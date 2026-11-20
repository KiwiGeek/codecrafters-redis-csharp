using System.Transactions;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Helpers;

internal record CommandHandler(System.Type CommandType, Func<Resp.Array, byte[], Context, Task<Token>> ExecuteAsync, bool ExecuteDuringTransaction);