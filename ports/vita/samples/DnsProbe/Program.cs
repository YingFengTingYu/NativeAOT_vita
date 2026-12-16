using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

try
{
    var result = await Dns.GetHostAddressesAsync("example.com", AddressFamily.InterNetwork)
        .WaitAsync(TimeSpan.FromSeconds(15));
    if (result.Length == 0) return 1;
    foreach (var ip in result)
    {
        if (ip.AddressFamily != AddressFamily.InterNetwork || ip.Equals(IPAddress.Any)) return 2;
        Console.WriteLine("IPv4 DNS example.com " + ip);
    }
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.ToString());
    return 3;
}
