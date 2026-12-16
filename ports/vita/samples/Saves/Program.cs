using System;
using System.IO;
using System.Linq;

var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.Create);
var dir = Path.Combine(home, Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(dir);
try
{
    string file = Path.Combine(dir, "slot.bin");
    string temp = file + ".tmp";
    string backup = file + ".bak";
    var data = new byte[32779];
    new Random(42).NextBytes(data);
    await File.WriteAllBytesAsync(temp, data);
    File.Copy(temp, file);
    if (!(await File.ReadAllBytesAsync(file)).SequenceEqual(data)) return 1;
    try { File.Copy(temp, file); return 2; }
    catch (IOException) { }
    Console.WriteLine("Copy and exclusive create OK");
    try { File.Move(temp, file); return 3; }
    catch (IOException) { }
    if (!File.Exists(temp) || !File.Exists(file)) return 4;
    Console.WriteLine("Move collision OK");
    File.WriteAllText(temp, "new");
    File.Move(temp, file, true);
    if (File.Exists(temp) || File.ReadAllText(file) != "new") return 5;
    Console.WriteLine("Overwrite OK");
    File.WriteAllText(temp, "next");
    File.Replace(temp, file, backup);
    if (File.Exists(temp) || File.ReadAllText(file) != "next" || File.ReadAllText(backup) != "new") return 6;
    Console.WriteLine("Replace and backup OK");
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    return 9;
}
finally { Directory.Delete(dir, true); }
