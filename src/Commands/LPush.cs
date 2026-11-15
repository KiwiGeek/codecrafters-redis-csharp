using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LPush : ICommand
{
    static LPush()
    {
        Lists = Program.Lists;
    }

    private static readonly Dictionary<BulkString, List<Token>> Lists;
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        if (!Lists.ContainsKey(listName)) { Lists.Add(listName, []); }
        List<Token> list = Lists[listName];
        int itemsWeAddedWhichWereConsumed = 0;
        for (int index = 2; index < input.Items.Count; index++)
        {
            Token value = input.Items.ElementAt(index);
            list.Insert(0, value);
            if (BlPop.GotListItem(listName)) itemsWeAddedWhichWereConsumed++;
        }

        return Lists[listName].Count + itemsWeAddedWhichWereConsumed;

    }
}