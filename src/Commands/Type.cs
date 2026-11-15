using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract  class Type : ICommand
{

    static Type()
    { 
        //Variables = Program.Variables;
        Streams = Program.Streams;
    }
    
    //private static readonly Dictionary<RespBulkString, (RespBulkString, DateTime)> Variables;
    private static readonly Dictionary<BulkString, RedisStream> Streams;
    
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new ArgumentException();

        if (Streams.ContainsKey(key)) return new SimpleString("stream");
        
        Array getCommand = new ([BulkString.FromString("get"), key]);
        byte[] getByteArray = await Get.ExecuteAsync(getCommand, context);
        Token getToken = RespDecoder.Decode(getByteArray);
        if (getToken.Equals(BulkString.Null)) return new SimpleString("none");
        string typeString = getToken switch
        {
            BulkString or SimpleString => "string",
            _ => "none"
        };

        return new SimpleString(typeString);
    }
}