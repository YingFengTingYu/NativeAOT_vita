using System.Runtime.InteropServices;

static class Divide
{
    [DllImport("__Internal")]
    static extern int input();

    static int Main()
    {
        int a = input(), b = input();
        return a / b + (int)((uint)a / (uint)b);
    }
}
