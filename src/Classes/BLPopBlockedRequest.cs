using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Classes;

public class BLPopBlockedRequest
{
    public TaskCompletionSource<byte[]> CompletionSource { get;  }
    private TimeSpan Timespan { get;  }
    public List<RespBulkString> ListKeys { get; }

    public BLPopBlockedRequest(TaskCompletionSource<byte[]> completionSource, TimeSpan timespan, List<RespBulkString> listKeys)
    {
        CompletionSource = completionSource;
        Timespan = timespan;
        ListKeys = listKeys;
        if (Timespan != TimeSpan.Zero)
        {
            // we have a time when we die. wait for it to expire, or for it to otherwise have completed.
            _ = WaitForTimeout();
        }
    }

    private async Task WaitForTimeout()
    {
        Task wait = Task.Delay(Timespan);
        await Task.WhenAny(wait, CompletionSource.Task);
        CompletionSource.TrySetResult(RespArray.Null.ToRespBytes());
    }
    
}