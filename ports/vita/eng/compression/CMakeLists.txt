cmake_minimum_required(VERSION 3.20)
project(VitaCompression C)
get_filename_component(native "${CMAKE_CURRENT_SOURCE_DIR}/../../../../src/native" ABSOLUTE)
set(external "${native}/external")
set(BUILD_SHARED_LIBS OFF CACHE BOOL "" FORCE)
set(ZLIB_COMPAT ON CACHE BOOL "" FORCE)
set(ZLIB_ENABLE_TESTS OFF CACHE BOOL "" FORCE)
set(ZLIBNG_ENABLE_TESTS OFF CACHE BOOL "" FORCE)
set(WITH_OPTIM OFF CACHE BOOL "" FORCE)
set(WITH_RUNTIME_CPU_DETECTION OFF CACHE BOOL "" FORCE)
set(SKIP_INSTALL_ALL ON)
add_subdirectory("${external}/zlib-ng" zlib-ng EXCLUDE_FROM_ALL)

file(GLOB codecs CONFIGURE_DEPENDS
    "${external}/brotli/c/common/*.c"
    "${external}/brotli/c/enc/*.c"
    "${external}/brotli/c/dec/*.c"
    "${external}/zstd/lib/common/*.c"
    "${external}/zstd/lib/compress/*.c"
    "${external}/zstd/lib/decompress/*.c"
    "${external}/zstd/lib/dictBuilder/*.c")
add_library(compression STATIC "${native}/libs/System.IO.Compression.Native/pal_zlib.c" ${codecs})
target_compile_definitions(compression PRIVATE BROTLI_BUILD_PORTABLE ZSTD_DISABLE_ASM ZSTD_LEGACY_SUPPORT=0)
target_include_directories(compression PRIVATE "${external}/brotli/c/include"
    "${external}/zstd/lib" "${native}" "${native}/libs/Common" "${native}/libs/System.Native/vita")
target_link_libraries(compression PRIVATE zlib)
