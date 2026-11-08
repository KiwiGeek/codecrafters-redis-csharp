using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CodeCrafters.Redis.Converters;

namespace CodeCrafters.Redis.Resp;

[JsonConverter(typeof(RespBulkStringConverter))]
public sealed class RespBulkString(byte[] value) : RespToken<byte[]>, IRespDecodable<RespBulkString>
{
    public override byte[] ToRespBytes()
    {
        List<byte> output =
        [
            Convert.ToByte('$'),
            ..System.Text.Encoding.UTF8.GetBytes(value.Length.ToString()),
            Convert.ToByte('\r'),
            Convert.ToByte('\n'),
            ..value,
            Convert.ToByte('\r'),
            Convert.ToByte('\n')
        ];
        return output.ToArray();
    }

    public override string ToJson()
    {
        return JsonSerializer.Serialize(this);
    }

    public override byte[] Value => value;

    public override string ToString() => Encoding.UTF8.GetString(value);

    public static RespBulkString FromString(string input)
    {
        return new RespBulkString(Encoding.UTF8.GetBytes(input));
    }
    
    public static RespBulkString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;       // consume the $
        int length = RespUtilities.ReadLength(data, ref offset);

        List<byte> result = [];
        for (int i = 0; i < length; i++)
        {
            result.Add(data[offset++]);
        }

        offset+=2;       // consume the /r/n
        return new RespBulkString(result.ToArray());
    }
}