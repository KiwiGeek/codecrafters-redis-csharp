using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ZRank : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string key = (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        
        // ensure the set exists?
        if (!context.SortedSets.ContainsKey(set)) return BulkString.Null;
        Dictionary<string, double> setToSearch = context.SortedSets[set];
        
        // if the key does not exist?
        if (!setToSearch.ContainsKey(key)) return BulkString.Null;
        List<KeyValuePair<string, double>> sortedSet = setToSearch
            .OrderBy(x => x.Value)
            .ThenBy(x => x.Key, StringComparer.InvariantCulture)
            .ToList();
       
        int index = sortedSet.FindIndex(x => x.Key == key);

        return new Integer(index);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}