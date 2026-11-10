using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class LRange : ICommand
{

    static LRange()
    {
        Lists = Program.Lists;
    }
    
    private static readonly Dictionary<RespBulkString, List<RespToken>> Lists;
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString listName = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        if (!Lists.TryGetValue(listName, out List<RespToken>? list)) return Task.FromResult(RespArray.Empty.ToRespBytes());
        RespArray results = new ([]);
        int startRangeIndex = int.Parse(input.Items.ElementAt(2).ToString()!);
        int endRangeIndex =  int.Parse(input.Items.ElementAt(3).ToString()!);
        if (startRangeIndex < 0) startRangeIndex = list.Count + startRangeIndex;
        if (endRangeIndex < 0) endRangeIndex = list.Count + endRangeIndex;
        for (int index = startRangeIndex; index <= endRangeIndex; index++)
        {
            try
            {
                results.Items.Add(list.ElementAt(index));
            }
            catch
            {
                // ignored, it's an out of index probably.
            }
        }
        return Task.FromResult(results.ToRespBytes());
    }
}