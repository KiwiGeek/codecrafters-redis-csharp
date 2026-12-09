using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Watch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        
        if (context.Transactions != null) 
            return new SimpleError("ERR WATCH inside MULTI is not allowed");

        foreach (Token t in input.Items[1..])
        {
            BulkString key = t as BulkString ?? throw new InvalidOperationException();

            if (context.Variables.ContainsKey(key))
            {
                Array fakeRequest = [];
                fakeRequest.Items.Add(BulkString.FromString("get"));
                fakeRequest.Items.Add(t);
                Token currentValue = await Get.ExecuteAsync(fakeRequest, [], context);
                context.WatchList.Add(key, currentValue);
            }
            else
            {
                context.WatchList.Add(key, null);
            }
            

        }
        
        return new SimpleString("OK");
    }
    
    public static bool ExecuteDuringTransaction => true;
    public static bool ExecuteDuringSubscription => false;

    internal static void UpdatedValue(BulkString key, Token newValue, Context context)
    {
        // are we watching that key?
        if (!context.WatchList.ContainsKey(key)) return;
        context.WatchList[key] = newValue;
    }
}