using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vita;

static class Program
{
    [ThreadStatic] static int _local;
    static readonly object Gate = new();
    static int _arrived, _done, _count, _errors;
    static bool _go;

    static unsafe void Log(string message)
    {
        fixed (byte* p = Encoding.UTF8.GetBytes(message + "\n\0"))
            Native.sceClibPrintf(p);
    }

    static unsafe int ThreadStatus(int id)
    {
        SceKernelThreadInfo info = default;
        info.size = (uint)sizeof(SceKernelThreadInfo);
        return Native.sceKernelGetThreadInfo(id, &info);
    }

    static void Allocate(int seed)
    {
        if (_local != 0) Interlocked.Increment(ref _errors);
        _local = seed;
        lock (Gate)
        {
            _arrived++;
            Monitor.PulseAll(Gate);
            while (!_go)
                if (!Monitor.Wait(Gate, 10000)) { _errors++; return; }
        }
        for (int round = 0; round < 8; round++)
        {
            var roots = new byte[128][];
            for (int i = 0; i < roots.Length; i++)
            {
                var buffer = new byte[2048];
                buffer[1023] = (byte)(seed + i + round);
                roots[i] = buffer;
                lock (Gate) _count++;
            }
            GC.Collect();
            for (int i = 0; i < roots.Length; i++)
                if (roots[i][1023] != seed + i + round || _local != seed)
                    Interlocked.Increment(ref _errors);
        }
        Interlocked.Increment(ref _done);
    }

    static int Main()
    {
        var workers = new Thread[3];
        lock (Gate)
        {
            if (Monitor.Wait(Gate, 15)) return 1;
            for (int i = 0; i < workers.Length; i++)
            {
                int seed = 1 + i;
                workers[i] = new Thread(() => Allocate(seed));
                workers[i].Start();
            }
            while (_arrived != workers.Length)
                if (!Monitor.Wait(Gate, 10000)) return 2;
            if (workers[0].Join(10)) return 3;
            _go = true;
            Monitor.PulseAll(Gate);
        }
        foreach (Thread worker in workers)
            if (!worker.Join(20000)) return 4;
        if (_count != 3072 || _errors != 0 || _done != workers.Length) return 5;
        Log("3 workers, 3072 arrays, 24 GC requests and lock OK");

        int id = -1;
        for (int i = 0; i < 64; i++)
        {
            var thread = new Thread(() =>
            {
                id = Native.sceKernelGetThreadId();
                if (id < 0 || ThreadStatus(id) < 0 || _local != 0) Interlocked.Increment(ref _errors);
                _local = 99;
            });
            thread.Start();
            if (!thread.Join(5000) || _errors != 0) return 6;
            // Join observes managed completion before the kernel frees the UID.
            if (!SpinWait.SpinUntil(() => (uint)ThreadStatus(id) ==
                (uint)SceKernelErrorCode.SCE_KERNEL_ERROR_UNKNOWN_THREAD_ID, 5000)) return 7;
            if ((i & 7) == 7) GC.Collect();
        }
        Log("64 fresh threads, isolated TLS and kernel retirement OK");

        int sum = 0;
        for (int batch = 0; batch < 8; batch++)
        {
            var work = new Task[32];
            for (int i = 0; i < work.Length; i++)
            {
                int n = i + 1;
                work[i] = Task.Run(() => Interlocked.Add(ref sum, n));
            }
            if (!Task.WhenAll(work).Wait(10000)) return 8;
            GC.Collect();
        }
        if (sum != 4224) return 9;
        Log($"256 tasks, sum={sum}, pool={ThreadPool.ThreadCount}, processors={Environment.ProcessorCount}");
        return 0;
    }
}
