// No CLR or pthreads. Check the event thread, copied arguments, stack bounds
// and exit status before using this platform's events for runtime teardown.
#include <stdint.h>
#include <psp2/kernel/clib.h>
#include <psp2/kernel/threadmgr.h>

static volatile int started, exited, ran;
static SceUID target;

static int event_handler(SceInt32 type, SceUID id, SceInt32 arg, void *context)
{
    if (id != target)
        return 0;
    int same = id == sceKernelGetThreadId() && sceKernelDelayThread(1) == 0;
    if (type == SCE_KERNEL_THREAD_EVENT_TYPE_START)
        started = same ? 1 : -1;
    if (type == SCE_KERNEL_THREAD_EVENT_TYPE_EXIT)
        exited = same ? 1 : -1;
    return 0;
}

static int worker(SceSize size, void *args)
{
    SceKernelThreadInfo info = { .size = sizeof(info) };
    SceUID id = sceKernelGetThreadId();
    if (size != sizeof(id) || *(SceUID *)args != id || sceKernelGetThreadInfo(id, &info) < 0)
        return 1;
    uintptr_t sp = (uintptr_t)&info;
    if (sp < (uintptr_t)info.stack || sp - (uintptr_t)info.stack >= info.stackSize)
        return 2;
    ran = 1;
    return 73;
}

int main(void)
{
    SceUID id = sceKernelCreateThread("vita-native", worker, 0x10000100, 512 * 1024, 0,
                                      SCE_KERNEL_THREAD_CPU_AFFINITY_MASK_DEFAULT, NULL);
    if (id < 0)
        return 1;
    target = id;
    // Process-wide target documented by VitaSDK's kernel/threadmgr/thread.h.
    SceUID handler = sceKernelRegisterThreadEventHandler("events", 0x10027,
        SCE_KERNEL_THREAD_EVENT_TYPE_START | SCE_KERNEL_THREAD_EVENT_TYPE_EXIT, event_handler, NULL);
    if (sceKernelStartThread(id, sizeof(id), &id) < 0)
        return 2;
    unsigned timeout = 5000000;
    int status = -1;
    int waited = sceKernelWaitThreadEnd(id, &status, &timeout);
    if (handler >= 0)
        sceKernelUnregisterThreadEventHandler(handler);
    int deleted = sceKernelDeleteThread(id);
    sceClibPrintf("native-thread handler=%x start=%d exit=%d ran=%d wait=%x status=%d delete=%x\n",
                  handler, started, exited, ran, waited, status, deleted);
    return started == 1 && exited == 1 && ran && waited == 0 && status == 73 && deleted == 0 ? 0 : 3;
}
