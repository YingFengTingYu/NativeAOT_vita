#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$native = "$repo/src/native/libs/System.Native"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$native/pal_vita.cpp" -o "$build/System.Native.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$native/pal_vita_threading.cpp" -o "$build/System.Threading.o"
Assert-VitaObject "$build/System.Native.o"
Assert-VitaObject "$build/System.Threading.o"
