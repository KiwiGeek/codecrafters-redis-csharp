using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class LRange : ICommand
{

    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        Array results = new ();
        if (!context.Lists.TryGetValue(listName, out List<Token>? list)) return results;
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
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}