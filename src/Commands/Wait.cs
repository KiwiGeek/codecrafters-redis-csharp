using System.Diagnostics;
using System.Net.Sockets;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Wait : ICommand
{
    public static async Task<Token> ExecuteAsync(
        Array input, byte[] rawRequest, Context context)
    {
        if (input.Items.Count < 3) throw new InvalidOperationException();

        int minReplicas = Convert.ToInt32(input.Items.ElementAt(1).ToString());
        int timeoutMs = Convert.ToInt32(input.Items.ElementAt(2).ToString());
        Stopwatch stopwatch = Stopwatch.StartNew();

        long targetOffset = context.LastWriteOffset;

        int confirmedReplicas = context.CountConfirmedReplicas(targetOffset);

        if (confirmedReplicas >= minReplicas) return new Integer(confirmedReplicas);

        Array getAck = [];
        getAck.Items.Add(BulkString.FromString("REPLCONF"));
        getAck.Items.Add(BulkString.FromString("GETACK"));
        getAck.Items.Add(BulkString.FromString("*"));

        byte[] request = getAck.ToRespBytes();

        context.RedisConfig.Replication.ReplicationOffset += request.Length;

        foreach (Socket socket in context.GetReplicaSockets())
        {
            await socket.SendAsync(request);
        }

        confirmedReplicas = context.CountConfirmedReplicas(targetOffset);

        while (confirmedReplicas < minReplicas && (timeoutMs == 0 || stopwatch.ElapsedMilliseconds < timeoutMs))
        {
            await Task.Delay(10);

            confirmedReplicas = context.CountConfirmedReplicas(targetOffset);
        }

        return new Integer(confirmedReplicas);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}