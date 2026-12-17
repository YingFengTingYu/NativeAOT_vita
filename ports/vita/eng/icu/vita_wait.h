#pragma once

#include <condition_variable>
#include <exception>
#include <pthread.h>

// SceKernel worker threads have no VitaSDK pthread cancellation event.
// Keep the standard condition variable and its atomic unlock/wait/relock.
// Only opt out of POSIX cancellation while inside ICU's wait.
inline void vita_icu_wait(std::condition_variable& condition, std::unique_lock<std::mutex>& lock)
{
    struct CancellationScope
    {
        int previous;

        CancellationScope()
        {
            if (pthread_setcancelstate(PTHREAD_CANCEL_DISABLE, &previous) != 0)
                std::terminate();
        }

        ~CancellationScope()
        {
            if (pthread_setcancelstate(previous, nullptr) != 0)
                std::terminate();
        }
    } scope;
    condition.wait(lock);
}
