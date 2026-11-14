using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Comparers;

public sealed class BulkStringComparer : IEqualityComparer<BulkString>
{
    public bool Equals(BulkString? x, BulkString? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;

        return x.ToRespBytes().AsSpan().SequenceEqual(y.ToRespBytes().AsSpan());
    }

    public int GetHashCode(BulkString obj)
    {
        HashCode hash = new();
        foreach (byte b in obj.ToRespBytes()) hash.Add(b);
        return hash.ToHashCode();
    }
}