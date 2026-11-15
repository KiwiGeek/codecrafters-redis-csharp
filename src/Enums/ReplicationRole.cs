using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Enums;

public readonly record struct ReplicationRole(string Value)
{
    public static readonly ReplicationRole Master = new("master");
    public static readonly ReplicationRole Slave = new("slave");

    public static implicit operator BulkString(ReplicationRole role) => BulkString.FromString(role.Value);
    public static implicit operator string(ReplicationRole role) => role.Value;
    public override string ToString() => Value;
}