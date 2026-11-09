using System.Text;

namespace CodeCrafters.Redis.Resp;

public class RespInteger(long value) : RespToken<long>, IRespDecodable<RespInteger>
{
    public override byte[] ToRespBytes() => Encoding.UTF8.GetBytes($":{value}\r\n");

    public override string JustGiveMeAFuckingString() => value.ToString();
    public long JustGiveMeAFuckingLong() => Convert.ToInt64(value.ToString());

    public static RespInteger Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;   // consume +
        StringBuilder sb = new();
        while (data[offset] != 0x0d)
        {
            sb.Append(data[offset++]);
        }

        offset += 2;
        return new RespInteger(long.Parse(sb.ToString()));
    }
    
}