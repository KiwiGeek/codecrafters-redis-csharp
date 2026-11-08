using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class Set : ICommand, IVariableConnectable
{
    private static Dictionary<RespBulkString, (RespBulkString, DateTime)>? _variables;

    public static void SetVariablesDictionary(Dictionary<RespBulkString, (RespBulkString, DateTime)> source)
    {
        _variables = source;
    }
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        if (_variables == null) throw new InvalidOperationException("Variables not initialized");
        
        RespBulkString key = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();
        RespBulkString value = input.Items.ElementAt(2) as RespBulkString ?? throw new InvalidOperationException();
        TimeSpan? timeToLive = null;

        RespToken? exToken = input.Items.FirstOrDefault(f => f.JustGiveMeAFuckingString().Equals("ex", StringComparison.OrdinalIgnoreCase));
        RespToken? pxToken = input.Items.FirstOrDefault(f => f.JustGiveMeAFuckingString().Equals("px", StringComparison.OrdinalIgnoreCase));
        if (exToken != null)
        {
            int indexOfEx = input.Items.IndexOf(exToken);
            if (indexOfEx >= 0 && indexOfEx+1 < input.Items.Count)
            {
                int exTimespan = Convert.ToInt32(input.Items.ElementAt(indexOfEx+1).JustGiveMeAFuckingString());
                timeToLive = TimeSpan.FromSeconds(exTimespan);
            }
        } 
        else if (pxToken != null)
        {
            int indexOfPx = input.Items.IndexOf(pxToken);
            if (indexOfPx >= 0 && indexOfPx+1 < input.Items.Count)
            {
                int pxTimespan = Convert.ToInt32(input.Items.ElementAt(indexOfPx+1).JustGiveMeAFuckingString());
                timeToLive = TimeSpan.FromMilliseconds(pxTimespan);
            }
        }
        DateTime expiry = timeToLive == null ? DateTime.MaxValue : DateTime.Now.Add(timeToLive.Value);
        
        _variables[key] = (value, expiry);
        return Task.FromResult(new RespSimpleString("OK").ToRespBytes());
    }
}