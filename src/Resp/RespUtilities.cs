namespace CodeCrafters.Redis.Resp;

public static class RespUtilities
{
    public static int ReadLength(ReadOnlySpan<byte> data, ref int offset)
    {
        int end = data[offset..].IndexOf((byte)'\r');
        if (end < 0)
            throw new FormatException("Missing CRLF");

        int length = int.Parse(data.Slice(offset, end));
        offset += end + 2;
        return length;
    }
}