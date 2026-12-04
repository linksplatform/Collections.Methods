#!/usr/bin/env node

import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";
import { collectLines, run, summarize } from "./check-csharp-coverage.mjs";

const report = (packages) => `<?xml version="1.0" encoding="utf-8"?>
<coverage line-rate="0.5" branch-rate="1" version="1.9">
  <packages>
${packages}
  </packages>
</coverage>`;

const classSource = (file, lines) => `      <class name="C" filename="${file}" line-rate="0">
        <methods>
          <method name="M" signature="()" line-rate="0">
            <lines>
${lines.map(([number, hits]) => `              <line number="${number}" hits="${hits}" branch="False" />`).join("\n")}
            </lines>
          </method>
        </methods>
        <lines>
${lines.map(([number, hits]) => `          <line number="${number}" hits="${hits}" branch="False" />`).join("\n")}
        </lines>
      </class>`;

const packageSource = (name, classes) => `    <package name="${name}" line-rate="0" branch-rate="1" complexity="1">
      <classes>
${classes.join("\n")}
      </classes>
    </package>`;

const library = "Platform.Collections.Methods";

const withReports = (sources, callback) => {
  const directory = mkdtempSync(join(tmpdir(), "coverage-"));
  try {
    const paths = sources.map((source, index) => {
      const path = join(directory, `coverage${index}.cobertura.xml`);
      writeFileSync(path, source);
      return path;
    });
    return callback(paths, directory);
  } finally {
    rmSync(directory, { recursive: true, force: true });
  }
};

const capture = (callback) => {
  const errors = [];
  const logs = [];
  const { error, log } = console;
  console.error = (message) => errors.push(message);
  console.log = (message) => logs.push(message);
  try {
    return { status: callback(), errors, logs };
  } finally {
    console.error = error;
    console.log = log;
  }
};

test("counts only the library package and each line once per class", () => {
  const source = report(
    [
      packageSource(library, [classSource("Trees/A.cs", [[1, 2], [2, 0]])]),
      packageSource("Platform.Collections.Methods.Tests", [classSource("Tests/T.cs", [[1, 0]])]),
    ].join("\n"),
  );
  const summary = summarize(collectLines([source], library));
  assert.deepEqual(summary, { files: [{ file: "Trees/A.cs", total: 2, missed: [2] }], total: 2, covered: 1 });
});

test("treats a line hit in any report or class as covered", () => {
  const first = report(packageSource(library, [classSource("Trees/A.cs", [[1, 0], [2, 1]])]));
  const second = report(packageSource(library, [classSource("Trees/A.cs", [[1, 3], [2, 0]])]));
  assert.deepEqual(summarize(collectLines([first, second], library)).covered, 2);
});

test("fails with the file and line of every uncovered line", () => {
  const source = report(packageSource(library, [classSource("Trees/A.cs", [[1, 1], [7, 0]]), classSource("Lists/B.cs", [[3, 0]])]));
  withReports([source], (paths, directory) => {
    const summaryPath = join(directory, "summary.md");
    const { status, errors, logs } = capture(() => run(paths, { GITHUB_STEP_SUMMARY: summaryPath }));
    assert.equal(status, 1);
    assert.deepEqual(errors, [
      "::error file=Lists/B.cs,line=3,title=Line not covered::No C# test executes this line.",
      "::error file=Trees/A.cs,line=7,title=Line not covered::No C# test executes this line.",
    ]);
    assert.deepEqual(logs, [`${library}: 1 of 3 lines covered (33.33%).`]);
    assert.match(readFileSync(summaryPath, "utf8"), /\| Trees\/A\.cs \| 50\.00% \| 7 \|/);
  });
});

test("passes when every line is covered", () => {
  const source = report(packageSource(library, [classSource("Trees/A.cs", [[1, 1], [2, 4]])]));
  withReports([source], (paths) => {
    const { status, errors } = capture(() => run(["--verbose", ...paths], {}));
    assert.equal(status, 0);
    assert.deepEqual(errors, []);
  });
});

test("fails when the report has no such package instead of passing vacuously", () => {
  const source = report(packageSource(library, [classSource("Trees/A.cs", [[1, 1]])]));
  withReports([source], (paths) => {
    const { status, errors } = capture(() => run(["--package", "Other", ...paths], {}));
    assert.equal(status, 1);
    assert.deepEqual(errors, ["::error title=C# coverage check failed::No coverage report contains the package Other"]);
  });
});

test("reports files relative to the workspace, so annotations find them", () => {
  const source = report(packageSource(library, [classSource("Trees/A.cs", [[1, 0]])])).replace(
    "  <packages>",
    "  <sources>\n    <source>/work/repo/csharp/Platform.Collections.Methods/</source>\n  </sources>\n  <packages>",
  );
  withReports([source], (paths) => {
    const { status, errors } = capture(() => run(paths, { GITHUB_WORKSPACE: "/work/repo" }));
    assert.equal(status, 1);
    assert.deepEqual(errors, [
      "::error file=csharp/Platform.Collections.Methods/Trees/A.cs,line=1,title=Line not covered::No C# test executes this line.",
    ]);
  });
});

test("prints the usage without reports", () => {
  const { status, errors } = capture(() => run([], {}));
  assert.equal(status, 2);
  assert.match(errors[0], /^Usage:/);
});
