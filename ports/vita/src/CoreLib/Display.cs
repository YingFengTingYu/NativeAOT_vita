using System.Runtime.InteropServices;

namespace Vita;

public static unsafe class Display
{
    [DllImport("__Internal")]
    private static extern int vita_show(char* text, int length);

    public static int Show(string text)
    {
        fixed (char* p = text)
            return vita_show(p, text.Length);
    }
}
