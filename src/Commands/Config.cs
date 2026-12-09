using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class Config : ICommand
{
    public static Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        BulkString subCommand = input.Items.ElementAt(1) as BulkString ?? throw new InvalidOperationException();
        if (!subCommand.ToString().Equals("get", StringComparison.InvariantCultureIgnoreCase)) throw new InvalidOperationException();
        string field = input.Items.ElementAt(2).ToString() ?? throw new InvalidOperationException();
        context.RedisConfig.KeyValueConfig.TryGetValue(field, out string? value);

        Array response = [];
        response.Items.Add(BulkString.FromString(field));
        response.Items.Add(BulkString.FromString(value!));
        return Task.FromResult((Token)response);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}