#requires -Version 7.3
param([switch]$ReuseRuntime)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$ReuseRuntime) {
    & "$PSScriptRoot/../eng/native-runtime.ps1"
    & "$PSScriptRoot/../eng/common-runtime.ps1"
    & "$PSScriptRoot/../eng/pal.ps1"
}
. "$PSScriptRoot/../eng/runtime-config.ps1"
$helpers = @("AllocFast","WriteBarriers") + (Get-ChildItem "$runtime/arm/*.S").BaseName
$objects = @("common","wks","gc-memory","PalVita","Events","clrgc.disabled") + $helpers | ForEach-Object { "$build/$_.o" }
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$port/tests/full/collector.cpp" -o "$build/test-gc.o"
arm-vita-eabi-g++ @cpu @objects "$build/test-gc.o" '-Wl,--gc-sections,-z,noexecstack' -lSceLibKernel_stub -o "$build/gc.elf"
Assert-VitaInstructions "$build/gc.elf"
$oldPath = $env:PYTHONPATH
try {
    $env:PYTHONPATH = "$tools/python"
    python "$port/tests/collector.py" "$build/gc.elf"
} finally { $env:PYTHONPATH = $oldPath }
