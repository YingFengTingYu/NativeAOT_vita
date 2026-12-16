#requires -Version 7.3
param([switch]$CompareServer)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$cxx = @('-O2','-include','alloca.h','-std=c++17','-fno-exceptions','-fno-rtti','-ffunction-sections','-fdata-sections',
    '-fno-short-enums','-fno-strict-aliasing','-Wno-invalid-offsetof','-Wno-attributes','-fmax-errors=8',"-I$clr")

$asm = @("$clr/runtime/arm/AllocFast.S","$clr/runtime/arm/WriteBarriers.S") +
    (Get-ChildItem "$runtime/arm/*.S").FullName
foreach ($source in $asm) {
    $obj = "$build/$([IO.Path]::GetFileNameWithoutExtension($source)).o"
    arm-vita-eabi-gcc @cpu @defines @includes -c $source -o $obj
    Assert-VitaInstructions $obj
    if ((arm-vita-eabi-readelf -rW $obj) -match 'MOV[WT]_PREL|R_ARM_TLS') { throw "Unsupported relocation in $obj" }
}
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$runtime/AsmOffsetsVerify.cpp" -o "$build/AsmOffsetsVerify.o"
Write-Host "Verified ARM32 offsets and $($asm.Count) helper objects"

# Follow the pinned NativeAOT CMake unity build, preserving source order.
$cmake = [IO.File]::ReadAllText("$runtime/CMakeLists.txt")
$group = [regex]::Match($cmake,'(?s)set\(GC_WKS_SVR_SOURCES(.*?)\)').Groups[1].Value
$units = [regex]::Matches($group,'\$\{GC_DIR\}/(\w+\.cpp)')
if ($units.Count -ne 21) { throw "Review the upstream GC unity sources" }
$units | ForEach-Object { '#include "gc/' + $_.Groups[1].Value + '"' } | Set-Content "$build/gc-unity.cpp"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$build/gc-unity.cpp" -o "$build/wks.o"
Assert-VitaObject "$build/wks.o"
arm-vita-eabi-nm -uC "$build/wks.o" | Set-Content "$build/wks-imports.txt"
arm-vita-eabi-size "$build/wks.o"
if ($CompareServer) {
    arm-vita-eabi-g++ @cpu @defines @includes @cxx -DFEATURE_SVR_GC -DSERVER_GC -c "$build/gc-unity.cpp" -o "$build/svr.o"
    Assert-VitaObject "$build/svr.o"
    arm-vita-eabi-size "$build/svr.o"
}
