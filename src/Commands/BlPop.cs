using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class BlPop : ICommand
{
    private static readonly SearchableQueue<BlPopBlockedRequest> BlockedQueue = new();

    public static bool GotListItem(BulkString list, Context context)
    {
        // clear out completed items from the queue.
        BlockedQueue.RemoveAllWhere(f=> f.CompletionSource.Task.IsCompleted);

        BlPopBlockedRequest? earliestBlockedRequest = BlockedQueue.DequeueWhere(f=> f.ListKeys.Contains(list));
        if (earliestBlockedRequest == null) return false;     // nothing was waiting on this list.
        
        // pop the item from the queue so we can use it.
        Token value = context.Lists[list].First();
        context.Lists[list].RemoveAt(0);

        // the response is a RespArray of two elements: the list, and the value
        Array result = new();
        result.Items.Add(list);
        result.Items.Add(value);
        earliestBlockedRequest.CompletionSource.TrySetResult(result);
        return true;
    }

    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        // clear out completed items from the queue.
        BlockedQueue.RemoveAllWhere(f=> f.CompletionSource.Task.IsCompleted);

        // for now, we're only going to allow BlPopping from one list.
        BulkString listName = input.Items.ElementAt(1) as BulkString ?? throw new ArgumentException();
        double timeoutSeconds = Double.Parse((input.Items.ElementAt(2).ToString()!), CultureInfo.InvariantCulture);
        
        // we should see if that list has any items; if it contains entries we pop it and return.
        if (context.Lists.ContainsKey(listName) && context.Lists[listName].Count > 0)
        {
            Token result = context.Lists[listName].First();
            context.Lists[listName].RemoveAt(0);
            return result;
        }
        
        // else, we don't have an item, so we need to create the background task
        TaskCompletionSource<Token> completionSource = new();
        TimeSpan timeout = timeoutSeconds == 0 ? TimeSpan.Zero : TimeSpan.FromSeconds(timeoutSeconds);
        List<BulkString> lists = [listName];
        BlPopBlockedRequest blockedRequest = new(completionSource, timeout, lists);
        BlockedQueue.Enqueue(blockedRequest);
        await completionSource.Task;
        return completionSource.Task.Result;
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}