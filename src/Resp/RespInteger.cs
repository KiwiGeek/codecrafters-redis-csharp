using System.Numerics;
using System.Text;
using CodeCrafters.Redis.Interfaces;

namespace CodeCrafters.Redis.Resp;

public class RespInteger(long value) : RespToken<long>, IRespDecodable<RespInteger>, INumberable, ILongable
{
    public override byte[] ToRespBytes() => Encoding.UTF8.GetBytes($":{value}\r\n");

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

    public T JustGiveMeAFuckingNumber<T>() where T : INumber<T> => (T)Convert.ChangeType(value.ToString(), typeof(T));
    public long JustGiveMeAFuckingLong() => Convert.ToInt64(value.ToString());
}