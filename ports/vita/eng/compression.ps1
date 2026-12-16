#requires -Version 7.3
param([ValidateRange(1,32)][int]$Jobs = 5)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/arm.ps1"
$root = Split-Path $PSScriptRoot
$build = "$root/artifacts/compression"
$dest = "$root/artifacts/sdk/full"
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$vs = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
$cmake = "$vs/Common7/IDE/CommonExtensions/Microsoft/CMake"
$env:PATH = "$cmake/CMake/bin;$cmake/Ninja;$env:PATH"
$flags = ($cpu -join ' ') + ' -ffunction-sections -fdata-sections -fno-short-enums'
cmake -S "$PSScriptRoot/compression" -B $build -G Ninja -DCMAKE_BUILD_TYPE=Release `
    "-DCMAKE_TOOLCHAIN_FILE=$env:VITASDK/share/vita.toolchain.cmake" "-DCMAKE_C_FLAGS=$flags" `
    -DCMAKE_TRY_COMPILE_TARGET_TYPE=STATIC_LIBRARY
cmake --build $build --target compression --parallel $Jobs
Copy-Item "$build/libcompression.a","$build/zlib-ng/libz.a" -Destination $dest -Force
