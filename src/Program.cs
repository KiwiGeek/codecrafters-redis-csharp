using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;

namespace CodeCrafters.Redis;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        CommandLineSettings cliSettings = CommandLineParser.Parse(args);

        RedisConfig config = new()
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
            }
        };

        RedisServer server = new(config);

        await server.RunAsync();
    }
}