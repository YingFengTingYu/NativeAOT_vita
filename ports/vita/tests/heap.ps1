#requires -Version 7.3
# Run after setup. First publish builds the GC archive if needed.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/activate.ps1"
$env:PYTHONPATH = "$root/.tools/python"
dotnet publish "$root/samples/Heap" -c Release -o "$root/artifacts/publish"
$elf = "$root/samples/Heap/obj/Release/net11.0-vita/vita/Heap.elf"
$vpk = "$root/artifacts/publish/Heap.vpk"
python "$PSScriptRoot/collector.py" $elf $vpk
python "$PSScriptRoot/collector.py" $elf $vpk --rebase
