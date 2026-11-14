using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;

namespace CodeCrafters.Redis.Resp;

[CollectionBuilder(typeof(RespArrayBuilder), nameof(RespArrayBuilder.Create))]
public class Array : Token<List<Token>>, IRespDecodable<Array>, IEnumerable<Token>
{
    
    public static Array Null => new (null!);
    private readonly List<Token>? _value;

    public Array(IEnumerable<Token>? value)
    {
        _value = value?.ToList();
    }

    public Array()
    {
        _value = new();
    }
    
    public List<Token> Items => _value!;
    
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
            
            foreach (Token token in _value)
            {
                output.AddRange(token.ToRespBytes());
            }
        }
        
        return output.ToArray();
    }

    public IEnumerator<Token> GetEnumerator() => Items.GetEnumerator();

    public override string ToString()
    {
        StringBuilder sb = new();
        sb.Append('[');
        foreach (Token token in _value!)
            sb.Append(token switch
            {
                SimpleString simpleString => simpleString.ToString(),
                BulkString bulkString => bulkString.ToString(),
                Integer integer => integer.ToString(),
                _ =>  throw new NotSupportedException($"Unsupported token type: {token.GetType().Name}")
            });
        sb.Append(']');
        return sb.ToString();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public static Array Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        if (data[offset..].StartsWith("*-1\r\n"u8))
        {
            offset += 5;
            return Null;
        }
        
        offset++;           // consume the *
        int items = RespUtilities.ReadLength(data, ref offset);

        List<Token> results = [];
        for (int i = 0; i < items; i++)
        {
            results.Add(RespDecoder.Decode(data.ToArray(), ref offset));
        }

        return [.. results];
    }
}

public static class RespArrayBuilder
{
    public static Array Create(ReadOnlySpan<Token> items) => new(items.ToArray());
}