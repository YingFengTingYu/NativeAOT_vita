// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "gcenv.h"
#include <psp2/kernel/processmgr.h>
#include <psp2/kernel/threadmgr.h>
#include <malloc.h>
extern "C" {
#include "pal_time.h"
}

void ShutdownVitaThread(bool external);

// The ARM RhCommonStub stores the delegate context here before branching
// to the managed reverse P/Invoke stub. Use the same emutls as managed TLS.
static __thread intptr_t t_thunkContext;

extern "C" intptr_t* RhpGetThunkData()
{
    return &t_thunkContext;
}

extern "C" intptr_t RhGetCurrentThunkContext()
{
    return t_thunkContext;
}

namespace
{
    // GCC emutls ABI. The Vita toolchain can build without gthreads, in
    // which case the libgcc fallback shares one instance between threads.
    struct Descriptor
    {
        size_t size;
        size_t alignment;
        uintptr_t index;
        const void* initial;
    };

    struct Slot
    {
        const Descriptor* key;
        void* value;
        Slot* next;
    };

    struct State
    {
        SceUID id;
        Slot* slots;
        State* next;
        bool external;
    };

    State mainState;
    State* threads;
    uint64_t retiredTime;
    unsigned char registryLock;
    bool callbacksEnabled;

    struct Guard
    {
        unsigned char& lock;
        explicit Guard(unsigned char& target = registryLock) : lock(target)
        {
            while (__atomic_test_and_set(&lock, __ATOMIC_ACQUIRE))
                if (sceKernelDelayThread(1) < 0)
                    abort();
        }
        ~Guard() { __atomic_clear(&lock, __ATOMIC_RELEASE); }
    };

    // The owner is the only thread that can retire its State. Other threads
    // (CPU sampling) must keep the registry lock for the full traversal.
    State* Find(SceUID id)
    {
        Guard guard;
        for (State* s = threads; s; s = s->next)
            if (s->id == id)
                return s;
        return nullptr;
    }

    void Register(State* state)
    {
        Guard guard;
        state->next = threads;
        threads = state;
    }

    State* Current()
    {
        SceUID id = sceKernelGetThreadId();
        if (State* state = Find(id))
            return state;

        // First TLS access can precede the managed reverse P/Invoke prolog
        // (notably the ARM delegate thunk). Never publish TLS without an exit
        // handler, or a recycled kernel UID could inherit the previous thread.
        if (id < 0 || !__atomic_load_n(&callbacksEnabled, __ATOMIC_ACQUIRE))
            abort();
        State* state = static_cast<State*>(malloc(sizeof(State)));
        if (!state)
            abort();
        *state = {id, nullptr, nullptr, true};
        Register(state);
        return state;
    }

    uint64_t RunningTime(SceUID id)
    {
        SceKernelThreadInfo info = {};
        info.size = sizeof(info);
        return sceKernelGetThreadInfo(id, &info) < 0 ? 0 : info.runClocks;
    }

    void Retire(State& state)
    {
        // Run exit callbacks and release the allocation context while all TLS
        // is still live. The runtime takes the ThreadStore lock internally.
        ShutdownVitaThread(state.external);
        {
            Guard guard;
            retiredTime += RunningTime(state.id);
            State** link = &threads;
            while (*link != &state)
                link = &(*link)->next;
            *link = state.next;
        }
        while (state.slots)
        {
            Slot* slot = state.slots;
            state.slots = slot->next;
            free(slot->value);
            free(slot);
        }
    }

    int OnThreadExit(SceInt32 event, SceUID id, SceInt32, void*)
    {
        if (event != SCE_KERNEL_THREAD_EVENT_TYPE_EXIT)
            return 0;
        // Never access another thread's TLS outside the registry lock.
        if (sceKernelGetThreadId() != id)
        {
            if (Find(id))
                abort();
            return 0;
        }
        State* state = Find(id);
        // Most kernel threads never use emutls. Runtime workers retire before
        // sceKernelExitDeleteThread and own a stack, not a heap, State.
        if (state && state->external)
        {
            Retire(*state);
            free(state);
        }
        return 0;
    }

    struct Start
    {
        BackgroundCallback callback;
        void* context;
    };

