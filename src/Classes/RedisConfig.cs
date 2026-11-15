using CodeCrafters.Redis.Enums;

namespace CodeCrafters.Redis.Classes;

internal class RedisConfig
{
    internal required ushort Port { get; set; }
    internal required ReplicationRole ReplicationRole { get; set; }
}