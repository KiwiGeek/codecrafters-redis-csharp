using System.Net.Sockets;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Enums;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Set : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();

        Token value;

        string strValue = input.Items.ElementAt(2).ToString()!;
        
        if (long.TryParse(strValue, out _))
        {
            value = new Integer(Convert.ToInt64(input.Items.ElementAt(2).ToString()));
        }
        else
        {
            value = input.Items.ElementAt(2) as BulkString ?? throw new InvalidOperationException();
        }
        
        TimeSpan? timeToLive = null;

        Token? exToken = input.Items.FirstOrDefault(f => (((BulkString)f).ToString().Equals("ex", StringComparison.OrdinalIgnoreCase)));
        Token? pxToken = input.Items.FirstOrDefault(f => ((BulkString)f).ToString().Equals("px", StringComparison.OrdinalIgnoreCase));
        if (exToken != null)
        {
            int indexOfEx = input.Items.IndexOf(exToken);
            if (indexOfEx >= 0 && indexOfEx+1 < input.Items.Count)
            {
                int exTimespan = Convert.ToInt32(((BulkString)input.Items.ElementAt(indexOfEx+1)).ToString());
                timeToLive = TimeSpan.FromSeconds(exTimespan);
            }
        } 
        else if (pxToken != null)
        {
            int indexOfPx = input.Items.IndexOf(pxToken);
            if (indexOfPx >= 0 && indexOfPx+1 < input.Items.Count)
            {
                int pxTimespan = Convert.ToInt32(((BulkString)input.Items.ElementAt(indexOfPx+1)).ToString());
                timeToLive = TimeSpan.FromMilliseconds(pxTimespan);
            }
        }
        DateTime expiry = timeToLive == null ? DateTime.MaxValue : DateTime.Now.Add(timeToLive.Value);
        
        context.Variables[key] = (value, expiry);
        Watch.UpdatedValue(key, value, context);

        if (context.RedisConfig.Replication.Role == ReplicationRole.Master)
        {
            context.RedisConfig.Replication.ReplicationOffset += rawRequest.Length;

            context.LastWriteOffset = context.RedisConfig.Replication.ReplicationOffset;

            foreach (Socket socket in context.GetReplicaSockets())
            {
                await socket.SendAsync(rawRequest);
            }
            AOFHelpers.AOFWrite(rawRequest);
            return new SimpleString("OK");
        }
        
        return new RawResponse([]);
        
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}