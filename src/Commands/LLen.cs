using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LLen : ICommand
{
    static LLen() { Lists = Program.Lists; }

    private static readonly Dictionary<BulkString, List<Token>> Lists;
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        return !Lists.TryGetValue(listName, out List<Token>? list) 
            ? new Integer(0) 
            : new Integer(list.Count);
    }
}