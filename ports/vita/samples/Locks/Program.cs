using System;
using System.IO;

var dir = Directory.CreateTempSubdirectory("locks-");
try
{
    var file = Path.Combine(dir.FullName, "store.dat");
    File.WriteAllBytes(file, new byte[128]);
    using var second = File.Open(file, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
    using (var first = File.Open(file, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
    {
        first.Lock(8, 32);
        second.Lock(40, 1);
        try { second.Lock(39, 1); return 1; }
        catch (IOException) { }
        first.Unlock(16, 8);
        second.Lock(16, 8);
        try { second.Lock(24, 1); return 2; }
        catch (IOException) { }
        try { second.Lock(15, 1); return 3; }
        catch (IOException) { }
    }
    second.Lock(8, 32);
    second.Unlock(0, 0);
    Console.WriteLine("Range overlap, split and close OK");
    return 0;
}
finally { dir.Delete(true); }
