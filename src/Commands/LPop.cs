using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LPop : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        if (!context.Lists.ContainsKey(listName)) { context.Lists.Add(listName, []); }
        List<Token> list = context.Lists[listName];
        // single item
        if (input.Items.Count == 2)
        {
            Token result = list.First();
            list.RemoveAt(0);
            return result;
        }

        long numberToPop = Convert.ToInt64((input.Items[2]).ToString());
        Array results = new();
        for (int i = 0; i < numberToPop; i++)
        {
            try
            {
                results.Items.Add(list.First());
                list.RemoveAt(0);
            }
            catch
            {
                // ignored
            }
        }

        return results;
        
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}