#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
foreach ($source in 'PalVita','Events') {
    arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/vita/$source.cpp" -o "$build/$source.o"
    Assert-VitaObject "$build/$source.o"
}
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/clrgc.disabled.cpp" -o "$build/clrgc.disabled.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$clr/gc/vita/gcenv.memory.cpp" -o "$build/gc-memory.o"
Assert-VitaObject "$build/gc-memory.o"
