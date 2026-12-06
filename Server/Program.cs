using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server;

internal static class NetworkStreamParser
{
    public static async Task<string> ParseIntoStringAsync(NetworkStream networkStream)
    {
        const int bufferSize = 256;
        var buffer = new byte[bufferSize];

        await networkStream.ReadExactlyAsync(buffer.AsMemory(0, bufferSize));

        return Encoding.UTF8.GetString(buffer);
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        var localAddress = IPAddress.Parse("127.0.0.1");
        const int localPort = 9000;
        var server = new TcpListener(localAddress, localPort);

        server.Start();

        Console.WriteLine($"Сервер запущен на порту {localPort}");

        var client = await server.AcceptTcpClientAsync();
        var info = await NetworkStreamParser.ParseIntoStringAsync(client.GetStream());

        Console.WriteLine($"Информация, полученная с клиента: {info}");

        client.Close();
        server.Stop();
    }
}