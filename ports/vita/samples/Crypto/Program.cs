using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

try
{
    if (Convert.ToHexString(SHA256.HashData("abc"u8)) != "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD") return 1;
    Console.WriteLine("SHA256 OK");
    using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    byte[] sig = key.SignData("vita"u8.ToArray(), HashAlgorithmName.SHA256);
    if (!key.VerifyData("vita"u8.ToArray(), sig, HashAlgorithmName.SHA256)) return 2;
    Console.WriteLine("ECDSA OK");
    // Exporting explicit parameters writes the curve type through an Int32
    // output pointer at the managed/native boundary.
    var parameters = key.ExportExplicitParameters(false);
    if (parameters.Curve.CurveType != ECCurve.ECCurveType.PrimeShortWeierstrass ||
        parameters.Curve.Prime?.Length != 32 || parameters.Q.X?.Length != 32) return 4;
    using var imported = ECDsa.Create(parameters);
    if (!imported.VerifyData("vita"u8.ToArray(), sig, HashAlgorithmName.SHA256)) return 5;
    Console.WriteLine("Explicit curve ABI OK");
    var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
    var names = new SubjectAlternativeNameBuilder();
    names.AddIpAddress(System.Net.IPAddress.Loopback);
    request.CertificateExtensions.Add(names.Build());
    var now = DateTimeOffset.UtcNow;
    using var cert = request.CreateSelfSigned(now.AddMinutes(-1), now.AddHours(1));
    Console.WriteLine("Certificate OK");
    return 0;
}
catch (Exception error)
{
    for (var e = error; e != null; e = e.InnerException)
        Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    return 3;
}
