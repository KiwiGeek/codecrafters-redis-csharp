using System.Net.Sockets;
using CodeCrafters.Redis.Comparers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

public record Context
{
    public required Socket Listener { get; init; }
    public List<Array>? Transactions { get; set; }
    public required Dictionary<BulkString, (Token, DateTime)> Variables { get; init; }
    public required Dictionary<BulkString, List<Token>> Lists { get; init; }
    public required Dictionary<BulkString, RedisStream> Streams { get; init; }
    public required Dictionary<BulkString, Token> WatchList { get; init; }

}