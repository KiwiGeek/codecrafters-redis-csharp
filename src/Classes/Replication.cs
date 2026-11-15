using CodeCrafters.Redis.Enums;

namespace CodeCrafters.Redis.Classes;

internal class Replication
{
    internal required ReplicationRole Role { get; set; }
    internal string? MasterAddress { get; set; }
    internal ushort? MasterPort { get; set; }
}