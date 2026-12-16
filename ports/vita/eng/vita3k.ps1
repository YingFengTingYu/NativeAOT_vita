#requires -Version 7.3
# Optional developer tool. Vita3K continuous is a rolling release, so verify
# the release asset digest before extracting, and record it for this install.
param([string]$Archive, [string]$Sha256)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$dest = "$PSScriptRoot/../.tools/vita3k"
if (Test-Path "$dest/Vita3K.exe") { throw "Vita3K already exists at $dest. Keep the existing portable profile." }
New-Item -ItemType Directory -Force "$dest/portable" | Out-Null
if (!$Archive) {
    $Archive = "$dest/windows-latest.zip"
    $url = 'https://github.com/Vita3K/Vita3K/releases'
    if (!$Sha256) {
        $assets = curl.exe -fsSL --retry 3 "$url/expanded_assets/continuous"
        $match = [regex]::Match(($assets -join "`n"), 'id="clipboard-button-sha256:([0-9a-f]{64})" aria-label="Copy to clipboard digest for windows-latest\.zip"')
        if (!$match.Success) { throw 'No Windows asset digest. Provide -Sha256 from the official Vita3K release.' }
        $Sha256 = $match.Groups[1].Value
    }
    curl.exe -fsSL --retry 3 "$url/download/continuous/windows-latest.zip" -o $Archive
}
if ($Sha256 -notmatch '^[0-9a-f]{64}$' -or (Get-FileHash -LiteralPath $Archive).Hash -ne $Sha256) {
    throw 'Provide the matching SHA-256 for the Windows Vita3K archive.'
}
tar.exe -xf $Archive -C $dest
if (!(Test-Path "$dest/Vita3K.exe")) { throw 'Vita3K.exe missing from archive' }
$Sha256 | Set-Content "$dest/archive.sha256"
Write-Host "Vita3K portable -> $dest ($Sha256)"
