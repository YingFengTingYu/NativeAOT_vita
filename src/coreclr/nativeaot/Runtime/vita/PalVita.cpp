// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "gcenv.h"
#include <minipal/time.h>
#include <minipal/memorybarrierprocesswide.h>
#include <psp2/kernel/processmgr.h>
#include <psp2/kernel/threadmgr.h>
#include <strings.h>

void RhFailFast() { abort(); }
void GCToOSInterface::DebugBreak() { abort(); }

int64_t minipal_hires_ticks() { return sceKernelGetProcessTimeWide(); }
int64_t minipal_hires_tick_frequency() { return 1000000; }
int64_t minipal_lowres_ticks() { return minipal_hires_ticks() / 1000; }

void minipal_microdelay(uint32_t us, uint32_t* sinceYield)
{
    if (sceKernelDelayThread(us ? us : 1) < 0)
        abort();
    if (sinceYield)
        *sinceYield = 0;
}

bool minipal_switch_to_thread(uint32_t count)
{
    return sceKernelDelayThread(count > 32 ? 1000 : 1) >= 0;
}

void minipal_sleep(uint32_t ms)
{
    if (ms == INFINITE)
        for (;;)
            minipal_microdelay(1000000, nullptr);
    do
    {
        uint32_t chunk = ms > 1000000 ? 1000000 : ms;
        minipal_microdelay(chunk * 1000, nullptr);
        ms -= chunk;
    } while (ms);
}

void PalSleep(uint32_t ms) { minipal_sleep(ms); }
UInt32_BOOL PalSwitchToThread() { return minipal_switch_to_thread(0); }
void GCToOSInterface::Sleep(uint32_t ms) { minipal_sleep(ms); }
void GCToOSInterface::YieldThread(uint32_t count)
{
    if (!minipal_switch_to_thread(count))
        abort();
}

uint64_t PalGetCurrentOSThreadId()
{
    int id = sceKernelGetThreadId();
    if (id < 0)
        abort();
    return static_cast<uint32_t>(id);
}

// GC suspension pairs this fence with barriers on every transition back
// into cooperative mode, including the assembly P/Invoke return path.
// An asynchronous hijack request outside that protocol is unsupported.
void minipal_memory_barrier_process_wide() { __atomic_thread_fence(__ATOMIC_SEQ_CST); }
void PalHijack(Thread*) { abort(); }

int32_t PalGetProcessCpuCount()
{
    int mask = sceKernelGetThreadCpuAffinityMask(sceKernelGetThreadId());
    return mask > 0 ? __builtin_popcount(static_cast<unsigned>(mask)) : 1;
}

uint32_t GCToOSInterface::GetTotalProcessorCount() { return PalGetProcessCpuCount(); }
uint32_t GCToOSInterface::GetMaxProcessorCount() { return GetTotalProcessorCount(); }

// No cache topology API. A zero hint selects the collector's own lower bound.
size_t GCToOSInterface::GetCacheSizePerLogicalCpu(bool) { return 0; }

int32_t _stricmp(const char* a, const char* b) { return strcasecmp(a, b); }

uint32_t PalGetEnvironmentVariable(const char* name, char* buffer, uint32_t capacity)
{
    const char* value = name ? getenv(name) : nullptr;
    if (!value)
        return 0;
    size_t length = strlen(value);
    if (!buffer || length >= capacity)
        return length + 1;
    memcpy(buffer, value, length + 1);
    return length;
}

char* PalCopyTCharAsChar(const TCHAR* text)
{
    size_t length = strlen(text) + 1;
    char* copy = new (std::nothrow) char[length];
    if (copy)
        memcpy(copy, text, length);
    return copy;
}

static SceUID MutexId(minipal_mutex* m)
{
    return static_cast<SceUID>(reinterpret_cast<uintptr_t>(m->_impl));
}

bool minipal_mutex_init(minipal_mutex* m)
{
    SceUID id = sceKernelCreateMutex("NativeAOT", SCE_KERNEL_MUTEX_ATTR_RECURSIVE, 0, nullptr);
    if (id < 0)
        return false;
    m->_impl = reinterpret_cast<MINIPAL_MUTEX_IMPL>(id);
    return true;
}

void minipal_mutex_destroy(minipal_mutex* m)
{
    if (sceKernelDeleteMutex(MutexId(m)) < 0)
        abort();
    m->_impl = nullptr;
}

void minipal_mutex_enter(minipal_mutex* m)
{
    if (sceKernelLockMutex(MutexId(m), 1, nullptr) < 0)
        abort();
}

void minipal_mutex_leave(minipal_mutex* m)
{
    if (sceKernelUnlockMutex(MutexId(m), 1) < 0)
        abort();
}

static __thread void* attached;

void PalAttachThread(void* thread)
{
    if (!thread || attached)
        abort();
    attached = thread;
}

void ShutdownVitaThread(bool external)
{
    // A native library may have used GCC emutls without entering managed code.
    if (external && !attached)
        return;
    if (!attached)
        abort();
    RuntimeThreadShutdown(attached);
    attached = nullptr;
}

bool PalGetMaximumStackBounds(void** low, void** high)
{
    SceKernelThreadInfo info = {};
    info.size = sizeof(info);
    if (sceKernelGetThreadInfo(sceKernelGetThreadId(), &info) < 0 || !info.stack || info.stackSize <= 0)
        return false;
    *low = info.stack;
    *high = static_cast<uint8_t*>(info.stack) + info.stackSize;
    return true;
}

void PalPrintFatalError(const char* message)
{
    fputs(message, stderr);
}

extern "C" size_t minipal_get_current_thread_id_no_cache()
{
    return static_cast<size_t>(PalGetCurrentOSThreadId());
}
