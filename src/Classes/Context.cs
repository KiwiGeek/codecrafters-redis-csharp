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
    internal required SortedSets SortedSets { get; init; }
    internal required RedisConfig RedisConfig { get; init; }
    internal required List<(Socket Socket, long AcknowledgedOffset)> Replicas { get; init; }
    internal long LastWriteOffset { get; set; }
    internal required int BytesProcessed { get; set; }
    internal required SocketSubscriptionMultiMap Subscriptions { get; init; }
    internal bool InSubscribeMode { get; set; }
    internal string UserName { get; set; } = "default";
    internal List<string> Passwords { get; set; } = [];
    internal bool Authenticated { get; set; } = false;
    
    internal void UpdateReplicaOffset(Socket socket, long offset)
    {
        lock (Replicas)
        {
            int index = Replicas.FindIndex(r => r.Socket == socket);

            if (index >= 0)
            {
                Replicas[index] = (
                    socket,
                    Math.Max(Replicas[index].AcknowledgedOffset, offset)
                );
            }
        }
    }
    
    internal int CountConfirmedReplicas(long offset)
    {
        lock (Replicas)
        {
            return Replicas.Count(r => r.AcknowledgedOffset >= offset);
        }
    }

    internal Socket[] GetReplicaSockets()
    {
        lock (Replicas)
        {
            return Replicas.Select(r => r.Socket).ToArray();
        }
    }
}