using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    private static Dictionary<RespBulkString, RespBulkString> _variables = new (new RespBulkStringComparer());
    
    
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

                    // Client disconnected normally.
                    if (length == 0) break;

                    try
                    {
                        RespArray input = RespDecoder.Decode(buffer[..length]) as RespArray ?? throw new InvalidOperationException();
                        RespBulkString command = input.Value.First() as RespBulkString ?? throw new InvalidOperationException();

                        byte[] response = command.ToString().ToLowerInvariant() switch
                        {
                            "ping" => PingCommand(input),
                            "echo" => EchoCommand(input),
                            "set" => SetCommand(input),
                            "get" => GetCommand(input),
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

    private static byte[] PingCommand(RespArray _)
    {
        return "+PONG\r\n"u8.ToArray();
    }

    private static byte[] EchoCommand(RespArray input)
    {
        RespBulkString echoMessage = input.Value.Skip(1).First() as RespBulkString ?? throw new InvalidOperationException();
        return echoMessage.ToRespBytes();
    }

    public static byte[] CommandCommand(RespArray _)
    {
        return RespArray.Empty.ToRespBytes();
    }

    public static byte[] SetCommand(RespArray input)
    {
        RespBulkString key = input.Value.Skip(1).First() as RespBulkString ?? throw new InvalidOperationException();
        RespBulkString value = input.Value.Skip(2).First() as RespBulkString ?? throw new InvalidOperationException();
        _variables[key] = value;
        return new RespSimpleString("OK").ToRespBytes();
    }

    public static byte[] GetCommand(RespArray input)
    {
        RespBulkString key = input.Value.Skip(1).First() as RespBulkString ?? throw new InvalidOperationException();
        return !_variables.ContainsKey(key) 
            ? RespBulkString.Null.ToRespBytes() 
            : _variables[key].ToRespBytes();
    }
    
}