#requires -Version 7.3
param([string]$LibnxList)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$port = Split-Path $PSScriptRoot
. "$port/eng/arm.ps1"
$source = Get-Content -Raw "$port/../../src/native/libs/System.Native/entrypoints.c"
$upstream = [regex]::Matches($source,'\bSystemNative_\w+') | ForEach-Object Value | Sort-Object -Unique -CaseSensitive
$symbols = arm-vita-eabi-nm -g --defined-only "$port/artifacts/sdk/full/vita-full.a"
$vita = $symbols | ForEach-Object {
    if ($_ -cmatch '\s(SystemNative_\w+)$') { $Matches[1] }
} | Sort-Object -Unique -CaseSensitive
if (!$upstream -or !$vita) { throw 'Empty System.Native inventory' }
$missing = @($upstream | Where-Object { $_ -cnotin $vita })
Write-Host "System.Native symbols only. No API behavior is inferred."
Write-Host "Upstream $($upstream.Count), Vita $($upstream.Count - $missing.Count), missing $($missing.Count)"
if ($LibnxList) {
    $nx = Get-Content -LiteralPath $LibnxList | ForEach-Object {
        if ($_ -cmatch '^System\.Native!(SystemNative_\w+)$') { $Matches[1] }
    } | Sort-Object -Unique -CaseSensitive
    if (!$nx) { throw 'Expected libnx directpinvoke.txt' }
    Write-Host "libnx $(@($nx | Where-Object { $_ -cin $upstream }).Count) in upstream list"
    Write-Host "Vita only in upstream list" ($upstream | Where-Object { $_ -cin $vita -and $_ -cnotin $nx })
    Write-Host "libnx only in upstream list" ($upstream | Where-Object { $_ -cin $nx -and $_ -cnotin $vita })
}
Write-Host "Absent from Vita" $missing
