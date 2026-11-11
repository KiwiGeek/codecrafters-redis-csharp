using System.Text;
using CodeCrafters.Redis.Interfaces;

namespace CodeCrafters.Redis.Resp;

public class RespArray : RespToken<List<RespToken>>, IRespDecodable<RespArray>, IStringable
{
    
    public static RespArray Null => new (null!);
    private readonly List<RespToken>? _value;

    public RespArray(List<RespToken>? value)
    {
        _value = value;
    }

    public static RespArray Empty => new ([]);
    
    public List<RespToken> Items => _value;
    
    public override byte[] ToRespBytes()
    {
        List<byte> output = [];
        if (_value is null)
        {
            output.AddRange([..Encoding.UTF8.GetBytes("*-1\r\n")]);
        }
        else
        {
            output.AddRange([
                Convert.ToByte('*'),
                ..Encoding.UTF8.GetBytes(_value.Count.ToString()),
                Convert.ToByte('\r'),
                Convert.ToByte('\n')
            ]);
            
            foreach (RespToken token in _value)
            {
                output.AddRange(token.ToRespBytes());
            }
        }
        
        return output.ToArray();
    }

    public string JustGiveMeAFuckingString()
    {
        StringBuilder sb = new();
        sb.Append('[');
        foreach (RespToken token in _value)
            sb.Append(token switch
            {
                IStringable stringable => stringable.JustGiveMeAFuckingString(),
                ILongable longable => longable.JustGiveMeAFuckingLong(),
                _ =>  throw new NotSupportedException($"Unsupported token type: {token.GetType().Name}")
            });
        sb.Append(']');
        return sb.ToString();
    }
    
    public static RespArray Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        // todo: Handle decoding RespNullArray
        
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