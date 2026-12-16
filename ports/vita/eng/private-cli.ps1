#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$src = Split-Path (Get-Command dotnet).Source
$cli = [IO.Path]::GetFullPath("$PSScriptRoot/../.tools/dotnet")
if ($src -eq $cli) { throw 'Run setup from a fresh PowerShell, before activating the Vita SDK.' }
New-Item -ItemType Directory -Force $cli | Out-Null
foreach ($file in 'dotnet.exe','LICENSE.txt','ThirdPartyNotices.txt') {
    Copy-Item -LiteralPath "$src/$file" -Destination $cli -Force
}
# The system SDK and its installed workloads are read-only inputs.
foreach ($dir in 'host/fxr/11.0.1','sdk/11.0.101','shared/Microsoft.NETCore.App/11.0.1',
    'templates/11.0.1','packs/Microsoft.NETCore.App.Ref/11.0.1','packs/Microsoft.NETCore.App.Host.win-x64/11.0.1') {
    New-Item -ItemType Directory -Force "$cli/$dir" | Out-Null
    Copy-Item "$src/$dir/*" "$cli/$dir" -Recurse -Force
}
$band = 'sdk-manifests/11.0.100'
New-Item -ItemType Directory -Force "$cli/$band" | Out-Null
Get-ChildItem "$src/$band" -Directory -Filter 'microsoft.*' |
    Copy-Item -Destination "$cli/$band" -Recurse -Force
