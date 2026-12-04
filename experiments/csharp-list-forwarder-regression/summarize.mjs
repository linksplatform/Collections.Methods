// Summarizes the output of run.sh: for every kind and N, the median over the
// runs of the per-run medians on main and here, and their ratio.
//   bash experiments/csharp-list-forwarder-regression/run.sh ... > run.log
//   node experiments/csharp-list-forwarder-regression/summarize.mjs < run.log
import { readFileSync } from "node:fs";

const groups = new Map();
for (const line of readFileSync(0, "utf8").split("\n")) {
  const match = /^(main|head)\s+(\S+)\s+N=(\d+)\s+median\s+([\d.]+) us/.exec(line);
  if (match) {
    const [, tree, kind, n, median] = match;
    const key = `${kind} N=${n}`;
    if (!groups.has(key)) {
      groups.set(key, { main: [], head: [] });
    }
    const entry = groups.get(key);
    (tree === 'main' ? entry.main : entry.head).push(Number(median));
  }
}
const middle = (values) => {
  const sorted = [...values].sort((a, b) => a - b);
  return sorted[Math.floor(sorted.length / 2)];
};
for (const [key, { main, head }] of groups) {
  const ratio = middle(head) / middle(main);
  process.stdout.write(`${key.padEnd(28)} main ${middle(main).toFixed(2).padStart(10)} us  here ${middle(head).toFixed(2).padStart(10)} us  here/main ${ratio.toFixed(2)}\n`);
}
