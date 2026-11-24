namespace CodeCrafters.Redis.Resp;

public static class RespDecoder
{

    public static Token Decode(ReadOnlySpan<byte> bytes)
    {
        int offset = 0;
        return Decode(bytes, ref offset);
    }

    public static Token Decode(ReadOnlySpan<byte> bytes, ref int offset)
    {
        return bytes[offset] switch
        {
            (byte)':' => Integer.Decode(bytes, ref offset),
            (byte)'$' => BulkString.Decode(bytes, ref offset),
            (byte)'*' => Array.Decode(bytes, ref offset),
            (byte)'+' => SimpleString.Decode(bytes, ref offset),
            (byte)'-' => SimpleError.Decode(bytes, ref offset),
            _ => throw new FormatException("Unknown Resp Token")
        };
    }

    public static bool TryDecode(ReadOnlySpan<byte> bytes, ref int offset, out Token? token)
    {
        int position = offset;
        try
        {
            token = Decode(bytes, ref position);
            offset = position;
            return true;
        }
        catch
        {
            token = null;
            return false;
        }
    }
    
}