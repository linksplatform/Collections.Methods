import assert from "node:assert/strict";
import test from "node:test";
import { findings } from "./check-codeql-results.mjs";

test("a completed analysis with no findings is green", () => {
  assert.deepEqual(findings([{ runs: [{ results: [] }] }]), []);
});

test("a successful analyzer process still fails the quality gate when it finds an alert", () => {
  const result = {
    ruleId: "cs/useless-cast-to-self",
    locations: [{ physicalLocation: {
      artifactLocation: { uri: "csharp/TestExtensions.cs" },
      region: { startLine: 22 },
    } }],
  };
  assert.deepEqual(findings([{ runs: [{ results: [result] }] }]), [
    "csharp/TestExtensions.cs:22 cs/useless-cast-to-self",
  ]);
});

test("a missing or malformed report fails closed", () => {
  for (const reports of [[], [{}], [{ runs: [] }], [{ runs: [{}] }]]) {
    assert.throws(() => findings(reports), /complete SARIF report/);
  }
});
