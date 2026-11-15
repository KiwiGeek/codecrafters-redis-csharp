using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

public class Exec : ICommand
{

    static readonly List<Array>? Transactions;
    
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        if (context.Transactions == null)
        {
            return new SimpleError("ERR EXEC without MULTI");
        }
        
        return new SimpleString("OK");
    }
}