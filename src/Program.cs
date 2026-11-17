using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Serialization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Commands;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;
namespace CodeCrafters.Redis;

internal abstract class Program
{
    private static readonly Dictionary<BulkString, (Token, DateTime)> Variables = new (new BulkStringComparer());
    private static readonly Dictionary<BulkString, List<Token>> Lists = new(new BulkStringComparer());
    private static readonly Dictionary<BulkString, RedisStream> Streams = new(new BulkStringComparer());
    private static readonly Dictionary<string, CommandHandler> Commands = CommandHelpers.DiscoverCommands();
    private static RedisConfig _config = null!;
    
    private static async Task Main(string[] args)
    {
        CommandLineSettings cliSettings = CommandLineParser.Parse(args);
        
        _config = new RedisConfig() 
        {
            Port = cliSettings.Port,
            Replication = new Replication()
            {
                Role = cliSettings.ReplicaOfAddress != null ? ReplicationRole.Slave : ReplicationRole.Master,
                MasterAddress = cliSettings.ReplicaOfAddress,
                MasterPort = cliSettings.ReplicaOfPort,
                ReplicationOffset = cliSettings.ReplicaOfAddress != null ? null : 0,
                ReplicationId = cliSettings.ReplicaOfAddress != null ? null : Generators.Alphanumeric(40).ToLowerInvariant()
            }
        };
        
        if (_config.Replication.Role == ReplicationRole.Slave)
        {
            // connect to the replication master
            TcpClient replicaClient = new ();
            await replicaClient.ConnectAsync(_config.Replication.ReplicationEndPoint);
            _ = BeginHandshake(replicaClient.Client);
        }
        
        TcpListener server = new (IPAddress.Any, _config.Port);
        server.Start();
    
        while (true)
        {
            Socket client = await server.AcceptSocketAsync();
            Task _ = BeginEventLoopAsync(client);
        }
  
        // ReSharper disable once FunctionNeverReturns
    }

    private static async Task BeginHandshake(Socket client)
    {
        try
        {
            await client.SendAsync( new Array([BulkString.FromString("PING")]).ToRespBytes(), SocketFlags.None);
            _ = await client.ReceiveAsync(new byte[1024]);          // consume PONG
            await client.SendAsync(new Array([BulkString.FromString("REPLCONF"), BulkString.FromString("listening-port"), BulkString.FromString(_config.Port.ToString())]).ToRespBytes(), SocketFlags.None);
            _ = await client.ReceiveAsync(new byte[1024]);          // consume +OK
            await client.SendAsync(new Array([BulkString.FromString("REPLCONF"), BulkString.FromString("capa"), BulkString.FromString("psync2")]).ToRespBytes(), SocketFlags.None);
            _ = await client.ReceiveAsync(new byte[1024]);          // consume +OK
            await client.SendAsync(new Array([BulkString.FromString("PSYNC"), BulkString.FromString("?"), BulkString.FromString("-1")]).ToRespBytes(), SocketFlags.None);
            _ = await client.ReceiveAsync(new byte[1024]);          // consume +OK
            _ = BeginEventLoopAsync(client);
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
            Console.WriteLine("Client disconnected a. ");
        }
    }

    private static async Task BeginEventLoopAsync(Socket client)
    {
        try
        {
            Context context = new()
            {
                Listener = client,
                Variables = Variables,
                Lists = Lists,
                Streams = Streams,
                Commands = Commands,
                WatchList = [],
                Config = _config
            };

            using (client)
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int length = await client.ReceiveAsync(buffer);
                    if (length == 0) break; // Client disconnected normally.

                    try
                    {
                        Array input = RespDecoder.Decode(buffer[..length]) as Array ??
                                      throw new InvalidOperationException();

                        // get the command associated with what we just did; DON'T EXECUTE IT.
                        Commands.TryGetValue((input.Items.First() as BulkString).ToString()
                                             ?? throw new InvalidOperationException(),
                            out CommandHandler? foundCommand);

                        if (foundCommand == null)
                        {
                            await client.SendAsync(new SimpleError($"Command '{input.Items.First().ToString()}' not found").ToRespBytes());
                        }
                        // are we: a) not in a transaction, or
                        //         b) that command is allowed during a transaction?
                        else if (context.Transactions == null || (foundCommand?.ExecuteDuringTransaction ?? false))
                        {
                            byte[] response = await foundCommand.ExecuteAsync(input, context);
                            await client.SendAsync(response);
                        }
                        else
                        {
                            // we're in a transaction, so let us appends it.
                            context.Transactions.Add(input);
                            await client.SendAsync(new SimpleString("QUEUED").ToRespBytes());
                        }

                    }
                    catch (Exception ex)
                    {
                        await Console.Error.WriteLineAsync($"Command error: {ex}");
                        await client.SendAsync("-ERR internal server error\r\n"u8.ToArray());
                    }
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