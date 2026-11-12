using System.ComponentModel.DataAnnotations;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Commands;

public class XRange : ICommand
{
    
    private static readonly Dictionary<RespBulkString, RedisStream> Streams;
    
    static XRange() { Streams = Program.Streams; }
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString streamName = (RespBulkString)input.Items.ElementAt(1);
        RespBulkString startEntry = (RespBulkString)input.Items.ElementAt(2);
        RespBulkString endEntry = (RespBulkString)input.Items.ElementAt(3);
        
        if (startEntry.JustGiveMeAFuckingString().Equals("-")) startEntry = RespBulkString.FromString("0-1");
        if (endEntry.JustGiveMeAFuckingString().Equals("+")) endEntry = RespBulkString.FromString($"{long.MaxValue}-{long.MaxValue}");

        if (!Streams.TryGetValue(streamName, out RedisStream? redisStream)) 
            return Task.FromResult(RespArray.Null.ToRespBytes());

        EntryId start = EntryId.Parse(startEntry.JustGiveMeAFuckingString().Contains('-') 
            ? startEntry 
            : RespBulkString.FromString($"{startEntry}-0"));

        EntryId end = EntryId.Parse(startEntry.JustGiveMeAFuckingString().Contains('-')
            ? endEntry
            : RespBulkString.FromString($"{endEntry}-{long.MaxValue}"));

        RespArray results = new RespArray([]);

        IEnumerable<KeyValuePair<EntryId, List<(RespBulkString Field, RespBulkString Value)>>> b =
            redisStream.Entries.Where(f => f.Key >= start && f.Key <= end);

        foreach (KeyValuePair<EntryId, List<(RespBulkString Field, RespBulkString Value)>> entry in b)
        {
            RespArray thisEntry = new RespArray([]);
            thisEntry.Items.Add(RespBulkString.FromString(entry.Key.ToString()));
            RespArray entries = new RespArray([]);
            foreach ((RespBulkString inField, RespBulkString inValue) in entry.Value)
            {
                entries.Items.Add(inField);
                entries.Items.Add(inValue);
            }
            thisEntry.Items.Add(entries);
            results.Items.Add(thisEntry);
        }
        
        
        return Task.FromResult(results.ToRespBytes());
    }
}