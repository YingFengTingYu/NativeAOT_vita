// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#pragma once

#include <signal.h>

extern bool PalCreateDumpInitialize();
extern void PalCreateCrashDumpIfEnabled();
#ifndef TARGET_VITA // VitaSDK newlib has no siginfo_t
extern void PalCreateCrashDumpIfEnabled(int signal, siginfo_t* siginfo = nullptr, void* context = nullptr, void* exceptionRecord = nullptr);
#endif
extern void PalCreateCrashDumpIfEnabled(void* pExceptionRecord);
