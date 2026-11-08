using System.Net;
using System.Net.Sockets;

namespace CodeCrafters.Redis;

abstract class Program
{
    private static void Main(string[] args)
    {
        TcpListener server = new TcpListener(IPAddress.Any, 6379);
        server.Start();
        server.AcceptSocket(); // wait for client
    }
}