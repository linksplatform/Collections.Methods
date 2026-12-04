#!/usr/bin/env node

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { readFileSync } from "node:fs";
import test from "node:test";
import { getJobs } from "./workflow-jobs.mjs";

const read = (path) => readFileSync(new URL(path, import.meta.url), "utf8");
const testWorkflow = read("../workflows/cpp-test.yml");
const deployWorkflow = read("../workflows/deploy-cpp.yml");
const benchmarksWorkflow = read("../workflows/benchmarks.yml");
const buildScript = read("../../cpp/build-and-test.sh");
const cmake = read("../../cpp/CMakeLists.txt");
const testJobs = getJobs(testWorkflow);
const deployJobs = getJobs(deployWorkflow);

test("the required C++ status rejects a failure of the current GCC job", () => {
  const job = testJobs.get("pipelineStatus");
  assert.match(job, /needs: \[plan, test, latest-gcc, coverage, pack\]/);
  assert.match(job, /LATEST_GCC: \$\{\{ needs\.latest-gcc\.result \}\}/);
  const script = job.split("run: |\n")[1].replace(/^ {10}/gm, "");
  for (const result of ["success", "failure", "cancelled", "skipped"]) {
    const execution = spawnSync("bash", ["-c", script], {
      env: { ...process.env, PLAN: "success", SELECTED: "true", TEST: "success", LATEST_GCC: result, COVERAGE: "success", PACK: "success" },
      encoding: "utf8",
    });
    assert.equal(execution.status, result === "success" ? 0 : 1, execution.stdout);
  }
});

test("keeps the workflow names that README badges reference", () => {
  assert.match(testWorkflow, /^name: Test cpp$/m);
  assert.match(deployWorkflow, /^name: Deploy new cpp version$/m);
});

test("tests pull requests and merge groups and shares one C++ suite for main", () => {
  assert.match(testWorkflow, /pull_request:\n    branches: \[main\]/);
  assert.match(testWorkflow, /merge_group:\n    types: \[checks_requested\]/);
  assert.doesNotMatch(testWorkflow, /\n  push:|\n    paths:/);
  assert.match(deployWorkflow, /push:\n    branches: \[main\]/);
  assert.match(deployJobs.get("test"), /uses: \$\/\.github\/workflows\/cpp-test\.yml/);
  assert.match(testJobs.get("plan"), /uses: \$\/\.github\/actions\/ci-plan/);
});

test("runs the tests instead of only compiling them", () => {
  assert.match(testJobs.get("test"), /\n {10}cpp\/build-and-test\.sh\n/);
  assert.match(buildScript, /ctest .*--no-tests=error/);
});

test("tests every compiler that consumes the headers, with sanitizers and tree validation", () => {
  const job = testJobs.get("test");
  for (const os of ["ubuntu-26.04", "macos-26", "windows-2025-vs2026"]) {
    assert.match(job, new RegExp(`os: ${os}\\n`));
  }
  assert.match(job, /cxx: g\+\+/);
  assert.match(job, /cxx: clang\+\+/);
  assert.match(job, /sanitizers: address;undefined/);
  assert.match(job, /tree-validation: '1'/);
  assert.match(job, /fail-fast: false/);
  // Matrix jobs share a job-level group unless it names the matrix entry.
  assert.match(job, /group: .*\$\{\{ matrix\.name \}\}/);
  assert.match(cmake, /-fsanitize=\$\{sanitizers\}/);
  assert.match(cmake, /ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION=1/);
});

test("lets the build script decide what is built", () => {
  assert.doesNotMatch(cmake, /CMAKE_CXX_FLAGS.*-march/);
  assert.match(buildScript, /-DLINKS_PLATFORM_TESTS=ON/);
  assert.match(buildScript, /-DLINKS_PLATFORM_TREE_VALIDATION=/);
  assert.match(buildScript, /-DLINKS_PLATFORM_COVERAGE=/);
  assert.match(buildScript, /cmake --build .*--config "\$build_type"/);
  assert.match(buildScript, /ctest .*--build-config "\$build_type"/);
});

