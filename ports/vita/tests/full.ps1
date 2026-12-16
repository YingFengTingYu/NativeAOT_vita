#requires -Version 7.3
param([switch]$ReuseRuntime)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$port = Split-Path $PSScriptRoot
if (!$ReuseRuntime) {
    & "$port/eng/full-corelib.ps1"
    & "$port/eng/full-runtime.ps1"
}
. "$port/eng/arm.ps1"
$build = "$port/artifacts/runtime"
$lib = "$port/artifacts/sdk/full/vita-full.a"
arm-vita-eabi-g++ @cpu "$build/Heap.o" $lib '-Wl,--wrap=__emutls_get_address,-q,-z,nocopyreloc,--gc-sections,-z,noexecstack' -lSceLibKernel_stub -o "$build/real.elf"
Assert-VitaInstructions "$build/real.elf"
vita-elf-create "$build/real.elf" "$build/real.velf"
vita-make-fself -s "$build/real.velf" "$build/eboot.bin"
& "$port/eng/pack.ps1" -Name FullHeap -Output $build -TitleId NAOT00003 -Title 'NativeAOT Full Heap'
$old = $env:PYTHONPATH
try {
    $env:PYTHONPATH = "$tools/python"
    python "$PSScriptRoot/collector.py" "$build/real.elf" "$port/artifacts/publish/FullHeap.vpk" --full
    python "$PSScriptRoot/collector.py" "$build/real.elf" "$port/artifacts/publish/FullHeap.vpk" --full --rebase
} finally { $env:PYTHONPATH = $old }
