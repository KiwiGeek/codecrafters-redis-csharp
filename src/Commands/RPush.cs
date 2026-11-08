using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class RPush : ICommand
{
    static RPush()
    {
        Lists = Program.Lists;
    }

    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;


    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        RespToken value = input.Items.ElementAt(2);
        if (!Lists.ContainsKey(listName)) { Lists.Add(listName, []); }
        List<RespToken> list = Lists[listName];
        list.Add(value);
        return Task.FromResult(new RespInteger(list.Count).ToRespBytes());

    }
}