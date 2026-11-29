cmake_minimum_required(VERSION 3.16)

set(LINKS_PLATFORM_TESTS ON CACHE BOOL "Whether to compile tests")
set(LINKS_PLATFORM_BENCHMARKS ON CACHE BOOL "Whether to compile benchmarks")
set(LINKS_PLATFORM_EXTRA_FLAGS "" CACHE STRING "Extra compiler flags")

set(CONAN_DISABLE_CHECK_COMPILER TRUE)

project(Platform.Collections.Methods CXX)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/bin)

add_library(${PROJECT_NAME}.Library INTERFACE)
target_include_directories(${PROJECT_NAME}.Library INTERFACE ${PROJECT_NAME})
target_compile_features(${PROJECT_NAME}.Library INTERFACE cxx_std_20)

# The headers need Platform.Interfaces (Polymorph.h). Conan provides it when its toolchain is used;
# otherwise the headers of the same release (cpp_0.3.41) are fetched from GitHub by commit.
find_package(Platform.Interfaces QUIET)
if(NOT TARGET Platform.Interfaces::Platform.Interfaces)
    include(FetchContent)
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

if(${LINKS_PLATFORM_TESTS})
    find_package(GTest REQUIRED)
    enable_testing()
    add_executable(${PROJECT_NAME}.Tests ${PROJECT_NAME}.Tests/AllTests.cpp)
    set_target_properties(${PROJECT_NAME}.Tests PROPERTIES CXX_STANDARD 20)
    target_link_libraries(${PROJECT_NAME}.Tests PRIVATE GTest::gtest)
    target_link_libraries(${PROJECT_NAME}.Tests PRIVATE GTest::gtest_main)
    target_link_libraries(${PROJECT_NAME}.Tests PRIVATE ${PROJECT_NAME}.Library)
    add_test(NAME ${PROJECT_NAME}.Tests COMMAND ${PROJECT_NAME}.Tests)
endif()

if(${LINKS_PLATFORM_BENCHMARKS})
    find_package(benchmark REQUIRED)
    add_executable(${PROJECT_NAME}.Benchmarks ${PROJECT_NAME}.Benchmarks/AllBenchmarks.cpp)
    set_target_properties(${PROJECT_NAME}.Benchmarks PROPERTIES CXX_STANDARD 20)
    target_link_libraries(${PROJECT_NAME}.Benchmarks PRIVATE benchmark::benchmark)
    target_link_libraries(${PROJECT_NAME}.Benchmarks PRIVATE ${PROJECT_NAME}.Library)
endif()