using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Comparers;

public sealed class RespBulkStringComparer : IEqualityComparer<RespBulkString>
{
    public bool Equals(RespBulkString? x, RespBulkString? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;

        return x.Value.AsSpan().SequenceEqual(y.Value);
    }

    public int GetHashCode(RespBulkString obj)
    {
        HashCode hash = new();

        foreach (byte b in obj.Value)
            hash.Add(b);

        return hash.ToHashCode();
    }
}