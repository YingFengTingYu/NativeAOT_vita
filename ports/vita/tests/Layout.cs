using System.Runtime;
using Vita;

namespace System.Runtime
{
    internal sealed class RuntimeExportAttribute : System.Attribute
    {
        public string Name { get; }
        public RuntimeExportAttribute(string name) => Name = name;
    }
}

static unsafe class Probe
{
    [RuntimeExport("probe_layout")]
    public static int CheckLayout()
    {
        SceCtrlData pad;
        SceDisplayFrameBuf display;
        SceTouchData touch;
        SceTouchReport report;
        SceGxmInitializeParams gxm;
        if (sizeof(SceCtrlData) != 32 || (byte*)&pad.Buttons != (byte*)&pad + 8) return 1;
        if (sizeof(SceDisplayFrameBuf) != 24 || (byte*)&display.Width != (byte*)&display + 16) return 2;
        if (sizeof(SceTouchData) != 144 || (byte*)&touch.Report0 != (byte*)&touch + 16) return 3;
        if (sizeof(SceTouchReport) != 16 || (byte*)&report.Info != (byte*)&report + 14) return 4;
        if (sizeof(SceGxmInitializeParams) != 20 || (byte*)&gxm.ParameterBufferSize != (byte*)&gxm + 16) return 5;
        return 0;
    }

    static int Main() => CheckLayout();

    // IMPORTS
}
