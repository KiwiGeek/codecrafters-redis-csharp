using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Subscribe : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString channel = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        context.Subscriptions.Add(context.Listener, channel.ToString());
        
        Array response = [];
        response.Items.Add(BulkString.FromString("subscribe"));
        response.Items.Add(channel);
        response.Items.Add(context.Subscriptions.GetValues(context.Listener).Count());
        context.InSubscribeMode = true;
        return response;
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => true;
}