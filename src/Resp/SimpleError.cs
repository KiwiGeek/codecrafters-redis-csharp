using System.Text;

namespace CodeCrafters.Redis.Resp;

public sealed class SimpleError(string? value) : Token<string?>, IRespDecodable<SimpleError>
{
    public override byte[] ToRespBytes()=> Encoding.UTF8.GetBytes($"-{value}\r\n");
    
    public static SimpleError Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;               // consume +
        StringBuilder sb = new();
        while (data[offset] != 0x0d)
        {
            sb.Append((char)data[offset++]);
        }

        offset += 2; // consume \r\n
        return new SimpleError(sb.ToString());
    }
    
}