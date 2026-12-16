using System.Runtime.InteropServices;

namespace Vita;

/// <summary>Single-producer GXM display queue. The system callback never enters the CLR.</summary>
public static unsafe class GxmDisplayQueue
{
    [DllImport("__Internal")] private static extern nint vita_display_callback();
    [DllImport("__Internal")] private static extern int vita_display_status();

    public static void Configure(ref SceGxmInitializeParams parameters)
    {
        parameters.displayQueueMaxPendingCount = 1;
        parameters.displayQueueCallbackDataSize = (uint)sizeof(SceDisplayFrameBuf);
        parameters.displayQueueCallback = (delegate* unmanaged<void*, void>)vita_display_callback();
    }

    public static int Present(SceGxmSyncObject* previous, SceGxmSyncObject* next, SceDisplayFrameBuf frame)
    {
        int result = Native.sceGxmDisplayQueueAddEntry(previous, next, &frame);
        if (result < 0) return result;
        result = Native.sceGxmDisplayQueueFinish();
        return result < 0 ? result : vita_display_status();
    }
}
