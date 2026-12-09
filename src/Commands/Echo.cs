using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Echo : ICommand 
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context __)
    {
        BulkString echoMessage = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        return echoMessage;
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}