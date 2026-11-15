using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

public class Watch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        BulkString key = input.Items[1] as BulkString;
        
        // we need to get the current value
        Array fakeRequest = [];
        fakeRequest.Items.Add(BulkString.FromString("get"));
        fakeRequest.Items.Add(input.Items[1]);
        Token currentValue = await Get.ExecuteAsync(fakeRequest, context);
        
        context.WatchList.Add(key, currentValue);
        return new SimpleString("OK");
    }
}