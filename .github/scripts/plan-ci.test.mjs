import assert from "node:assert/strict";
import test from "node:test";
import { plan, selectChecks } from "./plan-ci.mjs";

const all = { csharp: true, cpp: true, documentation: true, workflows: true, badges: true };
const none = Object.fromEntries(Object.keys(all).map((name) => [name, false]));

test("selects only workloads that consume the changed files", () => {
  assert.deepEqual(selectChecks([".gitkeep", "dev/log/issues/119/README.md"]), none);
  assert.deepEqual(selectChecks(["csharp/a project.csproj"]), { ...none, csharp: true, documentation: true });
  assert.deepEqual(selectChecks(["cpp/install-local-conan-dependencies.sh"]), { ...none, cpp: true, workflows: true });
  assert.deepEqual(selectChecks(["README.md"]), { ...all, workflows: false });
  assert.deepEqual(selectChecks([".github/scripts/push-nuget-package.sh"]), { ...all, documentation: false });
  assert.deepEqual(selectChecks([".github/workflows/deploy-cpp.yml"]), { ...none, cpp: true, workflows: true, badges: true });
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
  assert.deepEqual(result.checks, { ...none, csharp: true, documentation: true });
});

test("runs all checks when the comparison is missing or fails", () => {
  assert.deepEqual(plan({ base: "000", head: "head" }).checks, all);
  assert.deepEqual(plan({ base: "base", head: "head", git() { throw new Error("unavailable"); } }).checks, all);
});
