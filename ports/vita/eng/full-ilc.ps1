#requires -Version 7.3
param(
    [Parameter(Mandatory)][string]$Assembly,
    [Parameter(Mandatory)][string]$Output,
    [string]$Sdk = "$PSScriptRoot/../artifacts/sdk/full",
    [string]$ReferenceList,
    [int]$SegmentMiB = 4,
    [int]$HeapLimitMiB = 0
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$ilc = "$root/../../artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe"
$jit = "$root/../../artifacts/obj/vita/jit/jit/clrjit_universal_arm_x64.dll"
if (Test-Path "$root/.tools/compiler/ilc.exe") {
    $ilc = "$root/.tools/compiler/ilc.exe"
    $jit = "$root/.tools/compiler/clrjit_universal_arm_x64.dll"
}
if (!(Test-Path -LiteralPath $jit)) { throw 'Missing Vita ARM cross JIT. Run eng/build-jit.ps1.' }
if ($SegmentMiB -notin 4,8,16,32,64) { throw 'VitaGcSegmentMiB must be 4, 8, 16, 32 or 64.' }
if ($HeapLimitMiB -lt 0 -or $HeapLimitMiB -gt 512) { throw 'VitaGcHeapHardLimitMiB must be between 0 and 512.' }
$options = @("--runtimeopt:GCSegmentSize=$('{0:x}' -f ($SegmentMiB * 1MB))")
if ($HeapLimitMiB) {
    $options += "--runtimeopt:GCHeapHardLimit=$('{0:x}' -f ($HeapLimitMiB * 1MB))"
}
$invariant = if ($env:VITA_INVARIANT -eq 'false') { 'false' } else { 'true' }
if ($invariant -eq 'false') {
    $options += @('--directpinvoke','libSystem.Globalization.Native','--directpinvoke','System.Globalization.Native')
}
$inputs = [ordered]@{}
function Add-VitaReference([string]$Path) {
    $path = (Resolve-Path -LiteralPath $Path).Path
    $id = [Reflection.AssemblyName]::GetAssemblyName($path).Name
    if ($inputs.Contains($id) -and $inputs[$id] -ne $path) {
        throw "Conflicting implementations of $id in $path and $($inputs[$id])"
    }
    $inputs[$id] = $path
}
Get-ChildItem -LiteralPath $Sdk -Filter '*.dll' | ForEach-Object { Add-VitaReference $_.FullName }
if (Test-Path -LiteralPath "$Sdk/bcl") {
    Get-ChildItem -LiteralPath "$Sdk/bcl" -Filter '*.dll' | ForEach-Object { Add-VitaReference $_.FullName }
}
if ($ReferenceList) {
    foreach ($dependency in (Get-Content -LiteralPath $ReferenceList)) {
        if ($dependency) { Add-VitaReference $dependency }
    }
}
# A response file keeps large dependency graphs below the Windows command line limit.
$inputs.Values | ForEach-Object { '"-r:' + $_ + '"' } | Set-Content -LiteralPath "$Output.rsp" -Encoding utf8NoBOM
& $ilc $Assembly "@$Output.rsp" @options `
    --targetos vita --targetarch arm "--jitpath:$jit" --codegenopt:VitaLoopGcPolls=1 --Os --scanreflection --directpinvoke System.Native `
    --directpinvoke libSystem.IO.Compression.Native --directpinvoke System.IO.Compression.Native `
    --directpinvoke libSystem.Security.Cryptography.Native.OpenSsl --directpinvoke System.Security.Cryptography.Native.OpenSsl `
    --directpinvoke __Internal --noinlinetls --generateunmanagedentrypoints:System.Private.CoreLib,HIDDEN `
    --initassembly:System.Private.CoreLib --initassembly:System.Private.TypeLoader `
    --initassembly:System.Private.Reflection.Execution --initassembly:System.Private.StackTraceMetadata --runtimeopt:gcConservative=1 --runtimeopt:gcConcurrent=0 `
    --feature:System.ComponentModel.TypeDescriptor.IsComObjectDescriptorSupported=false `
    --feature:System.Diagnostics.Tracing.EventSource.IsSupported=false `
    --feature:System.Diagnostics.Debugger.IsSupported=false --feature:System.Diagnostics.StackTrace.IsSupported=true --stacktracedata:frames `
    --feature:System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported=false `
    --feature:System.StartupHookProvider.IsSupported=false --feature:System.Text.Json.JsonSerializer.IsReflectionEnabledByDefault=false `
    --feature:System.Resources.UseSystemResourceKeys=true "--feature:System.Globalization.Invariant=$invariant" `
    "-o:$Output"
