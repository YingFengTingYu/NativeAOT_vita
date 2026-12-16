#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$dest = "$root/artifacts/sdk/full"
New-Item -ItemType Directory -Force $dest | Out-Null
foreach ($lib in 'CoreLib','TypeLoader','Reflection.Execution') {
    Copy-Item "$root/artifacts/runtime/bin/aotsdk/System.Private.$lib.dll" -Destination $dest -Force
}
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
$files = 'Controller','Display','Font' | ForEach-Object { "$root/src/CoreLib/$_.cs" }
$files += (Get-ChildItem "$root/src/Sdk/*.cs").FullName
. "$PSScriptRoot/arm.ps1"
arm-vita-eabi-gcc @cpu -Wall -Werror -O2 -ffunction-sections -fdata-sections -c "$root/src/native/sdk.g.c" -o "$dest/sdk.o"
# SceLibc also exports C++ unwinding symbols. Keep the two C imports
# declared by user headers without preempting GCC's exception runtime.
$members = Import-Csv "$root/bindings/sdk.tsv" -Delimiter "`t" |
    Where-Object library -eq SceLibc | ForEach-Object { "SceLibc_SceLibc_$($_.function).o" }
Push-Location $dest
try {
    arm-vita-eabi-ar x "$env:VITASDK/arm-vita-eabi/lib/libSceLibc_stub.a" @members
    if (Test-Path ./sdk-libc.a) { Remove-Item -LiteralPath ./sdk-libc.a }
    arm-vita-eabi-ar rcs sdk-libc.a @members
} finally { Pop-Location }
dotnet $csc /nologo /noconfig /define:VITA_FULL /unsafe /nostdlib /optimize+ /warnaserror /nowarn:0169,0649 `
    /target:library "/out:$dest/Vita.dll" "/r:$dest/System.Private.CoreLib.dll" @files
