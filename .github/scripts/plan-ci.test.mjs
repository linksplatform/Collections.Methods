import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { mkdirSync, mkdtempSync, renameSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";
import { plan, selectChecks } from "./plan-ci.mjs";

const all = { csharp: true, cpp: true, documentation: true, workflows: true, badges: true, xmlDocs: true };
const none = Object.fromEntries(Object.keys(all).map((name) => [name, false]));

test("selects only workloads that consume the changed files", () => {
  assert.deepEqual(selectChecks([".gitkeep", "dev/log/issues/119/analysis.log.gz"]), none);
  assert.deepEqual(selectChecks(["csharp/a project.csproj"]), { ...none, csharp: true, documentation: true, xmlDocs: true });
  assert.deepEqual(selectChecks(["examples/NuGetConsumer/CollectionMethods.cs"]), { ...none, csharp: true, xmlDocs: true });
  assert.deepEqual(selectChecks(["cpp/install-local-conan-dependencies.sh"]), { ...none, cpp: true, workflows: true, xmlDocs: true });
  assert.deepEqual(selectChecks(["README.md"]), { ...all, workflows: false });
  assert.deepEqual(selectChecks([".github/scripts/push-nuget-package.sh"]), { ...all, documentation: false });
  assert.deepEqual(selectChecks([".github/scripts/pack-cpp-nuget.mjs"]), { ...all, documentation: false });
  assert.deepEqual(selectChecks([".github/workflows/deploy-cpp.yml"]), { ...none, cpp: true, workflows: true, badges: true });
});

test("checks the XML documentation of every source and of its own tooling", () => {
  assert.deepEqual(selectChecks(["Doxyfile"]), { ...none, xmlDocs: true });
  assert.deepEqual(selectChecks(["cpp/Platform.Collections.Methods/Trees/SizeBalancedTreeMethods.h"]), { ...none, cpp: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/check-xml-docs.mjs"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/check-doxygen-coverage.sh"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/workflows/xml-docs.yml"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/build-cpp-docs.sh"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/validate-cpp-docs.sh"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/doxygen-para-filter.mjs"]), { ...none, workflows: true, badges: true, xmlDocs: true });
  assert.deepEqual(selectChecks([".github/scripts/publish-docs.sh"]), { ...none, documentation: true, workflows: true, badges: true, xmlDocs: true });
});

test("verifies the unchecked comparison when its runner or workload changes", () => {
  for (const path of ["experiments/UncheckedPerformanceComparison.csproj",
    "experiments/unchecked/Program.cs", "experiments/unchecked/TreeWorkload.cs"]) {
    assert.deepEqual(selectChecks([path]), { ...none, csharp: true });
  }
});

test("runs Markdown lint for evidence notes and changes to its configuration", () => {
  assert.deepEqual(selectChecks(["dev/log/issues/119/pulls/120/final/nuget-scoped-keys.md"]), { ...none, badges: true });
  assert.deepEqual(selectChecks([".markdownlint.json"]), { ...none, badges: true, workflows: true });
});

test("reads changes past GitHub's 300-file filter and preserves spaces and newlines", () => {
  const paths = Array.from({ length: 350 }, (_, index) => `dev/log/${index}.txt`);
  paths.push("csharp/parent directory/line\nbreak.cs");
  const result = plan({
    base: "base",
    head: "head",
    git(command, args) {
      assert.equal(command, "git");
      assert.deepEqual(args, ["diff", "--no-renames", "--name-only", "-z", "base", "head", "--"]);
      return `${paths.join("\0")}\0`;
    },
  });
  assert.deepEqual(result.paths, paths);
  assert.deepEqual(result.checks, { ...none, csharp: true, documentation: true, xmlDocs: true });
});

test("selects both sides of a rename in a real Git diff after 350 earlier paths", (context) => {
  const directory = mkdtempSync(join(tmpdir(), "ci-plan-"));
  context.after(() => rmSync(directory, { recursive: true, force: true }));
  const git = (command, args, options = {}) =>
    execFileSync(command, args, { ...options, cwd: directory, encoding: "utf8" });
  git("git", ["init", "-qb", "main"]);
  git("git", ["config", "user.name", "CI test"]);
  git("git", ["config", "user.email", "ci-test@example.com"]);
  mkdirSync(join(directory, "csharp"));
  const oldPath = "csharp/a source.cs";
  writeFileSync(join(directory, oldPath), "source\n");
  git("git", ["add", "."]);
  git("git", ["commit", "-qm", "Initial inputs"]);
  const base = git("git", ["rev-parse", "HEAD"]).trim();
  mkdirSync(join(directory, "aaa"));
  for (let index = 0; index < 350; index++) {
    writeFileSync(join(directory, "aaa", String(index)), "");
  }
  mkdirSync(join(directory, "cpp"));
  const newPath = "cpp/renamed-\u03bb.h";
  renameSync(join(directory, oldPath), join(directory, newPath));
  git("git", ["add", "."]);
  git("git", ["commit", "-qm", "Rename source and add unrelated files"]);
  const result = plan({ base, head: "HEAD", git });
  assert.deepEqual(result.paths.slice(-2), [newPath, oldPath]);
  assert.deepEqual(result.checks, { ...none, csharp: true, cpp: true, documentation: true, xmlDocs: true });
});

test("runs all checks when the comparison is missing or fails", () => {
  assert.deepEqual(plan({ base: "000", head: "head" }).checks, all);
  assert.deepEqual(plan({ base: "base", head: "head", git() { throw new Error("unavailable"); } }).checks, all);
});

// Toolchain and lockfile changes must exercise their consumers.
test("selects checks for root dependency manifests and toolchain pins", () => {
  for (const path of ["global.json", "Directory.Build.props", "Directory.Packages.props"]) {
    const selected = selectChecks([path]);
    assert.equal(selected.csharp, true, path);
    assert.equal(selected.xmlDocs, true, path);
  }
  for (const path of ["package.json", "package-lock.json", "pyproject.toml", "uv.lock", ".python-version", ".nvmrc"]) {
    assert.equal(selectChecks([path]).workflows, true, path);
  }
  for (const path of ["package.json", "package-lock.json", ".nvmrc", ".markdownlint-cli2.jsonc", "experiments/verify-math-lint.mjs"]) {
    assert.equal(selectChecks([path]).badges, true, path);
  }
  for (const path of ["pyproject.toml", "uv.lock", ".python-version", ".github/actions/setup-tools/action.yml"]) {
    assert.equal(selectChecks([path]).cpp, true, path);
    assert.equal(selectChecks([path]).documentation, true, path);
  }
});

test("validates C# experiment source and dependency updates", () => {
  for (const project of ["dispatch-benchmarks", "list-forwarder-regression", "static-polymorphism", "static-virtual-design"]) {
    for (const file of ["Program.cs", "packages.lock.json", `csharp-${project}.csproj`]) {
      assert.equal(selectChecks([`experiments/csharp-${project}/${file}`]).csharp, true);
    }
  }
});
