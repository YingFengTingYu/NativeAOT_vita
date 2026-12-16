#requires -Version 7.3
param([switch]$All, [switch]$ReuseOutput)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/activate.ps1"
. "$root/eng/arm.ps1"

# Inspect normal dotnet publish output separately from the instrumented
# Vita3K packages in obj/.../vita/verify.
$apps = @('Hello','Watch','Views','Zones','Cultures')
if ($All) {
    $apps += @('Saves','Storage','Diagnostics','Pipes','Locks','Files','Json','Sockets',
               'Compression','Http','Crypto','Https')
}
foreach ($name in $apps) {
    $project = "$root/samples/$name"
    $obj = "$project/obj/Release/net11.0-vita/vita"
    if (!$ReuseOutput) {
        dotnet publish $project -c Release -o "$root/artifacts/publish"
    }
    $symbols = arm-vita-eabi-nm "$obj/$name.elf"
    if ($symbols -match '__wrap___managed__Main|__wrap_sceDisplaySetFrameBuf') {
        throw "Unexpected verification wrapper in $name"
    }
    $package = Get-Item "$root/artifacts/publish/$name.vpk"
    $zip = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        foreach ($entry in 'eboot.bin','sce_sys/param.sfo','sce_sys/icon0.png','sce_sys/livearea/contents/template.xml') {
            if (!$zip.GetEntry($entry).Length) { throw "Missing $entry in $name" }
        }
        if ($zip.Entries.FullName -match '\.(dll|so|a|exe|o)$') { throw "Unexpected binary in $name" }
        $icu = $name -eq 'Cultures'
        if ($icu -ne [bool]($symbols -cmatch ' icudt73_dat$') -or $icu -ne [bool]$zip.GetEntry('licenses/icu.txt')) {
            throw "ICU opt-in or license mismatch in $name"
        }
        $zones = @($zip.Entries.FullName -like 'usr/share/zoneinfo/*')
        if ($name -eq 'Zones') {
            foreach ($item in 'zone.tab','Asia/Shanghai','America/New_York','LICENSE','LICENSE_APACHE') {
                if (!$zip.GetEntry("usr/share/zoneinfo/$item").Length) { throw "Missing zone data $item" }
            }
            if ($zones.Count -ne 601) { throw "Unexpected tzdata 2026.2 entry count $($zones.Count)" }
        } elseif ($zones.Count) { throw "Unexpected time zone data in $name" }
        $stream = $zip.GetEntry('eboot.bin').Open()
        try {
            if ((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash "$obj/eboot.bin").Hash) {
                throw "Unexpected executable in $name"
            }
        } finally { $stream.Dispose() }
    } finally { $zip.Dispose() }
    Write-Host "PASS $name.vpk $($package.Length) $((Get-FileHash $package.FullName).Hash)"
}
