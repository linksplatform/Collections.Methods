#!/usr/bin/env node

import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";
import {
  DISPATCHES,
  END_MARKER,
  GROUPS,
  LISTS,
  START_MARKER,
  TREES,
  formatBytes,
  formatTime,
  main,
  mergeResults,
  parseParameters,
  readBenchmarkDotNet,
  readGoogleBenchmark,
  LINE_WIDTH,
  renderSection,
  replaceSection,
  wrap,
} from "./render-benchmarks.mjs";

const withDirectory = (body) => {
  const directory = mkdtempSync(join(tmpdir(), "render-benchmarks-"));
  try {
    return body(directory);
  } finally {
    rmSync(directory, { recursive: true, force: true });
  }
};

const benchmarkDotNetReport = {
  HostEnvironmentInfo: {
    BenchmarkDotNetVersion: "0.14.0",
    RuntimeVersion: ".NET 8.0.11",
    OsVersion: "Ubuntu 24.04",
    ProcessorName: "AMD EPYC",
    LogicalCoreCount: 4,
  },
  Benchmarks: [
    {
      Type: "TreeBenchmarks",
      Method: "SizeBalancedTree",
      Parameters: "N=1000&Order=Random",
      Statistics: { Mean: 200000 },
      Memory: { BytesAllocatedPerOperation: 0 },
    },
    {
      Type: "TreeBenchmarks",
      Method: "SizedAndThreadedAVLBalancedTree",
      Parameters: "N=1000&Order=Random",
      Statistics: { Mean: 100000 },
      Memory: { BytesAllocatedPerOperation: 0 },
    },
    { Type: "TreeBenchmarks", Method: "RecursionlessSizeBalancedTree", Parameters: "N=1000&Order=Random", Statistics: null },
  ],
};

const googleBenchmarkOutput = {
  context: { library_version: "v1.9.1", num_cpus: 4, mhz_per_cpu: 3000, library_build_type: "release" },
  benchmarks: [
    {
      run_name: "StorageBenchmarks/AbsoluteOpenDoublyLinkedList/N:1000",
      run_type: "iteration",
      real_time: 1,
      time_unit: "us",
      AllocatedBytes: 16000,
    },
    {
      run_name: "StorageBenchmarks/AbsoluteOpenDoublyLinkedList/N:1000",
      run_type: "aggregate",
      aggregate_name: "mean",
      real_time: 2,
      time_unit: "us",
      AllocatedBytes: 8016,
    },
    {
      run_name: "StorageBenchmarks/AbsoluteOpenDoublyLinkedList/N:1000",
      run_type: "aggregate",
      aggregate_name: "stddev",
      real_time: 0.1,
      time_unit: "us",
      AllocatedBytes: 0,
    },
  ],
};

test("parses the parameters of both frameworks", () => {
  assert.deepEqual(parseParameters("N=1000&Order=Random", "&", "="), { N: 1000, Order: "Random" });
  assert.deepEqual(parseParameters("N:100000/Order:Ascending", "/", ":"), { N: 100000, Order: "Ascending" });
  assert.deepEqual(parseParameters("", "&", "="), {});
});

test("reads the BenchmarkDotNet reports and skips failed benchmarks", () =>
  withDirectory((directory) => {
    writeFileSync(join(directory, "TreeBenchmarks-report-full-compressed.json"), JSON.stringify(benchmarkDotNetReport));
    writeFileSync(join(directory, "TreeBenchmarks-report-github.md"), "ignored");
    const { environment, records } = readBenchmarkDotNet(directory);
    assert.equal(environment.runtime, ".NET 8.0.11");
    assert.deepEqual(records, [
      {
        language: "C#",
        group: "TreeBenchmarks",
        structure: "SizeBalancedTree",
        parameters: { N: 1000, Order: "Random" },
        meanNanoseconds: 200000,
        allocatedBytes: 0,
      },
      {
        language: "C#",
        group: "TreeBenchmarks",
        structure: "SizedAndThreadedAVLBalancedTree",
        parameters: { N: 1000, Order: "Random" },
        meanNanoseconds: 100000,
        allocatedBytes: 0,
      },
    ]);
  }));

test("refuses a directory without BenchmarkDotNet reports", () =>
  withDirectory((directory) => assert.throws(() => readBenchmarkDotNet(directory), /No BenchmarkDotNet JSON reports/)));

