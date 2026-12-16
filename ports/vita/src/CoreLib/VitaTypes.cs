namespace Vita;

public unsafe struct SceDisplayFrameBuf
{
    public uint Size;
    public uint* Base;
    public uint Pitch, Format, Width, Height;
}

public struct SceCtrlData
{
    public ulong Timestamp;
    public uint Buttons;
    public byte LeftX, LeftY, RightX, RightY;
    public byte Up, Right, Down, Left, LT, RT, L1, R1;
    public byte Triangle, Circle, Cross, Square;
    private uint _reserved;
}

public struct SceTouchReport
{
    public byte Id, Force;
    public short X, Y;
    private ushort _r0, _r1, _r2, _r3;
    public ushort Info;
}

public struct SceTouchData
{
    public ulong Timestamp;
    public uint Status, ReportCount;
    public SceTouchReport Report0, Report1, Report2, Report3, Report4, Report5, Report6, Report7;
}

public unsafe struct SceGxmInitializeParams
{
    public uint Flags, DisplayQueueMaxPendingCount;
    // Native callback only. The bootstrap does not support managed callbacks.
    public void* DisplayQueueCallback;
    public uint DisplayQueueCallbackDataSize, ParameterBufferSize;
}
