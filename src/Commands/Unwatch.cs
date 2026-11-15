using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Unwatch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        context.WatchList.Clear();
        return new SimpleString("OK");
    }

    public static bool ExecuteDuringTransaction => true;
}