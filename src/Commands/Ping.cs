using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Ping : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input)
    {
        return new SimpleString("PONG");
    }
}