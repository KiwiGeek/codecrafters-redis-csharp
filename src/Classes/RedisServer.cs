using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Classes;

internal sealed class RedisServer(RedisConfig redisConfig)
{
    private readonly Dictionary<BulkString, (Token, DateTime)> _variables = new(new BulkStringComparer());
    private readonly Dictionary<BulkString, List<Token>> _lists = new(new BulkStringComparer());
    private readonly Dictionary<BulkString, RedisStream> _streams = new(new BulkStringComparer());
    private readonly Dictionary<string, CommandHandler> _commands = CommandHelpers.DiscoverCommands();
    private readonly List<(Socket Socket, long AcknowledgedOffset)> _replicas = [];

    internal async Task RunAsync()
    {
        if (redisConfig.Replication.Role == ReplicationRole.Slave)
        {
            TcpClient replicaClient = new();
            await replicaClient.ConnectAsync(redisConfig.Replication.ReplicationEndPoint);
            _ = ConnectToMasterAsync(replicaClient);
        }

        TcpListener server = new(IPAddress.Any, redisConfig.Port);
        server.Start();

        try
        {
            while (true)
            {
                Socket client = await server.AcceptSocketAsync();
                _ = HandleConnectionAsync(client);
            }
        }
        finally
        {
            server.Stop();
        }
    }

    private async Task ConnectToMasterAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                await ReplicationHandshake.ExecuteAsync(client.Client, redisConfig);
                await HandleConnectionAsync(client.Client);
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"Replication error: {ex}");
            }
        }
    }

    private Task HandleConnectionAsync(Socket socket)
    {
        Context context = CreateContext(socket);
        RedisConnection connection = new(context);
        return connection.RunAsync();
    }

    private Context CreateContext(Socket socket)
    {
        return new Context
        {
            Listener = socket,
            Variables = _variables,
            Lists = _lists,
            Streams = _streams,
            Commands = _commands,
            WatchList = [],
            RedisConfig = redisConfig,
            Replicas = _replicas,
            BytesProcessed = 0
        };
    }
}