#!/usr/bin/env node
// Proves that a documentation change touched only comments: for every changed C# and C++ source,
// it removes the `///` documentation lines from the base revision and from the working tree and
// compares what is left. Usage: node experiments/compare-code-without-comments.mjs [base=origin/main]
import { execFileSync } from "node:child_process";
import { readFileSync } from "node:fs";

const base = process.argv[2] ?? "origin/main";
const git = (...args) => execFileSync("git", args, { encoding: "utf8", maxBuffer: 1 << 26 });
const strip = (text) =>
  text
    .replace(/^﻿/, "")
    .split(/\r?\n/)
    .filter((line) => !/^\s*\/\/\/(?!\/)/.test(line))
    .map((line) => line.trimEnd())
    .join("\n")
    .replace(/\n{3,}/g, "\n\n");

const files = git("diff", "--name-only", "--diff-filter=M", base, "--", "*.cs", "*.h", "*.hpp", "*.cpp")
  .split("\n")
  .filter(Boolean);
let differences = 0;
for (const file of files) {
  const before = strip(git("show", `${base}:${file}`)).split("\n");
  const after = strip(readFileSync(file, "utf8")).split("\n");
  const removed = before.filter((line) => !after.includes(line));
  const added = after.filter((line) => !before.includes(line));
  if (removed.length > 0 || added.length > 0) {
    differences++;
    console.log(`${file}:`);
    for (const line of removed) console.log(`  - ${line}`);
    for (const line of added) console.log(`  + ${line}`);
  }
}
console.log(`${files.length} changed sources compared, ${differences} with changes outside /// comments.`);
