#requires -Version 7.3
# Run after building the SDK. Check the actual ARM inputs to the final link,
# including optional ICU, rather than relying on the linker's first warning.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$root = Split-Path $PSScriptRoot
. "$root/eng/arm.ps1"
$libs = @('vita-gc.a', 'full/vita-full.a', 'full/libcompression.a', 'full/libz.a',
          'full/libdotnetcrypto.a', 'full/libssl.a', 'full/libcrypto.a',
          'full/icu/libdotneticu.a', 'full/icu/libicuuc.a', 'full/icu/libicui18n.a')
foreach ($lib in $libs) {
    $attributes = Get-VitaToolOutput arm-vita-eabi-readelf '-A' "$root/artifacts/sdk/$lib"
    $tags = [regex]::Matches($attributes, 'Tag_ABI_enum_size:\s*([^\r\n]+)')
    if (!$tags.Count) { throw "No ARM enum attributes found in $lib" }
    foreach ($tag in $tags) {
        if ($tag.Groups[1].Value.Trim() -ne 'small') {
            throw "Incompatible enum ABI in $lib ($($tag.Value)). Rebuild the native libraries."
        }
    }
    Write-Host "PASS $lib ($($tags.Count) objects with enum attributes)"
}
# Check VitaSDK enum widths, structure offsets and bitfield bytes independently.
& "$PSScriptRoot/sdk-abi.ps1" -NativeOnly
