using System;
using System.IO;
using System.IO.MemoryMappedFiles;

string file = Path.GetTempFileName();
try
{
    var bytes = new byte[26023];
    new Random(54).NextBytes(bytes);
    File.WriteAllBytes(file, bytes);
    using var map = MemoryMappedFile.CreateFromFile(file, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
    using var reader = map.CreateViewStream(4109, 7919, MemoryMappedFileAccess.Read);
    var part = new byte[7919];
    reader.ReadExactly(part);
    if (!part.AsSpan().SequenceEqual(bytes.AsSpan(4109, part.Length))) return 1;
    Console.WriteLine("Unaligned read-only view OK");
    using (var cow = MemoryMappedFile.CreateFromFile(file, FileMode.Open, null, 0, MemoryMappedFileAccess.CopyOnWrite))
    using (var view = cow.CreateViewAccessor(8195, 512, MemoryMappedFileAccess.CopyOnWrite))
    {
        var changed = (byte)~bytes[8195];
        view.Write(0, changed);
        view.Flush();
        if (view.ReadByte(0) != changed) return 2;
    }
    if (!File.ReadAllBytes(file).AsSpan().SequenceEqual(bytes)) return 3;
    Console.WriteLine("Copy-on-write isolation OK");
    using var writable = MemoryMappedFile.CreateFromFile(file, FileMode.Open, null, 0, MemoryMappedFileAccess.ReadWrite);
    try
    {
        using var unsupported = writable.CreateViewAccessor(0, 128, MemoryMappedFileAccess.ReadWrite);
        return 5;
    }
    catch (IOException error)
    {
        Console.WriteLine("Shared writes rejected " + error.GetType().Name);
    }
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.ToString());
    return 4;
}
finally { File.Delete(file); }
