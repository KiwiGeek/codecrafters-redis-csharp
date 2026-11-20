using System.Net;
using System.Net.Sockets;
using System.Text;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    private static readonly Dictionary<BulkString, (Token, DateTime)> Variables = new(new BulkStringComparer());
    private static readonly Dictionary<BulkString, List<Token>> Lists = new(new BulkStringComparer());
    private static readonly Dictionary<BulkString, RedisStream> Streams = new(new BulkStringComparer());
    private static readonly Dictionary<string, CommandHandler> Commands = CommandHelpers.DiscoverCommands();
    private static RedisConfig _config = null!;
    private static readonly List<Socket> Replicas = [];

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
                ReplicationId = cliSettings.ReplicaOfAddress != null
                    ? null
                    : Generators.Alphanumeric(40).ToLowerInvariant()
            }
        };

        if (_config.Replication.Role == ReplicationRole.Slave)
        {
            // connect to the replication master
            TcpClient replicaClient = new();
            await replicaClient.ConnectAsync(_config.Replication.ReplicationEndPoint);
            _ = BeginHandshake(replicaClient.Client);
        }

        TcpListener server = new(IPAddress.Any, _config.Port);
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
            await using NetworkStream stream = new (client, ownsSocket: false);

            async Task SendCommandAsync(params string[] args)
            {
                Array command = new (args.Select(BulkString.FromString).ToList<Token>());
                await stream.WriteAsync(command.ToRespBytes());
            }

            // PING
            await SendCommandAsync("PING");
            await ReadLineAsync(stream); //             +PONG
            await SendCommandAsync("REPLCONF", "listening-port", _config.Port.ToString());
            await ReadLineAsync(stream); // +OK
            await SendCommandAsync("REPLCONF", "capa", "psync2");
            await ReadLineAsync(stream); // +OK
            await SendCommandAsync("PSYNC", "?", "-1");
            await ReadLineAsync(stream);
            await ReadRdbAsync(stream);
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
    }

    private static async Task<string> ReadLineAsync(System.IO.Stream stream)
    {
        using var buffer = new MemoryStream();
        byte[] single = new byte[1];

        while (true)
        {
            int read = await stream.ReadAsync(single);

            if (read == 0)
                throw new EndOfStreamException();

            if (single[0] == '\n')
                break;

            if (single[0] != '\r')
                buffer.WriteByte(single[0]);
        }

        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    private static async Task<byte[]> ReadRdbAsync(System.IO.Stream stream)
    {
        string header = await ReadLineAsync(stream);

        if (!header.StartsWith('$'))
            throw new InvalidDataException($"Unexpected RDB header: {header}");

        int length = int.Parse(header.AsSpan(1));

        byte[] rdb = new byte[length];
        await stream.ReadExactlyAsync(rdb);

        return rdb;
    }

    private static async Task BeginEventLoopAsync(Socket client)
    {
        Console.WriteLine($"Connected: {client.Connected}");
        Console.WriteLine($"Available: {client.Available}");
        Console.WriteLine($"Poll: {client.Poll(0, SelectMode.SelectRead)}");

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
                Config = _config,
                Replicas = Replicas,
            };

            using (client)
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];

                    int length = await client.ReceiveAsync(buffer);

                    if (length == 0)
                        break;
                    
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
                            await client.SendAsync(
                                new SimpleError($"Command '{input.Items.First()}' not found").ToRespBytes());
                        }
                        // are we: a) not in a transaction, or
                        //         b) that command is allowed during a transaction?
                        else if (context.Transactions == null || (foundCommand?.ExecuteDuringTransaction ?? false))
                        {
                            byte[] response = await foundCommand.ExecuteAsync(input, buffer[..length], context);
                            // if we're a replica, and we received a blank array back, don't sent it.
                            if (context.Config.Replication.Role == ReplicationRole.Slave && response.Length == 0) continue;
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