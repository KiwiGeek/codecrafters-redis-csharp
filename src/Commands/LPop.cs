using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LPop : ICommand
{
    static LPop()
    {
        Lists = Program.Lists;
    }

    private static readonly Dictionary<BulkString, List<Token>> Lists;
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        if (!Lists.ContainsKey(listName)) { Lists.Add(listName, []); }
        List<Token> list = Lists[listName];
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
}