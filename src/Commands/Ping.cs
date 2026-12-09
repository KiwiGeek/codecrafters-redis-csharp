using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Ping : ICommand
{
    public static async Task<Token> ExecuteAsync(Array _, byte[] __, Context context)
    {
        if (context.RedisConfig.Replication.Role == ReplicationRole.Slave) return new RawResponse([]);
        if (context.InSubscribeMode)
        {
            Array response = [];
            response.Items.Add(BulkString.FromString("pong"));
            response.Items.Add(BulkString.FromString(""));
            return response;
        }
        
        return new SimpleString("PONG");
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => true;
}