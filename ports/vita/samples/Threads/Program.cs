using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vita;

static class Program
{
    [ThreadStatic] static int _local;
    static readonly AsyncLocal<int> Context = new();
    static int _sum;

    static unsafe void Log(string message)
    {
        fixed (byte* p = Encoding.UTF8.GetBytes(message + "\n\0"))
            Native.sceClibPrintf(p);
    }

    static async Task<int> Continuation()
    {
        Context.Value = 91;
        await Task.Delay(25).ConfigureAwait(false);
        if (!Thread.CurrentThread.IsThreadPoolThread || Context.Value != 91) return -1;
        return await Task.Run(() => Context.Value + 1);
    }

    static int Main()
    {
        int main = Native.sceKernelGetThreadId();
        _local = 9;
        int dedicated = -1;
        var thread = new Thread(() =>
        {
            if (_local != 0 || Thread.CurrentThread.IsThreadPoolThread) return;
            dedicated = Native.sceKernelGetThreadId();
            _local = 27;
            Interlocked.Add(ref _sum, _local);
        }, 256 * 1024);
        thread.Start();
        if (!thread.Join(10000) || _sum != 27 || _local != 9 || dedicated < 0 || dedicated == main) return 1;
        Log($"Thread and TLS OK main={main} worker={dedicated}");

        using var queueReady = new ManualResetEventSlim();
        using var taskReady = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        using var queueDone = new ManualResetEventSlim();
        int first = -1, second = -1;
        Context.Value = 63;
        ThreadPool.GetMinThreads(out int minimum, out int io);
        if (minimum < 2 && !ThreadPool.SetMinThreads(2, io)) return 2;

        // Keep both callbacks blocked until the main thread has observed them.
        // No Task.Wait on the main thread until after both have started.
        if (!ThreadPool.QueueUserWorkItem(_ =>
        {
            if (Thread.CurrentThread.IsThreadPoolThread && Context.Value == 63)
                first = Native.sceKernelGetThreadId();
            _local = 40;
            queueReady.Set();
            if (release.Wait(10000) && _local == 40) Interlocked.Add(ref _sum, 40);
            queueDone.Set();
        })) return 3;
        if (!queueReady.Wait(10000)) return 4;
        var task = Task.Run(() =>
        {
            if (Thread.CurrentThread.IsThreadPoolThread && Context.Value == 63)
                second = Native.sceKernelGetThreadId();
            _local = 60;
            taskReady.Set();
            if (!release.Wait(10000) || _local != 60) return -1;
            Interlocked.Add(ref _sum, 60);
            return 60;
        });
        if (!taskReady.Wait(10000)) return 5;
        if (first < 0 || second < 0 || first == second || first == main || second == main) return 6;
        Log($"ThreadPool and Task.Run overlap queue={first} task={second}");
        GC.Collect();
        release.Set();
        if (!queueDone.Wait(10000) || !task.Wait(10000) || task.Result != 60 || _sum != 127 || _local != 9) return 7;

        var asyncWork = Continuation();
        if (!asyncWork.Wait(10000) || asyncWork.Result != 92 || Context.Value != 63) return 8;
        var fault = Task.Run(() => { throw new InvalidOperationException("worker"); });
        try { fault.GetAwaiter().GetResult(); return 9; }
        catch (InvalidOperationException e) when (e.Message == "worker") { }
        Log("AsyncLocal, timer, await, result and exception OK");

        using var cancel = new CancellationTokenSource();
        var pending = Task.Delay(Timeout.Infinite, cancel.Token);
        cancel.CancelAfter(15);
        try { pending.GetAwaiter().GetResult(); return 10; }
        catch (OperationCanceledException e) when (e.CancellationToken == cancel.Token) { }
        if (!pending.IsCanceled) return 11;

        using var signal = new AutoResetEvent(false);
        using var finish = new ManualResetEvent(false);
        WaitHandle[] events = [finish, signal];
        if (WaitHandle.WaitAny(events, 15) != WaitHandle.WaitTimeout) return 12;
        var producer = Task.Run(() =>
        {
            Thread.Sleep(15);
            signal.Set();
        });
        if (WaitHandle.WaitAny(events, 10000) != 1 || signal.WaitOne(0)) return 13;
        if (!producer.Wait(10000)) return 14;
        using var registered = new ManualResetEventSlim();
        bool timedOut = true;
        var registration = ThreadPool.RegisterWaitForSingleObject(finish, (_, expired) =>
        {
            timedOut = expired;
            registered.Set();
        }, null, 5000, true);
        finish.Set();
        if (!registered.Wait(10000) || timedOut) return 15;
        registration.Unregister(null);
        signal.Set();
        if (!WaitHandle.WaitAll(events, 1000)) return 16;
        Log("Cancellation, WaitAny, WaitAll and registered wait OK");
        return 0;
    }
}