test("reads the means of repeated Google Benchmark runs", () =>
  withDirectory((directory) => {
    const file = join(directory, "cpp.json");
    writeFileSync(file, JSON.stringify(googleBenchmarkOutput));
    const { environment, records } = readGoogleBenchmark(file, "g++ 13.3.0");
    assert.equal(environment.compiler, "g++ 13.3.0");
    assert.deepEqual(records, [
      {
        language: "C++",
        group: "StorageBenchmarks",
        structure: "AbsoluteOpenDoublyLinkedList",
        parameters: { N: 1000 },
        meanNanoseconds: 2000,
        allocatedBytes: 8016,
      },
    ]);
  }));

test("reads single Google Benchmark runs", () =>
  withDirectory((directory) => {
    const file = join(directory, "cpp.json");
    writeFileSync(file, JSON.stringify({ ...googleBenchmarkOutput, benchmarks: googleBenchmarkOutput.benchmarks.slice(0, 1) }));
    assert.equal(readGoogleBenchmark(file).records[0].allocatedBytes, 16000);
  }));

test("replaces only the languages that were measured again", () => {
  const old = (language, meanNanoseconds) => ({
    language,
    group: "ListBenchmarks",
    structure: LISTS[0],
    parameters: { N: 1000 },
    meanNanoseconds,
    allocatedBytes: 0,
  });
  const existing = { environments: { "C#": { runtime: "old" }, "C++": { compiler: "old" } }, records: [old("C++", 1), old("C#", 2)] };
  const merged = mergeResults(existing, [old("C++", 3)], {
    environments: { "C++": { compiler: "new" } },
    date: "2026-01-02T03:04:05Z",
    commit: "0123456789",
    runUrl: null,
  });
  assert.deepEqual(
    merged.records.map(({ language, meanNanoseconds }) => [language, meanNanoseconds]),
    [
      ["C#", 2],
      ["C++", 3],
    ],
  );
  assert.equal(merged.environments["C#"].runtime, "old");
  assert.deepEqual(merged.environments["C++"], { compiler: "new", date: "2026-01-02T03:04:05Z", commit: "0123456789", runUrl: null });
});

test("formats times and sizes like BenchmarkDotNet", () => {
  assert.equal(formatTime(999), "999 ns");
  assert.equal(formatTime(12345), "12.3 μs");
  assert.equal(formatTime(2.5e6), "2.5 ms");
  assert.equal(formatTime(3e9), "3 s");
  assert.equal(formatTime(null), "–");
  assert.equal(formatBytes(0), "0 B");
  assert.equal(formatBytes(1023.6), "1.00 KB");
  assert.equal(formatBytes(12312), "12.02 KB");
  assert.equal(formatBytes(1.5 * 1024 * 1024), "1.50 MB");
  assert.equal(formatBytes(undefined), "–");
});

test("renders a table for every group with ratios against the first structure", () => {
  const record = (language, group, structure, parameters, meanNanoseconds, allocatedBytes) => ({
    language,
    group,
    structure,
    parameters,
    meanNanoseconds,
    allocatedBytes,
  });
  const section = renderSection({
    environments: {
      "C#": { runtime: ".NET 8", benchmarkDotNet: "0.14.0", os: "Ubuntu", processor: "EPYC", logicalCores: 4, date: "2026-01-02T00:00:00Z", commit: "abcdef0123", runUrl: "https://github.com/linksplatform/Collections.Methods/actions/runs/1" },
    },
    records: [
      record("C#", "TreeBenchmarks", TREES[2], { N: 1000, Order: "Random" }, 50, 0),
      record("C#", "TreeBenchmarks", TREES[0], { N: 1000, Order: "Random" }, 100, 0),
      record("C++", "TreeBenchmarks", TREES[0], { N: 1000, Order: "Random" }, 40, 0),
      record("C++", "StorageBenchmarks", LISTS[1], { N: 1000 }, 1, 8016),
    ],
  });
  assert.ok(section.startsWith(START_MARKER) && section.endsWith(END_MARKER));
  for (const group of GROUPS) {
    assert.ok(section.includes(`\n### ${group.title}\n`), group.title);
  }
  assert.match(section, /\[Benchmarks\s+workflow\s+run\]\(https:\/\/github\.com\/linksplatform\/Collections\.Methods\/actions\/runs\/1\)\s+of\s+commit\s+`abcdef0`\s+on\s+2026-01-02/);
  assert.match(section, /^\* C\+\+: not measured yet\./m);
  // markdownlint (MD013) allows longer table rows and lines whose overflow is one word, such as a link.
  for (const line of section.split("\n")) {
    const fits = line.startsWith("|") || line.length <= LINE_WIDTH || !/\s/.test(line.slice(LINE_WIDTH));
    assert.ok(fits, `${line.length} characters: ${line}`);
  }
  assert.match(section, /\| 1000 \| Random \| SizeBalancedTree \| 100 ns \| 1\.00 \| 0 B \| 40 ns \| 1\.00 \| 0 B \|/);
  assert.match(section, /\| 1000 \| Random \| SizedAndThreadedAVLBalancedTree \| 50 ns \| 0\.50 \| 0 B \| – \| – \| – \|/);
  assert.doesNotMatch(section, /RecursionlessSizeBalancedTree \|/);
  assert.match(section, /\| 1000 \| AbsoluteOpenDoublyLinkedList \| – \| – \| 7\.83 KB \| 8\.0 \|/);
});

