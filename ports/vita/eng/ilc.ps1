#requires -Version 7.3
param([string]$Assembly, [string]$Output, [string]$CoreLib)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$options = @()
if ($env:VITA_GC -eq 'true') {
    # RhConfig parses these private runtime options as hex. Reserve 4 MiB per segment.
    $options = @('--runtimeopt','gcConservative=1','--runtimeopt','gcConcurrent=0',
                 '--runtimeopt','GCSegmentSize=400000')
}
$ilc = "$root/../../artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe"
if (Test-Path "$root/.tools/compiler/ilc.exe") { $ilc = "$root/.tools/compiler/ilc.exe" }
& $ilc $Assembly "-r:$CoreLib" `
    --systemmodule Vita.CoreLib --targetos vita --targetarch arm -O --noscan `
    --warnaserror --reflectiondata none --directpinvoke __Internal @options "-o:$Output"
