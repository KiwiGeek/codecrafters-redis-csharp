using System.Collections;
using System.Text;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class BitOp : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string operation = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        BulkString destination = input.Items.ElementAt(2) as BulkString ?? throw new InvalidOperationException();
        BulkString item1 = input.Items.ElementAt(3) as BulkString ?? throw new InvalidOperationException();
        BulkString item2 = input.Items.ElementAt(4) as BulkString ?? throw new InvalidOperationException();
        string item1Value = context.Variables.TryGetValue(item1, out var v1) ? v1.Item1.ToString() : string.Empty;
        string item2Value = context.Variables.TryGetValue(item2, out var v2) ? v2.Item1.ToString() : string.Empty;
        byte[] a = Encoding.Latin1.GetBytes(item1Value);
        byte[] b = Encoding.Latin1.GetBytes(item2Value);
        int length = Math.Max(a.Length, b.Length);
        System.Array.Resize(ref a, length);
        System.Array.Resize(ref b, length);
        BitArray bitsA = new(a);
        BitArray bitsB = new(b);

        switch (operation.ToLowerInvariant())
        {
            case "and":
                bitsA.And(bitsB);
                break;
            case "or":
                bitsA.Or(bitsB);
                break;
            default:
                throw new InvalidOperationException();
        }

        byte[] result = new byte[a.Length];
        bitsA.CopyTo(result, 0);
        string resultString = Encoding.Latin1.GetString(result);
        context.Variables[destination] = (BulkString.FromString(resultString), DateTime.MaxValue);
        return new Integer(resultString.Length);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}