using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Set : ICommand
{
    static Set() { Variables = Program.Variables; }
    
    private static readonly Dictionary<BulkString, (Token, DateTime)> Variables;

    public static async Task<Token> ExecuteAsync(Array input, Context __)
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
        
        Variables[key] = (value, expiry);
        return new SimpleString("OK");
    }
}