#include <psp2/kernel/sysmem.h>
#include <stddef.h>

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

// The display queue runs on a foreign system thread without CLR TLS. GXM
// copies each descriptor. The single producer drains the queue before reuse.
#include <psp2/display.h>
#include <psp2/gxm.h>

static int display_status;

static void vita_display_swap(const void *data) {
    int rc = sceDisplaySetFrameBuf((const SceDisplayFrameBuf *)data, SCE_DISPLAY_SETBUF_NEXTFRAME);
    if (rc >= 0) rc = sceDisplayWaitSetFrameBuf();
    __atomic_store_n(&display_status, rc, __ATOMIC_RELEASE);
}

SceGxmDisplayQueueCallback *vita_display_callback(void) {
    return vita_display_swap;
}

int vita_display_status(void) {
    return __atomic_load_n(&display_status, __ATOMIC_ACQUIRE);
}
