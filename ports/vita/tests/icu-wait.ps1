#requires -Version 7.3
# Build the unguarded reproducer only on explicit request, for emulator diagnostics.
param([switch]$Unguarded)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$guard = [int](!$Unguarded)
$dir = "$root/artifacts/icu-wait/$guard"
New-Item -ItemType Directory -Force $dir | Out-Null
arm-vita-eabi-g++ @cpu -std=c++17 -Wall -Werror -O2 "-DGUARDED=$guard" "$PSScriptRoot/icu-wait.cpp" `
    '-Wl,-q,--gc-sections' '-Wl,--start-group' -lstdc++ '-Wl,--whole-archive' -lpthread `
    '-Wl,--no-whole-archive' -lm '-Wl,--end-group' -lSceLibKernel_stub -lSceKernelThreadMgr_stub -o "$dir/Cond.elf"
vita-elf-create "$dir/Cond.elf" "$dir/Cond.velf"
vita-make-fself -s "$dir/Cond.velf" "$dir/eboot.bin"
& "$root/eng/pack.ps1" -Name Cond -Output $dir -PublishDir $dir -TitleId "NACV0000$guard" -Title "Native CV test $guard"
