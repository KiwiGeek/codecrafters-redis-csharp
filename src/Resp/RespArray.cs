using System.Text;

namespace CodeCrafters.Redis.Resp;

public class RespArray : RespToken<List<RespToken>>, IRespDecodable<RespArray>
{
    private readonly List<RespToken> _value;

    public RespArray(List<RespToken> value)
    {
        _value = value;
    }

    public static RespArray Empty => new ([]);
    
    public List<RespToken> Items => _value;
    
    public override byte[] ToRespBytes()
    {
        List<byte> output =
        [
            Convert.ToByte('*'),
            ..Encoding.UTF8.GetBytes(_value.Count.ToString()),
            Convert.ToByte('\r'),
            Convert.ToByte('\n')
        ];
        
        foreach (RespToken token in _value)
        {
            output.AddRange(token.ToRespBytes());
        }
        
        return output.ToArray();
    }

    public override string JustGiveMeAFuckingString()
    {
        StringBuilder sb = new();
        sb.Append('[');
        foreach (RespToken token in _value)
            sb.Append(token.JustGiveMeAFuckingString());
        sb.Append(']');
        return sb.ToString();
    }
    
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