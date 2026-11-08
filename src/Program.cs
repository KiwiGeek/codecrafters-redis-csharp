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
        while (true)
        {
            byte[] buffer = new byte[1024];
            int length = client.Receive(buffer);
            client.Send("+PONG\r\n"u8);
        }
    }
}