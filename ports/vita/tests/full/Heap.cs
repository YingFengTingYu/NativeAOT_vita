using System;
using System.Collections.Generic;

static class Heap
{
    static int Main()
    {
        var roots = new List<byte[]>();
        for (int i = 0; i < 128; i++)
        {
            var block = new byte[8192];
            block[0] = (byte)i;
            if ((i & 7) == 0)
                roots.Add(block);
        }
        GC.Collect();
        int sum = 0;
        foreach (var block in roots)
            sum += block[0];
        return sum == 960 ? 0 : 1;
    }
}
