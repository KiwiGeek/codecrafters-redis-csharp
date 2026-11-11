namespace CodeCrafters.Redis.Resp;

public static class RespDecoder
{

    public static RespToken Decode(byte[] bytes)
    {
        int offset = 0;
        return Decode(bytes, ref offset);
    }

    public static RespToken Decode(byte[] bytes, ref int offset)
    {
        return bytes[offset] switch
        {
            (byte)':' => RespInteger.Decode(bytes, ref offset),
            (byte)'$' => RespBulkString.Decode(bytes, ref offset),
            (byte)'*' => RespArray.Decode(bytes, ref offset),
            (byte)'+' => RespSimpleString.Decode(bytes, ref offset),
            (byte)'-' => RespSimpleError.Decode(bytes, ref offset),
            _ => throw new FormatException("Unknown Resp Token")
        };
    }

    public static bool TryDecode(ReadOnlySpan<byte> bytes, out RespToken? token)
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