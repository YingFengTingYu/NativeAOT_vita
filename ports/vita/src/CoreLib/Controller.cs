namespace Vita;

public static unsafe class Controller
{
    public const uint Start = 8;

    public static int WaitForPress(uint mask)
    {
        SceCtrlData data;
        for (;;)
        {
            int status = Display.WaitForVBlank();
            if (status < 0) return status;
            status = Native.sceCtrlPeekBufferPositive(0, &data, 1);
            if (status < 0) return status;
            if (status == 1 && (data.Buttons & mask) != 0) return 0;
        }
    }
}
