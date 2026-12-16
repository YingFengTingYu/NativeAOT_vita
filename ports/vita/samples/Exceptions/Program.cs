using System;
using System.Runtime.CompilerServices;

static class Program
{
    static int _state;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw()
    {
        try { throw new InvalidOperationException("vita"); }
        finally { _state = 1; }
    }

    static int Main()
    {
        try { Throw(); }
        catch (InvalidOperationException e) when (e.Message == "vita")
        {
            if (_state != 1) return 1;
            _state = 2;
        }
        return _state == 2 ? 0 : 2;
    }
}
