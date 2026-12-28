using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Acl : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string request = (input.Items.ElementAt(1) as BulkString)?.ToString().ToLowerInvariant() ?? throw new InvalidOperationException();
        if (request == "whoami")
        {
            return BulkString.FromString(context.UserName);
        }

        if (request == "getuser")
        {
            Array fakeResponse = [];
            fakeResponse.Items.Add(BulkString.FromString("flags"));
            Array flags = [];
            if (context.NoPass) flags.Items.Add(BulkString.FromString("nopass"));
            fakeResponse.Items.Add(flags);
            fakeResponse.Items.Add(BulkString.FromString("passwords"));
            Array passwords = [];
            fakeResponse.Items.Add(passwords);
            return fakeResponse;
            
        }
        
        throw new InvalidOperationException();
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}