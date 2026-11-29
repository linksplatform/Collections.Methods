#!/usr/bin/env node

import assert from "node:assert/strict";
import { mkdtempSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { spawnSync } from "node:child_process";
import test from "node:test";

const validator = new URL("./validate-csharp-docs.sh", import.meta.url).pathname;

const withSite = (files, check, contents = {}) => {
  const site = mkdtempSync(join(tmpdir(), "csharp-docs-"));
  try {
    for (const file of files) {
      const path = join(site, file);
      mkdirSync(join(path, ".."), { recursive: true });
      const content = file === "index.html"
        ? '<a href="Platform.Collections.Methods.Documentation.pdf">Documentation PDF</a>'
        : file.endsWith(".pdf") ? "%PDF-1.7\n" : "generated content";
      writeFileSync(path, contents[file] ?? content);
    }
    check(spawnSync("bash", [validator, site], { encoding: "utf8" }));
  } finally {
    rmSync(site, { recursive: true, force: true });
  }
};

const requiredFiles = [
  "index.html",
  "api/Platform.Collections.Methods.Lists.html",
  "api/Platform.Collections.Methods.Trees.html",
  "api/Platform.Collections.Methods.Trees.SizeBalancedTreeMethods-1.html",
  "api/Platform.Collections.Methods.Trees.RecursionlessSizeBalancedTreeMethods-1.html",
  "xrefmap.yml",
  "Platform.Collections.Methods.Documentation.pdf",
];

test("accepts a complete DocFX site", () => {
  withSite(requiredFiles, ({ status, stderr }) => {
    assert.equal(status, 0, stderr);
  });
});

for (const missingFile of requiredFiles) {
  test(`rejects a site missing ${missingFile}`, () => {
    withSite(requiredFiles.filter((file) => file !== missingFile), ({ status, stderr }) => {
      assert.notEqual(status, 0);
      assert.ok(stderr.includes(missingFile), stderr);
    });
  });
}

test("rejects an invalid documentation PDF", () => {
  withSite(requiredFiles, ({ status, stderr }) => {
    assert.notEqual(status, 0);
    assert.match(stderr, /Documentation PDF is invalid/);
  }, { "Platform.Collections.Methods.Documentation.pdf": "not a PDF" });
});

test("rejects a site with no documentation PDF link", () => {
  withSite(requiredFiles, ({ status, stderr }) => {
    assert.notEqual(status, 0);
    assert.match(stderr, /home page is missing its PDF link/);
  }, { "index.html": "generated content" });
});

// DocFX writes a page only for a namespace that has types and for each type
// (generic types get a -<arity> suffix), so a required page that names
// neither can never exist and would fail every documentation build.
test("requires only pages that DocFX generates for the library", () => {
  const library = new URL("../../csharp/Platform.Collections.Methods/", import.meta.url);
  const pages = new Set();
  for (const file of readdirSync(library, { recursive: true })) {
    if (!file.endsWith(".cs") || /(^|\/)(bin|obj)\//.test(file)) {
      continue;
    }
    const source = readFileSync(new URL(file, library), "utf8");
    const namespace = /^\s*namespace\s+([\w.]+)/m.exec(source)?.[1];
    if (!namespace) {
      continue;
    }
    pages.add(`api/${namespace}.html`);
    for (const [, type, parameters] of source.matchAll(/\bpublic\s+(?:\w+\s+)*(?:class|struct|interface)\s+(\w+)(?:<([^>]*)>)?/g)) {
      pages.add(`api/${namespace}.${type}${parameters ? `-${parameters.split(",").length}` : ""}.html`);
    }
  }
  const script = readFileSync(validator, "utf8");
  const required = [...script.matchAll(/^\s+(api\/\S+\.html)/gm)].map(([, page]) => page);
  assert.ok(required.length > 0);
  assert.deepEqual(required.filter((page) => !pages.has(page)), []);
});
