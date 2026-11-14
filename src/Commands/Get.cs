using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Get : ICommand
{
    private static readonly Dictionary<BulkString, (BulkString, DateTime)> Variables;

    static Get() { Variables = Program.Variables; }
    
    public static async Task<Token> ExecuteAsync(Array input)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();

        if (!Variables.TryGetValue(key, out (BulkString, DateTime) value)) return BulkString.Null;
        if (value.Item2 <= DateTime.Now) { Variables.Remove(key); }

        return !Variables.TryGetValue(key, out (BulkString, DateTime) variable) 
            ? BulkString.Null
            : variable.Item1;
    }
}