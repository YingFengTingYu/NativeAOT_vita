#requires -Version 7.3
param([string]$Name = 'Hello', [string]$Output = "$PSScriptRoot/../artifacts/probe")
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$root = Split-Path $PSScriptRoot
$base = "$Output/$Name"
Assert-VitaObject "$base.o"
$libs = (Import-Csv "$root/bindings/api.tsv" -Delimiter "`t").library |
    Sort-Object -Unique | ForEach-Object { "-l${_}_stub" }
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections `
    "$root/src/native/startup.c" "$root/src/native/divide.c" "$base.o" `
    '-Wl,-q,-z,nocopyreloc,--gc-sections,-z,noexecstack' @libs -o "$base.elf"
Assert-VitaInstructions "$base.elf"
vita-elf-create "$base.elf" "$base.velf"
vita-make-fself -s "$base.velf" "$Output/eboot.bin"
