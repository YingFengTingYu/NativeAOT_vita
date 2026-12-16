#requires -Version 7.3
param([switch]$SkipBuild)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$library = "$build/bin/aotsdk/System.Private.CoreLib.dll"
if (!$SkipBuild) {
    # Select Unix library source files through the upstream build's Linux flavor.
    # No target runtime pack, native code or Linux linker is used.
    Push-Location $repo
    try {
        dotnet build src/coreclr/nativeaot/System.Private.CoreLib/src/System.Private.CoreLib.csproj `
            -c Release -p:TargetOS=linux -p:TargetArchitecture=arm -p:EnablePackageValidation=false `
            "-p:IntermediatesDir=$build/obj" "-p:RuntimeBinDir=$build/bin/"
    } finally { Pop-Location }
}
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
dotnet $csc /nologo /noconfig /nostdlib /optimize+ /target:exe "/r:$library" "/out:$build/Heap.dll" "$port/tests/full/Heap.cs"
& "$repo/artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe" "$build/Heap.dll" "-r:$library" `
    --targetos vita --targetarch arm --Os --reflectiondata none --directpinvoke System.Native `
    --directpinvoke __Internal --noinlinetls --generateunmanagedentrypoints:System.Private.CoreLib,HIDDEN `
    --initassembly:System.Private.CoreLib --runtimeopt:gcConservative=1 --runtimeopt:gcConcurrent=0 `
    --runtimeopt:GCSegmentSize=400000 --feature:System.Diagnostics.Tracing.EventSource.IsSupported=false `
    --feature:System.Diagnostics.Debugger.IsSupported=false --feature:System.Diagnostics.StackTrace.IsSupported=false `
    --feature:System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported=false `
    --feature:System.Resources.UseSystemResourceKeys=true --feature:System.Globalization.Invariant=true `
    --feature:System.Threading.Thread.IsThreadStartSupported=false "-o:$build/Heap.o"
arm-vita-eabi-nm -u "$build/Heap.o" | Set-Content "$build/managed-imports.txt"
$symbols = arm-vita-eabi-nm --defined-only "$build/Heap.o"
foreach ($name in 'InitializeModules','RhNewArray','RhThrowEx','ProcessFinalizers','RhpResolveInterfaceMethod') {
    if (!($symbols -match " T ${name}$")) { throw "Missing NativeAOT export $name" }
}
Assert-VitaObject "$build/Heap.o"
