using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Commands;

internal abstract class XRead : ICommand
{
    
    private static readonly Dictionary<RespBulkString, RedisStream> Streams;
    
    static XRead() { Streams = Program.Streams; }
    
    public static async Task<byte[]> ExecuteAsync(RespArray input)
    {
        await Task.Delay(1);
        
        RespBulkString streamName = (RespBulkString)input.Items.ElementAt(2);
        EntryId start = EntryId.Parse(((RespBulkString)input.Items.ElementAt(3)).JustGiveMeAFuckingString().Contains('-') 
            ? (RespBulkString)input.Items.ElementAt(3) 
            : RespBulkString.FromString($"{input.Items.ElementAt(3)}-0"));
        if (!Streams.TryGetValue(streamName, out RedisStream? redisStream)) return RespArray.Null.ToRespBytes();
        
        RespArray results = new RespArray([]);

        List<(RespBulkString streamName, RedisStream stream)> streams = [];
        
        // don't append, cos multiple streams are coming.
        streams.Add((streamName, redisStream));

        foreach ((RespBulkString streamName, RedisStream stream) rs in streams)
        {
            RespArray stream = new RespArray([]);
            stream.Items.Add(streamName);
            
            IEnumerable<KeyValuePair<EntryId, List<(RespBulkString Field, RespBulkString Value)>>> b =
                redisStream.Entries.Where(f => f.Key >= start);

            RespArray arrayOfEntries = new RespArray([]);
            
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
                arrayOfEntries.Items.Add(thisEntry);
            }
            
            stream.Items.Add(arrayOfEntries);
            results.Items.Add(stream);
        }

       

        return results.ToRespBytes();
    }
}