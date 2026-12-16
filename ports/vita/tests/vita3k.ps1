#requires -Version 7.3
param([string]$Vita3KPath)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/activate.ps1"
$extra = @()
if ($Vita3KPath) { $extra = @("-p:Vita3KPath=$Vita3KPath") }
dotnet run --project "$root/samples/Hello" -c Release -p:VitaVerify=52ce8745 @extra
foreach ($project in 'FullHeap','HeapLimit','Exceptions','Finalizers','Devices') {
    dotnet run --project "$root/samples/$project" -c Release -p:VitaVerify=exit @extra
}
& "$PSScriptRoot/threading.ps1" -Vita3KPath $Vita3KPath
