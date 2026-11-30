using System.Text;

namespace CodeCrafters.Redis.Helpers;

internal static class StreamExtensions
{
    internal static async Task<string> ReadLineAsync(this System.IO.Stream stream)
    {
        using MemoryStream buffer = new();
        byte[] single = new byte[1];

        while (true)
        {
            int read = await stream.ReadAsync(single);
            if (read == 0) throw new EndOfStreamException();
            if (single[0] == '\n') break;
            if (single[0] != '\r') buffer.WriteByte(single[0]);
        }

        return Encoding.UTF8.GetString(buffer.ToArray());
    }
}