#!/usr/bin/env bash
# Build the C++ tests with CMake, then run them through CTest. CI calls this
# script, so a passing build always means that the tests were executed (the
# shared linksplatform/Workflows job only compiled them, and only when a pull
# request description was edited).
#
# CMakeLists.txt uses installed Platform.Interfaces, GTest and benchmark
# packages when CMake finds them (e.g. through CMAKE_PREFIX_PATH or a Conan
# toolchain) and fetches pinned commits of them otherwise.
#
# Environment:
#   BUILD_DIR        build directory relative to cpp/ (default: build)
#   BUILD_TYPE       CMake build type (default: Release)
#   SANITIZERS       sanitizers for the tests, e.g. "address;undefined" (default: none)
#   TREE_VALIDATION  1 makes every tree check itself after each attach and detach
#   COVERAGE         1 instruments the tests for gcov line coverage
#   BENCHMARKS       1 also builds the benchmarks (default: 0)
#   CMAKE_ARGS       extra arguments for the CMake configure step
#   CC, CXX          compilers; CMake reads them
#   VERBOSE=1        or RUNNER_DEBUG=1 traces every command (off by default)
set -euo pipefail

if [ "${VERBOSE:-}" = 1 ] || [ "${RUNNER_DEBUG:-}" = 1 ]; then
  set -x
fi

cd "$(dirname "$0")"
build_dir="${BUILD_DIR:-build}"
build_type="${BUILD_TYPE:-Release}"
on_off() { if [ "${1:-}" = 1 ]; then echo ON; else echo OFF; fi; }

# shellcheck disable=SC2086 # CMAKE_ARGS is a list of arguments.
cmake -S . -B "$build_dir" \
  -DCMAKE_BUILD_TYPE="$build_type" \
  -DLINKS_PLATFORM_TESTS=ON \
  -DLINKS_PLATFORM_BENCHMARKS="$(on_off "${BENCHMARKS:-}")" \
  -DLINKS_PLATFORM_SANITIZERS="${SANITIZERS:-}" \
  -DLINKS_PLATFORM_TREE_VALIDATION="$(on_off "${TREE_VALIDATION:-}")" \
  -DLINKS_PLATFORM_COVERAGE="$(on_off "${COVERAGE:-}")" \
  ${CMAKE_ARGS:-}
# --config and -C select the build type of multi-config generators (MSVC).
cmake --build "$build_dir" --config "$build_type" --parallel "${CMAKE_BUILD_PARALLEL_LEVEL:-2}"
# --no-tests=error turns "nothing was run" into a failure instead of a pass.
ctest --test-dir "$build_dir" --build-config "$build_type" --output-on-failure --no-tests=error
