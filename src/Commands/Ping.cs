using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class Ping : ICommand
{
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        return Task.FromResult("+PONG\r\n"u8.ToArray());
    }
}