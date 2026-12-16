using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

try
{
    using var server = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.None);
    Console.WriteLine("Pipe created");
    using var client = new AnonymousPipeClientStream(PipeDirection.In, server.ClientSafePipeHandle);
    Console.WriteLine("Pipe connected");
    var writer = Task.Run(() => server.Write("Vita test"u8));
    byte[] message = new byte[9];
    client.ReadExactly(message);
    await writer;
    if (!message.AsSpan().SequenceEqual("Vita test"u8)) return 1;
    Console.WriteLine("Anonymous pipe OK");
    return 0;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.GetType().Name + " " + e.Message);
    Console.Error.WriteLine(e.StackTrace);
    return 2;
}
