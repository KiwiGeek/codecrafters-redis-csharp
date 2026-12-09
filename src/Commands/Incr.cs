using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Incr : ICommand
{
    
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString variableName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidCastException();
        
        // see if Variables already contains 
        if (!context.Variables.ContainsKey(variableName))
        {
            context.Variables.Add(variableName, (new Integer(1), DateTime.MaxValue));
            return new Integer(1);
        }
        else
        {
            Token value = context.Variables[variableName].Item1;

            if (value is Integer integer)
            {
                integer++;
                (Token, DateTime) newValue = (new Integer(integer), context.Variables[variableName].Item2);
                context.Variables[variableName] = newValue;
                Watch.UpdatedValue(variableName, integer, context);
                AOFHelpers.AOFWrite(rawRequest);
                return integer;
            }
        }

        return new SimpleError("ERR value is not an integer or out of range");
    }
    
    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}