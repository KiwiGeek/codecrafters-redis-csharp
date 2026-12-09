using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class RPush : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        if (!context.Lists.ContainsKey(listName)) { context.Lists.Add(listName, []); }
        List<Token> list = context.Lists[listName];
        int itemsWeAddedWhichWereConsumed = 0;
        for (int index = 2; index < input.Items.Count; index++)
        {
            Token value = input.Items.ElementAt(index);
            list.Add(value);
            if (BlPop.GotListItem(listName, context)) itemsWeAddedWhichWereConsumed++;
        }
        return context.Lists[listName].Count + itemsWeAddedWhichWereConsumed;
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}