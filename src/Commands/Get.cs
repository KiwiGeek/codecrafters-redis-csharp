using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Get : ICommand
{

    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();

        if (!context.Variables.TryGetValue(key, out (Token, DateTime) value)) return BulkString.Null;
        if (value.Item2 <= DateTime.Now) { context.Variables.Remove(key); }

        return !context.Variables.TryGetValue(key, out (Token, DateTime) variable) 
            ? BulkString.Null
            : BulkString.FromString(variable.Item1.ToString());
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}