using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server;

internal static class NetworkStreamParser
{
    public static async Task<string> ParseIntoString(NetworkStream networkStream)
    {
        const int bufferSize = 256;
        var buffer = new byte[bufferSize];

        _ = await networkStream.ReadAsync(buffer.AsMemory(0, bufferSize));

        return Encoding.UTF8.GetString(buffer);
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        var localAddress = IPAddress.Parse("127.0.0.1");
        const int localPort = 9000;
        using var server = new TcpListener(localAddress, localPort);

        server.Start();
        
        Console.WriteLine($"Сервер запущен на порту {localPort}");

        while (true)
        {
            if (server.Pending()) continue;
            
            using var client = await server.AcceptTcpClientAsync();

            try
            {
                var info = await NetworkStreamParser.ParseIntoString(client.GetStream());

                Console.WriteLine($"Информация, полученная с клиента: {info}");
                
                return;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}