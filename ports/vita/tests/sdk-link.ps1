#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$test = "$root/artifacts/sdk-test"
New-Item -ItemType Directory -Force $test | Out-Null
$api = Import-Csv "$root/bindings/sdk.tsv" -Delimiter "`t"
$libs = $api.library | Where-Object { $_ } | Sort-Object -Unique | ForEach-Object { "-l${_}_stub" }
# Force a relocation to every declaration and wrapper, including the variable
# accessor. Never run this inventory as a guest. Many modules need setup.
@(
    '#include "sdk.g.c"'
    'void *volatile entries[] = {'
    $api | ForEach-Object { '    (void *)&' + $_.entry + ',' }
    '};'
    'int main(void) { return entries[0] == 0; }'
) | Set-Content "$test/references.c"
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections -I "$root/src/native" `
    "$test/references.c" '-Wl,--defsym=__sce_headroom=0x10000,-q,-z,nocopyreloc,--gc-sections,-z,noexecstack' @libs -o "$test/all.elf"
Assert-VitaInstructions "$test/all.elf"
vita-elf-create "$test/all.elf" "$test/all.velf"
vita-make-fself -s "$test/all.velf" "$test/eboot.bin"
Write-Host "PASS $($api.Count) header references with $($libs.Count) libraries through SELF"
