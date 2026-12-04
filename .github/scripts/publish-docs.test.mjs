#!/usr/bin/env node

/**
 * Tests for the input checks of publish-docs.sh, which run before it clones or pushes gh-pages.
 *
 * Run with: node --test .github/scripts/publish-docs.test.mjs
 */

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";

const publisher = new URL("./publish-docs.sh", import.meta.url).pathname;
// An unreachable repository makes sure no test can clone or push anything.
const environment = { ...process.env, GITHUB_REPOSITORY: "example/unreachable", GITHUB_TOKEN: "unused", GIT_TERMINAL_PROMPT: "0" };

const publish = (files, ...arguments_) => {
  const site = mkdtempSync(join(tmpdir(), "publish-docs-"));
  try {
    for (const file of files) {
      writeFileSync(join(site, file), "generated content");
    }
    return spawnSync("bash", [publisher, site, ...arguments_], { encoding: "utf8", env: environment, timeout: 30_000 });
  } finally {
    rmSync(site, { recursive: true, force: true });
  }
};

test("requires the repository and the token", () => {
  const { status, stderr } = spawnSync("bash", [publisher, ".", "cpp"], {
    encoding: "utf8",
    env: { ...process.env, GITHUB_REPOSITORY: "", GITHUB_TOKEN: "" },
  });
  assert.equal(status, 1);
  assert.match(stderr, /GITHUB_REPOSITORY and GITHUB_TOKEN are required\./);
});

test("requires a csharp or cpp target", () => {
  assert.match(publish(["index.html"]).stderr, /Usage: publish-docs\.sh SITE_DIRECTORY csharp\|cpp/);
  const { status, stderr } = publish(["index.html"], "rust");
  assert.equal(status, 1);
  assert.match(stderr, /The documentation target must be csharp or cpp, not rust\./);
});

test("requires the files of each site before it touches gh-pages", () => {
  const csharp = publish(["index.html"], "csharp");
  assert.equal(csharp.status, 1);
  assert.match(csharp.stderr, /must contain index\.html Platform\.Collections\.Methods\.pdf\./);
  const cpp = publish(["index.html"], "cpp");
  assert.equal(cpp.status, 1);
  assert.match(cpp.stderr, /must contain index\.html annotated\.html\./);
  assert.doesNotMatch(cpp.stderr, /Cloning/);
});
