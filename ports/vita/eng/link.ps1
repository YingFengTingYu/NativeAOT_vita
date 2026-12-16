#requires -Version 7.3
param([string]$Name = 'Hello', [string]$Output = "$PSScriptRoot/../artifacts/probe")
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$root = Split-Path $PSScriptRoot
$base = "$Output/$Name"
ConvertTo-VitaObject "$base.o" "$base.arm.o"
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections `
    "$root/src/native/startup.c" "$root/src/native/divide.c" "$base.arm.o" `
    '-Wl,-q,-z,nocopyreloc,--gc-sections,-z,noexecstack' -lSceDisplay_stub -lSceCtrl_stub -o "$base.elf"
Assert-VitaInstructions "$base.elf"
vita-elf-create "$base.elf" "$base.velf"
vita-make-fself -s "$base.velf" "$Output/eboot.bin"
