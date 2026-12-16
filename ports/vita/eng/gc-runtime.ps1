#requires -Version 7.3
param([switch]$ReuseRuntime)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$ReuseRuntime) {
    & "$PSScriptRoot/native-runtime.ps1"
    & "$PSScriptRoot/common-runtime.ps1"
    & "$PSScriptRoot/pal.ps1"
}
. "$PSScriptRoot/runtime-config.ps1"
$helpers = @("AllocFast","WriteBarriers") + (Get-ChildItem "$runtime/arm/*.S").BaseName
$objects = @("common","wks","gc-memory","PalVita","Events","clrgc.disabled") + $helpers | ForEach-Object { "$build/$_.o" }
arm-vita-eabi-g++ @cpu @defines @includes @cxx -c "$port/src/native/gc-startup.cpp" -o "$build/gc-startup.o"
# Keep each assembly helper separate for archive member selection. Combining
# their .text sections with ld -r would root unused dispatch helpers.
Assert-VitaObject "$build/gc-startup.o"
if (Test-Path "$build/vita-gc.a") { Remove-Item -LiteralPath "$build/vita-gc.a" }
arm-vita-eabi-ar rcs "$build/vita-gc.a" "$build/gc-startup.o" @objects
New-Item -ItemType Directory -Force "$port/artifacts/sdk" | Out-Null
Copy-Item "$build/vita-gc.a" "$port/artifacts/sdk/vita-gc.a" -Force
