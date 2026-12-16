#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$src = Split-Path (Get-Command dotnet).Source
$cli = [IO.Path]::GetFullPath("$PSScriptRoot/../.tools/dotnet")
if ($src -eq $cli) { throw 'Run setup from a fresh PowerShell, before activating the Vita SDK.' }
New-Item -ItemType Directory -Force $cli | Out-Null
foreach ($file in 'dotnet.exe','LICENSE.txt','ThirdPartyNotices.txt') {
    if (!(Test-Path "$cli/$file") -or (Get-FileHash "$src/$file").Hash -ne (Get-FileHash "$cli/$file").Hash) {
        Copy-Item -LiteralPath "$src/$file" -Destination $cli -Force
    }
}
# The system SDK and its installed workloads are read-only inputs.
foreach ($dir in 'host/fxr/11.0.1','sdk/11.0.101','shared/Microsoft.NETCore.App/11.0.1',
    'templates/11.0.1','packs/Microsoft.NETCore.App.Ref/11.0.1','packs/Microsoft.NETCore.App.Host.win-x64/11.0.1',
    'packs/NETStandard.Library.Ref/2.1.0','packs/Microsoft.WindowsDesktop.App.Ref/11.0.1','packs/Microsoft.AspNetCore.App.Ref/11.0.1') {
    # Ordinary net11.0 class libraries probe the host framework targeting packs
    # during restore, even when no desktop or ASP.NET APIs are used. Keep
    # installed reference packs available offline, outside the Vita ILC inputs.
    if ($dir -match '^packs/(NETStandard|Microsoft\.(WindowsDesktop|AspNetCore))\.' -and !(Test-Path "$src/$dir")) { continue }
    New-Item -ItemType Directory -Force "$cli/$dir" | Out-Null
    # Leave matching files in place even when a Roslyn build server has them open.
    $PSNativeCommandUseErrorActionPreference = $false
    robocopy.exe "$src/$dir" "$cli/$dir" /E /R:1 /W:1 /NP /NFL /NDL /NJH /NJS | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Failed to copy .NET component $dir" }
}
$band = 'sdk-manifests/11.0.100'
New-Item -ItemType Directory -Force "$cli/$band" | Out-Null
Get-ChildItem "$src/$band" -Directory -Filter 'microsoft.*' |
    Copy-Item -Destination "$cli/$band" -Recurse -Force
