// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "gcenv.h"
#include <psp2/kernel/sysmem.h>

namespace
{
    constexpr size_t Page = 4096;
    struct Block
    {
        uintptr_t start;
        size_t length;
        SceUID id;
    };

    // Track only our own reservations. Never free an arbitrary kernel block
    // supplied by a caller. Bound the table so GC bookkeeping cannot recurse.
    Block blocks[256];
    unsigned char locked;
    uint32_t initialBudget;

    struct Guard
    {
        Guard()
        {
            while (__atomic_test_and_set(&locked, __ATOMIC_ACQUIRE))
                __asm__ volatile("yield");
        }
        ~Guard() { __atomic_clear(&locked, __ATOMIC_RELEASE); }
    };

    size_t RoundPages(size_t size)
    {
        if (size > SIZE_MAX - (Page - 1))
            return 0;
        return (size + Page - 1) & ~(Page - 1);
    }

    uint32_t Available()
    {
        SceKernelFreeMemorySizeInfo info = {};
        info.size = sizeof(info);
        if (sceKernelGetFreeMemorySize(&info) < 0 || info.size_user < 0)
            return 0;
        return static_cast<uint32_t>(info.size_user);
    }

    bool CheckRange(void* address, size_t size, bool discard)
    {
        uintptr_t start = reinterpret_cast<uintptr_t>(address);
        if (!start || !size)
            return false;

        Guard guard;
        for (const Block& b : blocks)
        {
            if (b.start && start >= b.start && size <= b.length && start - b.start <= b.length - size)
            {
                if (discard)
                    memset(address, 0, size);
                return true;
            }
        }
        return false;
    }
}

// Consumed by the upstream gcenv.unix.inl page-size accessor.
uint32_t g_pageSizeUnixInl = Page;

bool GCToOSInterface::Initialize()
{
    // Use only the user-memory budget available at runtime startup. Display
    // memory and physically contiguous allocations have separate pools.
    initialBudget = Available();
    return initialBudget != 0;
}

void GCToOSInterface::Shutdown()
{
    Guard guard;
    for (Block& b : blocks)
    {
        if (b.start && sceKernelFreeMemBlock(b.id) < 0)
            abort();
        b = {};
    }
    initialBudget = 0;
}

void* GCToOSInterface::VirtualReserve(size_t size, size_t alignment, uint32_t flags, uint16_t node)
{
    size = RoundPages(size);
    if (!size || flags != VirtualReserveFlags::None || node != NUMA_NODE_UNDEFINED ||
        (alignment & (alignment - 1)))
        return nullptr;
    if (alignment < Page)
        alignment = Page;

    SceKernelAllocMemBlockOpt opt = {};
    opt.size = sizeof(opt);
    opt.attr = SCE_KERNEL_ALLOC_MEMBLOCK_ATTR_HAS_ALIGNMENT;
    opt.alignment = alignment;
    SceUID id = sceKernelAllocMemBlock("NativeAOT.GC", SCE_KERNEL_MEMBLOCK_TYPE_USER_MAIN_RW,
                                       size, alignment > Page ? &opt : nullptr);
    if (id < 0)
        return nullptr;

    void* address = nullptr;
    if (sceKernelGetMemBlockBase(id, &address) >= 0 && address &&
        !(reinterpret_cast<uintptr_t>(address) & (alignment - 1)))
    {
        // The entire reservation is backed. Ensure GC metadata and allocation
        // contexts are zero even if the underlying block was recycled.
        memset(address, 0, size);
        Guard guard;
        for (Block& b : blocks)
        {
            if (!b.start)
            {
                b = { reinterpret_cast<uintptr_t>(address), size, id };
                return address;
            }
        }
    }
    if (sceKernelFreeMemBlock(id) < 0)
        abort();
    return nullptr;
}

bool GCToOSInterface::VirtualRelease(void* address, size_t size)
{
    Guard guard;
    for (Block& b : blocks)
    {
        if (b.start && b.start == reinterpret_cast<uintptr_t>(address) && b.length == RoundPages(size))
        {
            if (sceKernelFreeMemBlock(b.id) < 0)
                return false;
            b = {};
            return true;
        }
    }
    return false;
}

bool GCToOSInterface::VirtualCommit(void* address, size_t size, uint16_t node)
{
    // Already backed. A repeated commit must preserve existing object data.
    return node == NUMA_NODE_UNDEFINED && CheckRange(address, size, false);
}

bool GCToOSInterface::VirtualDecommit(void* address, size_t size)
{
    // Vita frees whole blocks only. Ensure a subsequent commit reads zeros.
    return CheckRange(address, size, true);
}

bool GCToOSInterface::VirtualReset(void* address, size_t size, bool unlock)
{
    // None of the reservations created here are individually page-locked.
    return CheckRange(address, size, true);
}

void* GCToOSInterface::VirtualReserveAndCommitLargePages(size_t size, uint16_t node)
{
    return nullptr; // No large-page pool.
}

bool GCToOSInterface::SupportsWriteWatch() { return false; }

bool GCToOSInterface::GetWriteWatch(bool, void*, size_t, void**, uintptr_t*)
{
    return false;
}

void GCToOSInterface::ResetWriteWatch(void*, size_t)
{
    abort(); // A caller must check SupportsWriteWatch first.
}

size_t GCToOSInterface::GetVirtualMemoryMaxAddress()
{
    // Upper bound for GC card table calculations, rounded down so Align()
    // cannot wrap. Available physical bytes are not an address bound.
    return UINTPTR_MAX & ~(Page - 1);
}

size_t GCToOSInterface::GetVirtualMemoryLimit() { return initialBudget; }

uint64_t GCToOSInterface::GetPhysicalMemoryLimit(bool* isRestricted)
{
    if (isRestricted)
        *isRestricted = true;
    return initialBudget;
}

void GCToOSInterface::GetMemoryStatus(uint64_t limit, uint32_t* load, uint64_t* physical, uint64_t* commit)
{
    uint32_t available = Available();
    uint64_t used = available < initialBudget ? initialBudget - available : 0;
    if (!limit || limit > initialBudget)
        limit = initialBudget;
    uint64_t remaining = used < limit ? limit - used : 0;
    if (load)
        *load = remaining ? static_cast<uint32_t>(100 * used / limit) : 100;
    if (physical)
        *physical = remaining;
    if (commit)
        *commit = remaining;
}
