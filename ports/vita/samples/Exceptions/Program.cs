using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

static class Program
{
    static int _state;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw()
    {
        try { throw new InvalidOperationException("vita"); }
        finally { _state = 1; }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Divide(int x, int y) => x / y;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static uint UnsignedDivide(uint x, uint y) => x / y;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Remainder(int x, int y) => x % y;

    static int Main()
    {
        // This takes the Unix module lookup path with an instruction address.
        var captured = new InvalidOperationException("captured");
        ExceptionDispatchInfo.SetCurrentStackTrace(captured);
        try { throw captured; }
        catch (InvalidOperationException e) when (ReferenceEquals(e, captured)) { }

        try { Throw(); }
        catch (InvalidOperationException e) when (e.Message == "vita")
        {
            if (_state != 1) return 1;
            _state = 2;
        }
        if (_state != 2) return 2;
        if (Divide(-23, 5) != -4 || Remainder(-23, 5) != -3) return 3;
        if (UnsignedDivide(uint.MaxValue, 3) != 0x55555555) return 4;
        try { Divide(1, 0); return 5; }
        catch (DivideByZeroException) { _state = 3; }
        try { Divide(int.MinValue, -1); return 6; }
        catch (OverflowException) { return _state == 3 ? 0 : 7; }
    }
}
