using System.Text;

namespace CodeCrafters.Redis.Resp;

public sealed class RespSimpleString(string? value) : RespToken<string?>, IRespDecodable<RespSimpleString>
{
    public override byte[] ToRespBytes()=> Encoding.UTF8.GetBytes($"+{value}\r\n");
    public override string JustGiveMeAFuckingString() => value ?? "(nil)";
    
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