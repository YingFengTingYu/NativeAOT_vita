#requires -Version 7.3
param([switch]$Prebuilt)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$feed = "$root/artifacts/feed"
$dest = "$root/.tools/dotnet/sdk-manifests/11.0.100/nativeaot.vita/11.0.1"
New-Item -ItemType Directory -Force $dest, $feed | Out-Null
Copy-Item "$root/workload/WorkloadManifest.*" $dest -Force
if (!$Prebuilt) {
    foreach ($pack in 'Sdk','Templates') {
        dotnet pack "$root/workload/NativeAOT.Vita.$pack.nuspec" -o $feed
    }
}
. "$root/activate.ps1"
Push-Location $env:DOTNET_ROOT
try {
    dotnet workload install vita --skip-manifest-update --source $feed
    dotnet workload list
} finally {
    Pop-Location
}
