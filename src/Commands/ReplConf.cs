using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class ReplConf : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] _, Context context)
    {
        if (input.Items.Count < 2) throw new InvalidDataException();
        string subCommand = input.Items.ElementAt(1).ToString() ?? throw new InvalidOperationException();
        
        // listening-port
        // capa
        if (subCommand.Equals("listening-port",  StringComparison.OrdinalIgnoreCase)) return new SimpleString("OK");
        if (subCommand.Equals("capa",  StringComparison.OrdinalIgnoreCase)) return new SimpleString("OK");
        
        // ack
        Console.WriteLine($"{context.BytesProcessed}");
        if (subCommand.Equals("getack", StringComparison.OrdinalIgnoreCase))
        {
            Array result = [];
            result.Items.Add(BulkString.FromString("REPLCONF"));
            result.Items.Add(BulkString.FromString("ACK"));
            result.Items.Add(BulkString.FromString(context.BytesProcessed.ToString()));
            return result;
        }
        
        if (subCommand.Equals("ack", StringComparison.OrdinalIgnoreCase))
        {
            long replicaOffset = Convert.ToInt64(input.Items.ElementAt(2).ToString());
            context.UpdateReplicaOffset(context.Listener, replicaOffset);
            return NoResponse.Instance;
        }
        
        throw new InvalidDataException();
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}