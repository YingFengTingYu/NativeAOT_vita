// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "gcenv.h"
#include <psp2/kernel/error.h>
#include <psp2/kernel/threadmgr.h>

namespace
{
    struct Event
    {
        SceUID id;
        unsigned mode;
    };

    uint32_t WaitEvent(Event* e, uint32_t timeout)
    {
        if (!e)
            return WAIT_FAILED;

        unsigned pattern;
        if (timeout == 0)
        {
            int result = sceKernelPollEventFlag(e->id, 1, e->mode, &pattern);
            if (result == static_cast<int>(SCE_KERNEL_ERROR_EVF_COND))
                return WAIT_TIMEOUT;
            return result < 0 ? WAIT_FAILED : WAIT_OBJECT_0;
        }

        // Vita takes a 32-bit microsecond timeout. Split long finite waits.
        while (timeout)
        {
            unsigned chunk = timeout > 1000000 ? 1000000 : timeout;
            unsigned us = chunk * 1000;
            int result = sceKernelWaitEventFlag(e->id, 1, e->mode, &pattern, timeout == INFINITE ? nullptr : &us);
            if (result >= 0)
                return WAIT_OBJECT_0;
            if (result != static_cast<int>(SCE_KERNEL_ERROR_WAIT_TIMEOUT) || timeout == INFINITE)
                return WAIT_FAILED;
            timeout -= chunk;
        }
        return WAIT_TIMEOUT;
    }
}

HANDLE PalCreateEventW(LPSECURITY_ATTRIBUTES attrs, UInt32_BOOL manual, UInt32_BOOL initial, LPCWSTR name)
{
    if (attrs || name)
        return nullptr;
    Event* e = new (std::nothrow) Event;
    if (!e)
        return nullptr;
    e->mode = manual ? SCE_EVENT_WAITAND : SCE_EVENT_WAITCLEAR;
    e->id = sceKernelCreateEventFlag("NativeAOT", SCE_EVENT_WAITMULTIPLE, initial ? 1 : 0, nullptr);
    if (e->id < 0)
    {
        delete e;
        return nullptr;
    }
    return e;
}

UInt32_BOOL PalCloseHandle(HANDLE handle)
{
    Event* e = static_cast<Event*>(handle);
    if (!e || sceKernelDeleteEventFlag(e->id) < 0)
        return false;
    delete e;
    return true;
}

UInt32_BOOL PalSetEvent(HANDLE handle)
{
    return handle && sceKernelSetEventFlag(static_cast<Event*>(handle)->id, 1) >= 0;
}

UInt32_BOOL PalResetEvent(HANDLE handle)
{
    if (!handle)
        return false;
    unsigned pattern;
    int r = sceKernelPollEventFlag(static_cast<Event*>(handle)->id, 1, SCE_EVENT_WAITCLEAR, &pattern);
    return r >= 0 || r == static_cast<int>(SCE_KERNEL_ERROR_EVF_COND);
}

uint32_t PalWaitForSingleObjectEx(HANDLE handle, uint32_t timeout, UInt32_BOOL alertable)
{
    // There is no Windows APC queue on this target.
    return WaitEvent(static_cast<Event*>(handle), timeout);
}

class GCEvent::Impl
{
public:
    HANDLE handle;
    Impl(bool manual, bool initial) : handle(PalCreateEventW(nullptr, manual, initial, nullptr)) {}
};

GCEvent::GCEvent() : m_impl(nullptr) {}

bool GCEvent::CreateOSManualEventNoThrow(bool initial)
{
    if (m_impl)
        return false;
    m_impl = new (std::nothrow) Impl(true, initial);
    if (m_impl && !m_impl->handle)
    {
        delete m_impl;
        m_impl = nullptr;
    }
    return m_impl != nullptr;
}

bool GCEvent::CreateOSAutoEventNoThrow(bool initial)
{
    if (m_impl)
        return false;
    m_impl = new (std::nothrow) Impl(false, initial);
    if (m_impl && !m_impl->handle)
    {
        delete m_impl;
        m_impl = nullptr;
    }
    return m_impl != nullptr;
}

bool GCEvent::CreateManualEventNoThrow(bool initial) { return CreateOSManualEventNoThrow(initial); }
bool GCEvent::CreateAutoEventNoThrow(bool initial) { return CreateOSAutoEventNoThrow(initial); }
void GCEvent::Set() { if (!m_impl || !PalSetEvent(m_impl->handle)) abort(); }
void GCEvent::Reset() { if (!m_impl || !PalResetEvent(m_impl->handle)) abort(); }

uint32_t GCEvent::Wait(uint32_t timeout, bool alertable)
{
    return m_impl ? PalWaitForSingleObjectEx(m_impl->handle, timeout, alertable) : WAIT_FAILED;
}

void GCEvent::CloseEvent()
{
    if (!m_impl || !PalCloseHandle(m_impl->handle))
        abort();
    delete m_impl;
    m_impl = nullptr;
}
