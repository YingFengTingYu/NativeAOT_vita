// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;

namespace Internal.Runtime
{
    internal unsafe partial class FrozenObjectHeapManager
    {
        private static void* ClrVirtualReserve(nuint size)
        {
            // The shim will return null for failure
            return (void*)Interop.Sys.MMap(
                0,
                size,
#if TARGET_VITA
                // Vita reservations are backed RAM. Request real read/write memory
                // upfront rather than relying on a virtual-only reservation.
                Interop.Sys.MemoryMappedProtections.PROT_READ | Interop.Sys.MemoryMappedProtections.PROT_WRITE,
#else
                Interop.Sys.MemoryMappedProtections.PROT_NONE,
#endif
                Interop.Sys.MemoryMappedFlags.MAP_PRIVATE | Interop.Sys.MemoryMappedFlags.MAP_ANONYMOUS,
                -1,
                0);

        }

        private static void* ClrVirtualCommit(void* pBase, nuint size)
        {
            int result = Interop.Sys.MProtect(
                (nint)pBase,
                size,
                Interop.Sys.MemoryMappedProtections.PROT_READ | Interop.Sys.MemoryMappedProtections.PROT_WRITE);

            return result == 0 ? pBase : null;
        }

        private static void ClrVirtualFree(void* pBase, nuint size)
        {
            Debug.Assert(size != 0);
            Interop.Sys.MUnmap((nint)pBase, size);
        }
    }
}
