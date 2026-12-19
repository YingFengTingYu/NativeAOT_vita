using System;
using System.Runtime.InteropServices;
using System.Threading;
using Vita;

static unsafe class Program
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate int Entry(uint size, void* args);

    const int Count = 34;
    [ThreadStatic] static byte[] _local;
    static readonly Thread[] Threads = new Thread[Count];
    static readonly WeakReference[] Roots = new WeakReference[Count];
    static int _ready;
    static volatile bool _release;

    struct Input { public int Id, Index; }

    [UnmanagedCallersOnly]
    static int Direct(uint size, void* args) => Worker(size, args);

    [UnmanagedCallersOnly]
    static int OnNotification(int sender, int count, int value, void* context)
    {
        Input input = *(Input*)context;
        if (count == 1 && Native.sceKernelGetThreadId() == input.Id &&
            Thread.CurrentThread == Threads[input.Index] && _local[0] + 1 == value)
            _local[0] = (byte)value;
        return 0;
    }

    static bool Notify(Input input)
    {
        int id;
        fixed (byte* name = "native-callback\0"u8)
            id = Native.sceKernelCreateCallback(name, 0, &OnNotification, &input);
        if (id < 0) return false;
        // The native API dispatches back onto this same kernel thread.
        for (int i = 1; i <= 3; i++)
        {
            if (Native.sceKernelNotifyCallback(id, i) < 0 || Native.sceKernelCheckCallback() < 0 ||
                _local[0] != i) break;
        }
        return Native.sceKernelDeleteCallback(id) == 0 && _local[0] == 3;
    }

    static int Worker(uint size, void* args)
    {
        try
        {
            if (size != sizeof(Input) || args == null || _local != null) return -1;
            Input input = *(Input*)args;
            if (Native.sceKernelGetThreadId() != input.Id) return -2;
            int index = input.Index;
            Threads[index] = Thread.CurrentThread;
            _local = new byte[32768];
            _local[1234] = (byte)(index + 1);
            Roots[index] = new WeakReference(_local);
            if (!Notify(input)) return -5;
            if (index < 2)
            {
                Interlocked.Increment(ref _ready);
                while (!_release) { } // GC must reach the loop's poll.
            }
            else if (index % 4 == 0)
                GC.Collect();
            if (_local[1234] != index + 1 || Thread.CurrentThread != Threads[index]) return -3;
            return 10 + index;
        }
        catch { return -4; } // Never unwind managed exceptions through the kernel.
    }

    static int Create(delegate* unmanaged<uint, void*, int> callback)
    {
        fixed (byte* name = "native-worker\0"u8)
            return Native.sceKernelCreateThread(name, callback, 0x10000100, 512 * 1024, 0, 0, null);
    }

    static bool Start(int id, int index)
    {
        Input input = new() { Id = id, Index = index };
        return id >= 0 && Native.sceKernelStartThread(id, (uint)sizeof(Input), &input) == 0;
    }

    static bool Finish(int id, int index)
    {
        uint timeout = 5000000;
        int status = -1;
        if (id < 0 || Native.sceKernelWaitThreadEnd(id, &status, &timeout) < 0) return false;
        if (status != 10 + index + (index % 2) * 100) return false;
        Thread thread = Threads[index];
        return thread != null && thread != Thread.CurrentThread && !thread.IsAlive && thread.Join(0) &&
            (index < 2 || thread != Threads[index - 2]);
    }

    static int Main()
    {
        if (NativeThread.EnableCallbacks() != 0 || NativeThread.EnableCallbacks() != 0) return 1;
        int delta = 100;
        Entry callback = (size, args) => Worker(size, args) + delta;
        var thunk = (delegate* unmanaged<uint, void*, int>)Marshal.GetFunctionPointerForDelegate(callback);
        _local = new byte[] { 77 };
        int first = Create(&Direct);
        int second = Create(thunk);
        if (!Start(first, 0) || !Start(second, 1) ||
            !SpinWait.SpinUntil(() => Volatile.Read(ref _ready) == 2, 10000)) return 2;
        if (Threads[0] == Threads[1] || !Threads[0].IsAlive || !Threads[1].IsAlive) return 3;
        int before = GC.CollectionCount(2);
        for (int i = 0; i < 4; i++) GC.Collect();
        _release = true;
        if (!Finish(first, 0) || !Finish(second, 1) || GC.CollectionCount(2) - before < 4) return 4;
        Console.WriteLine("Native entry and delegate overlap, TLS and 4 collections OK");
        var collector = new Thread(() =>
        {
            for (int i = 0; i < 16; i++)
            {
                GC.Collect();
                Thread.Sleep(2);
            }
        });
        collector.Start();
        // Restart dormant threads with the exact same UIDs, then test fresh ones.
        for (int i = 2; i < 18; i++)
        {
            int id = i % 2 == 0 ? first : second;
            if (!Start(id, i) || !Finish(id, i)) return 5;
        }
        if (Native.sceKernelDeleteThread(first) < 0 || Native.sceKernelDeleteThread(second) < 0) return 9;
        for (int i = 18; i < Count; i++)
        {
            int id = Create(i % 2 == 0 ? &Direct : thunk);
            if (!Start(id, i) || !Finish(id, i) || Native.sceKernelDeleteThread(id) < 0) return 10;
        }
        if (!collector.Join(10000)) return 8;
        GC.KeepAlive(callback);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        foreach (var root in Roots)
            if (root.IsAlive) return 6;
        if (_local[0] != 77) return 7;
        Console.WriteLine("102 nested VitaSDK notifications and managed GC worker OK");
        Console.WriteLine("34 kernel exits, 16 UID restarts, managed Join and TLS root reclamation OK");
        return 0;
    }
}
