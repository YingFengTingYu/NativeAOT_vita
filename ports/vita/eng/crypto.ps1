#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$root = Split-Path $PSScriptRoot
$repo = [IO.Path]::GetFullPath("$root/../..")
$native = "$repo/src/native"
$src = "$native/libs/System.Security.Cryptography.Native"
$build = "$root/artifacts/netpkgs"
$dest = "$root/artifacts/sdk/full"
$package = 'openssl-1.1.1-1.1.1.r24282.g0a851f7-2-vita.pkg.tar.xz'
$url = 'https://github.com/vitasdk/vitasdk-autobuild/releases/download/packages-snapshot-20261216.93.1'
$sha = '83641d20bdba3d4dd5d33b50dc560dcf35a47dd9cff7031bc745305acd2f62c0'
New-Item -ItemType Directory -Force "$build/ssl","$build/obj" | Out-Null
if (!(Test-Path "$build/$package") -or (Get-FileHash "$build/$package").Hash -ne $sha) {
    curl.exe -fsSL --retry 3 "$url/$package" -o "$build/$package.partial"
    if ((Get-FileHash "$build/$package.partial").Hash -ne $sha) { throw 'Invalid VitaSDK crypto package' }
    Move-Item -LiteralPath "$build/$package.partial" -Destination "$build/$package" -Force
}
tar.exe -xf "$build/$package" -C "$build/ssl"
$ssl = "$build/ssl/arm-vita-eabi"
$flags = @('-O2','-std=gnu17','-fno-short-enums','-ffunction-sections','-fdata-sections','-DNDEBUG',
    '-DTARGET_UNIX','-DTARGET_VITA','-DOPENSSL_API_COMPAT=0x10100000L',"-I$ssl/include","-I$native/libs/System.Native/vita",
    "-I$src","-I$native/libs/Common","-I$native","-I$repo/src/coreclr/pal/inc/rt")
$cmake = Get-Content "$src/CMakeLists.txt" -Raw
$units = [regex]::Match($cmake, '(?s)set\(NATIVECRYPTO_SOURCES\s+([^)]+)\)').Groups[1].Value.Trim() -split '\s+'
if ($units.Count -lt 30) { throw 'Missing NativeAOT OpenSSL sources' }
$objects = foreach ($unit in $units) {
    $obj = "$build/obj/$unit.o"
    arm-vita-eabi-gcc @cpu @flags -c "$src/$unit" -o $obj
    $obj
}
arm-vita-eabi-ar rcs "$dest/libdotnetcrypto.a" @objects
Copy-Item "$ssl/lib/libssl.a","$ssl/lib/libcrypto.a" -Destination $dest -Force
