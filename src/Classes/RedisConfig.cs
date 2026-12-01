namespace CodeCrafters.Redis.Classes;

internal class RedisConfig
{
    internal required ushort Port { get; set; }
    internal required Replication Replication { get; set; }
    internal required KeyValueDict KeyValueConfig { get; init; }
}