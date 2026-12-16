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

function Assert-VitaObject([string]$Object) {
    Assert-VitaInstructions $Object
    $attributes = arm-vita-eabi-readelf -A $Object 2>&1
    foreach ($expected in 'Tag_CPU_arch: v7','Thumb-2','VFPv3','NEONv1','Tag_ABI_VFP_args: VFP registers') {
        if ($LASTEXITCODE -or !($attributes -match $expected) -or ($attributes -match 'Error:')) {
            throw "Wrong target attributes in $Object $attributes"
        }
    }
    $relocs = arm-vita-eabi-readelf -rW $Object
    if ($relocs -match 'R_ARM_THM_MOV[WT]_PREL') { throw "VitaSDK cannot import PREL MOVW/MOVT in $Object" }
}
