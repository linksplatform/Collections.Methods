#!/usr/bin/env node
// Proves that a documentation change touched only comments: for every changed C# and C++ source,
// it removes the `///` documentation lines from the base and the head revisions and compares what
// is left. Usage: node experiments/compare-code-without-comments.mjs [base=origin/main] [head=HEAD]
import { execFileSync } from "node:child_process";

const base = process.argv[2] ?? "origin/main";
const head = process.argv[3] ?? "HEAD";
const git = (...args) => execFileSync("git", args, { encoding: "utf8", maxBuffer: 1 << 26 });
const print = (line) => process.stdout.write(`${line}\n`);
const strip = (text) =>
  text
    .replace(/^\uFEFF/, "")
    .split(/\r?\n/)
    .filter((line) => !/^\s*\/\/\/(?!\/)/.test(line))
    .map((line) => line.trimEnd())
    .join("\n")
    .replace(/\n{3,}/g, "\n\n");

const files = git("diff", "--name-only", "--diff-filter=M", base, head, "--", "*.cs", "*.h", "*.hpp", "*.cpp")
  .split("\n")
  .filter(Boolean);
let differences = 0;
for (const file of files) {
  const before = strip(git("show", `${base}:${file}`)).split("\n");
  const after = strip(git("show", `${head}:${file}`)).split("\n");
  const removed = before.filter((line) => !after.includes(line));
  const added = after.filter((line) => !before.includes(line));
  if (removed.length > 0 || added.length > 0) {
    differences++;
    print(`${file}:`);
    for (const line of removed) {
      print(`  - ${line}`);
    }
    for (const line of added) {
      print(`  + ${line}`);
    }
  }
}
print(`${files.length} changed sources compared, ${differences} with changes outside /// comments.`);
