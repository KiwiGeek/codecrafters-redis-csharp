using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Exec : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        if (context.Transactions == null)
        {
            return new SimpleError("ERR EXEC without MULTI");
        }
        
        // we need to verify that no WATCHed variables have had their values changed by someone other than us
        foreach (BulkString key in context.WatchList.Keys)
        {
            if (context.Variables.ContainsKey(key))
            {
             
                // was it null and it's not now?
                if (
                       (context.WatchList[key] == null && context.Variables[key].Item1 != null) 
                    || context.WatchList[key]!.ToString() != context.Variables[key].Item1.ToString()
                    )
                {
                    context.Transactions = null;
                    context.WatchList.Clear();
                    return Array.Null;
                }
            }
        }
        
        Array transResult = [];
        foreach (Array t in context.Transactions)
        {
            context.Commands.TryGetValue(((t.First() as BulkString)!).ToString() 
                                         ?? throw new InvalidOperationException(), out CommandHandler? foundCommand);

            byte[] transResponse = await foundCommand!.ExecuteAsync(t, [], context);
            Token transResponseToken = RespDecoder.Decode(transResponse);
            transResult.Items.Add(transResponseToken);
        }
        context.Transactions = null;
        context.WatchList.Clear();
        return new Array(transResult);
    }
    
    public static bool ExecuteDuringTransaction => true;
    public static bool ExecuteDuringSubscription => false;
}