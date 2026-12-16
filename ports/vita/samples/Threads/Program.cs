using System;
using System.Threading;
using System.Threading.Tasks;

static class Program
{
    [ThreadStatic] static int _local;
    static int _value;

    static int Main()
    {
        _local = 9;
        var t = new Thread(() => { _local = 27; Interlocked.Add(ref _value, _local); });
        t.Start();
        if (!t.Join(10000) || _local != 9 || _value != 27) return 1;
        using var ready = new ManualResetEventSlim();
        if (!ThreadPool.QueueUserWorkItem(_ => { Interlocked.Increment(ref _value); ready.Set(); })) return 2;
        if (!ready.Wait(10000)) return 3;
        var task = Task.Run(() => Interlocked.Increment(ref _value));
        return task.Wait(10000) && task.Result == 29 ? 0 : 4;
    }
}
