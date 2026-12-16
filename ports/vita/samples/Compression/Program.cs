using System;
using System.IO;
using System.IO.Compression;
using System.Text;

byte[] original = Encoding.UTF8.GetBytes(new string('a', 70000) + "藏宝图");
for (int i = 0; i < 4; i++)
{
    using var packed = new MemoryStream();
    using (Stream encoder = i switch
    {
        0 => new DeflateStream(packed, CompressionLevel.Fastest, true),
        1 => new GZipStream(packed, CompressionLevel.Fastest, true),
        2 => new BrotliStream(packed, CompressionLevel.Fastest, true),
        _ => new ZstandardStream(packed, CompressionLevel.Fastest, true)
    }) encoder.Write(original);
    if (packed.Length >= original.Length || packed.Length == 0) return 1 + i;
    packed.Position = 0;
    using Stream decoder = i switch
    {
        0 => new DeflateStream(packed, CompressionMode.Decompress),
        1 => new GZipStream(packed, CompressionMode.Decompress),
        2 => new BrotliStream(packed, CompressionMode.Decompress),
        _ => new ZstandardStream(packed, CompressionMode.Decompress)
    };
    using var output = new MemoryStream();
    decoder.CopyTo(output);
    if (!original.AsSpan().SequenceEqual(output.ToArray())) return 5 + i;
    Console.WriteLine($"Codec {i} round trip {packed.Length} bytes");
}
using var zip = new MemoryStream();
using (var writer = new ZipArchive(zip, ZipArchiveMode.Create, true))
using (var data = writer.CreateEntry("data/score.txt").Open())
    data.Write(original);
zip.Position = 0;
using var reader = new ZipArchive(zip, ZipArchiveMode.Read);
using var restored = new MemoryStream();
reader.GetEntry("data/score.txt")!.Open().CopyTo(restored);
if (!original.AsSpan().SequenceEqual(restored.ToArray())) return 9;
Console.WriteLine("ZipArchive OK");
return 0;
