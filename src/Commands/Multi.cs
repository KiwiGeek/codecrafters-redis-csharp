using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

public class Multi : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        context.Transactions = new List<Array>();
        return new SimpleString("OK");
    }
}