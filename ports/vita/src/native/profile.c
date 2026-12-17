#include <psp2/kernel/processmgr.h>

// newlib exit() has already run atexit handlers and flushed stdio. Its
// _exit frees the process heap before stopping other threads. Managed
// background threads can still touch malloc-backed TLS and GC state then.
// Let the kernel reclaim the whole address space after stopping the process.
__attribute__((noreturn)) void __wrap__exit(int code)
{
    if (sceKernelExitProcess(code) < 0)
        __builtin_trap();
    for (;;) { }
}

// Keep the Unix BCL's per-application data (including X.509 stores) separate.
#ifdef VITA_NATIVE_HEAP_MIB
// newlib's default reservation is independent of the NativeAOT GC heap.
unsigned int _newlib_heap_size_user = VITA_NATIVE_HEAP_MIB * 1024u * 1024u;
#endif

const char VitaUserProfile[] = "/ux0:/data/" VITA_TITLE_ID;
