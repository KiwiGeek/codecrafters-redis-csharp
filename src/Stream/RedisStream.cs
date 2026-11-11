using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Stream;

public class RedisStream
{
    public SortedDictionary<StreamId, List<(RespBulkString Field, RespBulkString Value)>> Entries { get; } = [];
}