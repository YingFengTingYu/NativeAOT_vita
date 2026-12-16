namespace System
{
    public static class GC
    {
        [Runtime.InteropServices.DllImport("__Internal")]
        private static extern void RhCollect(uint generation, uint mode, int lowMemory);

        [Runtime.InteropServices.DllImport("__Internal")]
        private static extern int RhGetGcCollectionCount(int generation, int special);

        public static void Collect() => Collect(2);

        public static void Collect(int generation)
        {
            if (generation < 0) Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowArgumentOutOfRangeException();
            RhCollect((uint)generation, 2, 0);
        }

        public static int CollectionCount(int generation)
        {
            if (generation < 0) Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowArgumentOutOfRangeException();
            return RhGetGcCollectionCount(generation, 0);
        }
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
        internal static void ThrowArgumentOutOfRangeException() => abort();
    }
}
