using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Wait : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        if (input.Items.Count < 3) throw new InvalidOperationException();
        int numberReplicas = Convert.ToInt32(input.Items.ElementAt(1).ToString());
        int timeout = Convert.ToInt32(input.Items.ElementAt(2).ToString());
        return new Integer(context.Replicas.Count);
    }

    public static bool ExecuteDuringTransaction => false;
}