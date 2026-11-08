using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Comparers;

public sealed class RespBulkStringComparer : IEqualityComparer<RespBulkString>
{
    public bool Equals(RespBulkString? x, RespBulkString? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;

        return x.ToRespBytes().AsSpan().SequenceEqual(y.ToRespBytes().AsSpan());
    }

    public int GetHashCode(RespBulkString obj)
    {
        HashCode hash = new();
        foreach (byte b in obj.ToRespBytes()) hash.Add(b);
        return hash.ToHashCode();
    }
}