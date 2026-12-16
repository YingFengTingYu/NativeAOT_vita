#requires -Version 7.3
param([string]$Assembly, [string]$Output, [string]$CoreLib)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
& "$root/../../artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe" $Assembly "-r:$CoreLib" `
    --systemmodule Vita.CoreLib --targetos vita --targetarch arm -O --noscan `
    --warnaserror --reflectiondata none --directpinvoke __Internal "-o:$Output"
