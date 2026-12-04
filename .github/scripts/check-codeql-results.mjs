import { readdirSync, readFileSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

export const findings = (reports) => {
  if (reports.length === 0 || reports.some((report) =>
    !Array.isArray(report.runs) || report.runs.length === 0 ||
    report.runs.some((run) => !Array.isArray(run.results)))) {
    throw new Error("CodeQL did not produce a complete SARIF report.");
  }
  return reports.flatMap((report) =>
    report.runs.flatMap((run) => run.results.map((result) => {
      const location = result.locations?.[0]?.physicalLocation;
      const file = location?.artifactLocation?.uri ?? "(location unavailable)";
      const line = location?.region?.startLine ?? "?";
      return `${file}:${line} ${result.ruleId ?? "(rule unavailable)"}`;
    })));
};

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  try {
    const directory = process.argv[2];
    const reports = readdirSync(directory).filter((entry) => entry.endsWith(".sarif"))
      .map((entry) => JSON.parse(readFileSync(join(directory, entry), "utf8")));
    const results = findings(reports);
    if (results.length > 0) {
      console.error(`CodeQL reported ${results.length} findings:\n${results.join("\n")}`);
      process.exitCode = 1;
    } else {
      console.log("CodeQL reported zero findings.");
    }
  } catch (error) {
    console.error(`CodeQL results could not be checked: ${error.message}`);
    process.exitCode = 1;
  }
}
