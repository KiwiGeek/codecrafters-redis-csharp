using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Interfaces;

public interface IVariableConnectable
{
    static abstract void SetVariablesDictionary(Dictionary<RespBulkString, (RespBulkString, DateTime)> source);
}