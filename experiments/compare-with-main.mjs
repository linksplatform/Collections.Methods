// Prints the C# means of a results file (by default benchmarks/results.json)
// divided by those of a base results file, such as the one of main, per group,
// structure and parameters. git show origin/main:benchmarks/results.json writes
// the one of main.
// Usage: node experiments/compare-with-main.mjs <base-results.json> [results.json]
import { readFileSync } from 'node:fs';

const [basePath, headPath = 'benchmarks/results.json'] = process.argv.slice(2);
if (!basePath) {
  process.stderr.write('Usage: node experiments/compare-with-main.mjs <base-results.json> [results.json]\n');
  process.exit(2);
}
const load = (path) => JSON.parse(readFileSync(path, 'utf8')).records.filter((record) => record.language === 'C#');
const key = (record) => `${record.group} ${record.structure} ${JSON.stringify(record.parameters)}`;
const base = new Map(load(basePath).map((record) => [key(record), record]));
for (const record of load(headPath)) {
  const baseRecord = base.get(key(record));
  if (baseRecord) {
    const ratio = record.meanNanoseconds / baseRecord.meanNanoseconds;
    process.stdout.write(`${ratio.toFixed(2)}  ${key(record)}\n`);
  }
}
