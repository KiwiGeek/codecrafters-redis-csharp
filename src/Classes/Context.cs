using System.Net.Sockets;

namespace CodeCrafters.Redis.Classes;

public record Context
{
    public required Socket Listener { get; init; }
    public List<Redis.Resp.Array>? Transactions { get; set; }
}