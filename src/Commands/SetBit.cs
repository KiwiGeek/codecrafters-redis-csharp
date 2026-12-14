using System.Text;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class SetBit : ICommand
{
    public static Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        int index = int.Parse(input.Items.ElementAt(2).ToString()!);
        int bit = int.Parse(input.Items.ElementAt(3).ToString()!);

        if (bit is not (0 or 1)) throw new InvalidOperationException("Invalid bit value");
        if (index < 0) throw new InvalidOperationException("Invalid bit offset");

        bool value = bit == 1;

        // Retrieve existing value and expiration
        bool exists = context.Variables.TryGetValue(key, out var existing);

        string currentValue = exists ? existing.Item1.ToString()! : string.Empty;

        DateTime expiry = exists ? existing.Item2 : DateTime.MaxValue;

        int byteIndex = index / 8;
        int bitIndex = 7 - index % 8;
        byte mask = (byte)(1 << bitIndex);

        byte[] bytes = Encoding.Latin1.GetBytes(currentValue);

        // Extend the string if necessary
        if (byteIndex >= bytes.Length) System.Array.Resize(ref bytes, byteIndex + 1);

        int startingBit = (bytes[byteIndex] & mask) != 0 ? 1 : 0;

        // Set or clear the bit
        if (value) bytes[byteIndex] |= mask;
        else bytes[byteIndex] &= unchecked((byte)~mask);

        string newValue = Encoding.Latin1.GetString(bytes);

        // Store the updated value
        context.Variables[key] = (BulkString.FromString(newValue), expiry);

        return Task.FromResult<Token>(new Integer(startingBit));
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}