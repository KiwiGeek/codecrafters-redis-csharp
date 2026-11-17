using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ReplConf : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        return new SimpleString("OK");
    }

    public static bool ExecuteDuringTransaction => false;
}