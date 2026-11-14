using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

public class Multi : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input)
    {
        Program.Transactions = new();
        return new SimpleString("OK");
    }
}