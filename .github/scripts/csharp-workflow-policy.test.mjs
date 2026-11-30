#!/usr/bin/env node

import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import test from "node:test";
import { getJobs } from "./workflow-jobs.mjs";

const workflowPath = new URL("../workflows/csharp.yml", import.meta.url);
const workflow = readFileSync(workflowPath, "utf8");

const jobs = getJobs(workflow);

test("configures Git's initial branch before checkout runs", () => {
  const topLevel = workflow.slice(0, workflow.indexOf("\ndefaults:"));
  assert.match(topLevel, /\n  GIT_CONFIG_COUNT: '1'/);
  assert.match(topLevel, /\n  GIT_CONFIG_KEY_0: init\.defaultBranch/);
  assert.match(topLevel, /\n  GIT_CONFIG_VALUE_0: main/);
});

test("validates every maintained C# workflow input on pull requests", () => {
  assert.match(workflow, /pull_request:/);
  assert.match(workflow, /- '\.github\/scripts\/\*csharp\*'/);
  assert.match(workflow, /- 'csharp\/\*\*'/);
});

test("uses repository-owned build scripts instead of mutable downloads", () => {
  assert.doesNotMatch(workflow, /raw\.githubusercontent\.com/);
  assert.doesNotMatch(workflow, /\bwget\b/);
  assert.doesNotMatch(workflow, /python-pygments/);
  assert.doesNotMatch(workflow, /apt-get install(?:\s+-y)?\s+nuget/);
});

test("declares least-privilege checkout credentials", () => {
  const lines = workflow.split("\n");
  const failures = [];

  for (let index = 0; index < lines.length; index += 1) {
    if (!lines[index].includes("uses: actions/checkout@")) {
      continue;
    }
    const step = lines.slice(index, index + 8).join("\n");
    if (!/persist-credentials:\s*false/.test(step)) {
      failures.push(`line ${index + 1}: ${lines[index].trim()}`);
    }
  }

  assert.deepEqual(failures, []);
});

test("caps every job so hangs cannot run indefinitely", () => {
  assert.ok(jobs.size > 0, "workflow jobs should be parsed");
  for (const [name, job] of jobs) {
    assert.match(job, /\n    timeout-minutes:\s*\d+/, `${name} has no timeout`);
  }
});

test("pins the runner image so latest-image migrations do not create warnings", () => {
  assert.doesNotMatch(workflow, /runs-on: ubuntu-latest/);
  for (const [name, job] of jobs) {
    assert.match(job, /\n    runs-on: ubuntu-24\.04/, `${name} has an unpinned runner`);
  }
});

test("gates both package publishers on a release preflight", () => {
  const preflight = jobs.get("releasePreflight");
  assert.ok(preflight, "releasePreflight job should exist");
  assert.match(preflight, /NUGET_TOKEN: \$\{\{ secrets\.NUGET_TOKEN \}\}/);
  assert.match(preflight, /GITHUB_TOKEN: \$\{\{ secrets\.GITHUB_TOKEN \}\}/);
  assert.match(preflight, /NUGET_USER: \$\{\{ vars\.NUGET_USER \}\}/);
  assert.match(preflight, /preflight-nuget-release\.mjs check-version/);
  assert.match(preflight, /github\.event_name == 'push'/);
  assert.match(preflight, /continue-on-error: true\n +uses: NuGet\/login@/);

  for (const name of [
    "pushNuGetPackageToGitHubPackageRegistry",
    "pushToNuget",
  ]) {
    assert.match(
      jobs.get(name),
      /needs: \[test, coverage, treeValidation, releasePreflight\]/,
      `${name} must wait for the tests, coverage, tree validation and preflight`,
    );
  }
});

test("packs and publishes each NuGet package in separate ordered steps", () => {
  for (const [jobName, outputDirectory] of [
    ["pushNuGetPackageToGitHubPackageRegistry", "github-packages"],
    ["pushToNuget", "nuget-packages"],
  ]) {
    const job = jobs.get(jobName);
    const output = `"$RUNNER_TEMP/${outputDirectory}"`;
    const pack = job.indexOf("- name: Pack NuGet package");
    const push = job.indexOf("- name: Push NuGet package");

    assert.ok(pack >= 0, `${jobName} has no pack step`);
    assert.ok(push > pack, `${jobName} must push after packing`);
    assert.match(job.slice(pack, push), /run: dotnet pack /);
    assert.ok(job.slice(pack, push).includes(`--output ${output}`));
    assert.match(job.slice(push), /run: (?:dotnet nuget push|\.\.\/\.github\/scripts\/push-nuget-package\.sh) /);
    assert.ok(job.slice(push).includes(`${output}/*.nupkg`));
    assert.equal(
      job.slice(pack, push).includes("dotnet nuget push"),
      false,
      `${jobName} pushes inside the pack step`,
    );
  }

  const github = jobs.get("pushNuGetPackageToGitHubPackageRegistry");
  const addSource = github.indexOf("- name: Add GitHub NuGet source");
  assert.ok(addSource > github.indexOf("- name: Pack NuGet package"));
  assert.ok(addSource < github.indexOf("- name: Push NuGet package"));
  assert.match(github.slice(addSource), /run: dotnet nuget add source /);
  assert.match(github, /--source GitHub --api-key "\$GITHUB_TOKEN"/);
});

