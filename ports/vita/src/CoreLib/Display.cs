using System.Runtime.InteropServices;

namespace Vita;

public static unsafe class Display
{
    public const int Width = 960, Height = 544;

    private struct Frame
    {
        public uint Size;
        public uint* Base;
        public uint Pitch, Format, Width, Height;
    }

    [DllImport("__Internal")] private static extern uint* vita_framebuffer();
    [DllImport("__Internal")] private static extern int sceDisplaySetFrameBuf(Frame* frame, int sync);
    [DllImport("__Internal")] private static extern int sceDisplayWaitVblankStart();

    public static int WaitForVBlank() => sceDisplayWaitVblankStart();

    public static int Show(string text)
    {
        if (text == null) return -1;
        uint* pixels = vita_framebuffer();
        if (pixels == null) return -2;

        for (int i = 0; i < Width * Height; i++) pixels[i] = 0xff2c1a0e;
        fixed (char* message = text, font = Font.Columns)
        {
            int x = 48, y = 64;
            for (int i = 0; i < text.Length; i++)
            {
                int c = message[i];
                if (c == '\n' || x + 20 > Width - 48)
                {
                    x = 48;
                    y += 44;
                    if (y + 28 > Height) break;
                    if (c == '\n') continue;
                }
                if (c < 32 || c > 126) c = '?';
                for (int col = 0; col < 5; col++)
                {
                    int bits = font[(c - 32) * 5 + col];
                    for (int row = 0; row < 7; row++)
                    {
                        if ((bits & (1 << row)) == 0) continue;
                        for (int dy = 0; dy < 4; dy++)
                        {
                            uint* p = pixels + (y + row * 4 + dy) * Width + x + col * 4;
                            p[0] = p[1] = p[2] = p[3] = y == 64 ? 0xffbfe764u : 0xfff9f5eeu;
                        }
                    }
                }
                x += 24;
            }
        }

        Frame frame;
        frame.Size = (uint)sizeof(Frame);
        frame.Base = pixels;
        frame.Pitch = frame.Width = Width;
        frame.Height = Height;
        frame.Format = 0; // SCE_DISPLAY_PIXELFORMAT_A8B8G8R8
        return sceDisplaySetFrameBuf(&frame, 1);
    }
}