    int Worker(SceSize size, void* args)
    {
        if (size != sizeof(Start))
            abort();
        Start start = *static_cast<Start*>(args);
        State state = {sceKernelGetThreadId(), nullptr, nullptr, false};
        if (state.id < 0)
            abort();
        Register(&state);
        uint32_t status = start.callback(start.context);
        Retire(state);
        // The Vita kernel reclaims both the stack and thread UID on exit.
        sceKernelExitDeleteThread(status);
        abort();
    }

    bool StartThread(const char* name, BackgroundCallback callback, void* context, size_t stackSize)
    {
        if (!callback || stackSize > SIZE_MAX - 4095)
            return false;
        if (stackSize == 0)
            stackSize = 512 * 1024;
        if (stackSize < 64 * 1024)
            stackSize = 64 * 1024;
        stackSize = (stackSize + 4095) & ~size_t(4095);
        SceUID id = sceKernelCreateThread(name, Worker, 0x10000100, stackSize, 0,
                                          SCE_KERNEL_THREAD_CPU_AFFINITY_MASK_DEFAULT, nullptr);
        if (id < 0)
            return false;
        // sceKernelStartThread copies the argument block to the new stack.
        Start start = {callback, context};
        if (sceKernelStartThread(id, sizeof(start), &start) < 0)
        {
            sceKernelDeleteThread(id);
            return false;
        }
        return true;
    }
}

bool InitializeVitaThreads()
{
    mainState.id = sceKernelGetThreadId();
    threads = &mainState;
    return mainState.id >= 0;
}

extern "C" int32_t vita_enable_native_thread_callbacks()
{
    // VitaSDK kernel/threadmgr/thread.h specifies 0x10027 for the current
    // process. This registration lives for the rest of the process, including
    // native-only intervals between callbacks on the same thread.
    // Do not hold the TLS registry lock across a kernel registration call.
    static unsigned char installationLock;
    Guard guard(installationLock);
    if (!__atomic_load_n(&callbacksEnabled, __ATOMIC_ACQUIRE))
    {
        SceUID handler = sceKernelRegisterThreadEventHandler(".NET Native Exit", 0x10027,
            SCE_KERNEL_THREAD_EVENT_TYPE_EXIT, OnThreadExit, nullptr);
        if (handler < 0)
            return handler;
        __atomic_store_n(&callbacksEnabled, true, __ATOMIC_RELEASE);
    }
    return 0;
}

extern "C" void* __wrap___emutls_get_address(const Descriptor* descriptor)
{
    State* state = Current();
    for (Slot* s = state->slots; s; s = s->next)
        if (s->key == descriptor)
            return s->value;
    size_t alignment = descriptor->alignment;
    if (alignment < sizeof(void*))
        alignment = sizeof(void*);
    void* value = memalign(alignment, descriptor->size);
    Slot* slot = static_cast<Slot*>(malloc(sizeof(Slot)));
    if (!value || !slot)
        abort();
    if (descriptor->initial)
        memcpy(value, descriptor->initial, descriptor->size);
    else
        memset(value, 0, descriptor->size);
    *slot = {descriptor, value, state->slots};
    state->slots = slot;
    return value;
}

bool PalStartFinalizerThread(BackgroundCallback callback, void* context)
{
    return StartThread(".NET Finalizer", callback, context, 256 * 1024);
}

extern "C" int32_t SystemNative_CreateThread(uintptr_t stackSize, BackgroundCallback startAddress, void* parameter)
{
    static_assert(sizeof(uint32_t) == sizeof(void*), "Vita thread entry ABI");
    return StartThread(".NET Worker", startAddress, parameter, stackSize);
}

extern "C" double SystemNative_GetCpuUtilization(ProcessCpuInformation* previous)
{
    // Both process time and runClocks are in microseconds. Report busy time
    // in units of one CPU, as expected by the portable .NET thread pool.
    uint64_t busy;
    uint64_t now;
    {
        Guard guard;
        now = sceKernelGetProcessTimeWide();
        busy = retiredTime;
        for (State* s = threads; s; s = s->next)
            busy += RunningTime(s->id);
    }
    double result = 0;
    if (previous->lastRecordedCurrentTime && now > previous->lastRecordedCurrentTime &&
        busy >= previous->lastRecordedUserTime)
        result = 100.0 * (busy - previous->lastRecordedUserTime) / (now - previous->lastRecordedCurrentTime);
    previous->lastRecordedCurrentTime = now;
    previous->lastRecordedUserTime = busy;
    previous->lastRecordedKernelTime = 0;
    return result;
}
