using System.Security.Cryptography;
using System.Text;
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

        if (request == "setuser")
        {
            string command = (input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException();
            if (command[0] == '>')
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(command[1..]);
                byte[] hashBytes = SHA256.HashData(inputBytes);
                context.Passwords.Add(Convert.ToHexStringLower(hashBytes));
            }
            context.Authenticated = true;  
            return new SimpleString("OK");
        }

        if (request == "getuser")
        {
            Array fakeResponse = [];
            fakeResponse.Items.Add(BulkString.FromString("flags"));
            Array flags = [];
            if (!context.Passwords.Any()) flags.Items.Add(BulkString.FromString("nopass"));
            fakeResponse.Items.Add(flags);
            fakeResponse.Items.Add(BulkString.FromString("passwords"));
            Array passwords = [];
            foreach (string s in context.Passwords)
            {
                passwords.Items.Add(BulkString.FromString(s));
            }
            fakeResponse.Items.Add(passwords);
            return fakeResponse;
            
        }
        
        throw new InvalidOperationException();
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}