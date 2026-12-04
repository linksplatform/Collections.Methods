#!/usr/bin/env node

import assert from "node:assert/strict";
import test from "node:test";
import { evaluatePipeline, run } from "./check-csharp-pipeline-status.mjs";

const results = (overrides = {}) =>
  Object.fromEntries(
    [
      "test",
      "coverage",
      "treeValidation",
      "releasePreflight",
      "pushNuGetPackageToGitHubPackageRegistry",
      "pushToNuget",
      "publishRelease",
      "findChangedCsFiles",
      "generatePdfWithCode",
      "buildDocumentation",
      "publishDocumentation",
      "deployDocumentation",
    ].map((name) => [name, { result: overrides[name] ?? "skipped" }]),
  );

test("accepts a pull request after validation and documentation builds pass", () => {
  const needs = results({
    test: "success",
    coverage: "success",
    treeValidation: "success",
    findChangedCsFiles: "success",
    generatePdfWithCode: "success",
    buildDocumentation: "success",
    publishDocumentation: "success",
  });
  assert.deepEqual(
    evaluatePipeline({ eventName: "pull_request", csharpChanged: true, documentationChanged: true, needs }),
    { passed: true, failures: [] },
  );
});

test("rejects a skipped documentation assembly on pull requests", () => {
  const needs = results({
    test: "success",
    coverage: "success",
    treeValidation: "success",
    findChangedCsFiles: "success",
    generatePdfWithCode: "success",
    buildDocumentation: "success",
  });
  assert.deepEqual(
    evaluatePipeline({ eventName: "pull_request", csharpChanged: true, documentationChanged: true, needs }),
    {
      passed: false,
      failures: ["publishDocumentation: required job finished with skipped"],
    },
  );
});

test("accepts expected documentation skips when no maintained input changed", () => {
  const needs = results({
    test: "success",
    coverage: "success",
    treeValidation: "success",
    releasePreflight: "success",
    pushNuGetPackageToGitHubPackageRegistry: "success",
    pushToNuget: "success",
    publishRelease: "success",
    findChangedCsFiles: "success",
  });
  assert.deepEqual(
    evaluatePipeline({ eventName: "push", csharpChanged: true, releaseExpected: true, documentationChanged: false, needs }),
    { passed: true, failures: [] },
  );
});

test("turns a failed publish and its skipped release into an explicit failure", () => {
  const needs = results({
    test: "success",
    coverage: "success",
    treeValidation: "success",
    releasePreflight: "success",
    pushNuGetPackageToGitHubPackageRegistry: "success",
    pushToNuget: "failure",
    publishRelease: "skipped",
    findChangedCsFiles: "success",
  });
  const result = evaluatePipeline({
    eventName: "push", csharpChanged: true, releaseExpected: true,
    documentationChanged: false,
    needs,
  });

  assert.equal(result.passed, false);
  assert.deepEqual(result.failures, [
    "pushToNuget: required job finished with failure",
    "publishRelease: required job finished with skipped",
  ]);
});

test("rejects a pull request whose coverage or tree validation failed", () => {
  const needs = results({
    test: "success",
    coverage: "failure",
    treeValidation: "skipped",
    findChangedCsFiles: "success",
  });
  const result = evaluatePipeline({
    eventName: "pull_request", csharpChanged: true,
    documentationChanged: false,
    needs,
  });

  assert.equal(result.passed, false);
  assert.deepEqual(result.failures, [
    "coverage: required job finished with failure",
    "treeValidation: required job finished with skipped",
  ]);
});

test("reports cancelled jobs instead of allowing a grey timeout", () => {
  const needs = results({
    test: "cancelled",
    findChangedCsFiles: "skipped",
  });
  const result = evaluatePipeline({
    eventName: "pull_request", csharpChanged: true,
    documentationChanged: false,
    needs,
  });

  assert.equal(result.passed, false);
  assert.match(result.failures.join("\n"), /test: required job finished with cancelled/);
});

test("allows unrelated changes to skip tests with a successful planner", () => {
  const needs = results({ findChangedCsFiles: "success" });
  assert.deepEqual(evaluatePipeline({ eventName: "pull_request", needs }), { passed: true, failures: [] });
});

test("rejects a successful planner that omitted a job selection", () => {
  assert.equal(run({
    CSHARP_CHANGED: "false",
    DOCUMENTATION_CHANGED: "false",
    NEEDS_JSON: JSON.stringify(results({ findChangedCsFiles: "success" })),
  }), 1);
});

test("rejects an unexpected PR publication", () => {
  const needs = results({ findChangedCsFiles: "success", deployDocumentation: "success" });
  const result = evaluatePipeline({ eventName: "pull_request", needs });
  assert.deepEqual(result.failures, ["deployDocumentation: expected a skip, job finished with success"]);
});
