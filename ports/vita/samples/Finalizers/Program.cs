using System;
using System.Runtime.CompilerServices;
using System.Threading;

static class Program
{
    static int _count;
    static int _thread;

    sealed class Probe
    {
        ~Probe()
        {
            _thread = Environment.CurrentManagedThreadId;
            Interlocked.Increment(ref _count);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Allocate()
    {
        for (int i = 0; i < 32; ++i)
            GC.KeepAlive(new Probe());
    }

    static int Main()
    {
        Allocate();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        if (_thread == 0 || _thread == Environment.CurrentManagedThreadId) return 1;
        // A conservative scan may keep a last object alive in a register.
        if (_count < 31 || _count > 32) return 2;
        return 0;
    }
}
