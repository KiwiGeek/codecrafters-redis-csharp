using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Stream;

public readonly record struct StreamId(long Milliseconds, long Sequence)
    : IComparable<StreamId>, IStringable
{
    public int CompareTo(StreamId other)
    {
        int result = Milliseconds.CompareTo(other.Milliseconds);
        return result != 0
            ? result
            : Sequence.CompareTo(other.Sequence);
    }

    public override string ToString() => $"{Milliseconds}-{Sequence}";
    public string JustGiveMeAFuckingString() => ToString();
    
    public static StreamId Parse(RespBulkString entryId)
    {
        string[] parts = entryId.JustGiveMeAFuckingString().Split('-');

        return new StreamId(
            long.Parse(parts[0]),
            long.Parse(parts[1]));
    }
}