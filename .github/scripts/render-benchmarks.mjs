#!/usr/bin/env node

/**
 * Turns the results of the C# (BenchmarkDotNet) and C++ (Google Benchmark)
 * benchmarks into benchmarks/results.json and renders that file into the
 * benchmark section of README.md, which both NuGet packages ship.
 *
 *   node render-benchmarks.mjs normalize [--csharp <BenchmarkDotNet results directory>]
 *     [--cpp <Google Benchmark JSON file>] [--cpp-compiler <name>] [--run-url <url>]
 *     [--commit <sha>] [--results benchmarks/results.json]
 *   node render-benchmarks.mjs readme [--results benchmarks/results.json] [--readme README.md] [--check]
 *
 * normalize replaces the records of the languages it is given and keeps the
 * others, so the C# and C++ benchmarks can be measured separately. readme
 * --check fails when README.md does not show what results.json holds.
 */

import { readFileSync, readdirSync, writeFileSync, existsSync } from "node:fs";
import { join, resolve, dirname } from "node:path";
import { fileURLToPath } from "node:url";

const repositoryRoot = resolve(dirname(fileURLToPath(import.meta.url)), "..", "..");

export const START_MARKER = "<!-- benchmarks:start -->";
export const END_MARKER = "<!-- benchmarks:end -->";

export const LANGUAGES = ["C#", "C++"];

/** The structures in the order of the tables; the first of each kind is the baseline of the ratios. */
export const TREES = ["SizeBalancedTree", "RecursionlessSizeBalancedTree", "SizedAndThreadedAVLBalancedTree"];
export const LISTS = [
  "AbsoluteCircularDoublyLinkedList",
  "AbsoluteOpenDoublyLinkedList",
  "RelativeCircularDoublyLinkedList",
  "RelativeOpenDoublyLinkedList",
];

/** The benchmark groups, named as the C# benchmark classes, in the order of the README. */
export const GROUPS = [
  {
    name: "TreeBenchmarks",
    title: "Trees: attach and detach",
    description:
      "Attaches the nodes 1..N to an empty tree in the given order, then detaches all of them (in another random order for Random).",
    structures: TREES,
    parameters: ["N", "Order"],
  },
  {
    name: "TreeSearchBenchmarks",
    title: "Trees: search",
    description: "Looks every one of the N nodes up (Contains) in a tree built by attaching them in the given order.",
    structures: TREES,
    parameters: ["N", "Order"],
  },
  {
    name: "ListBenchmarks",
    title: "Lists: attach and detach",
    description: "Attaches the elements 1..N to an empty list as last ones, then detaches all of them from the first one.",
    structures: LISTS,
    parameters: ["N"],
  },
  {
    name: "StorageBenchmarks",
    title: "Memory: storage of N nodes",
    description:
      "Creates an empty tree or list that can hold N nodes besides the zero node; the allocated bytes are the memory it uses, the bytes per node divide them by N + 1.",
    structures: [...TREES, ...LISTS],
    parameters: ["N"],
    storage: true,
  },
  {
    name: "DispatchBenchmarks",
    title: "Static and dynamic polymorphism",
    description:
      "Runs the attach and detach of the tables above (in random order for the trees) with static and with dynamic polymorphism over the same algorithms: in C++ the static methods use CRTP and their dynamic versions virtual methods, in C# a structure implements the static abstract members of its interface and a class with virtual methods forwards to the same structure. The ratio divides the dynamic mean by the static one.",
    structures: [...TREES, ...LISTS],
    parameters: ["N"],
    dispatch: true,
  },
];

/** The dispatch versions of DispatchBenchmarks, in the order of the columns. */
export const DISPATCHES = ["Static", "Dynamic"];

const ORDERS = ["Ascending", "Descending", "Random"];

const TIME_UNITS = { ns: 1, us: 1e3, ms: 1e6, s: 1e9 };

