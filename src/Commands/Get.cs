using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Commands;

internal abstract class Get : ICommand, IVariableConnectable
{
    private static Dictionary<RespBulkString, (RespBulkString, DateTime)>? _variables;
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        if (_variables == null) throw new InvalidOperationException("Variables not initialized");

        RespBulkString key = input.Items.ElementAt(1) as RespBulkString ?? throw new InvalidOperationException();

        if (_variables.ContainsKey(key))
        {
            if (_variables[key].Item2 <= DateTime.Now)
            {
                _variables.Remove(key);   
            }
        }
        
        return Task.FromResult(!_variables.ContainsKey(key) 
            ? RespBulkString.Null.ToRespBytes() 
            : _variables[key].Item1.ToRespBytes());
    }

    public static void SetVariablesDictionary(Dictionary<RespBulkString, (RespBulkString, DateTime)> source)
    {
        _variables = source;
    }
}