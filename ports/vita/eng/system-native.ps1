#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$native = "$repo/src/native/libs/System.Native"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$native/pal_vita.cpp" -o "$build/System.Native.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$native/pal_vita_threading.cpp" -o "$build/System.Threading.o"
Assert-VitaObject "$build/System.Native.o"
Assert-VitaObject "$build/System.Threading.o"
$flags = @('-O2','-std=gnu17','-DTARGET_VITA','-fno-short-enums','-ffunction-sections','-fdata-sections','-DNDEBUG',
    "-I$native/vita","-I$native","-I$repo/src/native/libs/Common","-I$repo/src/native","-I$repo/src/coreclr/pal/inc/rt")
foreach ($file in 'pal_environment','pal_errno','pal_string','pal_networking','pal_runtimeinformation','vita/pal_vita_netinfo','vita/pal_vita_io') {
    $object = "$build/$([IO.Path]::GetFileName($file)).o"
    arm-vita-eabi-gcc @cpu @flags -c "$native/$file.c" -o $object
    Assert-VitaObject $object
}
