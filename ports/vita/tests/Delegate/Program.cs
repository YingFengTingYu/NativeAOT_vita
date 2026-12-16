using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

internal static unsafe class Program
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Callback(int value);

    private static int Apply(int delta)
    {
        Callback callback = x => x + delta;
        var ptr = (delegate* unmanaged[Cdecl]<int, int>)Marshal.GetFunctionPointerForDelegate(callback);
        int sum = 0;
        for (int i = 0; i < 128; i++) sum += ptr(i);
        GC.KeepAlive(callback);
        return sum;
    }

    private static int Main()
    {
        try
        {
            var worker = Task.Run(() => Apply(17));
            if (Apply(3) != 8512 || worker.GetAwaiter().GetResult() != 10304) return 1;
            Console.WriteLine("Delegate thunk context OK");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.ToString());
            return 2;
        }
    }
}
