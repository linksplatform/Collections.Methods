#!/usr/bin/env node

/**
 * Require full line coverage of the library by the C# tests.
 *
 * Reads the Cobertura reports that coverlet writes for
 * `dotnet test --collect "XPlat Code Coverage"` and fails with the file and
 * line of every library line that no test executed. Only the package named
 * by --package (default: Platform.Collections.Methods) is checked, so test
 * and benchmark code does not count.
 *
 * Usage: node check-csharp-coverage.mjs [--package <name>] [--verbose] <coverage.cobertura.xml>...
 * `--verbose`, VERBOSE=1 or RUNNER_DEBUG=1 prints the coverage of every file.
 * Writes a Markdown summary to GITHUB_STEP_SUMMARY when it is set. File names
 * are reported relative to GITHUB_WORKSPACE (or the current directory), so
 * the annotations point at the repository files.
 */

import { appendFileSync, readFileSync } from "node:fs";
import { isAbsolute, join, relative } from "node:path";

const attribute = (element, name) => new RegExp(`\\b${name}="([^"]*)"`).exec(element)?.[1];

// Line hits of every class of the package: Map<file, Map<line, hits>>.
// Hits of the same line in several classes (e.g. nested or partial classes,
// or several reports) are summed, so a line counts as covered if any run hit it.
export const collectLines = (reports, packageName, files = new Map(), root = undefined) => {
  let found = false;
  for (const report of reports) {
    // coverlet writes class file names relative to the single <source> directory.
    const source = /<source>([^<]*)<\/source>/.exec(report)?.[1];
    const resolve = (file) => {
      const path = source && !isAbsolute(file) ? join(source, file) : file;
      return root && isAbsolute(path) ? relative(root, path) : path;
    };
    const packagePattern = /<package\b[^>]*>[\s\S]*?<\/package>/g;
    for (const [packageSource] of report.matchAll(packagePattern)) {
      if (attribute(packageSource.slice(0, packageSource.indexOf(">")), "name") !== packageName) {
        continue;
      }
      found = true;
      for (const [classSource] of packageSource.matchAll(/<class\b[^>]*>[\s\S]*?<\/class>/g)) {
        const file = resolve(attribute(classSource.slice(0, classSource.indexOf(">")), "filename"));
        const lines = files.get(file) ?? new Map();
        files.set(file, lines);
        // Method bodies repeat the class lines; the class level list is enough.
        const classLines = classSource.slice(classSource.lastIndexOf("</methods>") + 1);
        for (const [line] of classLines.matchAll(/<line\b[^>]*>/g)) {
          const number = Number(attribute(line, "number"));
          lines.set(number, (lines.get(number) ?? 0) + Number(attribute(line, "hits")));
        }
      }
    }
  }
  if (!found) {
    throw new Error(`No coverage report contains the package ${packageName}`);
  }
  return files;
};

export const summarize = (files) => {
  const summary = [...files].map(([file, lines]) => {
    const missed = [...lines].filter(([, hits]) => hits === 0).map(([number]) => number).sort((a, b) => a - b);
    return { file, total: lines.size, missed };
  });
  summary.sort((a, b) => a.file.localeCompare(b.file));
  const total = summary.reduce((sum, { total: lines }) => sum + lines, 0);
  const missed = summary.reduce((sum, file) => sum + file.missed.length, 0);
  return { files: summary, total, covered: total - missed };
};

const percent = ({ total, covered }) => (total === 0 ? 100 : (100 * covered) / total).toFixed(2);

export const run = (args = process.argv.slice(2), environment = process.env) => {
  let verbose = environment.VERBOSE === "1" || environment.RUNNER_DEBUG === "1";
  let packageName = "Platform.Collections.Methods";
  const paths = [];
  for (let index = 0; index < args.length; index++) {
    if (args[index] === "--verbose") {
      verbose = true;
    } else if (args[index] === "--package") {
      packageName = args[++index];
    } else {
      paths.push(args[index]);
    }
  }
  if (paths.length === 0 || !packageName) {
    console.error("Usage: node check-csharp-coverage.mjs [--package <name>] [--verbose] <coverage.cobertura.xml>...");
    return 2;
  }

  let result;
  try {
    const reports = paths.map((path) => readFileSync(path, "utf8"));
    result = summarize(collectLines(reports, packageName, new Map(), environment.GITHUB_WORKSPACE || process.cwd()));
  } catch (error) {
    console.error(`::error title=C# coverage check failed::${error.message}`);
    return 1;
  }

  const rows = result.files.map((file) => `| ${file.file} | ${percent({ total: file.total, covered: file.total - file.missed.length })}% | ${file.missed.join(", ")} |`);
  if (verbose) {
    console.log(rows.join("\n"));
  }
  if (environment.GITHUB_STEP_SUMMARY) {
    appendFileSync(
      environment.GITHUB_STEP_SUMMARY,
      [`### C# line coverage of ${packageName}: ${percent(result)}%`, "", "| File | Lines | Missed lines |", "| --- | --- | --- |", ...rows, ""].join("\n"),
    );
  }
  for (const file of result.files) {
    for (const line of file.missed) {
      console.error(`::error file=${file.file},line=${line},title=Line not covered::No C# test executes this line.`);
    }
  }
  console.log(`${packageName}: ${result.covered} of ${result.total} lines covered (${percent(result)}%).`);
  return result.covered === result.total ? 0 : 1;
};

if (process.argv[1] && import.meta.url === new URL(`file://${process.argv[1]}`).href) {
  process.exitCode = run();
}
