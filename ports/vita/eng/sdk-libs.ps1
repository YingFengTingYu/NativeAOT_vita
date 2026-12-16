#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$dest = "$root/artifacts/sdk/full"
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item "$root/artifacts/runtime/bin/aotsdk/System.Private.CoreLib.dll" -Destination $dest -Force
$csc = Join-Path (Split-Path (Get-Command dotnet).Source) 'sdk/11.0.101/Roslyn/bincore/csc.dll'
$files = 'Controller','Display','Font','Native.g','VitaTypes' | ForEach-Object { "$root/src/CoreLib/$_.cs" }
dotnet $csc /nologo /noconfig /unsafe /nostdlib /optimize+ /warnaserror /nowarn:0169,0649 `
    /target:library "/out:$dest/Vita.dll" "/r:$dest/System.Private.CoreLib.dll" @files
