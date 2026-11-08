using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class Echo : ICommand 
{
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString echoMessage = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        return Task.FromResult(echoMessage.ToRespBytes());
    }
}