using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ZAdd : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string setName = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        double score = double.Parse((input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException(), CultureInfo.InvariantCulture);
        string member = (input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        
        // does the SortedSet have a set with this name?
        if (!context.SortedSets.ContainsKey(setName))
        {
            context.SortedSets.Add(setName, new Dictionary<string, double>());
        }
        Dictionary<string, double> dictionary = context.SortedSets[setName];
        
        // we now need to determine if this is an update, or an add.
        if (dictionary.ContainsKey(member))
        {
            // it's an update; get a reference to the entry
            dictionary[member] = score;
            return new Integer(0);
        }
        else
        {
            // it's an add.
            dictionary.Add(member, score);
            return new Integer(1);
        }
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}