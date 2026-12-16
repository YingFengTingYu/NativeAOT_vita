using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

try
{
    using var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    var port = ((IPEndPoint)listener.LocalEndpoint).Port;
    var serve = Task.Run(async () =>
    {
        using var connection = await listener.AcceptTcpClientAsync();
        using var stream = connection.GetStream();
        var request = new byte[4096];
        int used = 0;
        while (used < request.Length)
        {
            int n = await stream.ReadAsync(request.AsMemory(used));
            if (n == 0) return false;
            used += n;
            if (request.AsSpan(0, used).IndexOf("\r\n\r\n"u8) >= 0) break;
        }
        if (!request.AsSpan(0, used).StartsWith("GET /score HTTP/1.1\r\n"u8)) return false;
        await stream.WriteAsync("HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\n42"u8.ToArray());
        return true;
    });
    using var client = new HttpClient(new SocketsHttpHandler { UseProxy = false });
    client.Timeout = TimeSpan.FromSeconds(10);
    string result = await client.GetStringAsync($"http://127.0.0.1:{port}/score");
    if (result != "42" || !await serve) return 1;
    Console.WriteLine("HTTP loopback OK");
    return 0;
}
catch (Exception error)
{
    for (var e = error; e != null; e = e.InnerException)
        Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    return 2;
}
