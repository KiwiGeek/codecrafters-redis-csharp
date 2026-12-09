using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal interface ICommand
{
    static abstract Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context);
    static abstract bool ExecuteDuringTransaction { get; }
    static abstract bool ExecuteDuringSubscription { get; } 
}