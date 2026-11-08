using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

public class LLen : ICommand
{
    static LLen()
    {
        Lists = Program.Lists;
    }

    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;


    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        if (!Lists.TryGetValue(listName, out List<RespToken>? list)) return Task.FromResult(new RespInteger(0).ToRespBytes());
        
        return Task.FromResult(new RespInteger(list.Count).ToRespBytes());
        
    }
}