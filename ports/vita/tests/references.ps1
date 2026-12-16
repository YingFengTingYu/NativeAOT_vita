#requires -Version 7.3
param([string]$SdkRoot = (Split-Path $PSScriptRoot), [switch]$Emulator)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$dir = Join-Path ([IO.Path]::GetTempPath()) ("Vita dependencies " + [guid]::NewGuid().ToString('N'))
$feed = "$dir/packages"
New-Item -ItemType Directory -Force $feed | Out-Null
. "$SdkRoot/activate.ps1"
Get-ChildItem "$PSScriptRoot/References" -File -Recurse |
    Where-Object { $_.FullName -notmatch '[\\/](obj|bin)[\\/]' } |
    ForEach-Object {
        $target = Join-Path $dir ([IO.Path]::GetRelativePath("$PSScriptRoot/References",$_.FullName))
        New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $target
    }
Copy-Item "$SdkRoot/NuGet.Config" $dir
$cache = $env:NUGET_PACKAGES
Push-Location $dir
try {
    $env:NUGET_PACKAGES = "$dir/empty cache"
    foreach ($name in 'Bonus','Rules') {
        dotnet pack $name -c Release -o $feed -p:DisableTransitiveFrameworkReferenceDownloads=true
    }
    $tfm = if (Test-Path "$SdkRoot/.tools/dotnet/packs/NETStandard.Library.Ref/2.1.0") { 'netstandard2.1' } else { 'net11.0' }
    dotnet restore App --source $feed
    $assets = Get-Content App/obj/project.assets.json -Raw | ConvertFrom-Json -AsHashtable
    $rules = $assets.targets.Values | ForEach-Object { $_['Vita.Tests.Rules/1.0.0'] } | Where-Object { $_ }
    if (!$rules.compile.Contains('ref/net11.0/Rules.dll') -or !$rules.runtime.Contains('lib/net11.0/Rules.dll')) {
        throw 'Expected distinct NuGet compile and runtime assets for Rules'
    }
    dotnet publish App -c Release --no-restore
    $base = 'App/obj/Release/net11.0-vita/vita'
    $paths = Get-Content "$base/runtime-references.txt"
    foreach ($name in 'Bonus','Rules','Game','Levels') {
        if (!($paths | Where-Object { [IO.Path]::GetFileName($_) -eq "$name.dll" })) { throw "Missing $name.dll" }
    }
    if (!($paths.Replace('\','/') -like '*/lib/net11.0/Rules.dll') -or
        !($paths.Replace('\','/') -like "*/lib/$tfm/Bonus.dll")) { throw "Unexpected package runtime assets $paths" }
    Write-Host "PASS package implementations net11.0 and $tfm"
    if ($Emulator) {
        dotnet run --project App -c Release --no-restore -p:VitaVerify=exit
    }
    Write-Host "PASS project and transitive NuGet implementations in $dir"
} finally {
    Pop-Location
    $env:NUGET_PACKAGES = $cache
}
