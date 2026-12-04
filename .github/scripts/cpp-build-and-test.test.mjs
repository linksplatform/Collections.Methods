#!/usr/bin/env node

// Runs cpp/build-and-test.sh against stub cmake and ctest commands that log
// their arguments, so the options CI passes through the environment are
// checked without building anything.

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { chmodSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";
import { fileURLToPath } from "node:url";

const script = fileURLToPath(new URL("../../cpp/build-and-test.sh", import.meta.url));

const runWithStubs = (environment = {}, failing = "") => {
  const bin = mkdtempSync(join(tmpdir(), "cmake-stub-"));
  try {
    for (const tool of ["cmake", "ctest"]) {
      writeFileSync(
        join(bin, tool),
        [
          "#!/usr/bin/env bash",
          `printf '${tool}' >> "${join(bin, "calls")}"`,
          `printf ' [%s]' "$@" >> "${join(bin, "calls")}"`,
          `echo >> "${join(bin, "calls")}"`,
          tool === failing ? "exit 7" : "exit 0",
          "",
        ].join("\n"),
      );
      chmodSync(join(bin, tool), 0o755);
    }
    const result = spawnSync("bash", [script], {
      encoding: "utf8",
      env: {
        ...process.env,
        PATH: `${bin}:${process.env.PATH}`,
        VERBOSE: "",
        RUNNER_DEBUG: "",
        BUILD_TYPE: "",
        SANITIZERS: "",
        TREE_VALIDATION: "",
        COVERAGE: "",
        BENCHMARKS: "",
        CMAKE_ARGS: "",
        ...environment,
      },
    });
    let calls = [];
    try {
      calls = readFileSync(join(bin, "calls"), "utf8").trim().split("\n");
    } catch {
      // No tool was called.
    }
    return { ...result, calls };
  } finally {
    rmSync(bin, { recursive: true, force: true });
  }
};

test("configures, builds and runs the tests, failing when no test ran", () => {
  const { status, calls } = runWithStubs();
  assert.equal(status, 0);
  assert.equal(calls.length, 3);
  assert.match(calls[0], /^cmake \[-S\] \[\.\] \[-B\] \[build\] \[-DCMAKE_BUILD_TYPE=Release\] \[-DLINKS_PLATFORM_TESTS=ON\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_BENCHMARKS=OFF\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_TREE_VALIDATION=OFF\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_COVERAGE=OFF\]/);
  assert.equal(calls[1], "cmake [--build] [build] [--config] [Release] [--parallel] [2]");
  assert.match(calls[2], /^ctest .*\[--build-config\] \[Release\].*\[--no-tests=error\]/);
});

test("passes the CI options through to CMake", () => {
  const { status, calls } = runWithStubs({
    BUILD_TYPE: "Debug",
    SANITIZERS: "address;undefined",
    TREE_VALIDATION: "1",
    COVERAGE: "1",
    BENCHMARKS: "1",
    CMAKE_ARGS: "-DA=1 -DB=2",
  });
  assert.equal(status, 0);
  assert.match(calls[0], /\[-DCMAKE_BUILD_TYPE=Debug\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_SANITIZERS=address;undefined\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_TREE_VALIDATION=ON\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_COVERAGE=ON\]/);
  assert.match(calls[0], /\[-DLINKS_PLATFORM_BENCHMARKS=ON\] .*\[-DA=1\] \[-DB=2\]$/);
  assert.match(calls[2], /\[--build-config\] \[Debug\]/);
});

test("stops at the first failing step", () => {
  const configure = runWithStubs({}, "cmake");
  assert.equal(configure.status, 7);
  assert.equal(configure.calls.length, 1);
  const tests = runWithStubs({}, "ctest");
  assert.equal(tests.status, 7);
  assert.equal(tests.calls.length, 3);
});
