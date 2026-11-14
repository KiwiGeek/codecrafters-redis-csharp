using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

internal class XReadBlockedRequest
{
    
    internal TaskCompletionSource<Token> CompletionSource { get; }
    private TimeSpan Timespan { get; }
    internal List<(BulkString streamName, EntryId start)> Streams { get; }


    internal XReadBlockedRequest(
        TaskCompletionSource<Token> tcs, 
        List<(BulkString streamName, EntryId start)> streams, 
        TimeSpan timespan)
    {
        CompletionSource = tcs;
        Streams = streams;
        Timespan = timespan;
        if (Timespan != TimeSpan.Zero)
        {
            _ = WaitForTimeout();
        }
    }

    private async Task WaitForTimeout()
    {
        Task wait = Task.Delay(Timespan);
        await Task.WhenAny(wait, CompletionSource.Task);
        CompletionSource.TrySetResult(Array.Null);
    }
}