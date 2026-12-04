cmake_minimum_required(VERSION 3.16)

set(LINKS_PLATFORM_TESTS ON CACHE BOOL "Whether to compile tests")
set(LINKS_PLATFORM_BENCHMARKS ON CACHE BOOL "Whether to compile benchmarks")
set(LINKS_PLATFORM_EXTRA_FLAGS "" CACHE STRING "Extra compiler flags")
set(LINKS_PLATFORM_SANITIZERS "" CACHE STRING "Sanitizers for the tests, e.g. address;undefined")
set(LINKS_PLATFORM_COVERAGE OFF CACHE BOOL "Whether to instrument the tests for gcov line coverage")
set(LINKS_PLATFORM_TREE_VALIDATION OFF CACHE BOOL "Whether the trees validate themselves after every attach and detach (ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION)")

set(CONAN_DISABLE_CHECK_COMPILER TRUE)

project(Platform.Collections.Methods CXX)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/bin)

# The build script also passes this configuration to cmake --build and CTest.
# Check it against the generator's configurations when MSBuild or Ninja
# Multi-Config selects the configuration at build time.
get_property(is_multi_config GLOBAL PROPERTY GENERATOR_IS_MULTI_CONFIG)
if(is_multi_config AND NOT "${CMAKE_BUILD_TYPE}" STREQUAL "" AND
   NOT "${CMAKE_BUILD_TYPE}" IN_LIST CMAKE_CONFIGURATION_TYPES)
    message(FATAL_ERROR "Configuration '${CMAKE_BUILD_TYPE}' is unavailable: ${CMAKE_CONFIGURATION_TYPES}")
endif()

include(FetchContent)

add_library(${PROJECT_NAME}.Library INTERFACE)
target_include_directories(${PROJECT_NAME}.Library INTERFACE ${PROJECT_NAME})
target_compile_features(${PROJECT_NAME}.Library INTERFACE cxx_std_20)

# The headers need Platform.Interfaces (Polymorph.h). Conan provides it when its toolchain is used;
# otherwise the headers of the same release (cpp_0.3.41) are fetched from GitHub by commit.
find_package(Platform.Interfaces QUIET)
if(NOT TARGET Platform.Interfaces::Platform.Interfaces)
    FetchContent_Declare(PlatformInterfaces
        GIT_REPOSITORY https://github.com/linksplatform/Interfaces.git
        GIT_TAG 6b48e959bf25b5574fe2ee30afcccd8d7261403a # cpp_0.3.41
        # Only the headers are used, so the Interfaces CMake project (and its tests) is not added.
        SOURCE_SUBDIR headers-only)
    FetchContent_MakeAvailable(PlatformInterfaces)
    add_library(Platform.Interfaces INTERFACE)
    target_include_directories(Platform.Interfaces INTERFACE ${platforminterfaces_SOURCE_DIR}/cpp/Platform.Interfaces)
    add_library(Platform.Interfaces::Platform.Interfaces ALIAS Platform.Interfaces)
endif()
target_link_libraries(${PROJECT_NAME}.Library INTERFACE Platform.Interfaces::Platform.Interfaces)

# Applies the options of this file to a test or benchmark executable.
function(links_platform_configure target)
    set_target_properties(${target} PROPERTIES CXX_STANDARD 20 CXX_STANDARD_REQUIRED ON)
    target_link_libraries(${target} PRIVATE ${PROJECT_NAME}.Library)
    if(LINKS_PLATFORM_EXTRA_FLAGS)
        separate_arguments(extra_flags NATIVE_COMMAND "${LINKS_PLATFORM_EXTRA_FLAGS}")
        target_compile_options(${target} PRIVATE ${extra_flags})
    endif()
    if(LINKS_PLATFORM_TREE_VALIDATION)
        target_compile_definitions(${target} PRIVATE ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION=1)
    endif()
    if(MSVC)
        target_compile_options(${target} PRIVATE /W3 /bigobj /permissive-)
    else()
        target_compile_options(${target} PRIVATE -Wall -Wextra)
    endif()
endfunction()

if(${LINKS_PLATFORM_TESTS})
    find_package(GTest QUIET)
    if(NOT TARGET GTest::gtest_main)
        # Platforms without a GTest package (Windows, macOS without Homebrew's googletest) build it from source.
        set(INSTALL_GTEST OFF CACHE BOOL "" FORCE)
        set(gtest_force_shared_crt ON CACHE BOOL "" FORCE)
        FetchContent_Declare(googletest
            GIT_REPOSITORY https://github.com/google/googletest.git
            GIT_TAG b514bdc898e2951020cbdca1304b75f5950d1f59 # v1.15.2
            GIT_SHALLOW FALSE)
        FetchContent_MakeAvailable(googletest)
    endif()
    enable_testing()
    add_executable(${PROJECT_NAME}.Tests ${PROJECT_NAME}.Tests/AllTests.cpp)
    links_platform_configure(${PROJECT_NAME}.Tests)
    target_link_libraries(${PROJECT_NAME}.Tests PRIVATE GTest::gtest_main)
    if(LINKS_PLATFORM_SANITIZERS)
        list(JOIN LINKS_PLATFORM_SANITIZERS "," sanitizers)
        target_compile_options(${PROJECT_NAME}.Tests PRIVATE -fsanitize=${sanitizers} -fno-sanitize-recover=all -fno-omit-frame-pointer)
        target_link_options(${PROJECT_NAME}.Tests PRIVATE -fsanitize=${sanitizers})
    endif()
    if(LINKS_PLATFORM_COVERAGE)
        target_compile_options(${PROJECT_NAME}.Tests PRIVATE --coverage -O0 -fno-inline -fno-elide-constructors)
        target_link_options(${PROJECT_NAME}.Tests PRIVATE --coverage)
    endif()
    add_test(NAME ${PROJECT_NAME}.Tests COMMAND ${PROJECT_NAME}.Tests)
endif()

if(${LINKS_PLATFORM_BENCHMARKS})
    find_package(benchmark QUIET)
    if(NOT TARGET benchmark::benchmark)
        set(BENCHMARK_ENABLE_TESTING OFF CACHE BOOL "" FORCE)
        set(BENCHMARK_ENABLE_GTEST_TESTS OFF CACHE BOOL "" FORCE)
        set(BENCHMARK_ENABLE_INSTALL OFF CACHE BOOL "" FORCE)
        FetchContent_Declare(benchmark
            GIT_REPOSITORY https://github.com/google/benchmark.git
            GIT_TAG c58e6d0710581e3a08d65c349664128a8d9a2461 # v1.9.1
            GIT_SHALLOW FALSE)
        FetchContent_MakeAvailable(benchmark)
    endif()
    add_executable(${PROJECT_NAME}.Benchmarks ${PROJECT_NAME}.Benchmarks/AllBenchmarks.cpp)
    links_platform_configure(${PROJECT_NAME}.Benchmarks)
    target_link_libraries(${PROJECT_NAME}.Benchmarks PRIVATE benchmark::benchmark)
endif()
