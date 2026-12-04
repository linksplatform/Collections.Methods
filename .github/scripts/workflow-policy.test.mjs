#!/usr/bin/env node

// Repository-wide guards for the CI/CD problems found in linksplatform/Interfaces#150, so a
// fix applied to one workflow cannot regress in another.

import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";
import test from "node:test";
import { getJobs } from "./workflow-jobs.mjs";

const workflowsDirectory = new URL("../workflows/", import.meta.url);
const workflows = readdirSync(workflowsDirectory)
  .filter((name) => /\.ya?ml$/.test(name))
  .map((name) => ({ name, source: readFileSync(new URL(name, workflowsDirectory), "utf8") }));

const findLines = (pattern) =>
  workflows.flatMap(({ name, source }) =>
    source
      .split("\n")
      .map((line, index) => ({ line, location: `${name}:${index + 1}` }))
      .filter(({ line }) => !line.trimStart().startsWith("#") && pattern.test(line))
      .map(({ line, location }) => `${location}: ${line.trim()}`),
  );

test("finds every workflow", () => {
  assert.ok(workflows.length >= 8, `only ${workflows.length} workflows found`);
});

test("pins runner images so -latest label migrations cannot change builds", () => {
  assert.deepEqual(findLines(/(runs-on|os):\s*[\w-]*-latest/), []);
});

test("caps every job that runs on a runner", () => {
  const failures = [];
  for (const { name, source } of workflows) {
    for (const [job, body] of getJobs(source)) {
      if (/\n    runs-on:/.test(body) && !/\n    timeout-minutes:\s*\d+/.test(body)) {
        failures.push(`${name}: ${job}`);
      }
    }
  }
  assert.deepEqual(failures, []);
});

test("declares least-privilege token permissions in every workflow", () => {
  const failures = workflows
    .filter(({ source }) => !/^permissions:/m.test(source))
    .map(({ name }) => name);
  assert.deepEqual(failures, []);
});

test("never persists checkout credentials", () => {
  const failures = [];
  for (const { name, source } of workflows) {
    const lines = source.split("\n");
    lines.forEach((line, index) => {
      if (line.includes("uses: actions/checkout@")) {
        const step = lines.slice(index, index + 8).join("\n");
        if (!/persist-credentials:\s*false/.test(step)) {
          failures.push(`${name}:${index + 1}`);
        }
      }
    });
  }
  assert.deepEqual(failures, []);
});

test("names the default branch so checkout prints no 'Using master' hint", () => {
  const missing = workflows
    .filter(({ source }) => source.includes("uses: actions/checkout@"))
    .filter(({ source }) => !/^env:\n(?: {2}.*\n)*? {2}GIT_CONFIG_KEY_0: init\.defaultBranch\n {2}GIT_CONFIG_VALUE_0: main\n/m.test(source))
    .map(({ name }) => name);
  assert.deepEqual(missing, []);
});

test("uses no actions that run on the deprecated Node 20 runtime", () => {
  assert.deepEqual(
    findLines(
      /uses:\s*(?:actions\/(?:checkout|setup-dotnet|setup-node|setup-python|cache)@v[1-4]\b|actions\/(?:upload|download)-artifact@v[1-4]\b|ncipollo\/release-action|egor-tensin\/setup-gcc|ahmadnassri\/)/,
    ),
    [],
  );
});

test("pins all actions to a full commit hash", () => {
  const failures = findLines(/^\s*(?:-\s*)?uses:\s*[^.$\s]/).filter((entry) => {
    const reference = /uses:\s*(\S+)/.exec(entry)[1];
    if (reference.startsWith("docker://")) {
      return !/@sha256:[0-9a-f]{64}$/.test(reference);
    }
    return !/@[0-9a-f]{40}$/.test(reference);
  });
  assert.deepEqual(failures, []);
});

