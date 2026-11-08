using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class Get : ICommand
{
    private static readonly Dictionary<RespBulkString, (RespBulkString, DateTime)> Variables;

    static Get() { Variables = Program.Variables; }
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString key = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();

        if (!Variables.TryGetValue(key, out (RespBulkString, DateTime) value)) return Task.FromResult(RespBulkString.Null.ToRespBytes());
        if (value.Item2 <= DateTime.Now) { Variables.Remove(key); }

        return Task.FromResult(!Variables.TryGetValue(key, out (RespBulkString, DateTime) variable) 
            ? RespBulkString.Null.ToRespBytes() 
            : variable.Item1.ToRespBytes());
    }
}