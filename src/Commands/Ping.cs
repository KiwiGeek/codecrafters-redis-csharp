using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Ping : ICommand
{
    public static async Task<Token> ExecuteAsync(Array _, byte[] __, Context ___)
    {
        return new SimpleString("PONG");
    }
    
    public static bool ExecuteDuringTransaction => false;
}