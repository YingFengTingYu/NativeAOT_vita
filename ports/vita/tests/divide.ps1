#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$out = "$root/artifacts/probe"
& "$root/eng/compile.ps1" -Source "$PSScriptRoot/Divide.cs" -Name Divide
Assert-VitaObject "$out/Divide.o"
arm-vita-eabi-gcc @cpu -c -O2 "$root/src/native/divide.c" -o "$out/native.o"
Assert-VitaInstructions "$out/native.o"
arm-vita-eabi-gcc @cpu -nostdlib -r "$out/Divide.o" "$out/native.o" -lgcc -o "$out/combined.o"
Assert-VitaInstructions "$out/combined.o"
$names = arm-vita-eabi-nm "$out/combined.o"
foreach ($symbol in '__aeabi_idiv','__aeabi_uidiv','vita_div','vita_udiv') {
    if (!($names -cmatch " [TW] $symbol$")) { throw "Missing $symbol" }
}
'PASS: signed and unsigned division linked to ARM software routines.'
