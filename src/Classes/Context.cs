using System.Net.Sockets;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

internal record Context
{
    internal required Socket Listener { get; init; }
    internal List<Array>? Transactions { get; set; }
    internal required Dictionary<BulkString, (Token, DateTime)> Variables { get; init; }
    internal required Dictionary<BulkString, List<Token>> Lists { get; init; }
    internal required Dictionary<BulkString, RedisStream> Streams { get; init; }
    internal required Dictionary<BulkString, Token?> WatchList { get; init; }
    internal required Dictionary<string, CommandHandler> Commands { get; init; }
    internal required RedisConfig Config { get; init; }
    internal required List<Socket> Replicas { get; init; }
    internal required int BytesProcessed { get; set; }
}