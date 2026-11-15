using System.Text;

namespace CodeCrafters.Redis.Resp;

public sealed class SimpleString(string? value) : Token<string?>, IRespDecodable<SimpleString>
{
    
    public static SimpleString Null => new (null);
    
    public override byte[] ToRespBytes()=> Encoding.UTF8.GetBytes($"+{value}\r\n");
    public override string ToString() => value ?? "(nil)";
    
    public static SimpleString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++; // consume +
        int start = offset;
        while (data[offset] != 0x0d) offset++;
        string value = Encoding.UTF8.GetString(data[start..offset]);
        offset += 2; // consume \r\n

        return new SimpleString(value);
    }
    
}