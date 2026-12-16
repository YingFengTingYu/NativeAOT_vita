using Vita;

static class Program
{
    static int Main()
    {
        int result = Display.Show("Hello, PS Vita!\n.NET 11 NativeAOT\n\nPress START to exit.");
        if (result < 0) return result;
        return Controller.WaitForPress(Controller.Start);
    }
}