/** Parses "N=1000&Order=Random" (BenchmarkDotNet) or "N:1000/Order:Random" (Google Benchmark). */
export const parseParameters = (text, separator, assignment) =>
  Object.fromEntries(
    text
      .split(separator)
      .filter(Boolean)
      .map((pair) => {
        const index = pair.indexOf(assignment);
        const name = pair.slice(0, index);
        const value = pair.slice(index + 1);
        return [name, /^\d+$/.test(value) ? Number(value) : value];
      }),
  );

/** Reads the *-report-full*.json files that BenchmarkDotNet's json exporter writes into a results directory. */
export const readBenchmarkDotNet = (directory) => {
  const files = readdirSync(directory)
    .filter((name) => /-report-full(?:-compressed)?\.json$/.test(name))
    .sort();
  if (files.length === 0) {
    throw new Error(`No BenchmarkDotNet JSON reports in ${directory}.`);
  }
  let environment;
  const records = [];
  for (const file of files) {
    const report = JSON.parse(readFileSync(join(directory, file), "utf8"));
    const host = report.HostEnvironmentInfo;
    environment = {
      benchmarkDotNet: host.BenchmarkDotNetVersion,
      runtime: host.RuntimeVersion,
      os: host.OsVersion,
      processor: host.ProcessorName,
      logicalCores: host.LogicalCoreCount,
    };
    for (const benchmark of report.Benchmarks) {
      if (!benchmark.Statistics) {
        continue; // The benchmark failed; BenchmarkDotNet already reported why.
      }
      records.push({
        language: "C#",
        group: benchmark.Type,
        structure: benchmark.Method,
        parameters: parseParameters(benchmark.Parameters ?? "", "&", "="),
        meanNanoseconds: benchmark.Statistics.Mean,
        allocatedBytes: benchmark.Memory?.BytesAllocatedPerOperation ?? null,
      });
    }
  }
  return { environment, records };
};

/** Reads the JSON output of Google Benchmark, preferring the mean aggregates of repeated runs. */
export const readGoogleBenchmark = (file, compiler) => {
  const output = JSON.parse(readFileSync(file, "utf8"));
  const context = output.context;
  const environment = {
    googleBenchmark: context.library_version,
    compiler: compiler || null,
    cpus: context.num_cpus,
    mhzPerCpu: context.mhz_per_cpu,
    buildType: context.library_build_type,
  };
  const runs = output.benchmarks.filter((run) => !run.error_occurred);
  const means = runs.filter((run) => run.run_type === "aggregate" && run.aggregate_name === "mean");
  const selected = means.length > 0 ? means : runs.filter((run) => run.run_type !== "aggregate");
  const records = selected.map((run) => {
    const [group, structure, ...parameters] = run.run_name.split("/");
    return {
      language: "C++",
      group,
      structure,
      parameters: parseParameters(parameters.join("/"), "/", ":"),
      meanNanoseconds: run.real_time * TIME_UNITS[run.time_unit ?? "ns"],
      allocatedBytes: run.AllocatedBytes ?? null,
    };
  });
  return { environment, records };
};

const sortRecords = (records) =>
  [...records].sort(
    (a, b) =>
      LANGUAGES.indexOf(a.language) - LANGUAGES.indexOf(b.language) ||
      GROUPS.findIndex(({ name }) => name === a.group) - GROUPS.findIndex(({ name }) => name === b.group) ||
      (a.parameters.N ?? 0) - (b.parameters.N ?? 0) ||
      ORDERS.indexOf(a.parameters.Order) - ORDERS.indexOf(b.parameters.Order) ||
      [...TREES, ...LISTS].indexOf(a.structure) - [...TREES, ...LISTS].indexOf(b.structure) ||
      DISPATCHES.indexOf(a.parameters.Dispatch) - DISPATCHES.indexOf(b.parameters.Dispatch),
  );

