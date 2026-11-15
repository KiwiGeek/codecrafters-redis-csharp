using System.Text;

namespace CodeCrafters.Redis.Resp;

public class Integer(long value) : Token<long>, IRespDecodable<Integer>
{
    private long _value = value;
    
    public override byte[] ToRespBytes() => Encoding.UTF8.GetBytes($":{_value}\r\n");

    public static Integer Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;   // consume +
        StringBuilder sb = new();
        while (data[offset] != 0x0d)
        {
            sb.Append((char)data[offset++]);
        }

        offset += 2;
        return new Integer(long.Parse(sb.ToString()));
    }

    public static implicit operator long(Integer value) => value._value;
    public static implicit operator Integer(long value) => new (value);
    public static implicit operator Integer(int value) => new (Convert.ToInt64(value));
    public override string ToString() => _value.ToString();
    
}