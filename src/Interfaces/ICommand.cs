using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Interfaces;

public interface ICommand
{
    static abstract Task<byte[]> ExecuteAsync(RespArray input);
}