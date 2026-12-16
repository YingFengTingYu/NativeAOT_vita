using System;

static class Program
{
    static int Main()
    {
        const int limit = 16 * 1024 * 1024;
        GC.Collect();
        var info = GC.GetGCMemoryInfo();
        if (info.TotalAvailableMemoryBytes != limit) return 11;
        if (info.TotalCommittedBytes <= 0 || info.TotalCommittedBytes > limit) return 12;
        byte[] keep = new byte[1024 * 1024];
        keep[123] = 42;
        for (int i = 0; i < 128; i++)
        {
            var tmp = new byte[512 * 1024];
            tmp[0] = (byte)i;
            GC.KeepAlive(tmp);
        }
        GC.Collect();
        if (GC.GetGCMemoryInfo().TotalCommittedBytes > limit) return 13;
        return keep[123] == 42 ? 0 : 14;
    }
}
