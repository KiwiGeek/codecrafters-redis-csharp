using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Stream;

public readonly record struct EntryId(long Milliseconds, long Sequence)
    : IComparable<EntryId>, IStringable
{
    public int CompareTo(EntryId other)
    {
        int result = Milliseconds.CompareTo(other.Milliseconds);
        return result != 0
            ? result
            : Sequence.CompareTo(other.Sequence);
    }
    
    public static bool operator <(EntryId left, EntryId right)
        => left.CompareTo(right) < 0;

    public static bool operator >(EntryId left, EntryId right)
        => left.CompareTo(right) > 0;

    public static bool operator <=(EntryId left, EntryId right)
        => left.CompareTo(right) <= 0;

    public static bool operator >=(EntryId left, EntryId right)
        => left.CompareTo(right) >= 0;

    public override string ToString() => $"{Milliseconds}-{Sequence}";
    public string JustGiveMeAFuckingString() => ToString();
    
    public static EntryId Parse(RespBulkString entryId)
    {
        string[] parts = entryId.JustGiveMeAFuckingString().Split('-');

        return new EntryId(
            long.Parse(parts[0]),
            long.Parse(parts[1]));
    }
}