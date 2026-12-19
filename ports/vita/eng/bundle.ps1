#requires -Version 7.3
param([string]$Output = "$PSScriptRoot/../artifacts/dist")
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$repo = [IO.Path]::GetFullPath("$root/../..")
$stage = "$root/artifacts/bundles/$([guid]::NewGuid().ToString('N'))"
$archive = [IO.Path]::GetFullPath("$Output/NativeAOT_vita-11.0.1-dev.3-win-x64.zip", $pwd.Path)
New-Item -ItemType Directory -Force $stage,$Output | Out-Null
function Copy-VitaBundleFile([string]$Path, [string]$From = "$root/$Path") {
    $file = Join-Path $stage $Path
    New-Item -ItemType Directory -Force (Split-Path $file) | Out-Null
    Copy-Item -LiteralPath $From -Destination $file
}

foreach ($file in 'activate.ps1','install.ps1','global.json','NuGet.Config','README.md',
    'workload/Publish.targets','workload/WorkloadManifest.json','workload/WorkloadManifest.targets',
    'bindings/api.tsv','bindings/sdk.tsv','bindings/macros.tsv','artifacts/sdk/Vita.CoreLib.dll',
    'artifacts/sdk/vita-gc.a','src/native/divide.c','src/native/framebuffer.c','src/native/startup.c',
    'src/native/verify.c','src/native/profile.c','.tools/vitasdk.tar.bz2') {
    Copy-VitaBundleFile $file
}
foreach ($name in 'Vita.dll','System.Private.CoreLib.dll','System.Private.TypeLoader.dll','System.Private.Reflection.Execution.dll','System.Private.StackTraceMetadata.dll',
    'vita-full.a','libcompression.a','libz.a','libdotnetcrypto.a','libssl.a','libcrypto.a',
    'sdk-imports.a','sdk.o') {
    Copy-VitaBundleFile "artifacts/sdk/full/$name"
}
$bcl = @(Get-ChildItem "$root/artifacts/sdk/full/bcl/*.dll")
if ($bcl.Count -ne 180) { throw 'Run eng/libraries.ps1 first' }
foreach ($lib in $bcl) { Copy-VitaBundleFile "artifacts/sdk/full/bcl/$($lib.Name)" }
foreach ($name in 'arm','full-ilc','ilc','link','pack','private-cli','publish','run','vita3k','workload') {
    Copy-VitaBundleFile "eng/$name.ps1"
}
if (!(Test-Path "$root/artifacts/sdk/zoneinfo-2026.2/zone.tab")) { throw 'Run eng/zones.ps1 first' }
foreach ($name in 'libdotneticu.a','libicui18n.a','libicuuc.a','libicudata.a','LICENSE') {
    Copy-VitaBundleFile "artifacts/sdk/full/icu/$name"
}
foreach ($folder in 'assets','docs','samples','artifacts/sdk/zoneinfo-2026.2') {
    Get-ChildItem "$root/$folder" -File -Recurse |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
        ForEach-Object { Copy-VitaBundleFile ([IO.Path]::GetRelativePath($root,$_.FullName)) }
}
foreach ($file in 'LICENSE.TXT','THIRD-PARTY-NOTICES.TXT') {
    Copy-VitaBundleFile $file "$repo/$file"
}
$ilc = "$repo/artifacts/bin/coreclr/windows.x64.Release/ilc"
Get-ChildItem $ilc -File | Where-Object {
    $_.Extension -ne '.pdb' -and $_.Name -notlike 'clrjit_*'
} | ForEach-Object { Copy-VitaBundleFile ".tools/compiler/$($_.Name)" $_.FullName }
Copy-VitaBundleFile '.tools/compiler/clrjit_universal_arm_x64.dll' "$repo/artifacts/obj/vita/jit/jit/clrjit_universal_arm_x64.dll"
foreach ($pack in 'Sdk','Templates') {
    dotnet pack "$root/workload/NativeAOT.Vita.$pack.nuspec" -o "$stage/artifacts/feed"
}
$hashes = Get-ChildItem $stage -File -Force -Recurse | Sort-Object FullName | ForEach-Object {
    $path = [IO.Path]::GetRelativePath($stage,$_.FullName).Replace('\','/')
    "$((Get-FileHash -LiteralPath $_.FullName).Hash)  $path"
}
$hashes | Set-Content -LiteralPath "$stage/SHA256SUMS" -Encoding utf8NoBOM
$tmp = "$stage.zip"
[IO.Compression.ZipFile]::CreateFromDirectory($stage, $tmp, 'Fastest', $false)
Move-Item -LiteralPath $tmp -Destination $archive -Force
$hash = (Get-FileHash -LiteralPath $archive).Hash
"$hash  $([IO.Path]::GetFileName($archive))" | Set-Content -LiteralPath "$archive.sha256" -Encoding ascii
$installer = Join-Path (Split-Path $archive) 'install-vita.ps1'
$template = Get-Content -LiteralPath "$PSScriptRoot/install-vita.ps1.in" -Raw
[IO.File]::WriteAllText($installer, $template.Replace('@ARCHIVE_SHA256@', $hash))
"$((Get-FileHash -LiteralPath $installer).Hash)  install-vita.ps1" | Set-Content -LiteralPath "$installer.sha256" -Encoding ascii
Write-Host "$archive $hash"
