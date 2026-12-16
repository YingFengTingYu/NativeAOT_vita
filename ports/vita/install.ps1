#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!(Test-Path "$PSScriptRoot/SHA256SUMS")) { throw 'Use eng/setup.ps1 in a source checkout. This installer runs inside the extracted SDK bundle.' }
Push-Location $PSScriptRoot
try {
    if (!$IsWindows -or [Runtime.InteropServices.RuntimeInformation]::ProcessArchitecture -ne 'X64' -or
        (dotnet --version) -ne '11.0.101') { throw 'Requires Windows x64 and .NET SDK 11.0.101 x64.' }
    foreach ($line in Get-Content SHA256SUMS) {
        if ($line -notmatch '^([0-9A-F]{64})  (.+)$' -or (Get-FileHash -LiteralPath $Matches[2]).Hash -ne $Matches[1]) {
            throw "Package verification failed for $line"
        }
    }
    tar.exe -xf .tools/vitasdk.tar.bz2 -C .tools
    & ./eng/private-cli.ps1
    & ./eng/workload.ps1 -Prebuilt
    Write-Host "Installed. Activate in this shell with . '$PSScriptRoot/activate.ps1'"
} finally { Pop-Location }
