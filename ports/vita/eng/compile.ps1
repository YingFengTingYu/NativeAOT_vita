#requires -Version 7.3
param(
    [string]$Source = "$PSScriptRoot/../samples/Hello/Program.cs",
    [string]$Name = 'Hello',
    [string]$Output = "$PSScriptRoot/../artifacts/probe"
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
& "$PSScriptRoot/corelib.ps1" $Output
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
dotnet $csc /nologo /unsafe /nostdlib /noconfig /optimize+ /warnaserror /target:exe `
    "/out:$Output/$Name.dll" "/r:$Output/Vita.CoreLib.dll" $Source
& "$PSScriptRoot/ilc.ps1" "$Output/$Name.dll" "$Output/$Name.o" "$Output/Vita.CoreLib.dll"
