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
        
        RespArray results = new RespArray([]);
        
        int numberOfStreams = (input.Items.Count - 1) / 2;

        List<(RespBulkString streamName, EntryId startId, RedisStream stream)> streams = [];
        
        // don't append, cos multiple streams are coming.
        for (int i = 2; i < 2 + numberOfStreams; i++)
        {
            RespBulkString streamName = (RespBulkString)input.Items.ElementAt(i);
            if (!Streams.TryGetValue(streamName, out RedisStream? redisStream)) return RespArray.Null.ToRespBytes();
            EntryId start = EntryId.Parse(((RespBulkString)input.Items.ElementAt(i+numberOfStreams)).JustGiveMeAFuckingString().Contains('-') 
                 ? (RespBulkString)input.Items.ElementAt(i+numberOfStreams) 
                 : RespBulkString.FromString($"{input.Items.ElementAt(i+numberOfStreams)}-0"));
                
            streams.Add((streamName, start, redisStream));
        }

        foreach ((RespBulkString streamName, EntryId start, RedisStream stream) rs in streams)
        {
            RespArray stream = new RespArray([]);
            stream.Items.Add(rs.streamName);
            
            IEnumerable<KeyValuePair<EntryId, List<(RespBulkString Field, RespBulkString Value)>>> b =
                rs.stream.Entries.Where(f => f.Key >= rs.start);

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