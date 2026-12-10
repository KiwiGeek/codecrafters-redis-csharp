using System.ComponentModel;
using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ZRange : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        int startIndex = int.Parse((input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException(), CultureInfo.InvariantCulture);
        int endIndex = int.Parse((input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException(), CultureInfo.InvariantCulture);
        if (!context.SortedSets.ContainsKey(set)) return new Array();
        Dictionary<string, double> setToSearch = context.SortedSets[set];
        
        // adapt negative indices
        if (startIndex < 0 && Math.Abs(startIndex) > setToSearch.Count) startIndex = 0;
        if (startIndex < 0) startIndex = setToSearch.Count + startIndex;
        if (endIndex < 0) endIndex = setToSearch.Count + endIndex;
        
        if (endIndex < startIndex) return new Array();
        if (endIndex > setToSearch.Count-1) endIndex = setToSearch.Count-1;
        
        Array result = [];
        
        // if the key does not exist?
        List<KeyValuePair<string, double>> sortedSet = setToSearch
            .OrderBy(x => x.Value)
            .ThenBy(x => x.Key, StringComparer.InvariantCulture)
            .ToList();

        for (int i = startIndex; i <= endIndex; i++)
        {
            result.Items.Add(BulkString.FromString(sortedSet.ElementAt(i).Key));
        }

        return result;
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}