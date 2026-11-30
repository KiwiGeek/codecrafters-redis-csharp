using System.Net.Sockets;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Helpers;

internal static class SocketExtensions
{
    internal static async Task SendAllAsync(
        this Socket socket, ReadOnlyMemory<byte> data)
    {
        while (!data.IsEmpty)
        {
            int sent = await socket.SendAsync(data, SocketFlags.None);

            if (sent == 0) throw new EndOfStreamException();

            data = data[sent..];
        }
    }

    internal static Task SendAllAsync(this Socket socket, Token token)
    {
        return socket.SendAllAsync(token.ToRespBytes().AsMemory());
    }
}