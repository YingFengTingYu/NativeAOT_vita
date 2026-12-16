using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Vita;

static class Program
{
    static volatile int _stage;
    static volatile int _progress;
    static int _error;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void BusyLoop()
    {
        var root = new byte[32768];
        root[12345] = 137;
        _stage = 1;
        int n = 0;
        // No allocation, method calls, system calls or voluntary yields.
        while (_stage == 1)
            _progress = ++n;
        if (root[12345] != 137 || n == 0) _error = 3;
        GC.KeepAlive(root);
    }

    static unsafe int Main()
    {
        var worker = new Thread(BusyLoop);
        worker.Start();
        if (!SpinWait.SpinUntil(() => _progress != 0, 10000)) return 1;
        fixed (byte* p = "ConcurrentGC worker entered\n\0"u8) Native.sceClibPrintf(p);
        int count = GC.CollectionCount(2);
        for (int i = 0; i < 12; i++)
        {
            int before = _progress;
            GC.Collect();
            if (!SpinWait.SpinUntil(() => _progress != before, 5000)) return 2;
        }
        _stage = 2;
        if (!worker.Join(10000)) return 4;
        if (GC.CollectionCount(2) - count < 12) return 5;
        fixed (byte* p = "ConcurrentGC 12 collections completed\n\0"u8) Native.sceClibPrintf(p);
        return _error;
    }
}