test("requires every line of the headers to be covered by the tests", () => {
  const job = testJobs.get("coverage");
  assert.match(job, /COVERAGE: '1'/);
  assert.match(job, /gcovr /);
  assert.match(job, /--filter '\.\*\/Platform\\\.Collections\\\.Methods\/\.\*'/);
  assert.match(job, /--fail-under-line 100/);
});

test("packs with dotnet and verifies the package on every run", () => {
  const job = testJobs.get("pack");
  assert.match(job, /pack-cpp-nuget\.mjs "\$RUNNER_TEMP\/cpp-nuget"/);
  assert.match(job, /check-cpp-nuget-package\.sh "\$PACKAGE_PATH"/);
  assert.match(job, /check-cpp-nuget-package\.test\.mjs/);
  assert.match(job, /name: cpp-nuget-package/);
  assert.match(job, /if-no-files-found: error/);
});

test("deploys only what the local test workflow built and tested", () => {
  assert.match(deployJobs.get("test"), /uses: \$\/\.github\/workflows\/cpp-test\.yml/);
  assert.match(deployJobs.get("releasePreflight"), /needs: plan/);
  assert.match(deployJobs.get("releasePreflight"), /preflight-nuget-release\.mjs check-version/);
  assert.match(deployJobs.get("releasePreflight"), /NUSPEC: .*TemplateLibrary\.nuspec/);
  assert.match(deployJobs.get("releasePreflight"), /NUGET_OIDC_KEY: .*steps\.nuget-login\.outputs\.NUGET_API_KEY/);
  assert.match(deployJobs.get("pushToNuget"), /needs: \[test, releasePreflight\]/);
  assert.match(deployJobs.get("pushToNuget"), /push-nuget-package\.sh "\$RUNNER_TEMP\/cpp-nuget"\/\*\.nupkg/);
});

test("supports trusted publishing with the API key as a fallback", () => {
  const job = deployJobs.get("pushToNuget");
  assert.match(job, /\n      id-token: write/);
  assert.match(job, /uses: NuGet\/login@[0-9a-f]{40} # v\d/);
  assert.match(job, /NUGET_TOKEN: \$\{\{ secrets\.NUGET_TOKEN \}\}/);
  assert.match(job, /wait-for-package/);
});

test("creates the GitHub release only after the NuGet push succeeded", () => {
  const job = deployJobs.get("publishRelease");
  assert.match(job, /needs: \[test, pushToNuget\]/);
  assert.doesNotMatch(job, /\n    if:/);
  assert.match(job, /gh release create "\$tag" "\$archive"/);
});

test("runs the benchmarks only on request, but keeps them compiling on every change", () => {
  const triggers = benchmarksWorkflow.slice(benchmarksWorkflow.indexOf("\non:\n"), benchmarksWorkflow.indexOf("\npermissions:"));
  assert.match(triggers, /\n {2}workflow_dispatch:/);
  assert.doesNotMatch(triggers, /\n {2}(?:push|pull_request|pull_request_target|schedule):/);
  assert.match(getJobs(benchmarksWorkflow).get("cpp"), /BENCHMARKS: '1'/);
  assert.match(testJobs.get("test"), /benchmarks: '1'/);
});

test("proves on gcc and clang that the static methods make no virtual calls", () => {
  const job = testJobs.get("test");
  assert.equal(job.match(/dispatch-check: '1'/g)?.length, 2);
  assert.match(job, /if: \$\{\{ matrix\.dispatch-check == '1' \}\}/);
  assert.match(job, /run: CXX="\$MATRIX_CXX" cpp\/check-dispatch\.sh build/);
});

test("reports a run of one language, whose artifact a pattern would extract without its directory", () => {
  const job = getJobs(benchmarksWorkflow).get("report");
  assert.doesNotMatch(job, /pattern:/);
  for (const language of ["csharp", "cpp"]) {
    assert.match(
      job,
      new RegExp(
        `if: \\$\\{\\{ needs\\.${language}\\.result == 'success' \\}\\}\\n.*download-artifact@[0-9a-f]{40} # v8\\n.*with:\\n.*name: ${language}-benchmarks\\n.*path: \\$\\{\\{ runner\\.temp \\}\\}/results/${language}-benchmarks\\n`,
      ),
    );
  }
});
