#requires -Version 7.3
# Only the IL implementation libraries are shared with the Unix ARM32 build.
# CoreLib, the NativeAOT runtime and all PAL code come from the Vita port.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$id = 'microsoft.netcore.app.runtime.nativeaot.linux-arm'
$file = "$id.11.0.1.nupkg"
$archive = "$root/.tools/$file"
$sha = '94eec908f35f24e560ef7ca07d0f8d4243ccc9387abfc4dbf9a547c1d5c6aa69'
if (!(Test-Path $archive) -or (Get-FileHash $archive).Hash -ne $sha) {
    curl.exe -fsSL --retry 3 "https://api.nuget.org/v3-flatcontainer/$id/11.0.1/$file" -o "$archive.partial"
    if ((Get-FileHash "$archive.partial").Hash -ne $sha) { throw "Bad checksum for $file" }
    Move-Item -LiteralPath "$archive.partial" -Destination $archive -Force
}
$dest = "$root/artifacts/sdk/full/bcl"
New-Item -ItemType Directory -Force $dest | Out-Null
$zip = [IO.Compression.ZipFile]::OpenRead($archive)
try {
    $entries = @($zip.Entries | Where-Object FullName -cmatch '^runtimes/linux-arm/lib/net11\.0/[\w.]+\.dll$')
    if ($entries.Count -ne 180) { throw "Unexpected managed library set in $file" }
    foreach ($entry in $entries) {
        if ($entry.Name -in 'System.Private.CoreLib.dll','System.Private.TypeLoader.dll','System.Private.Reflection.Execution.dll','System.Private.StackTraceMetadata.dll') {
            throw "Unexpected runtime override $($entry.Name)"
        }
        $path = Join-Path $dest $entry.Name
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $path, $true)
        $reader = [Reflection.PortableExecutable.PEReader]::new([IO.File]::OpenRead($path))
        try {
            $header = $reader.PEHeaders.CorHeader
            if (!$reader.HasMetadata -or !($header.Flags -band 1) -or $header.ManagedNativeHeaderDirectory.Size) {
                throw "Not a pure IL assembly $path"
            }
        } finally { $reader.Dispose() }
    }
} finally { $zip.Dispose() }
Write-Host "Verified $($entries.Count) IL-only framework libraries"
