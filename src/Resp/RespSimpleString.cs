using System.Text;
using CodeCrafters.Redis.Interfaces;

namespace CodeCrafters.Redis.Resp;

public sealed class RespSimpleString(string? value) : RespToken<string?>, IRespDecodable<RespSimpleString>, IStringable
{
    
    public static RespSimpleString Null => new (null);
    public override byte[] ToRespBytes()=> Encoding.UTF8.GetBytes($"+{value}\r\n");
    public string JustGiveMeAFuckingString() => value ?? "(nil)";
    
    public static RespSimpleString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;               // consume +
        StringBuilder sb = new();
        while (data[offset] != 0x0d)
        {
            sb.Append(data[offset++]);
        }

        offset += 2; // consume \r\n
        return new RespSimpleString(sb.ToString());
    }
    
}