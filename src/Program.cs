using System.Net;
using System.Net.Sockets;
using System.Runtime.Loader;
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
            await using NetworkStream stream = new(client, ownsSocket: false);

            async Task SendCommandAsync(NetworkStream ns, params string[] args)
            {
                Array command = [.. args.Select(BulkString.FromString).ToList<Token>()];
                await ns.WriteAsync(command.ToRespBytes());
            }

            // PING
            await SendCommandAsync(stream, "PING");
            await ReadLineAsync(stream); // +PONG
            await SendCommandAsync(stream, "REPLCONF", "listening-port", _config.Port.ToString());
            await ReadLineAsync(stream); // +OK
            await SendCommandAsync(stream, "REPLCONF", "capa", "psync2");
            await ReadLineAsync(stream); // +OK
            await SendCommandAsync(stream, "PSYNC", "?", "-1");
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
        using MemoryStream buffer = new ();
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

    private static async Task/*<byte[]>*/ ReadRdbAsync(System.IO.Stream stream)
    {
        string header = await ReadLineAsync(stream);

        if (!header.StartsWith('$'))
            throw new InvalidDataException($"Unexpected RDB header: {header}");

        int length = int.Parse(header.AsSpan(1));

        byte[] rdb = new byte[length];
        await stream.ReadExactlyAsync(rdb);

        //return rdb;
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
                Config = _config,
                Replicas = Replicas,
                BytesProcessed = 0
            };

            using (client)
            {
                byte[] buffer = new byte[8192];
                int buffered = 0;

                while (true)
                {
                    if (buffered == buffer.Length) System.Array.Resize(ref buffer, buffer.Length * 2);
                    int length = await client.ReceiveAsync(buffer.AsMemory(buffered), SocketFlags.None);
                    if (length == 0) break;
                    buffered += length;
                    int offset = 0;

                    while (offset < buffered)
                    {
                        int commandStart = offset;

                        // Do we have a complete command?
                        if (!RespDecoder.TryDecode(buffer.AsSpan(0, buffered), ref offset, out Token? token))
                        {
                            break;   // Nope; wait for more data.
                        }

                        try
                        {
                            Array input = token as Array ?? throw new InvalidOperationException();

                            // Extract only the bytes belonging to this command.
                            byte[] commandBytes = buffer[commandStart..offset];
                            
                            string commandName = (input.Items.First() as BulkString)?.ToString() ?? throw new InvalidOperationException();

                            Commands.TryGetValue(commandName, out CommandHandler? foundCommand);

                            if (foundCommand == null)
                            {
                                await SendAllAsync(client, new SimpleError($"Command '{commandName}' not found"));
                            }
                            else if (context.Transactions == null || foundCommand.ExecuteDuringTransaction)
                            {
                                byte[] response = await foundCommand.ExecuteAsync(input, commandBytes, context);
                                if (context.Config.Replication.Role == ReplicationRole.Slave && response.Length == 0)
                                {
                                    context.BytesProcessed += (offset-commandStart);
                                    continue;
                                }
                                await client.SendAsync(response);
                            }
                            else
                            {
                                context.Transactions.Add(input);
                                await SendAllAsync(client, new SimpleString("QUEUED"));
                            }
                            context.BytesProcessed += (offset-commandStart);
                        }
                        catch (Exception ex)
                        {
                            await Console.Error.WriteLineAsync($"Command error: {ex}");
                            await SendAllAsync(client, new SimpleError("ERR internal server error"));
                        }
                    }

                    // Move any unprocessed bytes to the beginning of the buffer.
                    if (offset > 0)
                    {
                        int remaining = buffered - offset;

                        buffer.AsSpan(offset, remaining)
                            .CopyTo(buffer.AsSpan());

                        buffered = remaining;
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

    private static async Task SendAllAsync(Socket client, ReadOnlyMemory<byte> data)
    {
        while (!data.IsEmpty)
        {
            int sent = await client.SendAsync(data, SocketFlags.None);
            if (sent == 0) throw new EndOfStreamException();
            data = data[sent..];
        }
    }

    private static Task SendAllAsync(Socket client, Token data) => SendAllAsync(client, data.ToRespBytes());
}