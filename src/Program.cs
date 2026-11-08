using System.Net;
using System.Net.Sockets;

namespace CodeCrafters.Redis;

abstract class Program
{
    private static void Main(string[] args)
    {
        TcpListener server = new TcpListener(IPAddress.Any, 6379);
        server.Start();
        Socket client = server.AcceptSocket();
        client.Send("+PONG\r\n"u8);
        client.Close();
    }
}