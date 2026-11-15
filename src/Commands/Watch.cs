using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Watch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        
        if (context.Transactions != null) 
            return new SimpleError("ERR WATCH inside MULTI is not allowed");
        
        BulkString key = input.Items[1] as BulkString;
        
        // we need to get the current value
        Array fakeRequest = [];
        fakeRequest.Items.Add(BulkString.FromString("get"));
        fakeRequest.Items.Add(input.Items[1]);
        Token currentValue = await Get.ExecuteAsync(fakeRequest, context);
        
        context.WatchList.Add(key, currentValue);
        return new SimpleString("OK");
    }
    
    public static bool ExecuteDuringTransaction => true;

    internal static void UpdatedValue(BulkString key, Token newValue, Context context)
    {
        // are we watching that key?
        if (!context.WatchList.ContainsKey(key)) return;
        context.WatchList[key] = newValue;
    }
}