using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ZCard : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        if (!context.SortedSets.ContainsKey(set)) return new Integer(0);
        Dictionary<string, double> dictionary = context.SortedSets[set];
        return new Integer(dictionary.Count);
        
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}