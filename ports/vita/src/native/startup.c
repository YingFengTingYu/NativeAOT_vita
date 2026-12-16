#include <psp2/kernel/sysmem.h>
#include <psp2/kernel/threadmgr.h>
#include <psp2/ctrl.h>
#include <psp2/display.h>
#include <stddef.h>
#include <stdlib.h>

#if !defined(__ARM_ARCH_7A__) || !defined(__thumb2__) || !defined(__ARM_PCS_VFP) || !defined(__ARM_NEON) || defined(__ARM_FEATURE_IDIV)
#error "Vita requires ARMv7-A Thumb-2 hard-float NEON without hardware divide"
#endif
_Static_assert(sizeof(SceDisplayFrameBuf) == 24 && offsetof(SceDisplayFrameBuf, width) == 16, "display ABI");
_Static_assert(sizeof(SceCtrlData) == 32 && offsetof(SceCtrlData, buttons) == 8, "controller ABI");
_Static_assert(SCE_CTRL_START == 8 && SCE_DISPLAY_SETBUF_NEXTFRAME == 1, "Vita constants");

// Allocation-free, single-threaded runtime. One reverse transition from
// main, at most one outstanding P/Invoke, no callbacks or GC stack walks.
static struct {
    SceUID owner;
    void *entry;
    void *outgoing;
} thread;

static void check_owner(void) {
    if (sceKernelGetThreadId() != thread.owner) abort();
}

void RhpReversePInvoke(void *frame) {
    check_owner();
    if (!frame || thread.entry || thread.outgoing) abort();
    thread.entry = frame;
}

void RhpPInvoke(void *frame) {
    check_owner();
    if (!thread.entry || !frame || thread.outgoing) abort();
    thread.outgoing = frame;
}

void RhpPInvokeReturn(void *frame) {
    check_owner();
    if (!thread.entry || !frame || frame != thread.outgoing) abort();
    thread.outgoing = NULL;
}

void RhpReversePInvokeReturn(void *frame) {
    check_owner();
    if (!frame || frame != thread.entry || thread.outgoing) abort();
    thread.entry = NULL;
}

// CDRAM must be allocated in 256 KiB units. The process owns this single
// scanout buffer through exit. Do not free while the display is using it.
void *vita_framebuffer(void) {
    static void *base;
    if (base) return base;
    SceUID uid = sceKernelAllocMemBlock("Vita.AOT", SCE_KERNEL_MEMBLOCK_TYPE_USER_CDRAM_RW,
                                       2 * 1024 * 1024, NULL);
    if (uid < 0) return NULL;
    if (sceKernelGetMemBlockBase(uid, &base) < 0) {
        sceKernelFreeMemBlock(uid);
        base = NULL;
    }
    return base;
}

extern int __managed__Main(int, char **);

int main(int argc, char **argv) {
    thread.owner = sceKernelGetThreadId();
    if (thread.owner < 0) return thread.owner;
    int result = __managed__Main(argc, argv);
    if (thread.entry || thread.outgoing) abort();
    return result;
}
