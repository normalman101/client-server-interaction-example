using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Client;

class Program
{
    static async Task Main(string[] args)
    {
        var serverAddress = IPAddress.Parse("127.0.0.1");
        const int serverPort = 9000;
        using var client = new TcpClient();
        
        await client.ConnectAsync(serverAddress, serverPort);
        
        if (!client.Connected) return;

        var networkStream = client.GetStream();

        await networkStream.WriteAsync("Hello, world!"u8.ToArray());
    }
}