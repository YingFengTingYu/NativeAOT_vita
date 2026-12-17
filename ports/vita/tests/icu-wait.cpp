// Standalone VitaSDK condition-variable probe. No ICU or .NET dependency.
#include <psp2/kernel/threadmgr.h>
#include <psp2/kernel/clib.h>
#include "../eng/icu/vita_wait.h"

static std::mutex mutex;
static std::condition_variable condition;
static bool entered, ready;

static int worker(SceSize, void*)
{
    std::unique_lock<std::mutex> lock(mutex);
    entered = true;
    while (!ready)
    {
#if GUARDED
        vita_icu_wait(condition, lock);
#else
        condition.wait(lock);
#endif
    }
    return 0;
}

int main()
{
    int thread = sceKernelCreateThread("cvwait", worker, 0x10000100, 0x10000, 0, 0, nullptr);
    if (thread < 0 || sceKernelStartThread(thread, 0, nullptr) < 0)
        return 1;

    // Taking the mutex after entry proves that wait released it.
    for (int tries = 0; ; ++tries)
    {
        {
            std::lock_guard<std::mutex> lock(mutex);
            if (entered)
            {
                ready = true;
                break;
            }
        }
        if (tries == 5000)
            return 2;
        sceKernelDelayThread(1000);
    }
    condition.notify_all();
    int status = -1;
    unsigned timeout = 5000000;
    int result = sceKernelWaitThreadEnd(thread, &status, &timeout);
    sceClibPrintf("native-exit guarded=%d result=%x status=%x\n", GUARDED, result, status);
    if (result < 0)
        return 3;
    sceKernelDeleteThread(thread);
    return status;
}
