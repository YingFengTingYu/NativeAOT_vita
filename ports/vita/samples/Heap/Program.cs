using System;
using Vita;

public static class Program
{
    private sealed class Node
    {
        public Node Next;
        public byte[] Data;
    }

    private static bool Verify(Node head, int end)
    {
        var cursor = head;
        for (int i = end - 16; i < end; ++i)
        {
            var data = cursor.Data;
            if (data == null || data.Length != 8192 || data[17] != (byte)i || data[8191] != (byte)(i >> 8))
                return false;
            cursor = cursor.Next;
        }
        return cursor == head;
    }

    public static int Main()
    {
        var head = new Node();
        head.Next = head;
        for (int i = 1; i < 16; i++)
            head.Next = new Node { Next = head.Next };

        var cursor = head;
        for (int i = 0; i < 2048; ++i)
        {
            var next = new byte[8192];
            if (next[17] != 0) return 1;
            next[17] = (byte)i;
            next[8191] = (byte)(i >> 8);
            cursor.Data = next;
            cursor = cursor.Next;
            if ((i & 127) == 127)
            {
                // Older nodes keep new arrays alive through the ARM write barrier.
                GC.Collect((i & 128) == 0 ? 0 : 2);
                if (cursor != head || !Verify(head, i + 1)) return 2;
            }
        }

        GC.Collect();
        if (!Verify(head, 2048)) return 3;
        int full = GC.CollectionCount(2);
        if (full < 9 || GC.CollectionCount(0) - full < 8) return 4;

        int result = Display.Show("GC OK\n16 nodes\n2048 arrays\n8 gen0 + 9 full\n\nPress START to exit.");
        if (result < 0) return result;
        return Controller.WaitForPress(Controller.Start);
    }
}
