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
$startup = "$root/src/native/startup.c"
$extra = @()
if ($env:VITA_RUNTIME -eq 'Full') {
    $startup = "$root/artifacts/sdk/full/vita-full.a"
    $titleId = $env:VITA_TITLE_ID ?? 'NAOT00001'
    if ($titleId -cnotmatch '^[A-Z]{4}[0-9]{5}$') { throw 'Invalid Vita title ID' }
    $extra = @("$root/src/native/profile.c", ('-DVITA_TITLE_ID="' + $titleId + '"'),
        "$root/artifacts/sdk/full/sdk.o", "$root/artifacts/sdk/full/sdk-imports.a",
        "$root/artifacts/sdk/full/libcompression.a", "$root/artifacts/sdk/full/libz.a",
        '-Wl,--start-group', "$root/artifacts/sdk/full/libdotnetcrypto.a", "$root/artifacts/sdk/full/libssl.a",
        "$root/artifacts/sdk/full/libcrypto.a", '-lpthread','-Wl,--end-group', '-Wl,--wrap=__emutls_get_address','-lstdc++','-lm')
    $libs = (Import-Csv "$root/bindings/sdk.tsv" -Delimiter "`t").library | Where-Object { $_ -and $_ -notin 'SceLibc','SceLibMonoBridge' } |
        Sort-Object -Unique | ForEach-Object { "-l${_}_stub" }
} elseif ($env:VITA_GC -eq 'true') {
    $startup = "$root/artifacts/sdk/vita-gc.a"
    if (!(Test-Path $startup)) { & "$PSScriptRoot/gc-runtime.ps1" }
    $extra = @('-lstdc++','-lm')
}
if ($env:VITA_VERIFY_NONCE) {
    if ($env:VITA_VERIFY_NONCE -cnotmatch '^[0-9a-f]{32}$') { throw 'Invalid run token' }
    $extra += @("$root/src/native/verify.c", ('-DVITA_NONCE="' + $env:VITA_VERIFY_NONCE + '"'),
        '-Wl,--wrap=__managed__Main,--wrap=sceDisplaySetFrameBuf')
}
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections `
    "$root/src/native/framebuffer.c" "$root/src/native/divide.c" "$base.o" $startup `
    '-Wl,--defsym=__sce_headroom=0x10000,-q,-z,nocopyreloc,--gc-sections,-z,noexecstack' @extra @libs -o "$base.elf"
Assert-VitaInstructions "$base.elf"
vita-elf-create "$base.elf" "$base.velf"
vita-make-fself -s "$base.velf" "$Output/eboot.bin"
