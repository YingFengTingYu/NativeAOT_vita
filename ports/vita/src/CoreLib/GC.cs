namespace System
{
    public static class GC
    {
        [Runtime.InteropServices.DllImport("__Internal")]
        private static extern void RhCollect(uint generation, uint mode, int lowMemory);

        public static void Collect() => RhCollect(2, 2, 0);
    }
}

namespace Internal.Runtime.CompilerHelpers
{
    internal static class ThrowHelpers
    {
        // The experimental system module has no managed exception dispatcher.
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void abort();

        internal static void ThrowIndexOutOfRangeException() => abort();
    }
}