test("compares the static and dynamic versions of every structure in both languages", () => {
  const record = (language, structure, parameters, meanNanoseconds) => ({
    language,
    group: "DispatchBenchmarks",
    structure,
    parameters,
    meanNanoseconds,
    allocatedBytes: 0,
  });
  const merged = mergeResults(
    undefined,
    [
      record("C++", LISTS[0], { N: 1000, Dispatch: "Dynamic" }, 8000),
      record("C++", TREES[0], { N: 1000, Order: "Random", Dispatch: "Dynamic" }, 300),
      record("C++", TREES[0], { N: 1000, Order: "Random", Dispatch: "Static" }, 200),
      record("C++", LISTS[0], { N: 1000, Dispatch: "Static" }, 1000),
      record("C++", TREES[1], { N: 1000, Order: "Random", Dispatch: "Static" }, 100),
      // BenchmarkDotNet has no order parameter here: DispatchBenchmarks of C# always uses the random order.
      record("C#", TREES[0], { N: 1000, Dispatch: "Dynamic" }, 600),
      record("C#", TREES[0], { N: 1000, Dispatch: "Static" }, 400),
      record("C#", LISTS[3], { N: 1000, Dispatch: "Static" }, 2000),
    ],
    { environments: {}, date: "2026-01-02T00:00:00Z", commit: null, runUrl: null },
  );
  assert.deepEqual(
    merged.records.map(({ language, structure, parameters }) => `${language} ${structure}/${parameters.Dispatch}`),
    // C# comes first; records without an order (the lists) come before the trees, as in the other groups.
    [
      `C# ${TREES[0]}/Static`,
      `C# ${TREES[0]}/Dynamic`,
      `C# ${LISTS[3]}/Static`,
      `C++ ${LISTS[0]}/Static`,
      `C++ ${LISTS[0]}/Dynamic`,
      `C++ ${TREES[0]}/Static`,
      `C++ ${TREES[0]}/Dynamic`,
      `C++ ${TREES[1]}/Static`,
    ],
  );
  assert.deepEqual(DISPATCHES, ["Static", "Dynamic"]);
  const section = renderSection(merged);
  const table = section.slice(section.indexOf("### Static and dynamic polymorphism"));
  assert.match(table, /CRTP/);
  assert.match(table, /static abstract members/);
  assert.match(
    table,
    /^\| N \| Structure \| C# static mean \| C# dynamic mean \| C# dynamic \/ static \| C\+\+ static mean \| C\+\+ dynamic mean \| C\+\+ dynamic \/ static \|$/m,
  );
  assert.match(table, /^\| 1000 \| SizeBalancedTree \| 400 ns \| 600 ns \| 1\.50 \| 200 ns \| 300 ns \| 1\.50 \|$/m);
  assert.match(table, /^\| 1000 \| RecursionlessSizeBalancedTree \| – \| – \| – \| 100 ns \| – \| – \|$/m);
  assert.match(table, /^\| 1000 \| AbsoluteCircularDoublyLinkedList \| – \| – \| – \| 1 μs \| 8 μs \| 8\.00 \|$/m);
  assert.match(table, /^\| 1000 \| RelativeOpenDoublyLinkedList \| 2 μs \| – \| – \| – \| – \| – \|$/m);
  assert.doesNotMatch(table, /SizedAndThreadedAVLBalancedTree|AbsoluteOpenDoublyLinkedList/);
  // The dispatch records stay out of the other tables.
  assert.doesNotMatch(section.slice(0, section.indexOf("### Static and dynamic")), /\| (200|400) ns \|/);
});

