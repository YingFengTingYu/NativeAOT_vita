#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$dest = "$root/artifacts/sdk/full"
New-Item -ItemType Directory -Force $dest | Out-Null
foreach ($lib in 'CoreLib','TypeLoader','Reflection.Execution','StackTraceMetadata') {
    Copy-Item "$root/artifacts/runtime/bin/aotsdk/System.Private.$lib.dll" -Destination $dest -Force
}
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
$files = 'Controller','Display','Font' | ForEach-Object { "$root/src/CoreLib/$_.cs" }
$files += (Get-ChildItem "$root/src/Sdk/*.cs").FullName
. "$PSScriptRoot/arm.ps1"
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections -c "$root/src/native/sdk.g.c" -o "$dest/sdk.o"
# Keep only the declared C imports from archives that also export standard
# library internals. In particular, do not override GCC unwinding or getenv.
$api = Import-Csv "$root/bindings/sdk.tsv" -Delimiter "`t"
Push-Location $dest
try {
    if (Test-Path ./sdk-imports.a) { Remove-Item -LiteralPath ./sdk-imports.a }
    foreach ($lib in 'SceLibc','SceLibMonoBridge') {
        $members = @($api | Where-Object library -eq $lib | ForEach-Object { "${lib}_${lib}_$($_.function).o" })
        if (!$members.Count) { throw "No declared imports for $lib" }
        arm-vita-eabi-ar x "$env:VITASDK/arm-vita-eabi/lib/lib${lib}_stub.a" @members
        arm-vita-eabi-ar rcs sdk-imports.a @members
    }
} finally { Pop-Location }
$ref = Join-Path (Split-Path (Get-Command dotnet).Source) 'packs/Microsoft.NETCore.App.Ref/11.0.1/ref/net11.0'
$contracts = Get-ChildItem "$ref/*.dll" | ForEach-Object { "/r:$($_.FullName)" }
dotnet $csc /nologo /noconfig /define:VITA_FULL /unsafe /nostdlib /optimize+ /warnaserror /nowarn:0169,0649 `
    /target:library "/out:$dest/Vita.dll" @contracts @files
