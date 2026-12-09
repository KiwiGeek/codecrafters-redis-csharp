using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Helpers;

// ReSharper disable once NotAccessedPositionalProperty.Global
internal record CommandHandler(Type CommandType, Func<Resp.Array, byte[], Context, Task<Token>> ExecuteAsync, bool ExecuteDuringTransaction, bool ExecuteDuringSubscription);