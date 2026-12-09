using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Keys : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        // todo: allow filtering on key names
        Array result = [];

        foreach (KeyValuePair<BulkString, (Token, DateTime)> item in context.Variables)
        {
            result.Items.Add(item.Key);
        }

        return result;
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}