using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class GeoPos : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();

        Array results = [];
        
        // determine if that set exists. if it doesn't, we return a RespArray of [number of items] of NullArrays.
        if (!context.SortedSets.ContainsKey(set))
        {
            foreach (Token i in input.Items[2..])
            {
                results.Items.Add(Array.Null);
            }
            return results;
        }
        
        // iterate across all the input arguments after the set name
        foreach (Token token in input.Items[2..])
        {
            // does this name exist in the set?
            if (!context.SortedSets[set].ContainsKey((token as BulkString)?.ToString()))
            {
                results.Items.Add(Array.Null);
            }
            else
            {
                Array posArray = [];
                posArray.Items.Add(BulkString.FromString("0"));
                posArray.Items.Add(BulkString.FromString("0"));
                results.Items.Add(posArray);
            }
        }

        return results;
        
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}