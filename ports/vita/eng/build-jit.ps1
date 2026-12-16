#requires -Version 7.3
param([ValidateRange(1,64)][int]$Jobs = 6)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$repo = [IO.Path]::GetFullPath("$PSScriptRoot/../../..")
$jit = "$repo/artifacts/obj/vita/jit"
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$vs = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (!$vs) { throw 'Install the Visual Studio C++ x64 build tools with CMake and Ninja.' }
Push-Location $repo
try { dotnet msbuild src/coreclr/runtime-prereqs.proj -t:GenerateRuntimeVersionFile -p:Configuration=Release } finally { Pop-Location }
Import-Module "$vs/Common7/Tools/Microsoft.VisualStudio.DevShell.dll"
Enter-VsDevShell -VsInstallPath $vs -SkipAutomaticLocation -DevCmdArguments '-arch=x64 -host_arch=x64'
$env:VSLANG = '1033'
cmake -S "$repo/src/coreclr" -B $jit -G Ninja -DCMAKE_BUILD_TYPE=Release -DCLR_CMAKE_HOST_ARCH=x64 `
    -DCLR_CMAKE_TARGET_ARCH=x64 -DCLR_CMAKE_TARGET_OS=windows -DCLI_CMAKE_FALLBACK_OS=win10
cmake --build $jit --parallel $Jobs --target clrjit_universal_arm_x64
