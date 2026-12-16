using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

try
{
    using var server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    server.Bind(new IPEndPoint(IPAddress.Loopback, 0));
    server.Listen(2);
    var client = Task.Run(() =>
    {
        using var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        s.Connect(server.LocalEndPoint!);
        if (s.Send(new byte[] { 37 }) != 1) return -1;
        byte[] reply = new byte[1];
        return s.Receive(reply) == 1 ? reply[0] : -2;
    });
    using var peer = server.Accept();
    byte[] request = new byte[1];
    if (peer.Receive(request) != 1 || request[0] != 37) return 1;
    if (peer.Send(new byte[] { 42 }) != 1) return 2;
    if (!client.Wait(10000) || client.Result != 42) return 3;
    Console.WriteLine("TCP loopback OK");

    using var udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
    udp.Bind(new IPEndPoint(IPAddress.Loopback, 0));
    using var sender = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
    if (sender.SendTo(new byte[] { 81 }, udp.LocalEndPoint!) != 1) return 5;
    if (udp.Receive(request) != 1 || request[0] != 81) return 6;
    Console.WriteLine("UDP loopback OK");

    using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    var accepted = server.AcceptAsync();
    await socket.ConnectAsync(server.LocalEndPoint!);
    Console.WriteLine("ConnectAsync OK");
    using var remote = await accepted;
    Console.WriteLine("AcceptAsync OK");
    for (byte i = 0; i < 8; i++)
    {
        var pending = remote.ReceiveAsync(request.AsMemory(), SocketFlags.None);
        await Task.Delay(20);
        if (await socket.SendAsync(new byte[] { i }.AsMemory(), SocketFlags.None) != 1) return 7;
        if (await pending != 1 || request[0] != i) return 8;
    }
    Console.WriteLine("Async socket rearm OK");
    return 0;
}
catch (Exception ex)
{
    for (var e = ex; e != null; e = e.InnerException)
    {
        Console.Error.WriteLine(e.GetType().Name + " " + e.HResult);
        if (e is SocketException se) Console.Error.WriteLine("socket error " + se.NativeErrorCode);
        Console.Error.WriteLine(e.Message);
    }
    return 4;
}
