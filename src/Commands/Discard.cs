using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

public class Discard : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        if (context.Transactions == null) return new SimpleError("ERR DISCARD without MULTI");
        context.Transactions = null;
        return new SimpleString("OK");
    }
}