using System.Text;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Info : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        string? infoFilter = null;
        if (input.Items.Count > 1)
        {
            // we were given a parameter
            infoFilter = input.Items[1].ToString();
        }

        List<KeyValuePair<string,string>> result = [];
        
        // todo other settings
        
        InsertInfo(ref result, "role",context.RedisConfig.Replication.Role.ToString(), "replication", infoFilter);

        if (context.RedisConfig.Replication.Role == ReplicationRole.Master)
        {
            InsertInfo(ref result, "master_replid", context.RedisConfig.Replication.ReplicationId!, "replication", infoFilter);
            InsertInfo(ref result, "master_repl_offset",context.RedisConfig.Replication.ReplicationOffset!.ToString()!, "replication", infoFilter);
        }
        
        // build the result 
        StringBuilder sb = new();
        foreach (KeyValuePair<string,string> kvp in result)
        {
            sb.Append($"{kvp.Key}:{kvp.Value}\r\n");
        }
        return BulkString.FromString(sb.ToString());
    }

    private static void InsertInfo(ref List<KeyValuePair<string,string>> values, string key, string value, string category, string? filter)
    {
        if (filter != null && !category.Equals(filter, StringComparison.OrdinalIgnoreCase)) return;
        values.Add(new KeyValuePair<string, string>(key, value));
    }
    
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}