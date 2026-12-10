using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ZScore : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string key = (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        if (!context.SortedSets.ContainsKey(set)) return BulkString.Null;
        Dictionary<string, double> dictionary = context.SortedSets[set];
        if (!dictionary.ContainsKey(key)) return BulkString.Null;
        double score = dictionary[key];
        return BulkString.FromString(score.ToString(CultureInfo.InvariantCulture));
    }
    

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}