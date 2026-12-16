// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "gcenv.h"
#include <minipal/time.h>
#include <minipal/random.h>
#include <psp2/kernel/cpu.h>
#include <psp2/kernel/rng.h>
#include <errno.h>
#include <malloc.h>
#include <stdio.h>
#include <sys/time.h>

extern "C" int64_t SystemNative_GetSystemTimeAsTicks()
{
    timeval tv;
    if (gettimeofday(&tv, nullptr) != 0)
        abort();
    return static_cast<int64_t>(tv.tv_sec) * 10000000LL + tv.tv_usec * 10;
}

uint64_t minipal_get_system_time()
{
    // Unix epoch to Windows FILETIME in 100 ns units.
    return SystemNative_GetSystemTimeAsTicks() + 116444736000000000LL;
}

void minipal_get_non_cryptographically_secure_random_bytes(uint8_t* buffer, int32_t size)
{
    while (size > 0)
    {
        int32_t chunk = size > 64 ? 64 : size;
        if (sceKernelGetRandomNumber(buffer, chunk) < 0)
            abort();
        buffer += chunk;
        size -= chunk;
    }
}

extern "C"
{
[[noreturn]] void SystemNative_Abort() { abort(); }
void* SystemNative_Malloc(uintptr_t size) { return malloc(size); }
void SystemNative_Free(void* p) { free(p); }
void* SystemNative_AlignedAlloc(uintptr_t alignment, uintptr_t size)
{
    if (!alignment || (alignment & (alignment - 1)))
    {
        errno = EINVAL;
        return nullptr;
    }
    return memalign(alignment, size);
}
void SystemNative_AlignedFree(void* p) { free(p); }
int32_t SystemNative_GetErrNo() { return errno; }
void SystemNative_SetErrNo(int32_t code) { errno = code; }
char* SystemNative_GetEnv(const char* name) { return getenv(name); }
int32_t SystemNative_SchedGetCpu() { return sceKernelGetCpuId(); }
void SystemNative_GetNonCryptographicallySecureRandomBytes(uint8_t* p, int32_t n)
{
    minipal_get_non_cryptographically_secure_random_bytes(p, n);
}

// The managed Unix Stopwatch contract uses nanoseconds, while the kernel
// and the runtime's minipal_hires_tick_frequency use microseconds.
int64_t SystemNative_GetTimestamp() { return minipal_hires_ticks() * 1000; }
int64_t SystemNative_GetLowResolutionTimestamp() { return minipal_lowres_ticks(); }
void SystemNative_Log(uint8_t* data, int32_t length)
{
    if (length > 0)
        fwrite(data, 1, length, stdout);
}
void SystemNative_LogError(uint8_t* data, int32_t length)
{
    if (length > 0)
        fwrite(data, 1, length, stderr);
}

// Only anonymous private read/write mappings are expressible as regular
// Vita user memory. Report unsupported page permissions to the caller.
void* SystemNative_MMap(void* address, uint64_t length, int32_t protection,
                        int32_t flags, intptr_t fd, int64_t offset)
{
    if (!length || length > SIZE_MAX)
    {
        errno = EINVAL;
        return nullptr;
    }
    if (address || protection != 3 || flags != 0x12 || fd != -1 || offset != 0)
    {
        errno = ENOTSUP;
        return nullptr;
    }
    void* p = GCToOSInterface::VirtualReserve(static_cast<size_t>(length), 0, VirtualReserveFlags::None);
    if (!p)
        errno = ENOMEM;
    return p;
}

int32_t SystemNative_MProtect(void* p, uint64_t length, int32_t protection)
{
    if (protection != 3)
    {
        errno = ENOTSUP;
        return -1;
    }
    if (length <= SIZE_MAX && GCToOSInterface::VirtualCommit(p, static_cast<size_t>(length)))
        return 0;
    errno = EINVAL;
    return -1;
}

int32_t SystemNative_MUnmap(void* p, uint64_t length)
{
    if (length <= SIZE_MAX && GCToOSInterface::VirtualRelease(p, static_cast<size_t>(length)))
        return 0;
    errno = EINVAL;
    return -1;
}
}
