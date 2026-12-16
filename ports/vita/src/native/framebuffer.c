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
