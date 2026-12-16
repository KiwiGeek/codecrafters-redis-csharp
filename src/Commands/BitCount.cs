using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class BitCount : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString key = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        string keyString = key.ToString();

        int startByte = int.Parse((input.Items.ElementAtOrDefault(2) as BulkString)?.ToString() ?? "0");
        int endByte = int.Parse((input.Items.ElementAtOrDefault(3) as BulkString)?.ToString() ?? "999");
        
        if (!context.Variables.ContainsKey(key)) return new Integer(0);                 // if the key does not exist, we return 0;
        
        string strValue = context.Variables[key].Item1.ToString();
        if (startByte >= strValue.Length) return new Integer(0);                         // if the startByte is greater than the length of the string, we return 0;
        if (endByte >= strValue.Length) endByte = strValue.Length-1;
        if (startByte > endByte) return new Integer(0);
    
        // we now iterate across the bits associated with the byte range, and count the number of 1s.
        // we can get the value of a specific bit via: 
        // int bit = (value[byteIndex] >> bitIndex) & 1;
        int count = 0;
        for (int byteIndex = startByte; byteIndex <= endByte; byteIndex++)
        {
            for (int bitIndex = 0; bitIndex < 8; bitIndex++)
            {
                int bit = (strValue[byteIndex] >> bitIndex) & 1;
                if (bit == 1) count++;
            }
        }
        return new Integer(count);
    }
    

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}