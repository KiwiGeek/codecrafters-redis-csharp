using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class GetBit : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string key = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        int index = int.Parse((input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException());

        if (!context.Variables.TryGetValue(BulkString.FromString(key), out var entry)) return new Integer(0);

        string value = entry.Item1.ToString();

        int byteIndex = index / 8;
        int bitIndex = 7 - index % 8;

        if (byteIndex >= value.Length) return new Integer(0);

        int bit = (value[byteIndex] >> bitIndex) & 1;

        return new Integer(bit);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}