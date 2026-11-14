using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Stream;

public class RedisStream
{
    public SortedDictionary<EntryId, List<(BulkString Field, BulkString Value)>> Entries { get; } = [];
}