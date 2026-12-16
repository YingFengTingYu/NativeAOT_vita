# Shared settings for the Vita bootstrap and ARM object tests.
$tools = Join-Path (Split-Path $PSScriptRoot) .tools
$env:VITASDK = "$tools/vitasdk"
$env:PATH = "$env:VITASDK/bin;$env:PATH"
$cpu = @('-mcpu=cortex-a9', '-mthumb', '-mfpu=neon', '-mfloat-abi=hard')

function Assert-VitaInstructions([string]$Object) {
    $listing = arm-vita-eabi-objdump -d $Object
    if ($LASTEXITCODE -or !($listing -match 'Disassembly of section')) {
        throw "Cannot disassemble $Object"
    }
    $bad = $listing -match '\s[su]div(?:[a-z]{2})?(?:\.w)?\s'
    if ($bad) { throw "Hardware integer divide in $Object $bad" }
}

function ConvertTo-VitaObject([string]$Object, [string]$Destination) {
    Assert-VitaInstructions $Object
    $attr = "$Destination.attributes"
    arm-vita-eabi-objcopy --dump-section ".ARM.attributes=$attr" $Object "$Destination.raw"
    # Fail closed on a different ILC writer or a softfp object. Preserve the
    # PCS, rounding, alignment and VFP register ABI. Tag_File includes its tag.
    $bytes = [IO.File]::ReadAllBytes($attr)
    if ([Convert]::ToHexString($bytes) -ne '413B000000616561626900013000000043322E3039000561726D3774646D69000602080109030E000F0110011102140115001703180119011C012200') {
        throw 'Unexpected ILC ARM attributes. Recheck the ABI before linking.'
    }
    # CPU name, v7-A, ARM, Thumb-2, VFPv3, NEONv1. See AAELF32 / addenda32.
    [byte[]]$target = $bytes[0..22] + [Text.Encoding]::ASCII.GetBytes("cortex-a9`0") +
        @(6,10, 7,65, 8,1, 9,2, 10,3, 12,1) + $bytes[38..59]
    $target[1] = $target.Length - 1
    $target[12] = $target.Length - 11
    [IO.File]::WriteAllBytes($attr, $target)
    arm-vita-eabi-objcopy --update-section ".ARM.attributes=$attr" --set-section-alignment .text.thunks=4 $Object $Destination
    $attributes = arm-vita-eabi-readelf -A $Destination 2>&1
    foreach ($expected in 'Tag_CPU_arch: v7','Thumb-2','VFPv3','NEONv1','Tag_ABI_VFP_args: VFP registers') {
        if ($LASTEXITCODE -or !($attributes -match $expected) -or ($attributes -match 'Error:')) {
            throw "Wrong target attributes in $Destination $attributes"
        }
    }
}
