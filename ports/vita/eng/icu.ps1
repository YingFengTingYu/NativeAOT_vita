#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$root = Split-Path $PSScriptRoot
$repo = [IO.Path]::GetFullPath("$root/../..")
$native = "$repo/src/native"
$src = "$native/libs/System.Globalization.Native"
$build = "$root/artifacts/netpkgs"
$dest = "$root/artifacts/sdk/full/icu"
$package = 'icu4c-73.2-1-vita.pkg.tar.xz'
$url = 'https://github.com/vitasdk/vitasdk-autobuild/releases/download/packages-snapshot-20261216.93.1'
$sha = '3558169c9670aeb48a169b464a9493f15df9ce43cf71e85b2abdbcc0c8a76c0f'
New-Item -ItemType Directory -Force $dest,"$build/icu","$build/icu-obj" | Out-Null
if (!(Test-Path "$build/$package") -or (Get-FileHash "$build/$package").Hash -ne $sha) {
    curl.exe -fsSL --retry 3 "$url/$package" -o "$build/$package.partial"
    if ((Get-FileHash "$build/$package.partial").Hash -ne $sha) { throw 'Invalid VitaSDK ICU package' }
    Move-Item -LiteralPath "$build/$package.partial" -Destination "$build/$package" -Force
}
tar.exe -xf "$build/$package" -C "$build/icu"
$icu = "$build/icu/arm-vita-eabi"
$obj = "$build/icu-obj"
# Use the upstream static shim's local build flavor for the versioned
# symbols in VitaSDK's ICU libraries. Generate config.h for ICU 73.
'#define HAVE_UDAT_STANDALONE_SHORTER_WEEKDAYS 1','#define HAVE_UCOL_CLONE 1' |
    Set-Content -LiteralPath "$obj/config.h" -Encoding ascii
$flags = @('-O2','-std=gnu17','-fshort-enums','-ffunction-sections','-fdata-sections','-DNDEBUG',
    '-DLOCAL_BUILD','-DSTATIC_ICU','-DU_STATIC_IMPLEMENTATION','-DTARGET_UNIX','-DTARGET_VITA',
    "-I$obj","-I$icu/include","-I$src","-I$native/libs/Common","-I$native","-I$repo/src/coreclr/pal/inc/rt")
$objects = foreach ($unit in 'idna','common','calendarData','casing','collation','locale','localeNumberData',
                                'localeStringData','normalization','icushim_static','timeZoneInfo') {
    arm-vita-eabi-gcc @cpu @flags -c "$src/pal_$unit.c" -o "$obj/$unit.o"
    "$obj/$unit.o"
}
arm-vita-eabi-ar rcs "$dest/libdotneticu.a" @objects
$sourceArchive = "$build/icu4c-73_2-src.tgz"
$sourceHash = '818a80712ed3caacd9b652305e01afc7fa167e6f2e94996da44b90c2ab604ce1'
if (!(Test-Path $sourceArchive) -or (Get-FileHash $sourceArchive).Hash -ne $sourceHash) {
    curl.exe -fsSL --retry 3 https://github.com/unicode-org/icu/releases/download/release-73-2/icu4c-73_2-src.tgz -o "$sourceArchive.partial"
    if ((Get-FileHash "$sourceArchive.partial").Hash -ne $sourceHash) { throw 'Invalid ICU sources' }
    Move-Item -LiteralPath "$sourceArchive.partial" -Destination $sourceArchive -Force
}
# The SDK libraries omit ubrk and usearch. Rebuild both libraries from
# the matching upstream release, keeping the SDK's precompiled data.
New-Item -ItemType Directory -Force "$build/icu-src" | Out-Null
tar.exe -xf $sourceArchive -C "$build/icu-src" 'icu/source/common' 'icu/source/i18n' 'icu/LICENSE'
$vswhere = "${env:ProgramFiles(x86)}/Microsoft Visual Studio/Installer/vswhere.exe"
$vs = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
$cmake = "$vs/Common7/IDE/CommonExtensions/Microsoft/CMake"
$env:PATH = "$cmake/CMake/bin;$cmake/Ninja;$env:PATH"
$source = "$build/icu-src/icu/source"
# Patch just the two condition waits in the pinned, freshly extracted ICU.
# Leave pthreads in other native libraries and invariant applications alone.
Copy-Item "$PSScriptRoot/icu/vita_wait.h" "$source/common/" -Force
foreach ($unit in @{ File='umutex'; Condition='initCondition' },
                  @{ File='unifiedcache'; Condition='gInProgressValueAddedCond' }) {
    $path = "$source/common/$($unit.File).cpp"
    $code = [IO.File]::ReadAllText($path)
    $wait = "$($unit.Condition)->wait(lock);"
    if ([regex]::Matches($code, [regex]::Escape($wait)).Count -ne 1) { throw "Unexpected ICU wait in $path" }
    $code = $code.Replace($wait, "vita_icu_wait(*$($unit.Condition), lock);")
    [IO.File]::WriteAllText($path, '#include "vita_wait.h"' + [char]10 + $code)
}
$nativeBuild = "$build/icu-build"
cmake -S "$PSScriptRoot/icu" -B $nativeBuild -G Ninja -DCMAKE_BUILD_TYPE=Release `
    "-DCMAKE_TOOLCHAIN_FILE=$env:VITASDK/share/vita.toolchain.cmake" "-DICU_SOURCE=$source" `
    "-DCMAKE_CXX_FLAGS=$($cpu -join ' ')" -DCMAKE_TRY_COMPILE_TARGET_TYPE=STATIC_LIBRARY
cmake --build $nativeBuild --parallel 6
Copy-Item "$nativeBuild/libicuuc.a","$nativeBuild/libicui18n.a","$build/icu-src/icu/LICENSE" -Destination $dest -Force
python "$PSScriptRoot/icu-data.py" "$icu/share/icu/73.2/icudt73l" "$obj/icudt73l.dat"
Push-Location $obj
try {
    @"
.section .rodata.icudt73_dat,"a",%progbits
.balign 16
.global icudt73_dat
.type icudt73_dat, %object
icudt73_dat:
.incbin "icudt73l.dat"
.size icudt73_dat, .-icudt73_dat
"@ | Set-Content -LiteralPath icudata.S -Encoding ascii
    arm-vita-eabi-gcc @cpu -c icudata.S -o icudata.o
    arm-vita-eabi-ar rcs "$dest/libicudata.a" icudata.o
} finally { Pop-Location }
