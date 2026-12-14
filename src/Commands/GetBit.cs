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

        // get the value of key. if it's not defined, we should return 0.
        if (!context.Variables.ContainsKey(BulkString.FromString(key))) return new Integer(0);
        
        string value = context.Variables[BulkString.FromString(key)].ToString();
        int bit = (value[index / 8] >> (7 - index % 8)) & 1;
        
        return new Integer(bit);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}