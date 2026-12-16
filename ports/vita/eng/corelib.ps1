#requires -Version 7.3
param([string]$Output = "$PSScriptRoot/../artifacts/sdk")
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
New-Item -ItemType Directory -Force $Output | Out-Null
$core = (Get-ChildItem "$root/src/CoreLib/*.cs").FullName
dotnet $csc /nologo /unsafe /nostdlib /noconfig /optimize+ /warnaserror /nowarn:0169,0649 `
    /runtimemetadataversion:v4.0.30319 /target:library "/out:$Output/Vita.CoreLib.dll" $core
