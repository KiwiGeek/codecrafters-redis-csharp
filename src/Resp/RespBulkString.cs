using System.Text;
using CodeCrafters.Redis.Interfaces;

namespace CodeCrafters.Redis.Resp;

public sealed class RespBulkString : RespToken<byte[]>, IRespDecodable<RespBulkString>, IStringable
{
    public static RespBulkString Null => new (null);
    public string JustGiveMeAFuckingString() => Encoding.UTF8.GetString(_value ?? "(nil)"u8);
    public override string ToString() => Encoding.UTF8.GetString(_value!);

    public override bool Equals(object? obj) => obj is RespBulkString other && _value.AsSpan().SequenceEqual(other._value);
    public override int GetHashCode()
    {
        HashCode hash = new();

        foreach (byte b in _value)
            hash.Add(b);

        return hash.ToHashCode();
    }

    private readonly byte[]? _value;

    private RespBulkString(byte[]? value)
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


    public static RespBulkString FromString(string? input)
    {
        if (input == null) return Null;
        return new RespBulkString(Encoding.UTF8.GetBytes(input));
    }
    
    public static RespBulkString Decode(ReadOnlySpan<byte> data, ref int offset)
    {
        // todo: Handle decoding RespNullBulkString
        
        offset++;       // consume the $
        int length = RespUtilities.ReadLength(data, ref offset);

        List<byte> result = [];
        for (int i = 0; i < length; i++)
        {
            result.Add(data[offset++]);
        }

        offset+=2;       // consume the \r\n
        return new RespBulkString(result.ToArray());
    }
}