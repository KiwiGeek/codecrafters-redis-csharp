using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class StrLen : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        (Token, DateTime) value = context.Variables[key];
        string strValue = ((BulkString)value.Item1).ToString();
        return new Integer(strValue.Length);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}