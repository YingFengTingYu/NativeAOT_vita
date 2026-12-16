#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$wheel = "$root/.tools/tzdata-2026.2.whl"
$sha = 'bbe9af844f658da81a5f95019480da3a89415801f6cc966806612cc7169bffe7'
if (!(Test-Path $wheel) -or (Get-FileHash $wheel).Hash -ne $sha) {
    $url = 'https://files.pythonhosted.org/packages/ce/e4/dccd7f47c4b64213ac01ef921a1337ee6e30e8c6466046018326977efd95/tzdata-2026.2-py2.py3-none-any.whl'
    curl.exe -fsSL --retry 3 $url -o "$wheel.partial"
    if ((Get-FileHash "$wheel.partial").Hash -ne $sha) { throw 'Invalid tzdata package' }
    Move-Item -LiteralPath "$wheel.partial" -Destination $wheel -Force
}
# Only TZif data, zone.tab and notices go into a title. No Python dependency.
$dest = "$root/artifacts/sdk/zoneinfo-2026.2"
$zip = [IO.Compression.ZipFile]::OpenRead($wheel)
try {
    foreach ($entry in $zip.Entries) {
        if ($entry.FullName.StartsWith('tzdata/zoneinfo/')) {
            $name = $entry.FullName.Substring('tzdata/zoneinfo/'.Length)
            if ($name -ne 'zone.tab') {
                $stream = $entry.Open()
                try {
                    $header = [byte[]]::new(4)
                    if ($entry.Length -lt 4) { continue }
                    $stream.ReadExactly($header, 0, 4)
                    if ([Text.Encoding]::ASCII.GetString($header) -ne 'TZif') { continue }
                } finally { $stream.Dispose() }
            }
        } elseif ($entry.FullName.StartsWith('tzdata-2026.2.dist-info/licenses/')) {
            $name = $entry.Name
        } else { continue }
        if ($name -notmatch '^[a-z0-9._+/\-]+$' -or $name -match '(^|/)\.{0,2}(/|$)') { throw "Invalid zone path $name" }
        [IO.Directory]::CreateDirectory((Split-Path "$dest/$name")) | Out-Null
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, "$dest/$name", $true)
    }
} finally { $zip.Dispose() }
foreach ($file in 'zone.tab','Asia/Shanghai','America/New_York','LICENSE','LICENSE_APACHE') {
    if (!(Test-Path -LiteralPath "$dest/$file")) { throw "Missing zone data $file" }
}
