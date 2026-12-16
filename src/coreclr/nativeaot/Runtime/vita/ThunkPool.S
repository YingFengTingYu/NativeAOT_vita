// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// ARM32 ThunksMapping.cpp ABI. Resolve the data addresses at SELF load
// time instead of allocating writable executable memory at runtime.
.syntax unified
.thumb
.section .text.VitaThunkStubs,"ax",%progbits
.balign 4096
.global VitaThunkStubs
VitaThunkStubs:
.set page, 0
.rept 8
    .set slot, 0
    .rept 256
        movw r12, #:lower16:VitaThunkCells + page * 4096 + slot * 8
        movt r12, #:upper16:VitaThunkCells + page * 4096 + slot * 8
        ldr.w pc, [r12, #(4092 - slot * 8)]
        .set slot, slot + 1
    .endr
    .space 4096 - 256 * 12
    .set page, page + 1
.endr
.section .note.GNU-stack,"",%progbits
