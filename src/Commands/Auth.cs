using System.Security.Cryptography;
using System.Text;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Auth : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string username = (input.Items.ElementAt(1) as BulkString)?.ToString().ToLowerInvariant() ?? throw new InvalidOperationException();
        string password = (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        byte[] inputBytes = Encoding.UTF8.GetBytes(password);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        string hashString = Convert.ToHexStringLower(hashBytes);
        if (context.Passwords.Contains(hashString))
        {
            context.Authenticated = true;
            return new SimpleString("OK");
        }

        return new SimpleError("WRONGPASS you suck");
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}