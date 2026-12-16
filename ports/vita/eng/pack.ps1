#requires -Version 7.3
param(
    [string]$Name = 'Hello',
    [string]$Output = "$PSScriptRoot/../artifacts/probe",
    [string]$PublishDir = "$PSScriptRoot/../artifacts/publish",
    [ValidatePattern('^[A-Z]{4}[0-9]{5}$', Options='None')][string]$TitleId = 'NAOT00001',
    [ValidatePattern('^[0-9]{2}\.[0-9]{2}$')][string]$Version = '01.00',
    [string]$Title = 'NativeAOT Hello'
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$assets = "$PSScriptRoot/../assets"
New-Item -ItemType Directory -Force $PublishDir | Out-Null
vita-mksfoex -s "TITLE_ID=$TitleId" -s "APP_VER=$Version" -d PARENTAL_LEVEL=1 $Title "$Output/param.sfo"
$files = @()
foreach ($asset in 'icon0.png','livearea/contents/bg.png','livearea/contents/startup.png','livearea/contents/template.xml') {
    $files += @('-a', "$assets/$asset=sce_sys/$asset")
}
vita-pack-vpk @files -s "$Output/param.sfo" -b "$Output/eboot.bin" "$Output/$Name.vpk"
$destination = Join-Path $PublishDir "$Name.vpk"
if ([IO.Path]::GetFullPath($destination) -ne [IO.Path]::GetFullPath("$Output/$Name.vpk")) {
    Copy-Item -LiteralPath "$Output/$Name.vpk" -Destination $destination -Force
}
Write-Host "Vita package -> $destination"
