using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Commands;

internal abstract class XAdd : ICommand
{
    private static readonly Dictionary<RespBulkString, RedisStream> Streams;
    
    static XAdd() { Streams = Program.Streams; }
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString streamName = (RespBulkString)input.Items.ElementAt(1);
        EntryId entryId = GetEntryId(streamName, (RespBulkString)input.Items.ElementAt(2));
        if (!NotZeroZero(streamName, entryId)) return Task.FromResult(new RespSimpleError("ERR The ID specified in XADD must be greater than 0-0").ToRespBytes()); 
        if (!ValidEntryId(streamName, entryId)) return Task.FromResult(new RespSimpleError("ERR The ID specified in XADD is equal or smaller than the target stream top item").ToRespBytes());
        
        List<(RespBulkString key, RespBulkString value)> keyValueTuples = [];
        foreach (RespToken[] pair in input.Items.Skip(3).Chunk(2))
        {
            RespBulkString field = pair[0] as RespBulkString ?? throw new NullReferenceException();
            RespBulkString value = pair[1] as RespBulkString ?? throw new NullReferenceException();
            keyValueTuples.Add((field, value));
        }

        if (Streams.TryGetValue(streamName, out RedisStream? stream))
        {
            stream.Entries.Add(entryId, keyValueTuples);
        }
        else
        {
            RedisStream newStream = new();
            newStream.Entries.Add(entryId, keyValueTuples);
            Streams.Add(streamName, newStream);
        }

        return Task.FromResult(RespBulkString.FromString(entryId.JustGiveMeAFuckingString()).ToRespBytes());
    }

    private static EntryId GetEntryId(RespBulkString streamName, RespBulkString entryId)
    {
        // we have to determine the type of stream ID we were provided. It takes one of the following forms:
        // Explicit: 1526919030474-0
        // AutoGenerate Sequence: 1526919030474-*
        // AutoGenerate: *
        
        // if there's no *, it's explicit.
        string entryString = entryId.JustGiveMeAFuckingString();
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
        if (!Streams.TryGetValue(streamName, out RedisStream? stream)) return new EntryId(milliseconds, 0);
        EntryId latestEntry = stream.Entries.Last().Key;
        
        // if the milliseconds supplied is more than the milliseconds of the latest, return milliseconds,0
        if (milliseconds > latestEntry.Milliseconds) return new EntryId(milliseconds, 0);
        
        return new EntryId(milliseconds, latestEntry.Sequence + 1);
    
    }

    private static bool NotZeroZero(RespBulkString streamName, EntryId entryId) => !(entryId is { Milliseconds: 0, Sequence: 0 });
    
    private static bool ValidEntryId(RespBulkString streamName, EntryId entryId)
    {
        // are there any entries in the stream? If no, it's valid.
        if (!Streams.TryGetValue(streamName, out RedisStream? stream)) return true;
        
        // get the latest entry
        EntryId latestEntry = stream.Entries.Last().Key;
        
        // if the supplied milliseconds > latestEntry milliseconds, it's valid
        if (entryId.Milliseconds > latestEntry.Milliseconds) return true;
        if (entryId.Milliseconds < latestEntry.Milliseconds) return false;
        
        // if the supplied sequence > latestEntry sequence, it's valid
        if (entryId.Sequence > latestEntry.Sequence) return true;
        
        return false;
    }
}