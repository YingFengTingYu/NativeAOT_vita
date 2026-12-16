using System;
using System.IO;
using System.Linq;

Console.WriteLine("Vita standard output");
Console.Error.WriteLine("Vita standard error");
var sfo = File.ReadAllBytes("app0:sce_sys/param.sfo");
if (sfo.Length < 4 || sfo[0] != 0 || sfo[1] != 'P' || sfo[2] != 'S' || sfo[3] != 'F') return 1;
var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.Create);
if (home != "/ux0:/data/NAOT00015" || !Directory.Exists(home)) return 7;
string path = Path.Combine(home, Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(path);
try
{
    string file = Path.Combine(path, "save.txt");
    File.WriteAllText(file, "Hello");
    File.AppendAllText(file, " Vita 世界");
    if (File.ReadAllText(file) != "Hello Vita 世界") return 2;
    using (var stream = File.OpenRead(file))
    {
        if (stream.Seek(6, SeekOrigin.Begin) != 6 || stream.ReadByte() != 'V') return 3;
    }
    if (Directory.GetFiles(path, "*.txt").Length != 1) return 4;
    File.Delete(file);
    if (File.Exists(file)) return 5;
    try { File.ReadAllBytes(file); return 6; }
    catch (FileNotFoundException) { }
    Console.WriteLine("Vita files OK");
    return 0;
}
finally { Directory.Delete(path, true); }
