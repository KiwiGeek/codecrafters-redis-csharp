using System.Net;
using System.Net.Sockets;
using System.Reflection;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Commands;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;
using Type = CodeCrafters.Redis.Commands.Type;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    private static readonly Dictionary<BulkString, (Token, DateTime)> Variables = new (new BulkStringComparer());
    private static readonly Dictionary<BulkString, List<Token>> Lists = new(new BulkStringComparer());
    private static readonly Dictionary<BulkString, RedisStream> Streams = new(new BulkStringComparer());
    
    private static async Task Main()
    {
        TcpListener server = new (IPAddress.Any, 6379);
        server.Start();
                
        while (true)
        {
            Socket client = await server.AcceptSocketAsync();
            Task _ = BeginEventLoopAsync(client);
        }
        // ReSharper disable once FunctionNeverReturns
    }

    private static async Task BeginEventLoopAsync(Socket client)
    {
        Context conn = new()
        {
            Listener = client,
            Variables = Variables,
            Lists = Lists,
            Streams = Streams,
            WatchList = []
        };
        
        using (client)
        {
            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int length = await client.ReceiveAsync(buffer);
                    if (length == 0) break;  // Client disconnected normally.

                    try
                    {
                        Array input = RespDecoder.Decode(buffer[..length]) as Array ?? throw new InvalidOperationException();
                        
                        // are we in a transaction state? If so, we add it to the transaction queue 
                        // Unless we just did an EXEC
                        if (conn.Transactions != null 
                            && input.Items.First() is BulkString discardCommand 
                            && discardCommand.ToString().ToLowerInvariant() != "discard")
                        {
                            if (input.Items.First() is BulkString multiCommand
                                && multiCommand.ToString().ToLowerInvariant() == "exec")
                            {
                                Array transResult = [];
                                foreach (Array t in conn.Transactions)
                                {
                                    byte[] transResponse = await ExecuteCommand(t.First() as BulkString, t, conn);
                                    Token transResponseToken = RespDecoder.Decode(transResponse);
                                    transResult.Items.Add(transResponseToken);
                                }
                                conn.Transactions = null;
                                await client.SendAsync(new Array(transResult).ToRespBytes());
                                continue;
                            }
                            else
                            {
                                conn.Transactions.Add(input);
                                await client.SendAsync(new SimpleString("QUEUED").ToRespBytes());
                                continue;
                            }
                        }
                        
                        BulkString command = input.Items.First() as BulkString ?? throw new InvalidOperationException();

                        byte[] response = await ExecuteCommand(command, input, conn);

                        await client.SendAsync(response);
                    }
                    catch (Exception ex)
                    {
                        await Console.Error.WriteLineAsync($"Command error: {ex}");
                        await client.SendAsync("-ERR internal server error\r\n"u8.ToArray());
                    }
                }
            }
            catch (SocketException ex)
            {
                await Console.Error.WriteLineAsync($"Socket error: {ex}");
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"Client error: {ex}");
            }
            finally
            {
                Console.WriteLine("Client disconnected.");
            }
        }
    }

    private static async Task<byte[]> ExecuteCommand(BulkString command, Array input, Context context)
    {
        byte[] response = command.ToString().ToLowerInvariant() switch
        {
            "ping"    => await        Ping.ExecuteAsync(input, context),
            "echo"    => await        Echo.ExecuteAsync(input, context),
            "set"     => await         Set.ExecuteAsync(input, context),
            "get"     => await         Get.ExecuteAsync(input, context),
            "rpush"   => await       RPush.ExecuteAsync(input, context),
            "lrange"  => await      LRange.ExecuteAsync(input, context),
            "lpush"   => await       LPush.ExecuteAsync(input, context),
            "llen"    => await        LLen.ExecuteAsync(input, context),
            "lpop"    => await        LPop.ExecuteAsync(input, context),
            "blpop"   => await       BlPop.ExecuteAsync(input, context),
            "type"    => await        Type.ExecuteAsync(input, context),
            "xadd"    => await        XAdd.ExecuteAsync(input, context),
            "xrange"  => await      XRange.ExecuteAsync(input, context),
            "xread"   => await       XRead.ExecuteAsync(input, context),
            "incr"    => await        Incr.ExecuteAsync(input, context),
            "multi"   => await       Multi.ExecuteAsync(input, context),
            "exec"    => await        Exec.ExecuteAsync(input, context),
            "discard" => await     Discard.ExecuteAsync(input, context),
            "watch"   => await       Watch.ExecuteAsync(input, context),
            _         => throw new InvalidOperationException(command.ToString().ToLowerInvariant())
        };
        return response;
    }
}