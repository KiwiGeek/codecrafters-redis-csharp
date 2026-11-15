using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Exec : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, Context context)
    {
        if (context.Transactions == null)
        {
            return new SimpleError("ERR EXEC without MULTI");
        }
        
        Array transResult = [];
        foreach (Array t in context.Transactions)
        {
            context.Commands.TryGetValue((t.First() as BulkString).ToString() 
                                         ?? throw new InvalidOperationException(), out CommandHandler? foundCommand);

            byte[] transResponse = await foundCommand.ExecuteAsync(t, context);
            Token transResponseToken = RespDecoder.Decode(transResponse);
            transResult.Items.Add(transResponseToken);
        }
        context.Transactions = null;
        return new Array(transResult);
    }
    
    public static bool ExecuteDuringTransaction => true;
}