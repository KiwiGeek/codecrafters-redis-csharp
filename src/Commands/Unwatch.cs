using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Unwatch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        context.WatchList.Clear();
        return new SimpleString("OK");
    }

    public static bool ExecuteDuringTransaction => true;
    public static bool ExecuteDuringSubscription => false;
}