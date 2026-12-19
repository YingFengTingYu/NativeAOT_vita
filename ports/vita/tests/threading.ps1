#requires -Version 7.3
param([string]$SdkRoot = (Split-Path $PSScriptRoot), [string]$Vita3KPath,
      [ValidateRange(1,100)][int]$Repeat = 1)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$SdkRoot = (Resolve-Path -LiteralPath $SdkRoot).Path
. "$SdkRoot/activate.ps1"
if (!$Vita3KPath) { $Vita3KPath = "$SdkRoot/.tools/vita3k/Vita3K.exe" }
$emulator = (Resolve-Path -LiteralPath $Vita3KPath).Path
$log = Join-Path (Split-Path $emulator) portable/vita3k.log
$evidence = [ordered]@{
    BackgroundExit = @('Vita background allocation active at return')
    Threads = @('Thread and TLS OK main=(\d+) worker=(\d+)',
                'ThreadPool and Task.Run overlap queue=(\d+) task=(\d+)',
                'AsyncLocal, timer, await, result and exception OK',
                'Cancellation, WaitAny, WaitAll and registered wait OK')
    ConcurrentGC = @('ConcurrentGC worker entered','ConcurrentGC 12 collections completed')
    NativeThreads = @('Native entry and delegate overlap, TLS and 4 collections OK',
                      '102 nested VitaSDK notifications and managed GC worker OK',
                      '34 kernel exits, 16 UID restarts, managed Join and TLS root reclamation OK')
    ThreadStress = @('3 workers, 3072 arrays, 24 GC requests and lock OK',
                     '64 fresh threads, isolated TLS and kernel retirement OK',
                     '256 tasks, sum=4224, pool=[1-9]\d*, processors=[1-9]\d*')
}
for ($pass = 1; $pass -le $Repeat; $pass++) {
    foreach ($project in $evidence.Keys) {
        $folder = if ($project -eq 'BackgroundExit') { $PSScriptRoot } else { "$SdkRoot/samples" }
        dotnet run --project "$folder/$project" -c Release -p:VitaVerify=exit "-p:Vita3KPath=$emulator"
        # run.ps1 checks this run's unique nonce and installed executable.
        $lines = Get-Content -LiteralPath $log -Tail 400
        $start = ($lines | Select-String 'VITA_VERIFY [0-9a-f]{32} managed-entry' | Select-Object -Last 1).LineNumber
        if (!$start) { throw "No guest entry in $log" }
        $guest = $lines | Select-Object -Skip $start
        foreach ($pattern in $evidence[$project]) {
            $hit = $guest | Select-String -Pattern $pattern | Select-Object -First 1
            if (!$hit) { throw "$project did not report $pattern" }
            Write-Host "Guest $pass $($hit.Matches[0].Value)"
        }
    }
}
