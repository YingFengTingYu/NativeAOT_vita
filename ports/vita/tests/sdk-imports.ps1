#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/activate.ps1"
. "$root/eng/arm.ps1"
$project = "$root/tests/AllImports"
dotnet publish $project -c Release
$base = "$project/obj/Release/net11.0-vita/vita/AllImports"
$api = Import-Csv "$root/bindings/sdk.tsv" -Delimiter "`t"
$required = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($entry in $api.entry) {
    if (!$required.Add($entry)) { throw "Duplicate entry $entry" }
}
$imports = arm-vita-eabi-objdump -t "$base.elf" | Select-String '\.vitalink\.fstubs\.\S+\s+\S+\s+getenv$'
if ($imports) { throw "Unexpected system getenv import: $imports" }
foreach ($stage in 'ILC','ELF') {
    $symbols = if ($stage -eq 'ILC') {
        (arm-vita-eabi-nm -u "$base.o") -replace '^\s*U ',''
    } else {
        (arm-vita-eabi-nm -g --defined-only "$base.elf") -replace '^\S+\s+\S\s+',''
    }
    $missing = [Collections.Generic.HashSet[string]]::new($required, [StringComparer]::Ordinal)
    $missing.ExceptWith([string[]]$symbols)
    if ($missing.Count) { throw "Missing $($missing.Count) $stage entries including $($missing | Select-Object -First 5)" }
    Write-Host "PASS $stage $($required.Count) VitaSDK symbols"
}
