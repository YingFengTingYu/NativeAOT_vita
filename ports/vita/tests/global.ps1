#requires -Version 7.3
param([string]$Installer = "$PSScriptRoot/../artifacts/dist/install-vita.ps1")
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$Installer = (Resolve-Path -LiteralPath $Installer).Path
$work = Join-Path ([IO.Path]::GetTempPath()) ("Vita global " + [guid]::NewGuid().ToString('N'))
$cli = "$work\.tools\dotnet"
New-Item -ItemType Directory -Path "$work\eng" | Out-Null
Copy-Item "$PSScriptRoot/../eng/private-cli.ps1" "$work/eng"
Copy-Item "$PSScriptRoot/../NuGet.Config" $work
Write-Host "Testing $work"
& "$work/eng/private-cli.ps1"
$env:DOTNET_ROOT = $env:DOTNET_ROOT_X64 = $cli
$env:VITASDK = $env:VitaPortRoot = $env:VitaPwsh = $null
$env:DOTNET_CLI_HOME = "$work\home"
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:PATH = "$cli;$env:PATH"
$env:NUGET_PACKAGES = "$work\packages"
Push-Location $work
try {
    & $Installer -DotNetRoot $cli
    try { & $Installer -DotNetRoot $cli -Archive "$work\NuGet.Config"; throw 'Accepted corrupt ZIP' }
    catch { if ($_ -notmatch 'Vita ZIP SHA256 mismatch') { throw } }
    if (!((dotnet workload list) -match '^\s*vita\s+')) { throw 'Missing workload record' }
    dotnet new vita -n Hello
    dotnet publish Hello -c Release -p:VitaNativeHeapMiB=32
    if (!(Test-Path 'Hello/bin/Release/net11.0-vita/publish/Hello.vpk')) { throw 'Missing Hello VPK' }
    & $Installer -DotNetRoot $cli -Uninstall
    if ((dotnet workload list) -match '^\s*vita\s+') { throw 'Workload record left behind' }
    if (Test-Path "$cli/sdk-manifests/11.0.100/nativeaot.vita/11.0.1") { throw 'Manifest left behind' }
    Write-Host 'PASS install, ZIP rejection, workload discovery, template, publish and uninstall'
} finally { Pop-Location }
