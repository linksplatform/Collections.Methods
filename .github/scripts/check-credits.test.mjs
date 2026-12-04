#!/usr/bin/env node

/**
 * Tests for check-credits.mjs.
 *
 * Run with: node --test .github/scripts/check-credits.test.mjs
 */

import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { credits, findMissingCredits } from "./check-credits.mjs";

const repositoryRoot = resolve(dirname(fileURLToPath(import.meta.url)), "..", "..");
const readRepositoryFile = (path) => readFileSync(join(repositoryRoot, path), "utf8");

test("every source of an idea or algorithm is credited where it is used", () => {
  assert.deepEqual(findMissingCredits(readRepositoryFile), []);
});

test("reports a file that lost the credit to an original author", () => {
  const [path, required] = Object.entries(credits).find(([, texts]) => texts.includes("Chen Qifeng"));
  const read = (file) => {
    const contents = readRepositoryFile(file);
    return file === path ? contents.replaceAll("Chen Qifeng", "someone") : contents;
  };
  assert.ok(required.length > 1);
  assert.deepEqual(findMissingCredits(read), [{ path, missing: ["Chen Qifeng"] }]);
});

test("reports a file that does not exist", () => {
  const read = (file) => {
    if (file === "README.md") {
      throw Object.assign(new Error("ENOENT"), { code: "ENOENT" });
    }
    return readRepositoryFile(file);
  };
  assert.deepEqual(findMissingCredits(read), [{ path: "README.md", missing: credits["README.md"] }]);
});

test("credits every tree and list implementation in both languages", () => {
  for (const path of [
    "csharp/Platform.Collections.Methods/Trees/SizeBalancedTreeMethods.cs",
    "csharp/Platform.Collections.Methods/Trees/RecursionlessSizeBalancedTreeMethods.cs",
    "csharp/Platform.Collections.Methods/Trees/PartiallyLockFreeSizeBalancedTreeMethods.cs",
    "csharp/Platform.Collections.Methods/Trees/SizedAndThreadedAVLBalancedTreeMethods.cs",
    "csharp/Platform.Collections.Methods/Trees/SizedBinaryTreeMethodsBase.cs",
    "csharp/Platform.Collections.Methods/Lists/DoublyLinkedListMethodsBase.cs",
    "cpp/Platform.Collections.Methods/Trees/SizeBalancedTreeMethods.h",
    "cpp/Platform.Collections.Methods/Trees/RecursionlessSizeBalancedTreeMethods.h",
    "cpp/Platform.Collections.Methods/Trees/SizedAndThreadedAVLBalancedTreeMethods.h",
    "cpp/Platform.Collections.Methods/Trees/SizedBinaryTreeMethodsBase.h",
    "cpp/Platform.Collections.Methods/Lists/DoublyLinkedListMethodsBase.h",
  ]) {
    assert.ok(credits[path]?.length > 0, path);
  }
});