/** Merges new measurements into the existing results: the languages measured now replace their old records. */
export const mergeResults = (existing, measured, details) => {
  const languages = new Set(measured.map(({ language }) => language));
  const environments = { ...(existing?.environments ?? {}) };
  for (const [language, environment] of Object.entries(details.environments)) {
    environments[language] = { ...environment, date: details.date, commit: details.commit, runUrl: details.runUrl };
  }
  return {
    environments,
    records: sortRecords([...(existing?.records ?? []).filter(({ language }) => !languages.has(language)), ...measured]),
  };
};

/** Formats a duration in nanoseconds with three significant digits. */
export const formatTime = (nanoseconds) => {
  if (nanoseconds == null) {
    return "–";
  }
  const [unit, scale] =
    nanoseconds >= 1e9 ? ["s", 1e9] : nanoseconds >= 1e6 ? ["ms", 1e6] : nanoseconds >= 1e3 ? ["μs", 1e3] : ["ns", 1];
  return `${Number((nanoseconds / scale).toPrecision(3))} ${unit}`;
};

/** Formats a byte count in binary units, as BenchmarkDotNet does. */
export const formatBytes = (bytes) => {
  if (bytes == null) {
    return "–";
  }
  const rounded = Math.round(bytes);
  if (rounded < 1024) {
    return `${rounded} B`;
  }
  const [unit, scale] = rounded >= 1024 * 1024 ? ["MB", 1024 * 1024] : ["KB", 1024];
  return `${(rounded / scale).toFixed(2)} ${unit}`;
};

export const formatRatio = (value, baseline) => (value == null || !baseline ? "–" : (value / baseline).toFixed(2));

const parameterKey = (parameters) => JSON.stringify(parameters);

/** The longest line of generated prose, which markdownlint (MD013) checks; tables may be longer. */
export const LINE_WIDTH = 80;

