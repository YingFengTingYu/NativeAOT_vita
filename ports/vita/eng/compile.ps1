#requires -Version 7.3
param(
    [string]$Source = "$PSScriptRoot/../samples/Hello/Program.cs",
    [string]$Name = 'Hello',
    [string]$Output = "$PSScriptRoot/../artifacts/probe"
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
New-Item -ItemType Directory -Force $Output | Out-Null
$core = (Get-ChildItem "$root/src/CoreLib/*.cs").FullName
$flags = @('/nologo', '/unsafe', '/nostdlib', '/noconfig', '/optimize+', '/warnaserror')
dotnet $csc @flags /nowarn:0169,0649 /runtimemetadataversion:v4.0.30319 /target:library "/out:$Output/Vita.CoreLib.dll" $core
dotnet $csc @flags /target:exe "/out:$Output/$Name.dll" "/r:$Output/Vita.CoreLib.dll" $Source
& "$root/../../artifacts/bin/coreclr/windows.x64.Release/ilc/ilc.exe" "$Output/$Name.dll" "-r:$Output/Vita.CoreLib.dll" `
    --systemmodule Vita.CoreLib --targetos vita --targetarch arm -O --noscan `
    --warnaserror --reflectiondata none --directpinvoke __Internal "-o:$Output/$Name.o"
if ($LASTEXITCODE) { throw 'ILC failed' }
& "$root/.tools/vitasdk/bin/arm-vita-eabi-nm.exe" -u "$Output/$Name.o"
