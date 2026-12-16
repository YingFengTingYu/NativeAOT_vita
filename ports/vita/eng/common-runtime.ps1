#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$cmake = [IO.File]::ReadAllText("$runtime/CMakeLists.txt")
$group = [regex]::Match($cmake,'(?s)set\(COMMON_RUNTIME_SOURCES(.*?)\)').Groups[1].Value
$units = [regex]::Matches($group,'(?m)^    (\S+\.cpp)')
if ($units.Count -ne 45) { throw "Review the upstream NativeAOT sources" }
$dir = "$build/common"
New-Item -ItemType Directory -Force $dir | Out-Null
$objects = foreach ($unit in $units) {
    $source = $unit.Groups[1].Value.Replace('${RUNTIME_DIR}',"$clr/runtime").Replace('${GC_DIR}',"$clr/gc")
    if (![IO.Path]::IsPathRooted($source)) { $source = "$runtime/$source" }
    $object = "$dir/$([IO.Path]::GetFileNameWithoutExtension($source)).o"
    arm-vita-eabi-g++ @cpu @defines @includes @cxx -c $source -o $object
    $object
}
arm-vita-eabi-gcc @cpu @defines @includes -O2 -fno-short-enums -ffunction-sections -fdata-sections -c `
    "$repo/src/native/minipal/xoshiro128pp.c" -o "$dir/xoshiro128pp.o"
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$clr/runtime/SignalSafeThreadMap.cpp" -o "$dir/SignalSafeThreadMap.o"
arm-vita-eabi-ld -r @objects "$dir/SignalSafeThreadMap.o" "$dir/xoshiro128pp.o" -o "$build/common.o"
Assert-VitaObject "$build/common.o"
arm-vita-eabi-nm -uC "$build/common.o" | Set-Content "$build/common-imports.txt"
arm-vita-eabi-size "$build/common.o"
