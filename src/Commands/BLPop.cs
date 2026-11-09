using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

public class BLPop : ICommand
{
    
    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;
    private static readonly SearchableQueue<BLPopBlockedRequest> BlockedQueue = new();
    
    static BLPop()
    {
        Lists = Program.Lists;
    }

    public static bool GotListItem(RespBulkString list)
    {
        // clear out completed items from the queue.
        BlockedQueue.RemoveAllWhere(f=> f.CompletionSource.Task.IsCompleted);

        BLPopBlockedRequest? earliestBlockedRequest = BlockedQueue.DequeueWhere(f=> f.ListKeys.Contains(list));
        if (earliestBlockedRequest == null) return false;     // nothing was waiting on this list.
        
        // pop the item from the queue so we can use it.
        RespToken value = Lists[list].First();
        Lists[list].RemoveAt(0);

        // the response is a RespArray of two elements: the list, and the value
        RespArray result = new RespArray([]);
        result.Items.Add(list);
        result.Items.Add(value);
        earliestBlockedRequest.CompletionSource.TrySetResult(result.ToRespBytes());
        return true;
    }

    public static async Task<byte[]> ExecuteAsync(RespArray input)
    {
        // clear out completed items from the queue.
        BlockedQueue.RemoveAllWhere(f=> f.CompletionSource.Task.IsCompleted);

        // for now we're only going to allow blpoping from one list.
        // todo: blpop multiple lists.
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new ArgumentException();
        double timeoutSeconds = Convert.ToDouble((input.Items.ElementAt(2) as RespBulkString)?.JustGiveMeAFuckingString());
        
        // we should see if that list has any items; if it does we pop it and return.
        if (Lists.ContainsKey(listName) && Lists[listName].Count > 0)
        {
            RespToken result = Lists[listName].First();
            Lists[listName].RemoveAt(0);
            return result.ToRespBytes();
        }
        
        // else, we don't have an item, so we need to create the background task
        TaskCompletionSource<byte[]> completionSource = new();
        TimeSpan timeout = timeoutSeconds == 0 ? TimeSpan.Zero : TimeSpan.FromSeconds(timeoutSeconds);
        List<RespBulkString> lists = [listName];
        BLPopBlockedRequest blockedRequest = new(completionSource, timeout, lists);
        BlockedQueue.Enqueue(blockedRequest);
        await completionSource.Task;
        return completionSource.Task.Result;
    }
}