// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#pragma once

// Integer register image used by the ARM32 stack iterator. This is internal
// storage, not a cast of a kernel exception record or of a Unix ucontext.
struct NATIVE_CONTEXT
{
    uintptr_t regs[16];

    uintptr_t& R0() { return regs[0]; }
    uintptr_t& R1() { return regs[1]; }
    uintptr_t& R2() { return regs[2]; }
    uintptr_t& R3() { return regs[3]; }
    uintptr_t& R4() { return regs[4]; }
    uintptr_t& R5() { return regs[5]; }
    uintptr_t& R6() { return regs[6]; }
    uintptr_t& R7() { return regs[7]; }
    uintptr_t& R8() { return regs[8]; }
    uintptr_t& R9() { return regs[9]; }
    uintptr_t& R10() { return regs[10]; }
    uintptr_t& R11() { return regs[11]; }
    uintptr_t& R12() { return regs[12]; }
    uintptr_t& Sp() { return regs[13]; }
    uintptr_t& Lr() { return regs[14]; }
    uintptr_t& Pc() { return regs[15]; }

    uintptr_t GetIp() { return Pc(); }
    uintptr_t GetSp() { return Sp(); }

    template <typename F>
    void ForEachPossibleObjectRef(F visit)
    {
        for (unsigned i = 0; i <= 12; ++i)
            visit(&regs[i]);
    }
};

static_assert(sizeof(NATIVE_CONTEXT) == 16 * 4, "Vita ARM32 register layout");
