using System;
using Vita;

public static class Program
{
    public static int Main()
    {
        var root = new byte[8192];
        root[17] = 123;
        for (int i = 0; i < 2048; ++i)
        {
            var next = new byte[8192];
            if (next[17] != 0) return 1;
            next[17] = root[17];
            root = next;
            if ((i & 255) == 0) GC.Collect();
        }
        GC.Collect();
        if (root.Length != 8192 || root[17] != 123) return 2;

        int result = Display.Show("GC OK\n2049 arrays\n9 full collections\n\nPress START to exit.");
        if (result < 0) return result;
        return Controller.WaitForPress(Controller.Start);
    }
}
