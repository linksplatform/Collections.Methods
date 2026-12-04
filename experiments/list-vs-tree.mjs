// Tries the pairings behind README's "lists are X to Y times faster than a tree with 1000 elements".
// Run from the repository root: node experiments/list-vs-tree.mjs
import { readFileSync } from "node:fs";

const { records } = JSON.parse(readFileSync("benchmarks/results.json", "utf8"));
const at = (g) => records.filter((r) => r.group === g && r.parameters.N === 1000);
for (const lang of ["C#", "C++"]) {
  const lists = at("ListBenchmarks").filter((r) => r.language === lang);
  for (const order of ["Ascending", "Descending", "Random"]) {
    const trees = at("TreeBenchmarks").filter((r) => r.language === lang && r.parameters.Order === order);
    const rs = trees.flatMap((t) => lists.map((l) => t.meanNanoseconds / l.meanNanoseconds));
    process.stdout.write(`${lang} ${order} ${Math.min(...rs).toFixed(1)} ${Math.max(...rs).toFixed(1)}\n`);
  }
}
