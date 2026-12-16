// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "gcenv.h"
#include "gcenv.ee.h"
#include "gcheaputilities.h"
#include "gcconfig.h"
#include <psp2/kernel/modulemgr.h>
#include <psp2/kernel/threadmgr.h>

namespace
{
    // The executable and its statically linked class libraries share one module.
    SceKernelModuleInfo image;
}

bool InitializeVitaThreads();

bool PalInit()
{
    if (!InitializeVitaThreads())
        return false;
    SceUID module = sceKernelGetModuleIdByAddr(reinterpret_cast<void*>(&PalInit));
    image.size = sizeof(image);
    if (module < 0 || sceKernelGetModuleInfo(module, &image) < 0)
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
    // Unix RuntimeAugments passes the instruction pointer itself, just
    // like dladdr. Other native callers may pass the image base instead.
    if (!PalGetModuleHandleFromPointer(module))
        return 0;
    if (!memchr(image.path, 0, sizeof(image.path)))
        return 0;
    *path = image.path;
    return strlen(*path);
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
