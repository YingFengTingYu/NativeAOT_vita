#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$out = "$root/artifacts/probe"
& "$root/eng/compile.ps1" -Source "$PSScriptRoot/Divide.cs" -Name Divide
Assert-VitaObject "$out/Divide.o"
arm-vita-eabi-gcc @cpu -c -O2 "$root/src/native/divide.c" -o "$out/native.o"
Assert-VitaInstructions "$out/native.o"
arm-vita-eabi-gcc @cpu -nostdlib -r "$out/Divide.o" "$out/native.o" -lgcc -o "$out/combined.o"
Assert-VitaInstructions "$out/combined.o"
$names = arm-vita-eabi-nm "$out/combined.o"
foreach ($symbol in '__aeabi_idiv','__aeabi_uidiv','vita_div','vita_udiv') {
    if (!($names -cmatch " [TW] $symbol$")) { throw "Missing $symbol" }
}
foreach ($mode in 'arm','thumb') {
    foreach ($opcode in 'sdiv','udiv') {
        ".syntax unified`n.arch armv7-a`n.arch_extension idiv`n.$mode`n$opcode r0,r0,r1" |
            arm-vita-eabi-as -o "$out/bad-div.o" -
        try {
            Assert-VitaInstructions "$out/bad-div.o"
            throw "Did not catch $mode $opcode"
        } catch {
            if ($_.Exception.Message -notlike "Hardware integer divide *$opcode*") { throw }
        }
    }
}
'PASS: ARM and Thumb hardware divides rejected. Software division linked.'
