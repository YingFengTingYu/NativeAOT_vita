using System;
using System.Threading;

// A background thread must not prevent Main from returning, and its TLS must
// remain mapped until the kernel stops the process. No game, GPU or I/O needed.
int count = 0;
var worker = new Thread(() =>
{
    while (true)
    {
        byte[] item = new byte[256];
        Interlocked.Increment(ref count);
        GC.KeepAlive(item);
    }
}) { IsBackground = true };
worker.Start();
if (!SpinWait.SpinUntil(() => Volatile.Read(ref count) >= 1024, 10000)) return 1;
Console.WriteLine("Vita background allocation active at return");
return 0;
