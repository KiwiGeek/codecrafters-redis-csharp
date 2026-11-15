using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class XRead : ICommand
{
    
    private static readonly Dictionary<BulkString, RedisStream> Streams;
    private static readonly List<XReadBlockedRequest> BlockedQueue = new();
    
    static XRead() { Streams = Program.Streams; }

    public static void GotStreamItem(BulkString streamName, Context context)
    {
        // Clear out any expired queue items.
        BlockedQueue.RemoveAll(f=> f.CompletionSource.Task.IsCompleted);

        foreach (XReadBlockedRequest request in BlockedQueue)
        {
            if (request.Streams.Any(f => f.streamName.Equals(streamName)))
            {
                // we have a match; the easiest way to get a result
                // would be to ExecuteAsync again (now that we know there's a result)
                
                (BulkString streamName, EntryId start) requestWeFound = request.Streams.FirstOrDefault(f => f.streamName.Equals(streamName));

                Array fakedRequest = [];
                fakedRequest.Items.Add(BulkString.FromString("xread"));
                fakedRequest.Items.Add(BulkString.FromString("streams"));
                fakedRequest.Items.Add(requestWeFound.streamName);
                fakedRequest.Items.Add(BulkString.FromString(requestWeFound.start.ToString()));
                Token result = ExecuteAsync(fakedRequest, context).Result;
                request.CompletionSource.SetResult(result);
            }
        }
    }
    
    public static async Task<Token> ExecuteAsync(Array input, Context _)
    {
        await Task.Delay(1);
        
        // oh boy, do we have a blocking command?
        BulkString blockMaybe = input.Items.ElementAt(1) as BulkString ?? throw new ArgumentException();
        bool blockingRequested = false;
        int blockingMs = 0;
        if (blockMaybe.ToString().Equals("block", StringComparison.InvariantCultureIgnoreCase))
        {
            blockingRequested = true;
            blockingMs = int.Parse(input.Items.ElementAt(2).ToString()!);
            input.Items.RemoveAt(1);
            input.Items.RemoveAt(1);
        }
        
        bool needToBlock = blockingRequested;
        
        Array results = [];
        
        int numberOfStreams = (input.Items.Count - 1) / 2;

        List<(BulkString streamName, EntryId startId, RedisStream stream)> streams = [];
        
        for (int i = 2; i < 2 + numberOfStreams; i++)
        {
            BulkString streamName = (BulkString)input.Items.ElementAt(i);
            if (!Streams.TryGetValue(streamName, out RedisStream? redisStream)) return Array.Null;
            
            EntryId start;
            // handle "$" as a start point.
            if (input.Items.ElementAt(i + numberOfStreams).ToString().Equals("$"))
            {
                // we need to find the current max value in that list.
                start = redisStream.Entries.Last().Key;
            }
            else
            {
                start = EntryId.Parse(((BulkString)input.Items.ElementAt(i+numberOfStreams)).ToString().Contains('-') 
                 ? (BulkString)input.Items.ElementAt(i+numberOfStreams) 
                 : BulkString.FromString($"{input.Items.ElementAt(i+numberOfStreams)}-0"));
            }
            
            start = new EntryId(start.Milliseconds, start.Sequence + 1);
            streams.Add((streamName, start, redisStream));
        }

        foreach ((BulkString streamName, EntryId start, RedisStream stream) rs in streams)
        {
            Array stream = new();
            stream.Items.Add(rs.streamName);
            
            IEnumerable<KeyValuePair<EntryId, List<(BulkString Field, BulkString Value)>>> b =
                rs.stream.Entries.Where(f => f.Key >= rs.start);

            Array arrayOfEntries = new();
            
            foreach (KeyValuePair<EntryId, List<(BulkString Field, BulkString Value)>> entry in b)
            {
                Array thisEntry = new();
                thisEntry.Items.Add(BulkString.FromString(entry.Key.ToString()));
                Array entries = new();
                foreach ((BulkString inField, BulkString inValue) in entry.Value)
                {
                    entries.Items.Add(inField);
                    entries.Items.Add(inValue);
                    needToBlock = false;
                }
                thisEntry.Items.Add(entries);
                arrayOfEntries.Items.Add(thisEntry);
            }
            
            stream.Items.Add(arrayOfEntries);
            results.Items.Add(stream);
        }

        if (!needToBlock) return results;
        
        TaskCompletionSource<Token> tcs = new();
        TimeSpan timeout = blockingMs == 0 ? TimeSpan.Zero : TimeSpan.FromMilliseconds(blockingMs);
        List<(BulkString streamName, EntryId start)> blockingStreams = [];
        foreach ((BulkString streamName, EntryId start, RedisStream stream) rs in streams)
        {
            EntryId start = new EntryId(rs.start.Milliseconds, rs.start.Sequence - 1);
            blockingStreams.Add((rs.streamName, start));
        }
        XReadBlockedRequest blockedRequest = new(tcs, blockingStreams, timeout);
        BlockedQueue.Add(blockedRequest);
        await tcs.Task;
        return tcs.Task.Result;
    }
}