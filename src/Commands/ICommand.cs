using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal interface ICommand
{
    static abstract Task<Token> ExecuteAsync(Array input, Context context);
    static abstract bool ExecuteDuringTransaction { get; }
}