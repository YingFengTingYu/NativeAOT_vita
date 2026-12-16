using System;
using System.IO;
using System.Runtime.InteropServices;

try
{
    int pid = Environment.ProcessId;
    if (pid <= 0 || pid != Environment.ProcessId) return 1;
    Environment.SetEnvironmentVariable("VITA_BCL_KEY", "轨道");
    if ((string)Environment.GetEnvironmentVariables()["VITA_BCL_KEY"] != "轨道") return 2;
    Environment.SetEnvironmentVariable("VITA_BCL_KEY", null);
    if (Environment.GetEnvironmentVariable("VITA_BCL_KEY") != null) return 3;
    Console.WriteLine("Environment OK pid=" + pid);
    unsafe
    {
        byte* data = (byte*)NativeMemory.AlignedAlloc(1024, 64);
        data[10] = 123;
        data = (byte*)NativeMemory.AlignedRealloc(data, 2048, 64);
        if ((nuint)data % 64 != 0 || data[10] != 123) return 4;
        NativeMemory.AlignedFree(data);
    }
    Console.WriteLine("Aligned realloc OK");
    string temp = Path.GetTempFileName();
    try
    {
        if (!File.Exists(temp) || new FileInfo(temp).Length != 0 ||
            !temp.StartsWith("/ux0:/data/NAOT00023/tmp/", StringComparison.Ordinal)) return 5;
    }
    finally { File.Delete(temp); }
    Console.WriteLine("Temporary file OK");
    var dir = Directory.CreateTempSubdirectory("slot-");
    var previous = Environment.CurrentDirectory;
    try
    {
        if (!dir.Exists || !dir.Name.StartsWith("slot-", StringComparison.Ordinal)) return 6;
        Console.WriteLine("Temporary directory OK");
        Environment.CurrentDirectory = dir.FullName;
        Console.WriteLine("Changed cwd " + Environment.CurrentDirectory);
        File.WriteAllText("demo.txt", "hello");
        string path = Path.Combine(dir.FullName, "demo.txt");
        if (File.ReadAllText(path) != "hello" || !File.Exists("app0:sce_sys/param.sfo")) return 7;
        Console.WriteLine("Current directory OK");
        var now = new DateTime(2024, 1, 2, 3, 4, 6, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, now);
        Console.WriteLine("Set path timestamp");
        var time = File.GetLastWriteTimeUtc(path);
        Console.WriteLine("Modified UTC ticks=" + time.Ticks);
        if (time != now) return 8;
        using (var handle = File.OpenHandle(path, FileMode.Open, FileAccess.ReadWrite))
            File.SetLastWriteTimeUtc(handle, now.AddDays(1));
        if (File.GetLastWriteTimeUtc(path) != now.AddDays(1)) return 9;
        Console.WriteLine("Timestamps OK");
    }
    finally
    {
        Environment.CurrentDirectory = previous;
        dir.Delete(true);
    }
    Console.WriteLine("Directory cleanup OK");
    var drive = new DriveInfo("/ux0:/");
    Console.WriteLine("Drive " + drive.Name);
    long free = drive.AvailableFreeSpace;
    if (free <= 0 || drive.TotalSize < free) return 10;
    Console.WriteLine("Storage space OK " + free + "/" + drive.TotalSize);
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    return 11;
}
