using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class LPop : ICommand
{
    static LPop()
    {
        Lists = Program.Lists;
    }

    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        if (!Lists.ContainsKey(listName)) { Lists.Add(listName, []); }
        List<RespToken> list = Lists[listName];
        RespToken result = list.First();
        list.RemoveAt(0);
        return Task.FromResult(result.ToRespBytes());
    }
}