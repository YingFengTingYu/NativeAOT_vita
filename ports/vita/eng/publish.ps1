#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
$name = [IO.Path]::GetFileNameWithoutExtension($env:VITA_INPUT)
$output = [IO.Path]::GetFullPath($env:VITA_OUTPUT, $pwd.Path)
$publish = [IO.Path]::GetFullPath($env:VITA_PUBLISH, $pwd.Path)
New-Item -ItemType Directory -Force $output | Out-Null
if ($env:VITA_RUNTIME -eq 'Full') {
    & "$PSScriptRoot/full-ilc.ps1" $env:VITA_INPUT "$output/$name.o" -ReferenceList $env:VITA_REFS -SegmentMiB $env:VITA_SEGMENT -HeapLimitMiB $env:VITA_LIMIT
} else {
    & "$PSScriptRoot/ilc.ps1" $env:VITA_INPUT "$output/$name.o" "$root/artifacts/sdk/Vita.CoreLib.dll"
}
& "$PSScriptRoot/link.ps1" -Name $name -Output $output
& "$PSScriptRoot/pack.ps1" -Name $name -Output $output -PublishDir $publish `
    -TitleId $env:VITA_TITLE_ID -Version $env:VITA_VERSION -Title $env:VITA_TITLE -Icon $env:VITA_ICON -Manifest $env:VITA_MANIFEST
