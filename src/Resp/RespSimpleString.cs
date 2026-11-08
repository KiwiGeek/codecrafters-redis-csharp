using System.Text;
using System.Text.Json;

namespace CodeCrafters.Redis.Resp;

public sealed class RespSimpleString(string value) : RespToken<string>, IRespDecodable<RespSimpleString>
{
    public override byte[] ToRespBytes()
    {
        return Encoding.UTF8.GetBytes($"+{value}\r\n");
    }

    public override string ToJson()
    {
        return JsonSerializer.Serialize(value);
    }

    public override string Value { get; } = value;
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