// Prints the ratio ranges that README "Choosing a structure" quotes, from benchmarks/results.json.
import { readFileSync } from "node:fs";
const { records } = JSON.parse(readFileSync(process.argv[2] ?? "benchmarks/results.json", "utf8"));
const key = (r) => JSON.stringify([r.language, r.group, r.parameters]);
const by = (group, structure) => new Map(records.filter((r) => r.group === group && r.structure === structure).map((r) => [key(r), r.meanNanoseconds]));
const range = (group, a, b) => {
  const x = by(group, a), y = by(group, b);
  const ratios = [...x].filter(([k]) => y.has(k)).map(([k, v]) => v / y.get(k));
  return `${Math.min(...ratios).toFixed(2)}–${Math.max(...ratios).toFixed(2)} (${ratios.length})`;
};
const [S, R, A] = ["SizeBalancedTree", "RecursionlessSizeBalancedTree", "SizedAndThreadedAVLBalancedTree"];
console.log("AVL/SBT attach+detach", range("TreeBenchmarks", A, S));
console.log("AVL/SBT search", range("TreeSearchBenchmarks", A, S));
console.log("SBT/Recursionless attach+detach", range("TreeBenchmarks", S, R));
console.log("SBT/Recursionless search", range("TreeSearchBenchmarks", S, R));
console.log("Recursionless/SBT attach+detach", range("TreeBenchmarks", R, S));
const lists = records.filter((r) => r.group === "ListBenchmarks" && r.parameters.N === 1000);
const trees = records.filter((r) => r.group === "TreeBenchmarks" && r.parameters.N === 1000);
const ratios = [];
for (const l of lists) for (const t of trees) if (t.language === l.language) ratios.push(t.meanNanoseconds / l.meanNanoseconds);
console.log("tree(1000)/list(1000)", Math.min(...ratios).toFixed(0), Math.max(...ratios).toFixed(0));
const open = [];
for (const l of lists) if (l.structure.includes("Open")) {
  const c = lists.find((m) => m.language === l.language && m.structure === l.structure.replace("Open", "Circular"));
  open.push(l.meanNanoseconds / c.meanNanoseconds);
}
console.log("Open/Circular", Math.min(...open).toFixed(2), Math.max(...open).toFixed(2));
