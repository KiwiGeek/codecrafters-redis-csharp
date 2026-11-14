using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

internal class BlPopBlockedRequest
{
    internal TaskCompletionSource<Token> CompletionSource { get;  }
    private TimeSpan Timespan { get;  }
    internal List<BulkString> ListKeys { get; }

    internal BlPopBlockedRequest(TaskCompletionSource<Token> completionSource, TimeSpan timespan, List<BulkString> listKeys)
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
        CompletionSource.TrySetResult(Array.Null);
    }
    
}