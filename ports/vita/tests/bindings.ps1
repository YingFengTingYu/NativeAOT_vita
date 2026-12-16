#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
& "$root/eng/bindings.ps1" -Check
$out = "$root/artifacts/bindings"
New-Item -ItemType Directory -Force $out | Out-Null
$api = Import-Csv "$root/bindings/api.tsv" -Delimiter "`t"
# Root every raw import without invoking APIs against fake device handles.
$source = [IO.File]::ReadAllText("$PSScriptRoot/Layout.cs")
$wrappers = foreach ($line in Get-Content "$root/src/CoreLib/Native.g.cs") {
    if ($line -cmatch 'extern int (sce\w+)\((.*)\);') {
        $name = $Matches[1]
        $paramsText = $Matches[2]
        $arguments = [regex]::Matches($paramsText, '@\w+') | ForEach-Object Value
        "    [RuntimeExport(`"probe_$name`")] public static int $name($paramsText) => Native.$name($($arguments -join ', '));"
    }
}
if ($wrappers.Count -ne $api.Count) { throw 'Some signatures lack compile probes' }
$source = $source.Replace('// IMPORTS', ($wrappers -join "`n"))
[IO.File]::WriteAllText("$out/Check.cs", $source)
& "$root/eng/compile.ps1" -Source "$out/Check.cs" -Output $out -Name Check
& "$root/eng/link.ps1" -Name Check -Output $out
$imports = arm-vita-eabi-nm -u "$out/Check.o"
$linked = arm-vita-eabi-nm "$out/Check.elf"
foreach ($name in $api.function) {
    if (!($imports -cmatch " U $name$") -or !($linked -cmatch " T $name$")) {
        throw "Missing direct import or VitaSDK symbol $name"
    }
}
Write-Host "PASS: $($api.Count) managed imports compiled, linked and converted to SELF."
