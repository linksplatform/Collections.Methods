// Prints the ratio ranges that README "Choosing a structure" quotes, from benchmarks/results.json.
// Run from the repository root: node experiments/choosing-ranges.mjs
import { readFileSync } from "node:fs";

const { records } = JSON.parse(readFileSync("benchmarks/results.json", "utf8"));
const print = (...parts) => process.stdout.write(`${parts.join(" ")}\n`);
const key = (r) => JSON.stringify([r.language, r.group, r.parameters]);
const by = (group, structure) =>
  new Map(records.filter((r) => r.group === group && r.structure === structure).map((r) => [key(r), r.meanNanoseconds]));
const range = (group, a, b) => {
  const x = by(group, a);
  const y = by(group, b);
  const ratios = [...x].filter(([k]) => y.has(k)).map(([k, v]) => v / y.get(k));
  return `${Math.min(...ratios).toFixed(2)}–${Math.max(...ratios).toFixed(2)} (${ratios.length})`;
};

const [S, R, A] = ["SizeBalancedTree", "RecursionlessSizeBalancedTree", "SizedAndThreadedAVLBalancedTree"];
print("AVL/SBT attach+detach", range("TreeBenchmarks", A, S));
print("AVL/SBT search", range("TreeSearchBenchmarks", A, S));
print("SBT/Recursionless attach+detach", range("TreeBenchmarks", S, R));
print("SBT/Recursionless search", range("TreeSearchBenchmarks", S, R));
print("Recursionless/SBT attach+detach", range("TreeBenchmarks", R, S));

const lists = records.filter((r) => r.group === "ListBenchmarks" && r.parameters.N === 1000);
const trees = records.filter((r) => r.group === "TreeBenchmarks" && r.parameters.N === 1000);
const treeToList = lists.flatMap((l) =>
  trees.filter((t) => t.language === l.language).map((t) => t.meanNanoseconds / l.meanNanoseconds),
);
print("tree(1000)/list(1000)", Math.min(...treeToList).toFixed(0), Math.max(...treeToList).toFixed(0));

const openToCircular = lists
  .filter((l) => l.structure.includes("Open"))
  .map((l) => {
    const circular = lists.find((m) => m.language === l.language && m.structure === l.structure.replace("Open", "Circular"));
    return l.meanNanoseconds / circular.meanNanoseconds;
  });
print("Open/Circular", Math.min(...openToCircular).toFixed(2), Math.max(...openToCircular).toFixed(2));
