import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";

const workflow = readFileSync(new URL("../workflows/AutoMerge.yml", import.meta.url), "utf8");
const script = /        run: \|\n([\s\S]*)$/.exec(workflow)[1]
  .split("\n").map((line) => line.slice(10)).join("\n");

function run(t, mode, token = "test-token") {
  const directory = mkdtempSync(join(tmpdir(), "auto-merge-test-"));
  t.after(() => rmSync(directory, { recursive: true, force: true }));
  const calls = join(directory, "calls");
  writeFileSync(calls, "");
  writeFileSync(join(directory, "gh"), `#!/bin/bash
printf '%s\\n' "$*" >> "$GH_MOCK_CALLS"
case "$1" in
  api)
    case "$GH_MOCK_MODE" in
      unauthorized) echo 'gh: Bad credentials (HTTP 401)' >&2; exit 1 ;;
      unavailable) echo 'gh: Service Unavailable (HTTP 503)' >&2; exit 1 ;;
      disabled) echo false ;;
      enabled) echo true ;;
      *) exit 2 ;;
    esac ;;
  pr) exit 0 ;;
  *) exit 2 ;;
esac
`, { mode: 0o755 });
  const result = spawnSync("bash", ["-e", "-c", script], {
    encoding: "utf8",
    env: { ...process.env, PATH: `${directory}:${process.env.PATH}`,
      GH_TOKEN: token, GH_MOCK_MODE: mode, GH_MOCK_CALLS: calls,
      GITHUB_REPOSITORY: "example/repository", PR_URL: "https://github.com/example/repository/pull/1" },
  });
  assert.ifError(result.error);
  return { ...result, calls: readFileSync(calls, "utf8") };
}

for (const [mode, status] of [["unauthorized", "401"], ["unavailable", "503"]]) {
  test(`reports GitHub HTTP ${status} without claiming auto-merge is disabled`, (t) => {
    const result = run(t, mode);
    assert.notEqual(result.status, 0);
    assert.match(result.stderr, new RegExp(`HTTP ${status}`));
    assert.match(result.stdout, /Cannot read auto-merge settings/);
    assert.doesNotMatch(result.stdout, /Auto-merge is disabled/);
    assert.doesNotMatch(result.calls, /pr merge/);
  });
}

test("reports a disabled setting only after a successful settings request", (t) => {
  const result = run(t, "disabled");
  assert.notEqual(result.status, 0);
  assert.match(result.stdout, /Auto-merge is disabled/);
  assert.doesNotMatch(result.calls, /pr merge/);
});

test("enables auto-merge after successfully reading an enabled setting", (t) => {
  const result = run(t, "enabled");
  assert.equal(result.status, 0, result.stderr);
  assert.match(result.calls, /pr merge --auto --merge https:\/\/github.com\/example\/repository\/pull\/1/);
});

test("reports a missing Dependabot secret before calling GitHub", (t) => {
  const result = run(t, "enabled", "");
  assert.notEqual(result.status, 0);
  assert.match(result.stdout, /Auto-merge token missing/);
  assert.equal(result.calls, "");
});
