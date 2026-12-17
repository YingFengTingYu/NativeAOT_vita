#requires -Version 7.3
param([string]$Archive = "$PSScriptRoot/../artifacts/dist/NativeAOT_vita-11.0.1-dev.2-win-x64.zip",
      [string]$EmulatorArchive, [string]$EmulatorSha256)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$dir = Join-Path ([IO.Path]::GetTempPath()) ("Vita installed " + [guid]::NewGuid().ToString('N'))
$sdk = "$dir/Vita SDK"
$project = "$dir/Hello"
$Archive = (Resolve-Path -LiteralPath $Archive).Path
if ((Get-FileHash -LiteralPath $Archive).Hash -ne (Get-Content -LiteralPath "$Archive.sha256").Split(' ')[0]) {
    throw 'ZIP checksum mismatch'
}
if ($EmulatorArchive) { $EmulatorArchive = (Resolve-Path -LiteralPath $EmulatorArchive).Path }
Write-Host "Clean install -> $dir"
[IO.Compression.ZipFile]::ExtractToDirectory($Archive, $sdk)
$env:NUGET_PACKAGES = "$dir/packages"
$env:VitaPortRoot = $env:VitaPwsh = $env:VITASDK = $null
Copy-Item "$sdk/NuGet.Config" $dir
Push-Location $dir
try {
    & "$sdk/install.ps1"
    . "$sdk/activate.ps1"
    if ((Get-Command dotnet).Source -ne [IO.Path]::GetFullPath("$sdk/.tools/dotnet/dotnet.exe")) {
        throw 'Expected isolated dotnet.exe'
    }
    dotnet new vita -o $project
    $files = (Get-ChildItem -LiteralPath $project -File -Recurse -Force).Name | Sort-Object
    if (($files -join ',') -cne 'Hello.csproj,Program.cs') { throw "Unexpected template files $files" }
    Set-Location $project
    dotnet publish
    $package = "$project/bin/Release/net11.0-vita/publish/Hello.vpk"
    $zip = [IO.Compression.ZipFile]::OpenRead($package)
    try {
        foreach ($file in 'eboot.bin','sce_sys/param.sfo','sce_sys/icon0.png','sce_sys/livearea/contents/template.xml') {
            if (!$zip.GetEntry($file).Length) { throw "Missing $file in $package" }
        }
    } finally { $zip.Dispose() }
    if ($EmulatorArchive) {
        & "$sdk/eng/vita3k.ps1" -Archive $EmulatorArchive -Sha256 $EmulatorSha256
        dotnet run -c Release -p:VitaVerify=52ce8745
        dotnet run --project "$sdk/samples/Devices" -c Release -p:VitaVerify=exit
        dotnet run --project "$sdk/samples/HeapLimit" -c Release -p:VitaVerify=exit
        & "$PSScriptRoot/threading.ps1" -SdkRoot $sdk
        & "$PSScriptRoot/libraries.ps1" -SdkRoot $sdk
    }
    & "$PSScriptRoot/references.ps1" -SdkRoot $sdk -Emulator:([bool]$EmulatorArchive)
    Write-Host "PASS clean SDK installation, two-file template and publish -> $package"
} finally { Pop-Location }
