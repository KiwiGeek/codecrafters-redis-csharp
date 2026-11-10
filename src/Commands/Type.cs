using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract  class Type : ICommand
{
    
    static Type() { Variables = Program.Variables; }
    
    private static readonly Dictionary<RespBulkString, (RespBulkString, DateTime)> Variables;
    
    public static async Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString key = input.Items.ElementAt(1) as RespBulkString ?? throw new ArgumentException();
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