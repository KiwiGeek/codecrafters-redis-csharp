using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LLen : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        return !context.Lists.TryGetValue(listName, out List<Token>? list) 
            ? new Integer(0) 
            : new Integer(list.Count);
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}