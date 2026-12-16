using System.Runtime.InteropServices;

namespace Vita;

public static unsafe class Controller
{
    public const uint Start = 8;

    private struct Sample
    {
        public ulong Timestamp;
        public uint Buttons;
        public byte LeftX, LeftY, RightX, RightY;
        public ulong Pressure1, Pressure2;
    }

    [DllImport("__Internal")]
    private static extern int sceCtrlPeekBufferPositive(int port, Sample* data, int count);

    public static int WaitForPress(uint mask)
    {
        Sample data;
        for (;;)
        {
            int status = Display.WaitForVBlank();
            if (status < 0) return status;
            status = sceCtrlPeekBufferPositive(0, &data, 1);
            if (status < 0) return status;
            if (status == 1 && (data.Buttons & mask) != 0) return 0;
        }
    }
}
