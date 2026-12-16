#requires -Version 7.3
param(
    [Parameter(Mandatory)][string]$Assembly,
    [Parameter(Mandatory)][string]$Output,
    [string]$Sdk = "$PSScriptRoot/../artifacts/sdk/full",
    [int]$SegmentMiB = 4,
    [int]$HeapLimitMiB = 0
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$ilc = "$root/../../artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe"
if (Test-Path "$root/.tools/compiler/ilc.exe") { $ilc = "$root/.tools/compiler/ilc.exe" }
if ($SegmentMiB -notin 4,8,16,32,64) { throw 'VitaGcSegmentMiB must be 4, 8, 16, 32 or 64.' }
if ($HeapLimitMiB -lt 0 -or $HeapLimitMiB -gt 512) { throw 'VitaGcHeapHardLimitMiB must be between 0 and 512.' }
$options = @("--runtimeopt:GCSegmentSize=$('{0:x}' -f ($SegmentMiB * 1MB))")
if ($HeapLimitMiB) {
    $options += "--runtimeopt:GCHeapHardLimit=$('{0:x}' -f ($HeapLimitMiB * 1MB))"
}
$references = @(Get-ChildItem -LiteralPath $Sdk -Filter '*.dll' | ForEach-Object { "-r:$($_.FullName)" })
& $ilc $Assembly @references @options `
    --targetos vita --targetarch arm --Os --directpinvoke System.Native `
    --directpinvoke __Internal --noinlinetls --generateunmanagedentrypoints:System.Private.CoreLib,HIDDEN `
    --initassembly:System.Private.CoreLib --initassembly:System.Private.TypeLoader `
    --initassembly:System.Private.Reflection.Execution --runtimeopt:gcConservative=1 --runtimeopt:gcConcurrent=0 `
    --feature:System.Diagnostics.Tracing.EventSource.IsSupported=false `
    --feature:System.Diagnostics.Debugger.IsSupported=false --feature:System.Diagnostics.StackTrace.IsSupported=false `
    --feature:System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported=false `
    --feature:System.Resources.UseSystemResourceKeys=true --feature:System.Globalization.Invariant=true `
    --feature:System.Threading.Thread.IsThreadStartSupported=false "-o:$Output"
