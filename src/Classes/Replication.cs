using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Enums;

namespace CodeCrafters.Redis.Classes;

internal class Replication
{
    internal required ReplicationRole Role { get; init; }
    internal string? MasterAddress { get; init; }
    internal ushort? MasterPort { get; init; }
    internal ulong? ReplicationOffset { get; init; } 
    internal string? ReplicationId { get; init; }
    
    internal IPEndPoint ReplicationEndPoint => new(Dns.GetHostAddresses(MasterAddress ?? "127.0.0.1").First(ip => ip.AddressFamily == AddressFamily.InterNetwork), (int?)MasterPort ?? 8080);
}