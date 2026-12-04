// Prints the ratio ranges that README "Choosing a structure" quotes, from benchmarks/results.json,
// for both languages together and for each language.
// Run from the repository root: node experiments/choosing-ranges.mjs
import { readFileSync } from "node:fs";

const { records: all } = JSON.parse(readFileSync("benchmarks/results.json", "utf8"));
const print = (...parts) => process.stdout.write(`${parts.join(" ")}\n`);
const key = (r) => JSON.stringify([r.language, r.group, r.parameters]);
const span = (ratios, digits) =>
  `${Math.min(...ratios).toFixed(digits)}–${Math.max(...ratios).toFixed(digits)} (${ratios.length})`;

const [S, R, A] = ["SizeBalancedTree", "RecursionlessSizeBalancedTree", "SizedAndThreadedAVLBalancedTree"];

for (const language of [null, "C#", "C++"]) {
  const records = all.filter((r) => language === null || r.language === language);
  const by = (group, structure) =>
    new Map(records.filter((r) => r.group === group && r.structure === structure).map((r) => [key(r), r.meanNanoseconds]));
  const range = (group, a, b) => {
    const x = by(group, a);
    const y = by(group, b);
    return span([...x].filter(([k]) => y.has(k)).map(([k, v]) => v / y.get(k)), 2);
  };
  print(`## ${language ?? "both languages"}`);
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
  print("tree(1000)/list(1000)", span(treeToList, 0));

  const openToCircular = records
    .filter((r) => r.group === "ListBenchmarks" && r.structure.includes("Open"))
    .map((l) => {
      const circular = records.find(
        (m) => key(m) === key(l) && m.structure === l.structure.replace("Open", "Circular"),
      );
      return l.meanNanoseconds / circular.meanNanoseconds;
    });
  print("Open/Circular", span(openToCircular, 2));
}
