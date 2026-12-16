// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include <psp2/kernel/error.h>
#include <psp2/kernel/threadmgr.h>
#include <stdint.h>
#include <stdlib.h>

struct LowLevelMonitor
{
    SceUID mutex;
    SceUID condition;
};

namespace
{
    void Check(int status)
    {
        if (status < 0)
            abort();
    }

    // One semaphore per blocked waiter. Serialize the comparison and enqueue
    // against wake so a release between comparison and sleeping is not lost.
    struct Waiter
    {
        int32_t* address;
        SceUID semaphore;
        Waiter* next;
    };
    Waiter* waiters;
    unsigned char listLock;

    struct LockWaiters
    {
        LockWaiters()
        {
            while (__atomic_test_and_set(&listLock, __ATOMIC_ACQUIRE))
                Check(sceKernelDelayThread(1));
        }
        ~LockWaiters() { __atomic_clear(&listLock, __ATOMIC_RELEASE); }
    };
}

extern "C"
{
LowLevelMonitor* SystemNative_LowLevelMonitor_Create()
{
    auto monitor = static_cast<LowLevelMonitor*>(malloc(sizeof(LowLevelMonitor)));
    if (!monitor)
        return nullptr;
    monitor->mutex = sceKernelCreateMutex("AOT.monitor", 0, 0, nullptr);
    if (monitor->mutex >= 0)
    {
        monitor->condition = sceKernelCreateCond("AOT.monitor", 0, monitor->mutex, nullptr);
        if (monitor->condition >= 0)
            return monitor;
        Check(sceKernelDeleteMutex(monitor->mutex));
    }
    free(monitor);
    return nullptr;
}

void SystemNative_LowLevelMonitor_Destroy(LowLevelMonitor* monitor)
{
    Check(sceKernelDeleteCond(monitor->condition));
    Check(sceKernelDeleteMutex(monitor->mutex));
    free(monitor);
}

void SystemNative_LowLevelMonitor_Acquire(LowLevelMonitor* monitor)
{
    Check(sceKernelLockMutex(monitor->mutex, 1, nullptr));
}

void SystemNative_LowLevelMonitor_Release(LowLevelMonitor* monitor)
{
    Check(sceKernelUnlockMutex(monitor->mutex, 1));
}

void SystemNative_LowLevelMonitor_Wait(LowLevelMonitor* monitor)
{
    Check(sceKernelWaitCond(monitor->condition, nullptr));
}

int32_t SystemNative_LowLevelMonitor_TimedWait(LowLevelMonitor* monitor, int32_t milliseconds)
{
    if (milliseconds < 0)
        abort();
    do
    {
        int32_t chunk = milliseconds > 1000000 ? 1000000 : milliseconds;
        unsigned us = chunk * 1000;
        int result = sceKernelWaitCond(monitor->condition, &us);
        if (result >= 0)
            return 1;
        if (result != static_cast<int>(SCE_KERNEL_ERROR_WAIT_TIMEOUT))
            abort();
        milliseconds -= chunk;
    } while (milliseconds);
    return 0;
}

void SystemNative_LowLevelMonitor_Signal_Release(LowLevelMonitor* monitor)
{
    Check(sceKernelSignalCond(monitor->condition));
    SystemNative_LowLevelMonitor_Release(monitor);
}

static int32_t WaitOnAddress(int32_t* address, int32_t comparand, int32_t milliseconds)
{
    Waiter waiter = {address, sceKernelCreateSema("AOT.futex", 0, 0, 1, nullptr), nullptr};
    Check(waiter.semaphore);
    bool wait;
    {
        LockWaiters guard;
        wait = __atomic_load_n(address, __ATOMIC_ACQUIRE) == comparand;
        if (wait)
        {
            waiter.next = waiters;
            waiters = &waiter;
        }
    }
    int32_t signalled = 1;
    if (wait)
    {
        int result;
        do
        {
            int32_t chunk = milliseconds > 1000000 ? 1000000 : milliseconds;
            unsigned us = chunk > 0 ? static_cast<unsigned>(chunk) * 1000 : 0;
            result = sceKernelWaitSema(waiter.semaphore, 1, milliseconds < 0 ? nullptr : &us);
            if (result >= 0)
                break;
            if (milliseconds < 0 || result != static_cast<int>(SCE_KERNEL_ERROR_WAIT_TIMEOUT))
                abort();
            milliseconds -= chunk;
        } while (milliseconds);

        // A wake can claim the waiter while the timeout is returning. Only
        // report timeout when we actually unlinked it. Synchronize even the
        // successful path with the signal operation before deleting the UID.
        LockWaiters guard;
        if (result < 0)
        {
            for (Waiter** link = &waiters; *link; link = &(*link)->next)
            {
                if (*link == &waiter)
                {
                    *link = waiter.next;
                    signalled = 0;
                    break;
                }
            }
        }
    }
    Check(sceKernelDeleteSema(waiter.semaphore));
    return signalled;
}

void SystemNative_LowLevelFutex_WaitOnAddress(int32_t* address, int32_t comparand)
{
    WaitOnAddress(address, comparand, -1);
}

int32_t SystemNative_LowLevelFutex_WaitOnAddressTimeout(int32_t* address, int32_t comparand, int32_t milliseconds)
{
    if (milliseconds < 0)
        abort();
    return WaitOnAddress(address, comparand, milliseconds);
}

void SystemNative_LowLevelFutex_WakeByAddressSingle(int32_t* address)
{
    LockWaiters guard;
    for (Waiter** link = &waiters; *link; link = &(*link)->next)
    {
        Waiter* waiter = *link;
        if (waiter->address == address)
        {
            *link = waiter->next;
            Check(sceKernelSignalSema(waiter->semaphore, 1));
            return;
        }
    }
}
}
