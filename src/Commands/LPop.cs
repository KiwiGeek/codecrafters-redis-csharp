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
        // single item
        if (input.Items.Count == 2)
        {
            RespToken result = list.First();
            list.RemoveAt(0);
            return Task.FromResult(result.ToRespBytes());
        }

        long numberToPop = Convert.ToInt64(((IStringable)input.Items[2]).JustGiveMeAFuckingString());
        RespArray results = new RespArray([]);
        for (int i = 0; i < numberToPop; i++)
        {
            try
            {
                results.Items.Add(list.First());
                list.RemoveAt(0);
            }
            catch
            {
                // ignored
            }
        }

        return Task.FromResult(results.ToRespBytes());


    }
}