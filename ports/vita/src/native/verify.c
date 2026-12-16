// Only linked into explicitly requested emulator checks. Hash the actual
// submitted 32-bit framebuffer after the kernel accepted the display request.
#include <stdint.h>
#include <psp2/display.h>
#include <psp2/kernel/clib.h>

extern int __real___managed__Main(int argc, char **argv);
int __wrap___managed__Main(int argc, char **argv)
{
    sceClibPrintf("VITA_VERIFY " VITA_NONCE " managed-entry\n");
    int code = __real___managed__Main(argc, argv);
    sceClibPrintf("VITA_VERIFY " VITA_NONCE " managed-exit %d\n", code);
    return code;
}

#ifdef VITA_VERIFY_FRAME
extern int __real_sceDisplaySetFrameBuf(const SceDisplayFrameBuf *, SceDisplaySetBufSync);
int __wrap_sceDisplaySetFrameBuf(const SceDisplayFrameBuf *frame, SceDisplaySetBufSync sync)
{
    int result = __real_sceDisplaySetFrameBuf(frame, sync);
    if (result == 0 && frame && frame->base && frame->width == 960 && frame->height == 544 &&
        frame->pitch >= 960 && frame->pixelformat == SCE_DISPLAY_PIXELFORMAT_A8B8G8R8)
    {
        uint32_t hash = 2166136261u;
        const uint32_t *pixels = frame->base;
        for (unsigned y = 0; y < frame->height; ++y)
            for (unsigned x = 0; x < frame->width; ++x)
                hash = (hash ^ pixels[y * frame->pitch + x]) * 16777619u;
        sceClibPrintf("VITA_VERIFY " VITA_NONCE " frame %08x\n", (unsigned)hash);
    }
    return result;
}
#endif
