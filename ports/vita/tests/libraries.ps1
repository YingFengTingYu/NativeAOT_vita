#requires -Version 7.3
param([string]$SdkRoot = (Split-Path $PSScriptRoot), [string]$Vita3KPath,
      [string]$WindPackageSource)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$SdkRoot = (Resolve-Path -LiteralPath $SdkRoot).Path
. "$SdkRoot/activate.ps1"
if (!$Vita3KPath) { $Vita3KPath = "$SdkRoot/.tools/vita3k/Vita3K.exe" }
$emulator = (Resolve-Path -LiteralPath $Vita3KPath).Path
$log = Join-Path (Split-Path $emulator) portable/vita3k.log
$evidence = [ordered]@{
    Json = @()
    Saves = @('Copy and exclusive create OK','Move collision OK','Overwrite OK','Replace and backup OK')
    Storage = @('Environment OK pid=','Aligned realloc OK','Temporary file OK','Temporary directory OK',
                'Current directory OK','Timestamps OK','Storage space OK')
    Diagnostics = @('RaiseSaveError','Managed stack OK')
    Pipes = @('Anonymous pipe OK')
    Zones = @('IANA offsets and DST OK','TZ override OK')
    Locks = @('Range overlap, split and close OK')
    Watch = @('Timestamp event OK','Created OK','Changed OK','Renamed OK','Deleted OK')
    Views = @('Unaligned read-only view OK','Copy-on-write isolation OK','Shared writes rejected IOException')
    Cultures = @('Concurrent ICU OK','Chinese date','ICU date, number, casing, normalization, collation and IDN OK')
    Files = @('Vita standard output','Vita standard error','Vita files OK')
    Sockets = @('TCP loopback OK','UDP loopback OK','ConnectAsync OK','AcceptAsync OK','Async socket rearm OK')
    Http = @('HTTP loopback OK')
    Crypto = @('SHA256 OK','ECDSA OK','Explicit curve ABI OK','Certificate OK')
    Https = @('HTTPS loopback OK','Untrusted CA rejected .*(PartialChain|UntrustedRoot)')
    Compression = @('Codec 0 round trip','Codec 1 round trip','Codec 2 round trip','Codec 3 round trip','ZipArchive OK')
}
foreach ($project in $evidence.Keys) {
    dotnet run --project "$SdkRoot/samples/$project" -c Release -p:VitaVerify=exit "-p:Vita3KPath=$emulator"
    # run.ps1 checks this run's unique nonce and installed executable.
    $lines = Get-Content -LiteralPath $log -Tail 400
    $start = ($lines | Select-String 'VITA_VERIFY [0-9a-f]{32} managed-entry' | Select-Object -Last 1).LineNumber
    if (!$start) { throw "No guest entry in $log" }
    $guest = $lines | Select-Object -Skip $start
    $fault = $guest | Select-String 'handle_access_violation|SCE_KERNEL_ERROR_UNKNOWN_EVF_ID' | Select-Object -First 1
    if ($fault) { throw "$project guest fault: $($fault.Line)" }
    foreach ($pattern in $evidence[$project]) {
        $hit = $guest | Select-String -Pattern $pattern | Select-Object -First 1
        if (!$hit) { throw "$project did not report $pattern" }
        Write-Host "Guest $project $($hit.Matches[0].Value)"
    }
}
if ($WindPackageSource) {
    dotnet run --project "$PSScriptRoot/WindPackage" -c Release -p:VitaVerify=exit "-p:Vita3KPath=$emulator" "-p:RestoreSources=$WindPackageSource"
}
