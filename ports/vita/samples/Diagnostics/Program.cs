using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

try { RaiseSaveError(); }
catch (InvalidOperationException e)
{
    var text = e.StackTrace;
    Console.WriteLine(text);
    if (text == null || !text.Contains("RaiseSaveError", StringComparison.Ordinal)) return 1;
    var frames = new StackTrace(e, false);
    if (frames.FrameCount < 2) return 2;
    Console.WriteLine("Managed stack OK frames=" + frames.FrameCount);
    return 0;
}
return 3;

[MethodImpl(MethodImplOptions.NoInlining)]
static void RaiseSaveError() => throw new InvalidOperationException("test save error");
