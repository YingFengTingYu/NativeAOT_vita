#requires -Version 7.3
param([Parameter(Mandatory)][string]$Settings, [ValidateRange(1,3600)][int]$TimeoutSeconds = 60)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
foreach ($line in Get-Content -LiteralPath $Settings) {
    if ($line -cnotmatch '^(VITA_(?:ICON|MANIFEST|RUNTIME|NATIVE_HEAP|INVARIANT|GC|SEGMENT|LIMIT|INPUT|REFS|OUTPUT|PUBLISH|TITLE_ID|TITLE|VERSION|VERIFY|EMULATOR))=(.*)$') {
        throw "Invalid Vita launch settings in $Settings"
    }
    [Environment]::SetEnvironmentVariable($Matches[1], $Matches[2])
}
$emulator = $env:VITA_EMULATOR
if (!$emulator) { $emulator = "$PSScriptRoot/../.tools/vita3k/Vita3K.exe" }
if (!(Test-Path -LiteralPath $emulator -PathType Leaf)) { throw 'Run eng/vita3k.ps1 or set Vita3KPath to Vita3K.exe.' }
$emulator = (Resolve-Path -LiteralPath $emulator).Path
$base = Split-Path $emulator
$portable = "$base/portable"
if (!(Test-Path -LiteralPath $portable -PathType Container)) {
    throw 'Use a dedicated Vita3K installation with a portable directory next to Vita3K.exe.'
}
$env:APPDATA = "$base/profile/roaming"
$env:LOCALAPPDATA = "$base/profile/local"
New-Item -ItemType Directory -Force $env:APPDATA,$env:LOCALAPPDATA | Out-Null
$check = $env:VITA_VERIFY
$env:VITA_VERIFY_NONCE = $null
if ($check) {
    if ($check -notmatch '^(exit|[0-9a-f]{8})$') { throw 'VitaVerify must be exit or an eight-digit framebuffer hash.' }
    $env:VITA_VERIFY_NONCE = [guid]::NewGuid().ToString('N')
    $env:VITA_OUTPUT = Join-Path $env:VITA_OUTPUT verify
    $env:VITA_PUBLISH = $env:VITA_OUTPUT
}
& "$PSScriptRoot/publish.ps1"
$name = [IO.Path]::GetFileNameWithoutExtension($env:VITA_INPUT)
$pkg = (Resolve-Path -LiteralPath (Join-Path $env:VITA_PUBLISH "$name.vpk")).Path
if (Get-Process Vita3K -ErrorAction SilentlyContinue | Where-Object Path -eq $emulator) {
    throw 'This Vita3K profile is already in use.'
}
$launch = @{
    FilePath = $emulator
    WorkingDirectory = $base
    ArgumentList = @('--frontend','sdl','-z','-l','1',('"' + $pkg + '"'))
    PassThru = $true
}
if (!$check) {
    $app = Start-Process @launch -Wait
    exit $app.ExitCode
}
$app = Start-Process @launch -WindowStyle Hidden
try {
    $log = "$portable/vita3k.log"
    $marker = "VITA_VERIFY $env:VITA_VERIFY_NONCE "
    $expected = if ($check -eq 'exit') { 'managed-exit 0' } else { "frame $($check.ToLowerInvariant())" }
    $entered = $false
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while ($watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        Start-Sleep -Milliseconds 200
        if (Test-Path -LiteralPath $log) {
            $lines = Get-Content -LiteralPath $log -Tail 400
            $messages = @($lines | Where-Object { $_.Contains($marker) } | ForEach-Object { $_.Split($marker)[-1].Trim() })
            # A long interactive replay may have more than 400 lines between entry and exit.
            if (!$entered) {
                $entered = ($messages -contains 'managed-entry') -or
                    (Select-String -LiteralPath $log -SimpleMatch -Quiet -Pattern ($marker + 'managed-entry'))
            }
            if ($entered -and $messages -contains $expected) {
                # Managed return precedes newlib teardown. A still-running worker
                # can fault in that window even if the game reports exit code 0.
                $session = Get-Content -LiteralPath $log -Raw
                $entry = $session.IndexOf($marker + 'managed-entry', [StringComparison]::Ordinal)
                if ($entry -lt 0) { throw "Lost Vita verification session. Inspect $log" }
                $session = $session.Substring($entry)
                if ($session -match '\|C\||ArmDynarmicCallback::invalid_access') {
                    throw "Vita3K reported a critical error during verification. Inspect $log"
                }
                if ($check -eq 'exit' -and $session -notmatch 'The app exited with code 0\b') {
                    if ($app.HasExited -or $session -match 'The app exited with code ') { break }
                    continue
                }
                $installed = "$portable/fs/ux0/app/$env:VITA_TITLE_ID/eboot.bin"
                if ((Get-FileHash -LiteralPath $installed).Hash -ne (Get-FileHash -LiteralPath "$env:VITA_OUTPUT/eboot.bin").Hash) {
                    throw "Installed eboot.bin differs from $pkg"
                }
                Write-Host "PASS Vita3K $env:VITA_TITLE_ID installed executable, managed-entry, $expected"
                return
            }
            if ($messages -match '^(managed-exit|frame) ' -and ($check -ne 'exit' -or $messages -match '^managed-exit ')) { break }
        }
        if ($app.HasExited) { break }
    }
    throw "Vita3K did not report $expected. Observed $messages. Inspect $log"
} finally {
    if (!$app.HasExited) {
        Stop-Process -InputObject $app
        $app.WaitForExit()
    }
    $app.Dispose()
}
