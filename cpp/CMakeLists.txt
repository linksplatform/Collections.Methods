cmake_minimum_required(VERSION 4.5)

set(LINKS_PLATFORM_TESTS ON CACHE BOOL "Whether to compile tests")
set(LINKS_PLATFORM_BENCHMARKS ON CACHE BOOL "Whether to compile benchmarks")
set(LINKS_PLATFORM_EXTRA_FLAGS "" CACHE STRING "Extra compiler flags")
set(LINKS_PLATFORM_SANITIZERS "" CACHE STRING "Sanitizers for the tests, e.g. address;undefined")
set(LINKS_PLATFORM_COVERAGE OFF CACHE BOOL "Whether to instrument the tests for gcov line coverage")
set(LINKS_PLATFORM_TREE_VALIDATION OFF CACHE BOOL "Whether the trees validate themselves after every attach and detach (ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION)")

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
# otherwise the headers of the current source release (cpp_0.4.1) are fetched from GitHub by commit.
find_package(Platform.Interfaces 0.3.41 QUIET)
if(NOT TARGET Platform.Interfaces::Platform.Interfaces)
    FetchContent_Declare(PlatformInterfaces
        GIT_REPOSITORY https://github.com/linksplatform/Interfaces.git
        GIT_TAG 3dfbee614c1276425f216d032580c052d94da4e8 # cpp_0.4.1
        GIT_SUBMODULES ""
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
    find_package(GTest 1.18.0 QUIET)
    if(NOT TARGET GTest::gtest_main)
        # Platforms without a GTest package (Windows, macOS without Homebrew's googletest) build it from source.
        set(INSTALL_GTEST OFF CACHE BOOL "" FORCE)
        set(gtest_force_shared_crt ON CACHE BOOL "" FORCE)
        FetchContent_Declare(googletest
            GIT_REPOSITORY https://github.com/google/googletest.git
            GIT_TAG 063de7e9578f82b369302001269680b4b1553359 # v1.18.0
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
    set_tests_properties(${PROJECT_NAME}.Tests PROPERTIES TIMEOUT 900)
endif()

if(${LINKS_PLATFORM_BENCHMARKS})
    find_package(benchmark 1.10.0 QUIET)
    if(NOT TARGET benchmark::benchmark)
        set(BENCHMARK_ENABLE_TESTING OFF CACHE BOOL "" FORCE)
        set(BENCHMARK_ENABLE_GTEST_TESTS OFF CACHE BOOL "" FORCE)
        set(BENCHMARK_ENABLE_INSTALL OFF CACHE BOOL "" FORCE)
        FetchContent_Declare(benchmark
            GIT_REPOSITORY https://github.com/google/benchmark.git
            GIT_TAG f2bc56f35f4f2c9921496d19e25f558e69d1eff7 # v1.10.0
            GIT_SHALLOW FALSE)
        FetchContent_MakeAvailable(benchmark)
    endif()
    add_executable(${PROJECT_NAME}.Benchmarks ${PROJECT_NAME}.Benchmarks/AllBenchmarks.cpp)
    links_platform_configure(${PROJECT_NAME}.Benchmarks)
    target_link_libraries(${PROJECT_NAME}.Benchmarks PRIVATE benchmark::benchmark)
endif()
