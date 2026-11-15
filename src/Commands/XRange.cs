using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class XRange : ICommand
{
    
    private static readonly Dictionary<BulkString, RedisStream> Streams;
    
    static XRange() { Streams = Program.Streams; }
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        BulkString streamName = (BulkString)input.Items.ElementAt(1);
        BulkString startEntry = (BulkString)input.Items.ElementAt(2);
        BulkString endEntry = (BulkString)input.Items.ElementAt(3);
        
        if (startEntry.ToString().Equals("-")) startEntry = BulkString.FromString("0-1");
        if (endEntry.ToString().Equals("+")) endEntry = BulkString.FromString($"{long.MaxValue}-{long.MaxValue}");

        if (!Streams.TryGetValue(streamName, out RedisStream? redisStream)) return Array.Null;

        EntryId start = EntryId.Parse(startEntry.ToString().Contains('-') 
            ? startEntry 
            : BulkString.FromString($"{startEntry}-0"));

        EntryId end = EntryId.Parse(startEntry.ToString().Contains('-')
            ? endEntry
            : BulkString.FromString($"{endEntry}-{long.MaxValue}"));

        Array results = new();

        IEnumerable<KeyValuePair<EntryId, List<(BulkString Field, BulkString Value)>>> b =
            redisStream.Entries.Where(f => f.Key >= start && f.Key <= end);

        foreach (KeyValuePair<EntryId, List<(BulkString Field, BulkString Value)>> entry in b)
        {
            Array thisEntry = new();
            thisEntry.Items.Add(BulkString.FromString(entry.Key.ToString()));
            Array entries = new();
            foreach ((BulkString inField, BulkString inValue) in entry.Value)
            {
                entries.Items.Add(inField);
                entries.Items.Add(inValue);
            }
            thisEntry.Items.Add(entries);
            results.Items.Add(thisEntry);
        }
        
        return results;
    }
}