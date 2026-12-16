using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

try
{
    DateTimeOffset now = DateTimeOffset.UtcNow;
    using var caKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var ca = new CertificateRequest("CN=Vita Test CA", caKey, HashAlgorithmName.SHA256);
    ca.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
    ca.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign, true));
    using var root = ca.CreateSelfSigned(now.AddMinutes(-2), now.AddDays(1));

    using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
    var names = new SubjectAlternativeNameBuilder();
    names.AddIpAddress(IPAddress.Loopback);
    request.CertificateExtensions.Add(names.Build());
    request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
    using var leaf = request.Create(root, now.AddMinutes(-1), now.AddHours(1), RandomNumberGenerator.GetBytes(16));
    using var cert = leaf.CopyWithPrivateKey(key);
    var context = SslStreamCertificateContext.Create(cert, new X509Certificate2Collection(root), offline: true);

    foreach (bool trust in new[] { true, false })
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serve = Task.Run(async () =>
        {
            using var connection = await listener.AcceptTcpClientAsync();
            using var stream = new SslStream(connection.GetStream());
            try
            {
                await stream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
                {
                    ServerCertificateContext = context, EnabledSslProtocols = SslProtocols.Tls12
                });
                var buffer = new byte[4096];
                int used = 0;
                do
                {
                    int n = await stream.ReadAsync(buffer.AsMemory(used));
                    if (n == 0) return false;
                    used += n;
                }
                while (used < buffer.Length && buffer.AsSpan(0, used).IndexOf("\r\n\r\n"u8) < 0);
                if (!buffer.AsSpan(0, used).StartsWith("GET /score HTTP/1.1\r\n"u8)) return false;
                await stream.WriteAsync("HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\n42"u8.ToArray());
                return true;
            }
            catch (Exception e) when (!trust && e is IOException or AuthenticationException)
            {
                return false;
            }
        });
        var policy = new X509ChainPolicy
        {
            TrustMode = X509ChainTrustMode.CustomRootTrust,
            RevocationMode = X509RevocationMode.NoCheck, DisableCertificateDownloads = true
        };
        if (trust) policy.CustomTrustStore.Add(root);
        var status = X509ChainStatusFlags.NoError;
        using var client = new HttpClient(new SocketsHttpHandler
        {
            UseProxy = false,
            SslOptions = new SslClientAuthenticationOptions
            {
                CertificateChainPolicy = policy, EnabledSslProtocols = SslProtocols.Tls12,
                RemoteCertificateValidationCallback = (_, _, chain, errors) =>
                {
                    if (errors == SslPolicyErrors.RemoteCertificateChainErrors && chain != null)
                    {
                        foreach (var item in chain.ChainStatus) status |= item.Status;
                    }
                    return errors == SslPolicyErrors.None;
                }
            }
        });
        client.Timeout = TimeSpan.FromSeconds(15);
        try
        {
            string result = await client.GetStringAsync($"https://127.0.0.1:{port}/score");
            if (!trust || result != "42" || !await serve) return 1;
            Console.WriteLine("HTTPS loopback OK");
        }
        catch (HttpRequestException e) when (!trust && e.InnerException is AuthenticationException)
        {
            if (await serve) return 2;
            if ((status & (X509ChainStatusFlags.PartialChain | X509ChainStatusFlags.UntrustedRoot)) == 0)
                return 4;
            Console.WriteLine("Untrusted CA rejected " + status);
        }
    }
    return 0;
}
catch (Exception error)
{
    for (var e = error; e != null; e = e.InnerException)
        Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    return 3;
}
