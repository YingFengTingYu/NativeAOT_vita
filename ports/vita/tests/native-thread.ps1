#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$dir = "$root/artifacts/native-thread"
New-Item -ItemType Directory -Force $dir | Out-Null
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 "$PSScriptRoot/native-thread.c" '-Wl,-q,--gc-sections' -lSceLibKernel_stub -lSceKernelThreadMgr_stub -o "$dir/Thread.elf"
vita-elf-create "$dir/Thread.elf" "$dir/Thread.velf"
vita-make-fself -s "$dir/Thread.velf" "$dir/eboot.bin"
& "$root/eng/pack.ps1" -Name Thread -Output $dir -PublishDir $dir -TitleId NATV00001 -Title 'Native thread probe'
