using System.Net.Sockets;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

internal static class ReplicationHandshake
{
    internal static async Task ExecuteAsync(Socket socket, RedisConfig config)
    {
        await using NetworkStream stream = new(socket, ownsSocket: false);

        await SendCommandAsync(stream, "PING");
        await stream.ReadLineAsync();
        await SendCommandAsync(stream, "REPLCONF", "listening-port", config.Port.ToString());
        await stream.ReadLineAsync();
        await SendCommandAsync(stream, "REPLCONF", "capa", "psync2");
        await stream.ReadLineAsync();
        await SendCommandAsync(stream, "PSYNC", "?", "-1");
        await stream.ReadLineAsync();
        await ReadRdbAsync(stream);
    }

    private static async Task SendCommandAsync(NetworkStream stream, params string[] args)
    {
        Array command = [.. args.Select(BulkString.FromString).ToList<Token>()];
        await stream.WriteAsync(command.ToRespBytes());
    }

    private static async Task ReadRdbAsync(NetworkStream stream)
    {
        string header = await stream.ReadLineAsync();

        if (!header.StartsWith('$'))
        {
            throw new InvalidDataException($"Unexpected RDB header: {header}");
        }

        int length = int.Parse(header.AsSpan(1));
        byte[] rdb = new byte[length];
        await stream.ReadExactlyAsync(rdb);
    }
}