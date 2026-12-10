using System.Net.Sockets;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Publish : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string channel = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        IEnumerable<Socket> sockets = context.Subscriptions.GetSockets(channel);

        Array message = [];
        message.Items.Add(BulkString.FromString("message"));
        message.Items.Add(BulkString.FromString(channel));
        message.Items.Add(input.Items.ElementAt(2));

        IEnumerable<Socket> enumerable = sockets.ToList();
        foreach (Socket socket in enumerable)
        {
            socket.Send(message);
        }
        
        return new Integer(enumerable.Count());
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}