test("keeps CI definitions in this repository instead of a mutable @main", () => {
  assert.deepEqual(findLines(/uses:\s*linksplatform\/Workflows\//), []);
  assert.deepEqual(findLines(/uses:\s*[^#\s]+@(?:main|master)\b/), []);
});

test("does not install the nuget CLI that Ubuntu 24.04 no longer ships", () => {
  assert.deepEqual(findLines(/apt-get install[^#\n]*\bnuget\b/), []);
});

test("runs pull request checks on code changes, not only on edits", () => {
  assert.deepEqual(findLines(/^\s*-\s*edited\s*$|types:\s*\[\s*edited\s*\]/), []);
});

test("does not trust the spoofable github.actor for bot checks", () => {
  assert.deepEqual(findLines(/github\.(?:triggering_)?actor\s*==/), []);
});

// Since 2026-12-02 GitHub blocks pull_request_target in public repositories
// without an Actions event policy, and the run fails before its first step, so
// it cannot even report what to configure.
test("does not use pull_request_target, which GitHub blocks in public repositories", () => {
  assert.deepEqual(findLines(/^\s*pull_request_target\s*:/), []);
  const autoMerge = workflows.find(({ name }) => name === "AutoMerge.yml").source;
  assert.match(autoMerge, /\non:\n  pull_request:\n/);
  // Dependabot pull requests receive only Dependabot secrets.
  assert.match(autoMerge, /Settings > Secrets and variables > Dependabot/);
});

test("lets cancelled runs stop instead of forcing jobs with always()", () => {
  assert.deepEqual(findLines(/\balways\(\)/), []);
});

test("lets every workflow supersede stale runs without cancelling a writer", () => {
  const missing = workflows
    .filter(({ source }) => !/^concurrency:/m.test(source))
    .filter(({ source }) =>
      [...getJobs(source).values()].some((body) => /\n    runs-on:/.test(body) && !/\n    concurrency:/.test(body)),
    )
    .map(({ name }) => name);
  assert.deepEqual(missing, []);

  const writers = workflows
    .filter(({ source }) => /^\s+(?:contents|packages|id-token|pages):\s*write/m.test(source))
    .filter(({ source }) => /cancel-in-progress:\s*true/.test(source))
    .map(({ name }) => name);
  assert.deepEqual(writers, []);
});

test("keeps pending release and documentation writers queued", () => {
  const csharp = getJobs(workflows.find(({ name }) => name === "csharp.yml").source);
  for (const job of ["pushNuGetPackageToGitHubPackageRegistry", "pushToNuget", "publishRelease"]) {
    assert.match(csharp.get(job), /\n    concurrency:\n      group: csharp-[a-z-]+\n      queue: max\n/);
  }
  // Both documentation sites are pushed to gh-pages, so their deployments share one queue.
  const xmlDocs = getJobs(workflows.find(({ name }) => name === "xml-docs.yml").source);
  for (const deploy of [csharp.get("deployDocumentation"), xmlDocs.get("deployCppDocumentation")]) {
    assert.match(deploy, /\n    concurrency:\n      group: gh-pages\n      queue: max\n/);
  }
  const cpp = workflows.find(({ name }) => name === "deploy-cpp.yml").source;
  assert.match(cpp, /\nconcurrency:\n  group: deploy-cpp-.*\n  queue: max\n/);
  assert.deepEqual(findLines(/^\s+queue:(?!\s+max\s*$)/), []);
});

test("scans the repository for committed secrets with a pinned scanner", () => {
  const secrets = workflows.find(({ name }) => name === "secrets.yml");
  assert.ok(secrets, "secrets.yml is missing");
  assert.match(secrets.source, /npm ci --ignore-scripts/);
  assert.match(secrets.source, /npm run lint:secrets/);
  const manifest = JSON.parse(readFileSync(new URL("../../package.json", import.meta.url), "utf8"));
  for (const name of ["secretlint", "@secretlint/secretlint-rule-preset-recommend"]) {
    assert.match(manifest.devDependencies[name], /^\d+\.\d+\.\d+$/);
  }
  assert.doesNotMatch(secrets.source, /\n    paths:/);
});

test("runs the extra zizmor pass offline on purpose, so it prints no fallback warning", () => {
  const workflow = workflows.find(({ name }) => name === "workflows.yml").source;
  // Without a token zizmor warns "running in offline mode by default"; the
  // action step before it already runs the online audits.
  assert.match(workflow, /uses: zizmorcore\/zizmor-action@/);
  assert.match(workflow, /zizmor --offline /);
});

test("keeps every shell script executable, since the workflows run them directly", () => {
  // A script added without the executable bit fails in CI with "Permission denied" (exit code 126).
  const repository = new URL("../../", import.meta.url).pathname;
  const failures = execFileSync("git", ["ls-files", "--stage", "--", "*.sh"], { cwd: repository, encoding: "utf8" })
    .split("\n")
    .filter((line) => line && !line.startsWith("100755 "))
    .map((line) => line.split("\t")[1]);
  assert.deepEqual(failures, []);
});
