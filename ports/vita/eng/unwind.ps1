#requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. "$PSScriptRoot/runtime-config.ps1"
$llvm = "$repo/src/native/external/llvm-libunwind"
$uflags = @("-I$llvm/include","-I$llvm/src",'-D_LIBUNWIND_IS_BAREMETAL','-D_LIBUNWIND_IS_NATIVE_ONLY',
    '-D_LIBUNWIND_HAS_NO_THREADS','-D_LIBUNWIND_NO_HEAP','-D_LIBUNWIND_DISABLE_VISIBILITY_ANNOTATIONS',
    '-D_LIBUNWIND_DISABLE_ZERO_COST_APIS=1')
foreach ($unit in 'UnixNativeCodeManager','UnwindHelpers') {
    arm-vita-eabi-g++ @cpu @defines @includes @cxx @uflags -c "$runtime/unix/$unit.cpp" -o "$build/$unit.o"
}
$objects = foreach ($unit in 'Unwind-EHABI.cpp','libunwind.cpp','UnwindRegistersSave.S','UnwindRegistersRestore.S') {
    $obj = "$build/$unit.o"
    if ($unit.EndsWith('cpp')) {
        arm-vita-eabi-g++ @cpu @defines @includes @cxx @uflags -c "$llvm/src/$unit" -o $obj
    } else {
        arm-vita-eabi-gcc @cpu @uflags -c "$llvm/src/$unit" -o $obj
    }
    $obj
}
# Resolve bundled LLVM EHABI references together, then hide LLVM definitions
# to avoid colliding with VitaSDK's libgcc exception handling symbols.
$symbols = foreach ($obj in $objects) {
    arm-vita-eabi-nm --extern-only --defined-only --format=just-symbols $obj
}
$symbols | Sort-Object -CaseSensitive -Unique | Set-Content "$build/unwind-symbols.txt" -Encoding ascii
arm-vita-eabi-ld -r -z noexecstack "$build/UnixNativeCodeManager.o" "$build/UnwindHelpers.o" @objects -o "$build/unwind.o"
arm-vita-eabi-objcopy "--localize-symbols=$build/unwind-symbols.txt" "$build/unwind.o"
Assert-VitaObject "$build/unwind.o"
