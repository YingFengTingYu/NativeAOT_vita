#requires -Version 7.3
param([switch]$ReuseRuntime)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$ReuseRuntime) {
    & "$PSScriptRoot/native-runtime.ps1"
    & "$PSScriptRoot/common-runtime.ps1"
    & "$PSScriptRoot/pal.ps1"
    & "$PSScriptRoot/unwind.ps1"
    & "$PSScriptRoot/system-native.ps1"
}
. "$PSScriptRoot/runtime-config.ps1"
arm-vita-eabi-g++ @cpu @defines @includes @cxx "-I$repo/src/native/libs/System.Native" "-I$repo/src/native/libs/Common" -c "$runtime/vita/Threads.cpp" -o "$build/VitaThreads.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/vita/Platform.cpp" -o "$build/Platform.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/../Bootstrap/main.cpp" -o "$build/real-startup.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/vita/ThunkPool.cpp" -o "$build/VitaThunkPool.o"
arm-vita-eabi-gcc @cpu -c "$runtime/vita/ThunkPool.S" -o "$build/VitaThunkStubs.o"
$helpers = @('AllocFast','WriteBarriers') + (Get-ChildItem "$runtime/arm/*.S").BaseName
$units = @('real-startup','common','wks','clrgc.disabled','PalVita','Events','gc-memory','unwind',
           'pal_environment','pal_errno','pal_string','pal_networking','pal_runtimeinformation','pal_vita_netinfo','pal_vita_io','System.Native','System.Threading','Platform','VitaThreads','VitaThunkPool','VitaThunkStubs') + $helpers
$objects = $units | ForEach-Object { "$build/$_.o" }
if (Test-Path "$build/vita-full.a") { Remove-Item -LiteralPath "$build/vita-full.a" }
arm-vita-eabi-ar rcs "$build/vita-full.a" @objects
$dest = "$port/artifacts/sdk/full"
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item -LiteralPath "$build/vita-full.a" -Destination $dest -Force
