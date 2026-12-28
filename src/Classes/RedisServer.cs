using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Classes;

internal sealed class RedisServer
{
    private readonly Dictionary<BulkString, (Token, DateTime)> _variables = new(new BulkStringComparer());
    private readonly Dictionary<BulkString, List<Token>> _lists = new(new BulkStringComparer());
    private readonly Dictionary<BulkString, RedisStream> _streams = new(new BulkStringComparer());
    private readonly Dictionary<string, CommandHandler> _commands = CommandHelpers.DiscoverCommands();
    private readonly SocketSubscriptionMultiMap _subscriptions = new();
    private readonly List<(Socket Socket, long AcknowledgedOffset)> _replicas = [];
    private readonly List<string> _passwords = [];
    private readonly SortedSets _sortedSets = [];
    internal required RedisConfig RedisConfig;

    [SetsRequiredMembers]
    internal RedisServer(RedisConfig redisConfig)
    {
        RedisConfig = redisConfig;
        
        // if we were supplied a dbfilename, we should ingest that file.
        if (!RedisConfig.KeyValueConfig.ContainsKey("dbfilename") || !RedisConfig.KeyValueConfig.ContainsKey("dir")) return;
        if (!File.Exists(Path.Join(RedisConfig.KeyValueConfig["dir"], RedisConfig.KeyValueConfig["dbfilename"]))) return;
        RdbHelpers.ReadRdb(Path.Join(RedisConfig.KeyValueConfig["dir"], RedisConfig.KeyValueConfig["dbfilename"]), _variables, out _);
    }
    
    internal async Task RunAsync()
    {
        if (RedisConfig.Replication.Role == ReplicationRole.Slave)
        {
            TcpClient replicaClient = new();
            await replicaClient.ConnectAsync(RedisConfig.Replication.ReplicationEndPoint);
            _ = ConnectToMasterAsync(replicaClient);
        }

        TcpListener server = new(IPAddress.Any, RedisConfig.Port);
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
                await ReplicationHandshake.ExecuteAsync(client.Client, RedisConfig);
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
            RedisConfig = RedisConfig,
            Replicas = _replicas,
            BytesProcessed = 0,
            Subscriptions = _subscriptions,
            SortedSets = _sortedSets,
            Passwords = _passwords
        };
    }
}