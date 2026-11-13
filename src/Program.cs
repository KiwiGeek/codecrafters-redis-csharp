using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Commands;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Type = CodeCrafters.Redis.Commands.Type;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    internal static readonly Dictionary<RespBulkString, (RespBulkString, DateTime)> Variables = new (new RespBulkStringComparer());
    internal static readonly Dictionary<RespBulkString, List<RespToken>> Lists = new(new RespBulkStringComparer());
    internal static readonly Dictionary<RespBulkString, RedisStream> Streams = new(new RespBulkStringComparer());
    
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
                        RespArray input = RespDecoder.Decode(buffer[..length]) as RespArray ?? throw new InvalidOperationException();
                        RespBulkString command = input.Items.First() as RespBulkString ?? throw new InvalidOperationException();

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
                            "blpop" => await BLPop.ExecuteAsync(input),
                            "type" => await Type.ExecuteAsync(input),
                            "xadd" => await XAdd.ExecuteAsync(input),
                            "xrange" => await XRange.ExecuteAsync(input),
                            "xread" => await XRead.ExecuteAsync(input),
                            _ => throw new NotImplementedException(command.ToString().ToLowerInvariant())
                        };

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

    
}