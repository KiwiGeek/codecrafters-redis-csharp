using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LRange : ICommand
{

    static LRange()
    {
        Lists = Program.Lists;
    }
    
    private static readonly Dictionary<BulkString, List<Token>> Lists;
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        Array results = new ();
        if (!Lists.TryGetValue(listName, out List<Token>? list)) return results;
        int startRangeIndex = int.Parse(input.Items.ElementAt(2).ToString()!);
        int endRangeIndex =  int.Parse(input.Items.ElementAt(3).ToString()!);
        if (startRangeIndex < 0) startRangeIndex = list.Count + startRangeIndex;
        if (endRangeIndex < 0) endRangeIndex = list.Count + endRangeIndex;
        for (int index = startRangeIndex; index <= endRangeIndex; index++)
        {
            try
            {
                results.Items.Add(list.ElementAt(index));
            }
            catch
            {
                // ignored, it's an out of index, probably.
            }
        }
        return results;
    }
}