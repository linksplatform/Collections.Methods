#!/usr/bin/env node

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import test from "node:test";

const workflowPath = new URL("../workflows/codeql.yml", import.meta.url);
const workflow = readFileSync(workflowPath, "utf8");

test("uses current CodeQL language identifiers and build-free extraction", () => {
  assert.match(workflow, /language: \[ 'actions', 'c-cpp', 'csharp' \]/);
  assert.match(workflow, /build-mode: none/);
  assert.doesNotMatch(workflow, /language: \[ 'cpp'/);
  assert.doesNotMatch(workflow, /build-mode: manual/);
});

test("does not duplicate the repositories' language build pipelines", () => {
  assert.doesNotMatch(workflow, /apt-get/);
  assert.doesNotMatch(workflow, /dotnet (?:restore|build)/);
  assert.doesNotMatch(workflow, /cmake/);
});

test("uses action versions backed by the current Node runtime", () => {
  assert.match(workflow, /actions\/checkout@[0-9a-f]{40} # v7/);
  assert.match(workflow, /github\/codeql-action\/init@[0-9a-f]{40} # v4/);
  assert.match(workflow, /github\/codeql-action\/analyze@[0-9a-f]{40} # v4/);
  assert.doesNotMatch(workflow, /actions\/setup-dotnet@/);
});

test("pins the runner and disables persisted checkout credentials", () => {
  assert.match(workflow, /runs-on: ubuntu-24\.04/);
  assert.doesNotMatch(workflow, /runs-on: ubuntu-latest/);
  assert.match(workflow, /persist-credentials: false/);
});

test("prevents checkout's default-branch warning", () => {
  assert.match(workflow, /GIT_CONFIG_COUNT: '1'/);
  assert.match(workflow, /GIT_CONFIG_KEY_0: init\.defaultBranch/);
  assert.match(workflow, /GIT_CONFIG_VALUE_0: main/);
});

test("reviews dependency changes on pull requests", () => {
  assert.match(workflow, /actions\/dependency-review-action@[0-9a-f]{40} # v5/);
  assert.match(workflow, /fail-on-severity: high/);
});

test("turns off the C# feed check that warns about an empty feed set", () => {
  // github/codeql#22766: the check logs "No NuGet feeds are reachable" for an
  // empty set even when nuget.org is reachable.
  assert.match(workflow, /CODEQL_EXTRACTOR_CSHARP_BUILDLESS_NUGET_FEEDS_CHECK: 'false'/);
});

test("excludes only the queries that report the unity builds of the C++ tests and benchmarks", () => {
  assert.match(workflow, /config-file: \.\/\.github\/codeql\/codeql-config\.yml/);
  const config = readFileSync(new URL("../codeql/codeql-config.yml", import.meta.url), "utf8");
  const excluded = [...config.matchAll(/^\s+id: (\S+)$/gm)].map(([, id]) => id);
  assert.deepEqual(excluded, ["cpp/include-non-header", "cpp/unused-static-variable"]);
  assert.doesNotMatch(config, /paths-ignore|disable-default-queries/);
});
