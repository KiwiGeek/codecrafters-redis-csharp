using System.Net;
using System.Net.Sockets;

namespace CodeCrafters.Redis;

internal abstract class Program
{
    private static async Task Main()
    {
        TcpListener server = new (IPAddress.Any, 6379);
        server.Start();
                
        while (true)
        {
            Socket client = await server.AcceptSocketAsync();
            Task _ = BeginEventLoopAsync(client);
        }
        // ReSharper disable once FunctionNeverReturns
    }

    private static async Task BeginEventLoopAsync(Socket client)
    {
        while (true)
        {
            byte[] buffer = new byte[1024];
            await client.ReceiveAsync(buffer);
            await client.SendAsync("+PONG\r\n"u8.ToArray());
        }
        // ReSharper disable once FunctionNeverReturns
    }
}