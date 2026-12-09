using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Discard : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        if (context.Transactions == null) return new SimpleError("ERR DISCARD without MULTI");
        context.Transactions = null;
        context.WatchList.Clear();
        return new SimpleString("OK");
    }
    
    public static bool ExecuteDuringTransaction => true;
    public static bool ExecuteDuringSubscription => false;
}