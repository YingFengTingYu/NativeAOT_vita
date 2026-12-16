// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#include <stdint.h>

// Matches System.Runtime.ThunkPool. Each stub points at a two-word cell.
// The managed allocator writes the common stub pointer to the last word.
namespace
{
    constexpr uint32_t PageSize = 4096;
    constexpr unsigned Pages = 8;
    unsigned allocated;
    uintptr_t PageOffset(const void* address, const void* base)
    {
        return (reinterpret_cast<uintptr_t>(address) - reinterpret_cast<uintptr_t>(base)) & ~(PageSize - 1);
    }
}

extern "C"
{
    alignas(PageSize) uint8_t VitaThunkCells[Pages * PageSize];
    extern const uint8_t VitaThunkStubs[];

    int RhpGetNumThunkBlocksPerMapping() { return 1; }
    int RhpGetNumThunksPerBlock() { return 256; }
    int RhpGetThunkSize() { return 12; }
    int RhpGetThunkBlockSize() { return PageSize; }

    void* RhpGetThunkDataBlockAddress(const void* stub)
    {
        return VitaThunkCells + PageOffset(stub, VitaThunkStubs);
    }

    const void* RhpGetThunkStubsBlockAddress(const void* data)
    {
        return VitaThunkStubs + PageOffset(data, VitaThunkCells);
    }

    int32_t RhAllocateThunksMapping(const void** stubs)
    {
        // ThunkBlocks.GetNewThunksBlock serializes allocation. Retired slots
        // are returned by the managed free list, pages live for the title.
        if (allocated >= Pages)
            return static_cast<int32_t>(0x8007000e); // E_OUTOFMEMORY
        *stubs = VitaThunkStubs + allocated++ * PageSize;
        return 0;
    }
}
