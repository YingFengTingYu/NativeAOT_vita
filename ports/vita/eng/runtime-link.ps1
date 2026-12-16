#requires -Version 7.3
# Diagnostic relocatable link. All undefined symbols are preserved and reported.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$clr/gc/vita/gcenv.memory.cpp" -o "$build/gc-memory.o"
Assert-VitaObject "$build/gc-memory.o"
$helpers = @("AllocFast","WriteBarriers")+(Get-ChildItem "$runtime/arm/*.S").BaseName
$objects = @("common","Heap","wks","gc-memory") + $helpers | ForEach-Object { "$build/$_.o" }
arm-vita-eabi-ld -r -z noexecstack @objects -o "$build/linked.o"
arm-vita-eabi-nm -uC "$build/linked.o" | Set-Content "$build/linked-imports.txt"
Write-Host "$((Get-Content "$build/linked-imports.txt").Count) unresolved symbols before library resolution and section GC"
arm-vita-eabi-size "$build/linked.o"
