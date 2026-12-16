#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$tools = Join-Path $root .tools
New-Item -ItemType Directory -Force $tools | Out-Null
if ((dotnet --version) -ne '11.0.101' -or !$IsWindows -or
    [System.Runtime.InteropServices.RuntimeInformation]::ProcessArchitecture -ne 'X64') {
    throw 'Run from the checkout with PowerShell 7 x64 and dotnet SDK 11.0.101 on Windows.'
}

function Get-VerifiedArchive($Path, $Url, $Sha256) {
    if (!(Test-Path $Path) -or (Get-FileHash $Path).Hash -ne $Sha256) {
        curl.exe -fLsS --retry 3 --output "$Path.partial" $Url
        if ($LASTEXITCODE -or (Get-FileHash "$Path.partial").Hash -ne $Sha256) {
            throw "Download or SHA256 verification failed for $Url"
        }
        Move-Item -LiteralPath "$Path.partial" -Destination $Path -Force
    }
}

$sdk = "$tools/vitasdk.tar.bz2"
Get-VerifiedArchive $sdk `
    'https://github.com/vitasdk/autobuilds/releases/download/sdk-snapshot-20261207.996.1/vitasdk-x86_64-w64-mingw32-2026-12-07_13-29-31.tar.bz2' `
    'd648101d4a851fe0a555f02b11b1e5b9cc38c34dad9b004bab3d7bd028e9c779'
if (!(Test-Path "$tools/vitasdk/bin/arm-vita-eabi-gcc.exe")) {
    tar.exe -xf $sdk -C $tools
    if ($LASTEXITCODE) { throw 'VitaSDK extraction failed' }
}

$package = 'runtime.win-x64.microsoft.dotnet.ilcompiler'
$version = '11.0.1'
$name = "$package.$version.nupkg"
$cache = $env:NUGET_PACKAGES ?? "$HOME/.nuget/packages"
$ilc = "$tools/$name"
$hash = '40b9ca3182b12c9a9cbbba4930701a73ece93b52c81786938b5cb7751f2c9752'
$local = "$cache/$package/$version/$name"
if ((Test-Path $local) -and (Get-FileHash $local).Hash -eq $hash) {
    $ilc = $local
} else {
    Get-VerifiedArchive $ilc "https://api.nuget.org/v3-flatcontainer/$package/$version/$name" $hash
}
New-Item -ItemType Directory -Force "$tools/ilc" | Out-Null
tar.exe -xf $ilc -C "$tools/ilc" tools
if ($LASTEXITCODE) { throw 'ILCompiler extraction failed' }
& "$tools/ilc/tools/ilc.exe" --version
if ($LASTEXITCODE) { throw 'ILCompiler failed' }
& "$tools/vitasdk/bin/arm-vita-eabi-gcc.exe" -dumpfullversion
if ($LASTEXITCODE) { throw 'Vita GCC failed' }

Push-Location "$root/../.."
try {
    dotnet build src/coreclr/tools/aot/ILCompiler/ILCompiler.csproj -c Release `
        "-p:CoreCLRArtifactsPath=$tools/ilc/tools"
    if ($LASTEXITCODE) { throw 'Vita ILC build failed' }
} finally {
    Pop-Location
}

& "$PSScriptRoot/bindings.ps1" -Check
& "$PSScriptRoot/corelib.ps1"
# Keep the MSVC developer environment out of the VitaSDK builds below.
& "$PSHOME/pwsh.exe" -NoProfile -File "$PSScriptRoot/build-jit.ps1"
if ($LASTEXITCODE) { throw 'Vita ARM cross JIT build failed' }
& "$PSScriptRoot/full-corelib.ps1"
& "$PSScriptRoot/libraries.ps1"
& "$PSScriptRoot/zones.ps1"
& "$PSScriptRoot/compression.ps1"
& "$PSScriptRoot/crypto.ps1"
& "$PSScriptRoot/icu.ps1"
& "$PSScriptRoot/sdk-libs.ps1"
& "$PSScriptRoot/full-runtime.ps1"
& "$PSScriptRoot/gc-runtime.ps1" -ReuseRuntime
& "$PSScriptRoot/private-cli.ps1"
& "$PSScriptRoot/workload.ps1"
