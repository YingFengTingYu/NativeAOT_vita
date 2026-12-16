#requires -Version 7.3
param(
    [string]$Name = 'Hello',
    [string]$Output = "$PSScriptRoot/../artifacts/probe",
    [string]$PublishDir = "$PSScriptRoot/../artifacts/publish",
    [ValidatePattern('^[A-Z]{4}[0-9]{5}$', Options='None')][string]$TitleId = 'NAOT00001',
    [ValidatePattern('^[0-9]{2}\.[0-9]{2}$')][string]$Version = '01.00',
    [string]$Title = 'NativeAOT Hello',
    [string]$Icon,
    [string]$Manifest
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$assets = "$PSScriptRoot/../assets"
New-Item -ItemType Directory -Force $PublishDir | Out-Null
vita-mksfoex -s "TITLE_ID=$TitleId" -s "APP_VER=$Version" -d PARENTAL_LEVEL=1 $Title "$Output/param.sfo"
if (!$Icon) { $Icon = "$assets/icon0.png" }
$Icon = (Resolve-Path -LiteralPath $Icon).Path
$header = Get-Content -LiteralPath $Icon -AsByteStream -TotalCount 26
if ([Convert]::ToHexString([byte[]]$header) -notmatch '^89504E470D0A1A0A0000000D494844520000008000000080(01|02|04|08)03$') {
    throw 'VitaIcon needs a 128x128 indexed PNG.'
}
$entries = @{}
if ($Manifest) {
    foreach ($line in Get-Content -LiteralPath $Manifest) {
        if (!$line) { continue }
        $src, $target, $identity = $line.Split('|')
        if (!$target) { $target = $identity }
        $target = $target.Replace('\', '/') -replace '^(\./)+', ''
        if ($target -match '^(eboot\.bin|sce_sys)(/|$)|(^|/)(\.\.?|)(/|$)|[:*?"<>|]' -or $entries.ContainsKey($target)) {
            throw "Invalid, duplicate or reserved VitaAsset path '$target'"
        }
        if (!(Test-Path -LiteralPath $src -PathType Leaf)) { throw "Missing VitaAsset '$src'" }
        $entries[$target] = $src
    }
}
$files = @('-a', "$Icon=sce_sys/icon0.png")
foreach ($asset in 'livearea/contents/bg.png','livearea/contents/startup.png','livearea/contents/template.xml') {
    $files += @('-a', "$assets/$asset=sce_sys/$asset")
}
vita-pack-vpk @files -s "$Output/param.sfo" -b "$Output/eboot.bin" "$Output/$Name.vpk"
if ($entries.Count) {
    # Avoid the Windows command-line length limit for large projects.
    $zip = [IO.Compression.ZipFile]::Open("$Output/$Name.vpk", 'Update')
    try {
        foreach ($target in ($entries.Keys | Sort-Object)) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $entries[$target], $target) | Out-Null
        }
    } finally { $zip.Dispose() }
}
$destination = Join-Path $PublishDir "$Name.vpk"
if ([IO.Path]::GetFullPath($destination) -ne [IO.Path]::GetFullPath("$Output/$Name.vpk")) {
    Copy-Item -LiteralPath "$Output/$Name.vpk" -Destination $destination -Force
}
Write-Host "Vita package -> $destination"