/** Whether a word at the start of a line would begin a list, heading or quote. */
const startsMarkdown = (word) => /^(#|>|[-*+]$|\d+[.)]$)/.test(word);

/**
 * Wraps text at spaces into lines of at most LINE_WIDTH characters; the first
 * line starts with prefix and the others with as many spaces. A word longer
 * than a line, such as a link, stays whole, and a word that would start a
 * list, heading or quote at the start of a line stays on the line before.
 */
export const wrap = (text, prefix = "") => {
  const indent = " ".repeat(prefix.length);
  const lines = [];
  let line = prefix;
  for (const word of text.split(/\s+/).filter(Boolean)) {
    const start = lines.length === 0 ? prefix : indent;
    if (line.length > start.length && line.length + 1 + word.length > LINE_WIDTH && !startsMarkdown(word)) {
      lines.push(line);
      line = indent + word;
    } else {
      line = line.length > start.length ? `${line} ${word}` : line + word;
    }
  }
  lines.push(line);
  return lines.join("\n");
};

const describeEnvironment = (language, environment) => {
  if (!environment) {
    return `${language}: not measured yet.`;
  }
  const where =
    language === "C#"
      ? `${environment.runtime}, BenchmarkDotNet ${environment.benchmarkDotNet}, ${environment.os}, ${environment.processor}, ${environment.logicalCores} logical cores`
      : `${environment.compiler ? `${environment.compiler}, ` : ""}Google Benchmark ${environment.googleBenchmark}, ${environment.cpus} CPUs at ${environment.mhzPerCpu} MHz`;
  const source = environment.runUrl ? `[Benchmarks workflow run](${environment.runUrl})` : "local run";
  const commit = environment.commit ? ` of commit \`${environment.commit.slice(0, 7)}\`` : "";
  const date = environment.date ? ` on ${environment.date.slice(0, 10)}` : "";
  return `${language}: ${where} (${source}${commit}${date}).`;
};

/** Both languages measure the dispatch, so each has a static mean, a dynamic mean and their ratio. */
const renderDispatchGroup = (group, inGroup) => {
  const columns = LANGUAGES.flatMap((language) => [
    ...DISPATCHES.map((dispatch) => `${language} ${dispatch.toLowerCase()} mean`),
    `${language} dynamic / static`,
  ]);
  const header = [...group.parameters, "Structure", ...columns];
  const lines = [
    `### ${group.title}`,
    "",
    wrap(group.description),
    "",
    `| ${header.join(" | ")} |`,
    `| ${header.map((_, index) => (index < group.parameters.length + 1 ? "---" : "---:")).join(" | ")} |`,
  ];
  const sizes = [...new Set(inGroup.map((record) => record.parameters.N))].sort((a, b) => a - b);
  for (const N of sizes) {
    for (const structure of group.structures) {
      const means = LANGUAGES.map((language) =>
        DISPATCHES.map(
          (dispatch) =>
            inGroup.find(
              (record) =>
                record.language === language &&
                record.structure === structure &&
                record.parameters.N === N &&
                record.parameters.Dispatch === dispatch,
            )?.meanNanoseconds,
        ),
      );
      if (means.flat().every((mean) => mean == null)) {
        continue;
      }
      const cells = means.flatMap(([staticMean, dynamicMean]) => [
        formatTime(staticMean),
        formatTime(dynamicMean),
        formatRatio(dynamicMean, staticMean),
      ]);
      lines.push(`| ${[N, structure, ...cells].join(" | ")} |`);
    }
  }
  return lines.join("\n");
};

const renderGroup = (group, records) => {
  const inGroup = records.filter((record) => record.group === group.name);
  if (group.dispatch) {
    return renderDispatchGroup(group, inGroup);
  }
  const find = (language, structure, parameters) =>
    inGroup.find(
      (record) =>
        record.language === language &&
        record.structure === structure &&
        parameterKey(record.parameters) === parameterKey(parameters),
    );
  const parameterSets = [];
  for (const record of sortRecords(inGroup)) {
    const parameters = Object.fromEntries(group.parameters.map((name) => [name, record.parameters[name]]));
    if (!parameterSets.some((known) => parameterKey(known) === parameterKey(parameters))) {
      parameterSets.push(parameters);
    }
  }
  parameterSets.sort(
    (a, b) => (a.N ?? 0) - (b.N ?? 0) || ORDERS.indexOf(a.Order) - ORDERS.indexOf(b.Order),
  );
  const kind = group.storage ? "Structure" : group.structures === LISTS ? "List" : "Tree";
  const columns = group.storage
    ? LANGUAGES.flatMap((language) => [`${language} allocated`, `${language} bytes per node`])
    : LANGUAGES.flatMap((language) => [`${language} mean`, `${language} ratio`, `${language} allocated`]);
  const header = [...group.parameters, kind, ...columns];
  const lines = [
    `### ${group.title}`,
    "",
    wrap(group.description),
    "",
    `| ${header.join(" | ")} |`,
    `| ${header.map((_, index) => (index < group.parameters.length + 1 ? "---" : "---:")).join(" | ")} |`,
  ];
  for (const parameters of parameterSets) {
    for (const structure of group.structures) {
      const cells = LANGUAGES.flatMap((language) => {
        const record = find(language, structure, parameters);
        if (group.storage) {
          const perNode = record?.allocatedBytes == null ? null : record.allocatedBytes / (parameters.N + 1);
          return [formatBytes(record?.allocatedBytes), perNode == null ? "–" : perNode.toFixed(1)];
        }
        const baseline = find(language, group.structures[0], parameters);
        return [
          formatTime(record?.meanNanoseconds),
          formatRatio(record?.meanNanoseconds, baseline?.meanNanoseconds),
          formatBytes(record?.allocatedBytes),
        ];
      });
      if (cells.every((cell) => cell === "–")) {
        continue;
      }
      lines.push(`| ${[...group.parameters.map((name) => parameters[name]), structure, ...cells].join(" | ")} |`);
    }
  }
  return lines.join("\n");
};

/** Renders the benchmark section of the README, between and including its markers. */
export const renderSection = (results) => {
  const parts = [
    START_MARKER,
    "<!-- Generated by render-benchmarks.mjs from benchmarks/results.json. -->",
    "",
    wrap(
      "Run the [Benchmarks workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/benchmarks.yml) with commit-results to update these results, which come from:",
    ),
    "",
    ...LANGUAGES.map((language) => wrap(describeEnvironment(language, results.environments?.[language]), "* ")),
    "",
    wrap(
      "Mean is the time of one invocation, which handles all N nodes; ratio compares it with the first structure of the same table, language and parameters; allocated is the heap memory one invocation allocates. Shared runners are noisy, so compare ratios rather than absolute times, and measure on your own hardware for decisions.",
    ),
    ...GROUPS.flatMap((group) => ["", renderGroup(group, results.records ?? [])]),
    "",
    END_MARKER,
  ];
  return parts.join("\n");
};

/** Replaces the benchmark section of a README. */
export const replaceSection = (readme, section) => {
  const start = readme.indexOf(START_MARKER);
  const end = readme.indexOf(END_MARKER);
  if (start < 0 || end < start) {
    throw new Error(`README.md must contain ${START_MARKER} followed by ${END_MARKER}.`);
  }
  return readme.slice(0, start) + section + readme.slice(end + END_MARKER.length);
};

const parseArguments = (argv) => {
  const [command, ...rest] = argv;
  const options = {};
  for (let index = 0; index < rest.length; index++) {
    const name = rest[index];
    if (!name.startsWith("--")) {
      throw new Error(`Unexpected argument ${name}.`);
    }
    if (name === "--check") {
      options.check = true;
    } else {
      options[name.slice(2)] = rest[++index];
    }
  }
  return { command, options };
};

export const main = (argv) => {
  const { command, options } = parseArguments(argv);
  const resultsPath = resolve(options.results ?? join(repositoryRoot, "benchmarks", "results.json"));
  if (command === "normalize") {
    const measured = [];
    const environments = {};
    if (options.csharp) {
      const { environment, records } = readBenchmarkDotNet(options.csharp);
      environments["C#"] = environment;
      measured.push(...records);
    }
    if (options.cpp) {
      const { environment, records } = readGoogleBenchmark(options.cpp, options["cpp-compiler"]);
      environments["C++"] = environment;
      measured.push(...records);
    }
    if (measured.length === 0) {
      throw new Error("Pass --csharp, --cpp or both.");
    }
    const existing = existsSync(resultsPath) ? JSON.parse(readFileSync(resultsPath, "utf8")) : undefined;
    const results = mergeResults(existing, measured, {
      environments,
      date: options.date ?? new Date().toISOString(),
      commit: options.commit ?? null,
      runUrl: options["run-url"] ?? null,
    });
    writeFileSync(resultsPath, `${JSON.stringify(results, null, 2)}\n`);
    console.log(`Wrote ${results.records.length} results to ${resultsPath}.`);
    return 0;
  }
  if (command === "readme") {
    const readmePath = resolve(options.readme ?? join(repositoryRoot, "README.md"));
    const results = JSON.parse(readFileSync(resultsPath, "utf8"));
    const readme = readFileSync(readmePath, "utf8");
    const updated = replaceSection(readme, renderSection(results));
    if (options.check) {
      if (updated !== readme) {
        console.error(
          `${readmePath} does not show ${resultsPath}; run: node .github/scripts/render-benchmarks.mjs readme`,
        );
        return 1;
      }
      console.log(`${readmePath} shows ${resultsPath}.`);
      return 0;
    }
    writeFileSync(readmePath, updated);
    console.log(`Rendered ${resultsPath} into ${readmePath}.`);
    return 0;
  }
  throw new Error("Usage: render-benchmarks.mjs normalize|readme [options]");
};

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try {
    process.exitCode = main(process.argv.slice(2));
  } catch (error) {
    console.error(error.message);
    process.exitCode = 1;
  }
}
