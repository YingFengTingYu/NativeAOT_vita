# Shared ARM32 definitions for NativeAOT's checked offsets, helpers and GC.
param([switch]$Background)
. "$PSScriptRoot/arm.ps1"
$port = Split-Path $PSScriptRoot
$repo = [IO.Path]::GetFullPath("$port/../..")
$clr = "$repo/src/coreclr"
$runtime = "$clr/nativeaot/Runtime"
$build = "$port/artifacts/runtime"
$offsets = "$build/obj/nativeaot/Runtime/Full"
New-Item -ItemType Directory -Force $offsets | Out-Null
$defines = @(
    '-DHOST_ARM','-DTARGET_ARM','-DHOST_UNIX','-DTARGET_UNIX','-DHOST_VITA','-DTARGET_VITA',
    '-DHOST_32BIT','-DTARGET_32BIT','-DUNIX_ARM_ABI','-DNATIVEAOT','-DFEATURE_NATIVEAOT',
    '-DFEATURE_64BIT_ALIGNMENT','-DFEATURE_CONSERVATIVE_GC',
    '-DFEATURE_HIJACK','-DFEATURE_EMULATED_TLS','-DVERIFY_HEAP','-DNDEBUG','-D_LIB','-DFEATURE_RX_THUNKS'
)
if ($Background) { $defines += '-DFEATURE_USE_SOFTWARE_WRITE_WATCH_FOR_GC_HEAP' }
else { $defines += '-DVITA_BLOCKING_GC' }
$includes = @("-I$offsets","-I$runtime","-I$runtime/arm","-I$runtime/inc","-I$runtime/vita","-I$runtime/unix",
    "-I$clr/runtime","-I$clr/gc","-I$clr/gc/env","-I$clr/pal/inc/rt","-I$repo/src/native","-I$repo/src/native/containers")
$version = ([xml](Get-Content "$repo/eng/Versions.props" -Raw)).Project.PropertyGroup[0]
$product = "$($version.MajorVersion).$($version.MinorVersion).$($version.PatchVersion)"
if ($product -notmatch '^11\.\d+\.\d+$') { throw "Cannot identify runtime version $product" }
"#define RuntimeProductVersion $product" | Set-Content "$offsets/runtime_version.h"
arm-vita-eabi-g++ @cpu @defines @includes -x c++ -E -P "$runtime/../Runtime.Base/src/AsmOffsets.cspp" -o "$offsets/AsmOffsets.cs"
arm-vita-eabi-g++ @cpu @defines @includes -E -P "$runtime/unix/AsmOffsets.cpp" -o "$offsets/AsmOffsets.inc"
$cxx = @('-O2','-include','alloca.h','-std=c++17','-fno-exceptions','-fno-rtti','-ffunction-sections','-fdata-sections',
    '-fno-short-enums','-fno-strict-aliasing','-Wno-invalid-offsetof','-Wno-attributes','-fmax-errors=8',"-I$clr")
