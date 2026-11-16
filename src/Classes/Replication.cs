using CodeCrafters.Redis.Enums;

namespace CodeCrafters.Redis.Classes;

internal class Replication
{
    internal required ReplicationRole Role { get; set; }
    internal string? MasterAddress { get; set; }
    internal ushort? MasterPort { get; set; }
    internal ulong? ReplicationOffset { get; set; }
    internal string? ReplicationId { get; set; }
}