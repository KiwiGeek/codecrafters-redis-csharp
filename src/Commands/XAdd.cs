using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class XAdd : ICommand
{

    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString streamName = (BulkString)input.Items.ElementAt(1);
        EntryId entryId = GetEntryId(streamName, (BulkString)input.Items.ElementAt(2), context);
        if (!NotZeroZero(streamName, entryId)) return new SimpleError("ERR The ID specified in XADD must be greater than 0-0"); 
        if (!ValidEntryId(streamName, entryId, context)) return new SimpleError("ERR The ID specified in XADD is equal or smaller than the target stream top item");
        
        List<(BulkString key, BulkString value)> keyValueTuples = [];
        foreach (Token[] pair in input.Items.Skip(3).Chunk(2))
        {
            BulkString field = pair[0] as BulkString ?? throw new NullReferenceException();
            BulkString value = pair[1] as BulkString ?? throw new NullReferenceException();
            keyValueTuples.Add((field, value));
        }

        if (context.Streams.TryGetValue(streamName, out RedisStream? stream))
        {
            stream.Entries.Add(entryId, keyValueTuples);
        }
        else
        {
            RedisStream newStream = new();
            newStream.Entries.Add(entryId, keyValueTuples);
            context.Streams.Add(streamName, newStream);
        }

        XRead.GotStreamItem(streamName, context);
        return entryId;
    }

    private static EntryId GetEntryId(BulkString streamName, BulkString entryId, Context context)
    {
        // we have to determine the type of stream ID we were provided. It takes one of the following forms:
        // Explicit: 1526919030474-0
        // AutoGenerate Sequence: 1526919030474-*
        // AutoGenerate: *
        
        // if there's no *, it's explicit.
        string entryString = entryId.ToString();
        if (!entryString.Contains('*')) { return EntryId.Parse(entryId); }
        
        // if it's just '*', it's autogenerate everything. So let's cheat, and generate the milliseconds
        // and adjust the input, and then fail through to the other handling below.
        if (entryString == "*")
        {
            // get the unix millisecond timestamp
            entryString = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()}-*";
        }
        
        long milliseconds = long.Parse(entryString.Split('-').First());
        if (milliseconds == 0) return new EntryId(0, 1);
        
        // okay, let's see if there's a stream entry with that milliseconds. If there's not, the sequence we want is 0.
        // if there is, we get the max sequence and increment it by one.
        if (!context.Streams.TryGetValue(streamName, out RedisStream? stream)) return new EntryId(milliseconds, 0);
        EntryId latestEntry = stream.Entries.Last().Key;
        
        // if the milliseconds supplied is more than the milliseconds of the latest, return milliseconds,0
        if (milliseconds > latestEntry.Milliseconds) return new EntryId(milliseconds, 0);
        
        return new EntryId(milliseconds, latestEntry.Sequence + 1);
    
    }

    private static bool NotZeroZero(BulkString _, EntryId entryId) => !(entryId is { Milliseconds: 0, Sequence: 0 });
    
    private static bool ValidEntryId(BulkString streamName, EntryId entryId, Context context)
    {
        // are there any entries in the stream? If no, it's valid.
        if (!context.Streams.TryGetValue(streamName, out RedisStream? stream)) return true;
        
        // get the latest entry
        EntryId latestEntry = stream.Entries.Last().Key;
        
        // if the supplied milliseconds > latestEntry milliseconds, it's valid
        if (entryId.Milliseconds > latestEntry.Milliseconds) return true;
        if (entryId.Milliseconds < latestEntry.Milliseconds) return false;
        
        // if the supplied sequence > latestEntry sequence, it's valid
        if (entryId.Sequence > latestEntry.Sequence) return true;
        
        return false;
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}