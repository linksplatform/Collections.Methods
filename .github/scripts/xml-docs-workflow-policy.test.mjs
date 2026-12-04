#!/usr/bin/env node

/**
 * Policy tests for .github/workflows/xml-docs.yml, which checks the XML documentation of the
 * C# and C++ sources and builds, validates and publishes the C++ API documentation.
 *
 * Run with: node --test .github/scripts/xml-docs-workflow-policy.test.mjs
 */

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import test from "node:test";
import { getJobs } from "./workflow-jobs.mjs";

const workflow = readFileSync(new URL("../workflows/xml-docs.yml", import.meta.url), "utf8");
const jobs = getJobs(workflow);

test("checks the content and the coverage of the XML documentation", () => {
  const check = jobs.get("check");
  assert.match(check, /if: \$\{\{ needs\.plan\.outputs\.xmlDocs == 'true' \}\}/);
  assert.match(check, /node --test .*check-xml-docs\.test\.mjs .*doxygen-para-filter\.test\.mjs .*validate-cpp-docs\.test\.mjs .*publish-docs\.test\.mjs/);
  assert.match(check, /node \.github\/scripts\/check-xml-docs\.mjs\n/);
  assert.match(check, /sha256sum --check --strict/);
  assert.match(check, /check-doxygen-coverage\.sh/);
});

test("builds and validates the C++ API documentation before uploading it", () => {
  const check = jobs.get("check");
  const build = check.indexOf("build-cpp-docs.sh _site-cpp");
  const validate = check.indexOf("validate-cpp-docs.sh _site-cpp");
  const upload = check.indexOf("actions/upload-artifact@");
  assert.ok(build > check.indexOf("check-doxygen-coverage.sh"), "the site is built after the coverage check");
  assert.ok(build < validate && validate < upload, "the site is validated between its build and its upload");
  assert.match(check, /name: cpp-documentation\n *path: _site-cpp\n *if-no-files-found: error/);
});

test("publishes the C++ API documentation only from main, after the checks, through the gh-pages queue", () => {
  const deploy = jobs.get("deployCppDocumentation");
  assert.ok(deploy, "deployCppDocumentation job should exist");
  assert.match(deploy, /needs: \[plan, check\]/);
  assert.match(deploy, /if: \$\{\{ github\.event_name == 'push' && needs\.plan\.outputs\.xmlDocs == 'true' \}\}/);
  assert.match(deploy, /\n    concurrency:\n      group: gh-pages\n      queue: max\n/);
  assert.match(deploy, /\n    permissions:\n      actions: read\n      contents: write\n/);
  assert.match(deploy, /fetch-depth: 0/);
  assert.match(deploy, /GITHUB_SHA=refs\/remotes\/origin\/main node \.github\/scripts\/plan-ci\.mjs/);
  assert.match(deploy, /--name cpp-documentation --dir _site-cpp/);
  assert.match(deploy, /validate-cpp-docs\.sh _site-cpp/);
  assert.match(deploy, /publish-docs\.sh _site-cpp cpp/);
  for (const step of ["Download the verified", "Validate the downloaded", "Publish the C\\+\\+ API documentation to gh-pages"]) {
    assert.match(deploy, new RegExp(`name: ${step}[^\\n]*\\n *if: \\$\\{\\{ steps\\.publication\\.outputs\\.xmlDocs == 'false' \\}\\}`));
  }
  for (const [name, job] of jobs) {
    if (name !== "deployCppDocumentation") {
      assert.doesNotMatch(job, /contents: write/, `${name} must not write to the repository`);
    }
  }
});

test("keeps every main commit eligible for publication", () => {
  assert.match(workflow, /\nconcurrency:\n  group: \$\{\{ github\.workflow \}\}-\$\{\{ github\.ref == 'refs\/heads\/main' && github\.sha \|\| github\.ref \}\}\n/);
  assert.match(workflow, /cancel-in-progress: \$\{\{ github\.ref != 'refs\/heads\/main' \}\}/);
  assert.match(workflow, /\npermissions:\n  contents: read\n/);
});
