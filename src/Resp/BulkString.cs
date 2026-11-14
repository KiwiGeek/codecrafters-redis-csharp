using System.Text;

namespace CodeCrafters.Redis.Resp;

public sealed class BulkString : Token<byte[]>, IRespDecodable<BulkString>
{
    public static BulkString Null => new (null);
    public override string ToString() => Encoding.UTF8.GetString(_value!);

    public override bool Equals(object? obj) => obj is BulkString other && _value.AsSpan().SequenceEqual(other._value);
    public override int GetHashCode()
    {
        HashCode hash = new();

        foreach (byte b in _value!)
            hash.Add(b);

        return hash.ToHashCode();
    }

    private readonly byte[]? _value;

    private BulkString(byte[]? value)
    {
        _value = value;
    }
    
    public override byte[] ToRespBytes()
    {
        List<byte> output = [];
        if (_value is null)
        {
            output.AddRange([.. Encoding.UTF8.GetBytes("$-1\r\n")]);
        }
        else
        {
            output.AddRange([
                        Convert.ToByte('$'),
                        ..Encoding.UTF8.GetBytes(_value.Length.ToString()),
                        Convert.ToByte('\r'),
                        Convert.ToByte('\n'),
                        .._value,
                        Convert.ToByte('\r'),
                        Convert.ToByte('\n')
                    ]);
        }
       
        return output.ToArray();
    }


    public static BulkString FromString(string? input)
    {
        if (input == null) return Null;
        return new BulkString(Encoding.UTF8.GetBytes(input));
    }
    
    public static BulkString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        if (data[offset..].StartsWith("$-1\r\n"u8))
        {
            offset += 5;
            return Null;
        }

        offset++;       // consume the $
        int length = RespUtilities.ReadLength(data, ref offset);

        List<byte> result = [];
        for (int i = 0; i < length; i++)
        {
            result.Add(data[offset++]);
        }

        offset+=2;       // consume the \r\n
        return new BulkString(result.ToArray());
    }
}