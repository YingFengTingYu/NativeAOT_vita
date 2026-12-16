using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

static class Program
{
    static readonly List<byte[]> Roots = new();

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Allocate(int round)
    {
        Roots.Clear();
        for (int i = 0; i < 128; ++i)
        {
            var bytes = new byte[8192];
            bytes[0] = (byte)i;
            bytes[^1] = (byte)round;
            if ((i & 7) == 0) Roots.Add(bytes);
        }
    }

    static int Main()
    {
        for (int round = 0; round < 32; ++round)
        {
            Allocate(round);
            GC.Collect();
            int sum = 0;
            foreach (byte[] block in Roots)
            {
                sum += block[0];
                if (block[^1] != round) return 1;
            }
            if (sum != 960 || Roots.Count != 16) return 2;
        }
        return 0;
    }
}
