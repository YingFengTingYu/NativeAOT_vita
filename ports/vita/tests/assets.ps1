#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$out = "$root/artifacts/asset test"
New-Item -ItemType Directory -Force $out | Out-Null
$elf = "$root/samples/Devices/obj/Release/net11.0-vita/vita/verify/eboot.bin"
if (!(Test-Path $elf)) { throw 'Run tests/vita3k.ps1 first' }
Copy-Item $elf $out -Force
$asset = "$root/samples/Devices/message.txt"
$spec = "$out/manifest.txt"
$pack = @{Name='Content'; Output=$out; PublishDir=$out; Manifest=$spec; Icon="$root/assets/icon0.png"}
foreach ($bad in '../escape', '/root', 'a//b', 'a/..', 'ux0:data', 'sce_sys/param.sfo', 'eboot.bin', 'DATA/test') {
    @("$asset|data/test|", "$asset|$bad|") | Set-Content $spec
    try { & "$root/eng/pack.ps1" @pack; throw "Accepted bad package path '$bad'" }
    catch { if ($_.Exception.Message -notlike 'Invalid, duplicate or reserved VitaAsset*') { throw } }
}
"$asset||data/a file.txt" | Set-Content $spec
& "$root/eng/pack.ps1" @pack
$zip = [IO.Compression.ZipFile]::OpenRead("$out/Content.vpk")
try {
    foreach ($name in 'sce_sys/icon0.png','data/a file.txt') {
        $src = if ($name -like '*.png') { $pack.Icon } else { $asset }
        $stream = $zip.GetEntry($name).Open()
        try {
            if ((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash $src).Hash) { throw "$name mismatch" }
        } finally { $stream.Dispose() }
    }
} finally { $zip.Dispose() }
Write-Host 'PASS asset bytes, icon, reserved paths, traversal and case-insensitive duplicates'
