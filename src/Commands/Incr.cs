using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Incr : ICommand
{
    
    private static readonly Dictionary<BulkString, (Token, DateTime)> Variables;

    static Incr() { Variables = Program.Variables; }

    
    public static async Task<Token> ExecuteAsync(Array input)
    {
        BulkString variableName = input.Items.ElementAt(1) as BulkString ?? throw new InvalidCastException();
        
        // see if Variables already contains 
        if (!Variables.ContainsKey(variableName))
        {
            Variables.Add(variableName, (new Integer(1), DateTime.MaxValue));
            return new Integer(1);
        }
        else
        {
            Integer integer = Variables[variableName].Item1 as Integer;
            integer++;
            (Token, DateTime) newValue = (new Integer(integer), Variables[variableName].Item2);
            Variables[variableName] = newValue;
            return integer;
        }

        return default;
    }
}