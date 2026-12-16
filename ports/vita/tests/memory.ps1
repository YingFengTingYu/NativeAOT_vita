#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/../eng/runtime-config.ps1"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$clr/gc/vita/gcenv.memory.cpp" -o "$build/gc-memory.o"
Assert-VitaObject "$build/gc-memory.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$port/tests/full/memory.cpp" -o "$build/memory-test.o"
arm-vita-eabi-gcc @cpu "$build/memory-test.o" "$build/gc-memory.o" '-Wl,--gc-sections' -lSceLibKernel_stub -o "$build/memory.elf"
Assert-VitaInstructions "$build/memory.elf"
$oldPath = $env:PYTHONPATH
try {
    $env:PYTHONPATH = "$tools/python"
    python "$port/tests/memory.py" "$build/memory.elf"
} finally { $env:PYTHONPATH = $oldPath }
