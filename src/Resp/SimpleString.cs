using System.Text;

namespace CodeCrafters.Redis.Resp;

public sealed class SimpleString(string? value) : Token<string?>, IRespDecodable<SimpleString>
{
    
    public static SimpleString Null => new (null);
    
    public override byte[] ToRespBytes()=> Encoding.UTF8.GetBytes($"+{value}\r\n");
    public override string ToString() => value ?? "(nil)";
    
    public static SimpleString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;               // consume +
        StringBuilder sb = new();
        while (data[offset] != 0x0d)
        {
            sb.Append(data[offset++]);
        }

        offset += 2; // consume \r\n
        return new SimpleString(sb.ToString());
    }
    
}