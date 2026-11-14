namespace CodeCrafters.Redis.Resp;

public static class RespDecoder
{

    public static Token Decode(byte[] bytes)
    {
        int offset = 0;
        return Decode(bytes, ref offset);
    }

    public static Token Decode(byte[] bytes, ref int offset)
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

    public static bool TryDecode(ReadOnlySpan<byte> bytes, out Token? token)
    {
        try
        {
            int offset = 0;
            token = Decode(bytes.ToArray(), ref offset);
            return true;
        }
        catch
        {
            token = null;
            return false;
        }
    }
    
}