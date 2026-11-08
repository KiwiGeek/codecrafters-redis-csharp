using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

public class LRange : ICommand
{

    static LRange()
    {
        Lists = Program.Lists;
    }
    
    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        if (!Lists.ContainsKey(listName)) return Task.FromResult(RespArray.Empty.ToRespBytes());
        RespArray results = new RespArray([]);
        int startRangeIndex = int.Parse(input.Items.ElementAt(2).ToString()!);
        int endRangeIndex =  int.Parse(input.Items.ElementAt(3).ToString()!);
        for (int index = startRangeIndex; index <= endRangeIndex; index++)
        {
            try
            {
                results.Items.Add(Lists[listName].ElementAt(index));
            }
            catch
            {
                // ignored, it's an out of index probably.
            }
        }
        return Task.FromResult(results.ToRespBytes());
    }
}