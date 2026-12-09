using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract  class Type : ICommand
{

    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new ArgumentException();

        if (context.Streams.ContainsKey(key)) return new SimpleString("stream");
        
        Array getCommand = [BulkString.FromString("get"), key];
        byte[] getByteArray = await Get.ExecuteAsync(getCommand, [], context);
        Token getToken = RespDecoder.Decode(getByteArray);
        if (getToken.Equals(BulkString.Null)) return new SimpleString("none");
        string typeString = getToken switch
        {
            BulkString or SimpleString => "string",
            _ => "none"
        };

        return new SimpleString(typeString);
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}