using System.Runtime.InteropServices;

namespace Vita;

/// <summary>Opt in to managed callbacks on native Vita user threads.</summary>
public static class NativeThread
{
    /// <summary>
    /// Call before starting native workers. Returns zero or a negative VitaSDK error.
    /// Registration lasts until process exit. Only use normal threads with sufficient
    /// stack, blocking permitted, and kernel EXIT events on their own thread.
    /// Return normally from callbacks. Do not call a thread exit API while managed
    /// frames are active or invoke managed code from a kernel event handler.
    /// </summary>
    [DllImport("__Internal", EntryPoint = "vita_enable_native_thread_callbacks")]
    public static extern int EnableCallbacks();
}