test("publishes to nuget.org only when the preflight found the version missing", () => {
  const job = jobs.get("pushToNuget");
  assert.match(job, /\n      id-token: write/);
  assert.match(job, /uses: NuGet\/login@[0-9a-f]{40} # v\d/);
  assert.match(
    job,
    /if: \$\{\{ needs\.releasePreflight\.outputs\.publishRequired == 'true' && vars\.NUGET_USER != '' \}\}/,
  );
  assert.match(job, /PUBLISH_REQUIRED: \$\{\{ needs\.releasePreflight\.outputs\.publishRequired \}\}/);
  assert.match(job, /NUGET_OIDC_KEY: .*steps\.nuget-login\.outputs\.NUGET_API_KEY/);
  assert.match(job, /NUGET_TOKEN: \$\{\{ secrets\.NUGET_TOKEN \}\}/);
  assert.match(job, /continue-on-error: true\n +uses: NuGet\/login@/);
  assert.match(job, /wait-for-package/);
  assert.match(job, /check-csharp-nuget-consumer\.sh/);
  assert.doesNotMatch(job, /run: dotnet nuget push/);
});

test("detects changed documentation inputs without third-party actions", () => {
  const job = jobs.get("findChangedCsFiles");
  assert.doesNotMatch(workflow, /uses: tj-actions\//);
  assert.match(job, /fetch-depth: 0/);
  assert.match(job, /git diff --name-only "\$BASE_SHA" "\$GITHUB_SHA"/);
  assert.match(job, /git cat-file -e/);
});

test("builds PDF and API documentation in parallel before publishing both", () => {
  const pdf = jobs.get("generatePdfWithCode");
  const documentation = jobs.get("buildDocumentation");
  const publisher = jobs.get("publishDocumentation");

  assert.ok(pdf, "generatePdfWithCode job should exist");
  assert.ok(documentation, "buildDocumentation job should exist");
  assert.ok(publisher, "publishDocumentation job should exist");
  assert.match(pdf, /needs: \[findChangedCsFiles\]/);
  assert.match(documentation, /needs: \[findChangedCsFiles\]/);
  assert.doesNotMatch(documentation, /needs:.*generatePdfWithCode/);
  assert.doesNotMatch(pdf, /github\.event_name == 'push'/);
  assert.doesNotMatch(documentation, /github\.event_name == 'push'/);
  assert.match(pdf, /name: csharp-pdf/);
  assert.match(documentation, /name: csharp-documentation/);
  assert.doesNotMatch(workflow, /actions\/download-artifact@/);
  assert.match(
    publisher,
    /needs: \[findChangedCsFiles, generatePdfWithCode, buildDocumentation\]/,
  );
  assert.match(publisher, /--name csharp-documentation/);
  assert.match(publisher, /--name csharp-pdf/);
  assert.match(
    publisher,
    /if: \$\{\{ needs\.findChangedCsFiles\.outputs\.documentationChanged == 'true' \}\}/,
  );
  assert.match(
    publisher,
    /- name: Publish documentation to gh-pages\n        if: \$\{\{ github\.event_name == 'push' \}\}/,
  );
});

test("validates generated API pages before upload and after download", () => {
  const documentation = jobs.get("buildDocumentation");
  const publisher = jobs.get("publishDocumentation");

  assert.match(documentation, /docfx" docfx\.json --warningsAsErrors/);
  assert.match(documentation, /validate-csharp-docs\.sh _site/);
  assert.match(publisher, /validate-csharp-docs\.sh _site/);
});

test("aggregates every job result so skipped dependents cannot hide failures", () => {
  const gate = jobs.get("pipelineStatus");
  assert.ok(gate, "pipelineStatus job should exist");
  assert.match(gate, /if: \$\{\{ !cancelled\(\) \}\}/);
  assert.match(gate, /check-csharp-pipeline-status\.mjs/);

  for (const name of [...jobs.keys()].filter((name) => name !== "pipelineStatus")) {
    assert.match(gate, new RegExp(`\\n      - ${name}(?:\\n|$)`), `${name} is not observed`);
  }
});

test("requires full line coverage of the library", () => {
  const job = jobs.get("coverage");
  assert.ok(job, "coverage job should exist");
  assert.match(job, /--collect "XPlat Code Coverage"/);
  assert.match(job, /check-csharp-coverage\.mjs "\$RUNNER_TEMP"\/coverage\/\*\*\/coverage\.cobertura\.xml/);
  assert.match(workflow, /- '\.github\/scripts\/\*csharp\*'/);
});

test("runs the tests with trees that validate themselves after every change", () => {
  const job = jobs.get("treeValidation");
  assert.ok(job, "treeValidation job should exist");
  assert.match(job, /-p:TreeValidation=true/);
  // Debug would evaluate the tree dumps passed to Debug.WriteLine.
  assert.match(job, /--configuration Release/);
  const project = readFileSync(new URL("../../csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj", import.meta.url), "utf8");
  assert.match(project, /Condition="'\$\(TreeValidation\)' == 'true'"/);
  assert.match(project, /ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION/);
});

test("runs the C# benchmarks only on request", () => {
  const benchmarks = readFileSync(new URL("../workflows/benchmarks.yml", import.meta.url), "utf8");
  assert.match(getJobs(benchmarks).get("csharp"), /dotnet run --project Platform\.Collections\.Methods\.Benchmarks/);
  assert.doesNotMatch(benchmarks, /\n {2}(?:push|pull_request|schedule):/);
  // The tests build the whole solution, so the benchmarks keep compiling.
  assert.match(readFileSync(new URL("./validate-csharp-package.sh", import.meta.url), "utf8"), /dotnet (?:build|test)/);
});

// pdflatex stops at the first character it has no mapping for. inputenc maps
// Latin-1, Cyrillic and the typographic dashes, quotes and dots; every other
// character of the C# sources needs a \DeclareUnicodeCharacter of its own.
test("maps every character of the C# sources in the PDF preamble", () => {
  const script = readFileSync(new URL("./generate-csharp-pdf.sh", import.meta.url), "utf8");
  const declared = new Set([...script.matchAll(/\\DeclareUnicodeCharacter\{([0-9A-F]+)\}/g)].map(([, code]) => Number.parseInt(code, 16)));
  // The workflow runs the tests from csharp/, so pathspecs and files are
  // resolved against the repository root, not the working directory.
  const repositoryUrl = new URL("../../", import.meta.url);
  const repository = fileURLToPath(repositoryUrl);
  const mappedByInputenc = (code) => code < 0x100 || (code >= 0x400 && code <= 0x4ff) || (code >= 0x2013 && code <= 0x2026);
  const sources = execFileSync("git", ["ls-files", "-z", "--", "csharp/Platform.Collections.Methods/*.cs", "csharp/Platform.Collections.Methods.Tests/*.cs"], { cwd: repository, encoding: "utf8" })
    .split("\0")
    .filter(Boolean);
  assert.ok(sources.length > 0);
  const unmapped = new Set();
  for (const source of sources) {
    for (const character of readFileSync(new URL(source, repositoryUrl), "utf8").replace(/^﻿/, "")) {
      const code = character.codePointAt(0);
      if (!mappedByInputenc(code) && !declared.has(code)) {
        unmapped.add(`U+${code.toString(16).toUpperCase().padStart(4, "0")} ${character} in ${source}`);
      }
    }
  }
  assert.deepEqual([...unmapped], []);
});

// docfx builds README.md into the documentation site, which contains only the
// README and the API pages, so a relative link to any other repository file
// is an invalid link there and fails the --warningsAsErrors build.
test("links the README only to absolute URLs and anchors", () => {
  const readme = readFileSync(new URL("../../README.md", import.meta.url), "utf8");
  const relative = [...readme.matchAll(/\]\(([^)\s]+)\)|(?:src|href)="([^"]+)"/g)]
    .map(([, markdown, html]) => markdown ?? html)
    .filter((target) => !/^(?:https?:|mailto:|#)/.test(target));
  assert.deepEqual(relative, []);
});

// The documentation home page is the README, and validate-csharp-docs.sh
// requires it to link the PDF that DocFX writes; the namespace links must
// name pages DocFX writes, which it does only for namespaces with types.
test("links the README to the DocFX PDF and to the namespace pages", () => {
  const readme = readFileSync(new URL("../../README.md", import.meta.url), "utf8");
  const docfx = JSON.parse(readFileSync(new URL("../../csharp/docfx.json", import.meta.url), "utf8"));
  assert.ok(readme.includes(`/csharp/${docfx.build.globalMetadata.pdfFileName})`));
  const validator = readFileSync(new URL("./validate-csharp-docs.sh", import.meta.url), "utf8");
  const pages = new Set([...validator.matchAll(/^\s+(api\/\S+\.html)/gm)].map(([, page]) => page));
  const linked = [...readme.matchAll(/linksplatform\.github\.io\/Collections\.Methods\/csharp\/(api\/[^)]+\.html)\)/g)].map(([, page]) => page);
  assert.ok(linked.length > 0);
  assert.deepEqual(linked.filter((page) => !pages.has(page)), []);
});