test("reads the C# dispatch benchmarks of BenchmarkDotNet with their dispatch parameter", () =>
  withDirectory((directory) => {
    const report = {
      HostEnvironmentInfo: benchmarkDotNetReport.HostEnvironmentInfo,
      Benchmarks: [
        {
          Type: "DispatchBenchmarks",
          Method: "SizeBalancedTree",
          Parameters: "N=1000&Dispatch=Dynamic",
          Statistics: { Mean: 1234 },
          Memory: { BytesAllocatedPerOperation: 0 },
        },
      ],
    };
    writeFileSync(join(directory, "DispatchBenchmarks-report-full-compressed.json"), JSON.stringify(report));
    assert.deepEqual(readBenchmarkDotNet(directory).records, [
      {
        language: "C#",
        group: "DispatchBenchmarks",
        structure: "SizeBalancedTree",
        parameters: { N: 1000, Dispatch: "Dynamic" },
        meanNanoseconds: 1234,
        allocatedBytes: 0,
      },
    ]);
  }));

test("wraps prose at the line width without starting markdown on a new line", () => {
  assert.equal(wrap("short text", "* "), "* short text");
  const words = Array.from({ length: 30 }, (_, index) => `word${index}`).join(" ");
  const wrapped = wrap(words, "* ").split("\n");
  assert.ok(wrapped.length > 1);
  assert.ok(wrapped.every((line) => line.length <= LINE_WIDTH));
  assert.ok(wrapped[0].startsWith("* word0 ") && wrapped.slice(1).every((line) => line.startsWith("  word")));
  assert.equal(wrapped.join(" ").replace(/\s+/g, " ").slice(2), words);
  const link = `[run](https://example.com/${"x".repeat(LINE_WIDTH)})`;
  assert.equal(wrap(`see ${link} now`), `see\n${link}\nnow`);
  const beforeList = `${"a".repeat(LINE_WIDTH - 2)} - b`;
  assert.equal(wrap(beforeList), `${"a".repeat(LINE_WIDTH - 2)} -\nb`);
  assert.equal(wrap(`${"a".repeat(LINE_WIDTH - 5)} 1. # > + b`), `${"a".repeat(LINE_WIDTH - 5)} 1. # > +\nb`);
});

test("replaces the section between the markers", () => {
  const readme = `a\n${START_MARKER}\nold\n${END_MARKER}\nb\n`;
  assert.equal(replaceSection(readme, `${START_MARKER}\nnew\n${END_MARKER}`), `a\n${START_MARKER}\nnew\n${END_MARKER}\nb\n`);
  assert.throws(() => replaceSection("no markers", "x"), /must contain/);
});

test("normalizes, renders and checks the README from the command line", () =>
  withDirectory((directory) => {
    const cpp = join(directory, "cpp.json");
    const results = join(directory, "results.json");
    const readme = join(directory, "README.md");
    writeFileSync(cpp, JSON.stringify(googleBenchmarkOutput));
    writeFileSync(readme, `# Title\n\n${START_MARKER}\n${END_MARKER}\n`);
    assert.throws(() => main(["normalize", "--results", results]), /Pass --csharp, --cpp or both/);
    assert.equal(main(["normalize", "--cpp", cpp, "--cpp-compiler", "g++", "--results", results, "--date", "2026-01-02"]), 0);
    assert.equal(JSON.parse(readFileSync(results, "utf8")).records.length, 1);
    assert.equal(main(["readme", "--check", "--results", results, "--readme", readme]), 1);
    assert.equal(main(["readme", "--results", results, "--readme", readme]), 0);
    assert.equal(main(["readme", "--check", "--results", results, "--readme", readme]), 0);
    assert.match(readFileSync(readme, "utf8"), /AbsoluteOpenDoublyLinkedList \| – \| – \| 7\.83 KB/);
    assert.throws(() => main(["unknown"]), /Usage/);
    assert.throws(() => main(["readme", "stray"]), /Unexpected argument/);
  }));

test("keeps the README in sync with the committed results", () => {
  assert.equal(main(["readme", "--check"]), 0);
});
