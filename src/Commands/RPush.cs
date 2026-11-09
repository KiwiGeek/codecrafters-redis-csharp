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
        if (!Lists.ContainsKey(listName)) { Lists.Add(listName, []); }
        List<RespToken> list = Lists[listName];
        int itemsWeAddedWhichWereConsumed = 0;
        for (int index = 2; index < input.Items.Count; index++)
        {
            RespToken value = input.Items.ElementAt(index);
            list.Add(value);
            if (BLPop.GotListItem(listName)) itemsWeAddedWhichWereConsumed++;
        }
        return Task.FromResult(new RespInteger(Lists[listName].Count + itemsWeAddedWhichWereConsumed).ToRespBytes());

    }
}