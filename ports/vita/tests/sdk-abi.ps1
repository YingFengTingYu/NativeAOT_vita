#requires -Version 7.3
param([switch]$NativeOnly)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$dir = "$root/artifacts/sdk-test"
New-Item -ItemType Directory -Force $dir | Out-Null
# Include all enum values, even those deprecated in the VitaSDK headers.
arm-vita-eabi-gcc @cpu -std=gnu17 -Wall -Werror -Wno-deprecated-declarations -fno-toplevel-reorder `
    -c "$PSScriptRoot/Abi/layout.g.c" -o "$dir/abi.o"
arm-vita-eabi-objcopy --dump-section ".vita_bits=$dir/abi.bin" "$dir/abi.o"
$actual = [Convert]::ToHexString([IO.File]::ReadAllBytes("$dir/abi.bin"))
if ($actual -ne (Get-Content "$PSScriptRoot/Abi/expected.hex")) { throw 'GCC bitfield bytes differ from libclang offsets' }
Write-Host 'PASS VitaSDK GCC layouts, enum values and bitfield bytes'
if (!$NativeOnly) {
    . "$root/activate.ps1"
    dotnet run --project "$PSScriptRoot/Abi" -c Release -p:VitaVerify=exit
}
