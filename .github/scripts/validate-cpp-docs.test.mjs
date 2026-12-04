#!/usr/bin/env node

/**
 * Tests for validate-cpp-docs.sh.
 *
 * Run with: node --test .github/scripts/validate-cpp-docs.test.mjs
 */

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";

const validator = new URL("./validate-cpp-docs.sh", import.meta.url).pathname;
const prefix = "classPlatform_1_1Collections_1_1Methods";
const template = "_3_01TSelf_00_01TElement_01_4.html";
const sizeBalancedTree = `${prefix}_1_1Trees_1_1SizeBalancedTreeMethods${template}`;

const requiredFiles = [
  "index.html",
  "annotated.html",
  "files.html",
  `${prefix}_1_1GenericCollectionMethodsBase${template}`,
  `${prefix}_1_1Lists_1_1AbsoluteCircularDoublyLinkedListMethods${template}`,
  `${prefix}_1_1Lists_1_1RelativeOpenDoublyLinkedListMethods${template}`,
  `${prefix}_1_1Trees_1_1SizedBinaryTreeMethodsBase${template}`,
  sizeBalancedTree,
  `${prefix}_1_1Trees_1_1RecursionlessSizeBalancedTreeMethods${template}`,
  `${prefix}_1_1Trees_1_1SizedAndThreadedAVLBalancedTreeMethods${template}`,
];

const defaultContent = {
  "index.html": "<title>Platform.Collections.Methods</title>",
  [sizeBalancedTree]: "<p>Implements a size balanced tree.</p><p>Реализует дерево, сбалансированное по размеру.</p>",
};

const withSite = (files, check, contents = {}) => {
  const site = mkdtempSync(join(tmpdir(), "cpp-docs-"));
  try {
    for (const file of files) {
      writeFileSync(join(site, file), contents[file] ?? defaultContent[file] ?? "generated content");
    }
    check(spawnSync("bash", [validator, site], { encoding: "utf8" }));
  } finally {
    rmSync(site, { recursive: true, force: true });
  }
};

test("accepts a complete Doxygen site", () => {
  withSite(requiredFiles, ({ status, stdout, stderr }) => {
    assert.equal(status, 0, stderr);
    assert.match(stdout, /Validated the Doxygen home page and the C\+\+ class pages\./);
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

test("rejects a home page that does not show the README", () => {
  withSite(requiredFiles, ({ status, stderr }) => {
    assert.notEqual(status, 0);
    assert.match(stderr, /does not show the README/);
  }, { "index.html": "<title>Untitled</title>" });
});

test("rejects class pages without the English or the Russian description", () => {
  for (const content of ["<p>Implements a size balanced tree.</p>", "<p>Реализует дерево, сбалансированное по размеру.</p>"]) {
    withSite(requiredFiles, ({ status, stderr }) => {
      assert.notEqual(status, 0);
      assert.match(stderr, /lacks its English or Russian description/);
    }, { [sizeBalancedTree]: content });
  }
});
