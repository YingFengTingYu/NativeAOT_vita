// Minimal system module for the allocation-free Vita bootstrap.
namespace System
{
    // NativeAOT places the method table in the first word of every object.
    public unsafe class Object { private void* _methodTable; }
    public abstract class ValueType { }
    public abstract class Enum : ValueType { }
    public abstract class Array
    {
        private readonly int _length;
        public int Length => _length;
    }
    internal sealed class Array<T> : Array { }
    public abstract class Delegate { }
    public abstract class MulticastDelegate : Delegate { }
    public abstract class Attribute { }
    public class Exception { }
    public struct Void { }
    public struct Boolean { private bool value; }
    public struct Char { private char value; }
    public struct Byte { private byte value; }
    public struct SByte { private sbyte value; }
    public struct Int16 { private short value; }
    public struct UInt16 { private ushort value; }
    public struct Int32 { private int value; }
    public struct UInt32 { private uint value; }
    public struct Int64 { private long value; }
    public struct UInt64 { private ulong value; }
    public struct Single { private float value; }
    public struct Double { private double value; }
    public unsafe struct IntPtr { private void* value; }
    public unsafe struct UIntPtr { private void* value; }
    internal sealed class RuntimeType { private IntPtr _methodTable; }
    public struct RuntimeTypeHandle { private IntPtr value; }
    public struct RuntimeMethodHandle { private IntPtr value; }
    public struct RuntimeFieldHandle { private IntPtr value; }

    public sealed class String
    {
        private readonly int _stringLength;
        private char _firstChar;
        public int Length => _stringLength;
        public ref readonly char GetPinnableReference() => ref _firstChar;
    }
}

namespace System.Runtime.InteropServices
{
    public sealed class InAttribute : Attribute { }

    public sealed class DllImportAttribute : Attribute
    {
        public string Value { get; }
        public DllImportAttribute(string library) => Value = library;
    }
}

namespace System
{
    public enum AttributeTargets { All = 32767 }
    public sealed class AttributeUsageAttribute : Attribute
    {
        public AttributeTargets ValidOn { get; }
        public bool AllowMultiple { get; set; }
        public bool Inherited { get; set; } = true;
        public AttributeUsageAttribute(AttributeTargets validOn) => ValidOn = validOn;
    }
}
