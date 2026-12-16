using System;
using System.IO;
using System.Threading;

var dir = Directory.CreateTempSubdirectory("watch-");
try
{
    var stamp = Path.Combine(dir.FullName, "timestamp.txt");
    File.WriteAllText(stamp, "no content change");
    using var timestamp = new ManualResetEventSlim();
    using var created = new ManualResetEventSlim();
    using var modified = new ManualResetEventSlim();
    using var moved = new ManualResetEventSlim();
    using var deleted = new ManualResetEventSlim();
    using var watcher = new FileSystemWatcher(dir.FullName, "*.txt");
    watcher.Created += (_, e) => { if (e.Name == "a.txt") created.Set(); };
    watcher.Changed += (_, e) =>
    {
        if (e.Name == "a.txt") modified.Set();
        if (e.Name == "timestamp.txt") timestamp.Set();
    };
    watcher.Renamed += (_, e) => { if (e.OldName == "a.txt" && e.Name == "b.txt") moved.Set(); };
    watcher.Deleted += (_, e) => { if (e.Name == "b.txt") deleted.Set(); };
    watcher.Error += (_, e) => Console.Error.WriteLine(e.GetException().ToString());
    watcher.EnableRaisingEvents = true;
    File.SetLastWriteTimeUtc(stamp, new DateTime(2020, 6, 15, 16, 12, 0, DateTimeKind.Utc));
    if (!timestamp.Wait(3000)) return 6;
    Console.WriteLine("Timestamp event OK");
    var file = Path.Combine(dir.FullName, "a.txt");
    var renamed = Path.Combine(dir.FullName, "b.txt");
    File.WriteAllText(file, "hello");
    if (!created.Wait(3000)) return 1;
    Console.WriteLine("Created OK");
    modified.Reset();
    File.AppendAllText(file, "!");
    if (!modified.Wait(3000)) return 2;
    Console.WriteLine("Changed OK");
    File.Move(file, renamed);
    if (!moved.Wait(3000)) return 3;
    Console.WriteLine("Renamed OK");
    File.Delete(renamed);
    if (!deleted.Wait(3000)) return 4;
    Console.WriteLine("Deleted OK");
    watcher.EnableRaisingEvents = false;
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.ToString());
    return 5;
}
finally { dir.Delete(true); }
