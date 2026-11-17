using System.Net;
using System.Net.Sockets;
using CodeCrafters.Redis.Enums;

namespace CodeCrafters.Redis.Classes;

internal class Replication
{
    internal required ReplicationRole Role { get; set; }
    internal string? MasterAddress { get; set; }
    internal ushort? MasterPort { get; set; }
    internal ulong? ReplicationOffset { get; set; } 
    internal string? ReplicationId { get; set; }
    
    internal IPEndPoint ReplicationEndPoint => new(Dns.GetHostAddresses(MasterAddress).First(ip => ip.AddressFamily == AddressFamily.InterNetwork), (int)MasterPort);
}