using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Commands;

internal abstract  class Type : ICommand
{

    static Type()
    { 
        Variables = Program.Variables;
        Streams = Program.Streams;
    }
    
    private static readonly Dictionary<RespBulkString, (RespBulkString, DateTime)> Variables;
    private static readonly Dictionary<RespBulkString, RedisStream> Streams;
    
    public static async Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString key = input.Items.ElementAt(1) as RespBulkString ?? throw new ArgumentException();

        if (Streams.ContainsKey(key)) return new RespSimpleString("stream").ToRespBytes();
        
        RespArray getCommand = new ([RespBulkString.FromString("get"), key]);
        byte[] getByteArray = await Get.ExecuteAsync(getCommand);
        RespToken getToken = RespDecoder.Decode(getByteArray);
        if (getToken.Equals(RespBulkString.Null)) return new RespSimpleString("none").ToRespBytes();
        string typeString = "none";
        switch (getToken)
        {
            case RespBulkString:
            case RespSimpleString:
                typeString = "string";
                break;
        }
        

        return new RespSimpleString(typeString).ToRespBytes();
    }
}