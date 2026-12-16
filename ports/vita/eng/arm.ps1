# Shared settings for the Vita bootstrap and ARM object tests.
$tools = Join-Path (Split-Path $PSScriptRoot) .tools
$env:VITASDK = "$tools/vitasdk"
$env:PATH = "$env:VITASDK/bin;$env:PATH"
$cpu = @('-mcpu=cortex-a9', '-mthumb', '-mfpu=neon', '-mfloat-abi=hard')

# Large CoreLib objects produce hundreds of thousands of listing lines. Read
# one stream per tool to avoid a PowerShell pipeline object per line.
function Get-VitaToolOutput([string]$Tool, [string]$Option, [string]$Object) {
    $info = [Diagnostics.ProcessStartInfo]::new((Get-Command $Tool -CommandType Application).Source)
    $info.ArgumentList.Add($Option)
    $info.ArgumentList.Add([IO.Path]::GetFullPath($Object, $pwd.Path))
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process = [Diagnostics.Process]::Start($info)
    try {
        $errors = $process.StandardError.ReadToEndAsync()
        $listing = $process.StandardOutput.ReadToEnd()
        $process.WaitForExit()
        $message = $errors.GetAwaiter().GetResult()
        if ($process.ExitCode -or $message -match 'Error:') { throw "$Tool $Object failed $message" }
        return $listing
    } finally { $process.Dispose() }
}

function Assert-VitaInstructions([string]$Object) {
    # objdump spends most of its time looking up managed symbol names. Keep
    # ARM/Thumb/data mapping symbols so instruction boundaries are unchanged.
    # Use the original object for attribute and relocation checks and linking.
    $scan = [IO.Path]::GetTempFileName()
    try {
        arm-vita-eabi-objcopy --strip-all --wildcard --keep-symbol='$[tad]*' $Object $scan
        if ($LASTEXITCODE) { throw "Cannot prepare instruction check for $Object" }
        $listing = Get-VitaToolOutput arm-vita-eabi-objdump '-d' $scan
    } finally { Remove-Item -LiteralPath $scan -Force }
    if (!$listing.Contains('Disassembly of section')) { throw "Cannot disassemble $Object" }
    if ($listing -match '\s[su]div(?:[a-z]{2})?(?:\.w)?\s') { throw "Hardware integer divide in $Object $($Matches[0])" }
}

function Assert-VitaObject([string]$Object) {
    Assert-VitaInstructions $Object
    $attributes = Get-VitaToolOutput arm-vita-eabi-readelf '-A' $Object
    foreach ($expected in 'Tag_CPU_arch: v7','Thumb-2','VFPv3','NEONv1','Tag_ABI_VFP_args: VFP registers') {
        if (!$attributes.Contains($expected)) { throw "Wrong target attributes in $Object $attributes" }
    }
    $relocs = Get-VitaToolOutput arm-vita-eabi-readelf '-rW' $Object
    if ($relocs -match 'R_ARM_THM_MOV[WT]_PREL') { throw "VitaSDK cannot import PREL MOVW/MOVT in $Object" }
}
