using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;

namespace CodeCrafters.Redis;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        CommandLineSettings cliSettings = CommandLineParser.Parse(args);

        KeyValueDict config = new();
        if (cliSettings.Directory != null) config.Add("dir", cliSettings.Directory);
        if (cliSettings.DbFileName != null) config.Add("dbfilename", cliSettings.DbFileName);
        
        RedisConfig redisConfig = new()
        {
            Port = cliSettings.Port,
            Replication = new Replication
            {
                Role = cliSettings.ReplicaOfAddress != null
                    ? ReplicationRole.Slave
                    : ReplicationRole.Master,

                MasterAddress = cliSettings.ReplicaOfAddress,
                MasterPort = cliSettings.ReplicaOfPort,
                ReplicationOffset = 0,

                ReplicationId = cliSettings.ReplicaOfAddress != null
                    ? null
                    : Generators.Alphanumeric(40).ToLowerInvariant()
            },
            KeyValueConfig = config
        };

        RedisServer server = new(redisConfig);

        await server.RunAsync();
    }
}