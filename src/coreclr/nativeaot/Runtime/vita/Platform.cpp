// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "gcenv.h"
#include "gcenv.ee.h"
#include "gcheaputilities.h"
#include "gcconfig.h"
#include <psp2/kernel/modulemgr.h>
#include <psp2/kernel/threadmgr.h>
#include <malloc.h>

namespace
{
    // The executable and its statically linked class libraries share one module.
    SceKernelModuleInfo image;
    SceUID mainId = -1;

    struct Start
    {
        BackgroundCallback callback;
        void* context;
    };

    int FinalizerMain(SceSize size, void* args)
    {
        if (size != sizeof(Start))
            abort();
        Start start = *static_cast<Start*>(args);
        return start.callback(start.context);
    }

    // GCC emutls object descriptor on the Vita ARM32 ABI.
    struct Descriptor
    {
        size_t size;
        size_t alignment;
        uintptr_t index;
        const void* initial;
    };

    struct TlsSlot
    {
        const Descriptor* key;
        void* value;
    };

    // Only the main and finalizer threads live for the entire process.
    // libgcc falls back to one global object when gthreads are inactive.
    TlsSlot slots[2][32];
}

extern SceUID g_vitaFinalizerId;

extern "C" void* __wrap___emutls_get_address(const Descriptor* descriptor)
{
    SceUID id = sceKernelGetThreadId();
    if (id < 0 || (id != mainId && id != g_vitaFinalizerId))
        abort();
    for (TlsSlot& slot : slots[id == mainId ? 0 : 1])
    {
        if (slot.key == descriptor)
            return slot.value;
        if (slot.key)
            continue;
        size_t alignment = descriptor->alignment;
        if (alignment < sizeof(void*))
            alignment = sizeof(void*);
        void* value = memalign(alignment, descriptor->size);
        if (!value)
            abort();
        if (descriptor->initial)
            memcpy(value, descriptor->initial, descriptor->size);
        else
            memset(value, 0, descriptor->size);
        slot = {descriptor, value};
        return value;
    }
    abort();
}

bool PalInit()
{
    mainId = sceKernelGetThreadId();
    SceUID module = sceKernelGetModuleIdByAddr(reinterpret_cast<void*>(&PalInit));
    image.size = sizeof(image);
    if (mainId < 0 || module < 0 || sceKernelGetModuleInfo(module, &image) < 0)
        return false;
    if (!image.segments[0].vaddr || !image.segments[0].memsz)
        return false;
    GCConfig::Initialize();
    return GCToOSInterface::Initialize();
}

HANDLE PalGetModuleHandleFromPointer(void* pointer, bool pinModule)
{
    uintptr_t address = reinterpret_cast<uintptr_t>(pointer);
    for (auto& segment : image.segments)
    {
        uintptr_t base = reinterpret_cast<uintptr_t>(segment.vaddr);
        if (address >= base && address - base < segment.memsz)
            return image.segments[0].vaddr;
    }
    return nullptr;
}

int32_t PalGetModuleFileName(const TCHAR** path, HANDLE module)
{
    *path = nullptr;
    if (module != image.segments[0].vaddr)
        return 0;
    if (!memchr(image.path, 0, sizeof(image.path)))
        return 0;
    *path = image.path;
    return strlen(*path);
}

bool PalStartFinalizerThread(BackgroundCallback callback, void* context)
{
    SceUID id = sceKernelCreateThread(".NET Finalizer", FinalizerMain, 0x10000100,
                                      256 * 1024, 0, 0, nullptr);
    if (id < 0)
        return false;
    Start start = {callback, context};
    g_vitaFinalizerId = id;
    if (sceKernelStartThread(id, sizeof(start), &start) < 0)
    {
        g_vitaFinalizerId = -1;
        sceKernelDeleteThread(id);
        return false;
    }
    return true;
}

bool PalSetCurrentThreadName(const char* requested)
{
    // Kernel names are set at creation. Report failure on a rename request.
    SceKernelThreadInfo info = {};
    info.size = sizeof(info);
    return sceKernelGetThreadInfo(sceKernelGetThreadId(), &info) >= 0 &&
           requested && strncmp(info.name, requested, sizeof(info.name)) == 0;
}

HANDLE PalCreateLowMemoryResourceNotification()
{
    // Like the Unix PAL, rely on the collector's GetMemoryStatus polling.
    return nullptr;
}

uint32_t PalCompatibleWaitAny(UInt32_BOOL alertable, uint32_t timeout, uint32_t count,
                              HANDLE* handles, UInt32_BOOL allowReentrantWait)
{
    return count == 1 && handles ? PalWaitForSingleObjectEx(handles[0], timeout, alertable) : WAIT_FAILED;
}

void PalCreateCrashDumpIfEnabled(void* exceptionRecord)
{
    // The Unix createdump helper cannot run on Vita. Keep the failure observable.
    fprintf(stderr, "NativeAOT Vita fatal exception %p (dump unavailable)\n", exceptionRecord);
}
