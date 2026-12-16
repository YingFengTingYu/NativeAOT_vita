using System.Runtime.InteropServices;

namespace System;

// Entry points requested by ARM32 RyuJIT. Never compile a managed / inside
// these methods: the JIT would recursively request the same helper.
public static class Math
{
    [DllImport("__Internal")] private static extern int vita_div(int x, int y);
    [DllImport("__Internal")] private static extern uint vita_udiv(uint x, uint y);
    internal static int DivInt32(int x, int y) => vita_div(x, y);
    internal static uint DivUInt32(uint x, uint y) => vita_udiv(x, y);
}
