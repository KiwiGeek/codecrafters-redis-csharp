using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Commands;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;
using Type = CodeCrafters.Redis.Commands.Type;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    internal static readonly Dictionary<BulkString, (Token, DateTime)> Variables = new (new BulkStringComparer());
    internal static readonly Dictionary<BulkString, List<Token>> Lists = new(new BulkStringComparer());
    internal static readonly Dictionary<BulkString, RedisStream> Streams = new(new BulkStringComparer());
    internal static List<Array>? Transactions;
    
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
                        if (Transactions != null)
                        {

                            if (input.Items.First() is BulkString multiCommand
                                && multiCommand.ToString().ToLowerInvariant() == "exec")
                            {
                                Array transResult = [];
                                foreach (Array t in Transactions)
                                {
                                    byte[] transResponse =await ExecuteCommand(t.First() as BulkString, t);
                                    Token transResponseToken = RespDecoder.Decode(transResponse);
                                    transResult.Items.Add(transResponseToken);
                                }
                                Transactions = null;
                                await client.SendAsync(new Array(transResult).ToRespBytes());
                                continue;
                            }
                            else
                            {
                                Transactions.Add(input);
                                await client.SendAsync(new SimpleString("QUEUED").ToRespBytes());
                                continue;
                            }
                        }
                        
                        BulkString command = input.Items.First() as BulkString ?? throw new InvalidOperationException();

                        byte[] response = await ExecuteCommand(command, input);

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

    private static async Task<byte[]> ExecuteCommand(BulkString command, Array input)
    {
        byte[] response = command.ToString().ToLowerInvariant() switch
        {
            "ping" => await Ping.ExecuteAsync(input),
            "echo" => await Echo.ExecuteAsync(input),
            "set"  => await Set.ExecuteAsync(input),
            "get"  => await Get.ExecuteAsync(input),
            "rpush" => await RPush.ExecuteAsync(input),
            "lrange" => await LRange.ExecuteAsync(input),
            "lpush" => await LPush.ExecuteAsync(input),
            "llen" => await LLen.ExecuteAsync(input),
            "lpop" => await LPop.ExecuteAsync(input),
            "blpop" => await BlPop.ExecuteAsync(input),
            "type" => await Type.ExecuteAsync(input),
            "xadd" => await XAdd.ExecuteAsync(input),
            "xrange" => await XRange.ExecuteAsync(input),
            "xread" => await XRead.ExecuteAsync(input),
            "incr" => await Incr.ExecuteAsync(input),
            "multi" => await Multi.ExecuteAsync(input),
            "exec" => await Exec.ExecuteAsync(input),
            _ => throw new InvalidOperationException(command.ToString().ToLowerInvariant())
        };
        return response;
    }
}