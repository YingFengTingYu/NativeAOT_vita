#requires -Version 7.3
# Run after setup and installing the two Python test dependencies.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/activate.ps1"
$env:PYTHONPATH = "$root/.tools/python"
if ($env:PYTHONOPTIMIZE) { throw 'Run the CPU checks with Python assertions enabled.' }
& "$PSScriptRoot/divide.ps1"
& "$PSScriptRoot/bindings.ps1"
python "$PSScriptRoot/layout.py"

# A new project outside the checkout must not inherit any runtime build imports.
$testDir = Join-Path ([IO.Path]::GetTempPath()) ("Vita smoke " + [guid]::NewGuid().ToString('N'))
$project = Join-Path $testDir Hello
Write-Host "Test project -> $project"
dotnet new vita -o $project
$files = (Get-ChildItem -LiteralPath $project -File -Recurse -Force).Name | Sort-Object
if (($files -join ',') -cne 'Hello.csproj,Program.cs') { throw "Unexpected template files $files" }
Push-Location -LiteralPath $project
try {
    dotnet publish
    $work = 'obj/Release/net11.0-vita/vita'
    python "$PSScriptRoot/collector.py" "$work/Hello.elf" 'bin/Release/net11.0-vita/publish/Hello.vpk' --full --hello --rebase
    dotnet publish -c Release -p:VitaRuntime=Bootstrap -o "$testDir/Custom output"
    python "$PSScriptRoot/hello.py" $work "$testDir/Custom output/Hello.vpk"
    $PSNativeCommandUseErrorActionPreference = $false
    $bad = dotnet publish -p:VitaRuntime=Bootstrap -p:VitaTitleId=bad -o "$testDir/invalid" 2>&1
    if (!$LASTEXITCODE -or !($bad -match 'TitleId') -or (Test-Path "$testDir/invalid/Hello.vpk")) {
        throw "Invalid title ID did not fail as expected: $bad"
    }
    $PSNativeCommandUseErrorActionPreference = $true
    $bad = $null
} finally {
    Pop-Location
}
Write-Host 'PASS: template, default and custom output, invalid Title ID rejection.'
