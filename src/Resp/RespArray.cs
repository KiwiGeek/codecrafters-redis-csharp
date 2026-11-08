using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeCrafters.Redis.Resp;

public class RespArray(List<RespToken> value) : RespToken<List<RespToken>>, IRespDecodable<RespArray>
{

    public static RespArray Empty => new ([]);
    
    public override byte[] ToRespBytes()
    {
        List<byte> output =
        [
            Convert.ToByte('*'),
            ..System.Text.Encoding.UTF8.GetBytes(value.Count.ToString()),
            Convert.ToByte('\r'),
            Convert.ToByte('\n')
        ];
        
        foreach (RespToken token in value)
        {
            output.AddRange(token.ToRespBytes());
        }
        
        return output.ToArray();
    }

    public override string ToJson() => JsonSerializer.Serialize(value);

    public override List<RespToken> Value => value;
    public static RespArray Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        offset++;           // consume the *
        int items = RespUtilities.ReadLength(data, ref offset);

        List<RespToken> results = [];
        for (int i = 0; i < items; i++)
        {
            results.Add(RespDecoder.Decode(data.ToArray(), ref offset));
        }

        return new RespArray(results);
    }
}