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

const description = "<p>Implements a size balanced tree.</p><p>Реализует дерево, сбалансированное по размеру.</p>";
const parameter = (text) => `<tr><td class="paramname">root</td><td>${text}</td></tr>`;
const returns = (text) => `<dl class="section return"><dt>Returns</dt><dd>${text}</dd></dl>`;
const bilingualDetails = parameter("The root. <br  />\nКорень.") + returns("The node. <br  />\nУзел.");

const defaultContent = {
  "index.html": "<title>Platform.Collections.Methods</title>",
  [sizeBalancedTree]: description + bilingualDetails,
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
    }, { [sizeBalancedTree]: content + bilingualDetails });
  }
});

test("rejects parameter and return value descriptions that do not show an English and then a Russian line", () => {
  for (const details of [
    parameter("The root.Корень."),
    parameter("The root. <br  />\nThe root again."),
    parameter("<br  />\nКорень."),
    returns("The node.") + "<p>Узел.</p>",
  ]) {
    withSite(requiredFiles, ({ status, stderr }) => {
      assert.notEqual(status, 0);
      assert.match(stderr, /does not show an English and then a Russian line/);
      assert.ok(stderr.includes(sizeBalancedTree), stderr);
    }, { [sizeBalancedTree]: description + details });
  }
});

test("rejects class pages without any parameter or return value description", () => {
  withSite(requiredFiles, ({ status, stderr }) => {
    assert.notEqual(status, 0);
    assert.match(stderr, /show no parameter or return value descriptions/);
  }, { [sizeBalancedTree]: description });
});
