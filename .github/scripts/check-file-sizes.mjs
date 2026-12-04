import { execFileSync } from "node:child_process";
import { lstatSync, readFileSync } from "node:fs";

const code = /(?:\.(?:c|cc|cpp|cs|h|hpp|mjs|py|sh|ya?ml)|\/CMakeLists\.txt)$/i;
const documentation = /\.md$/i;

const paths = execFileSync("git", ["ls-files", "-z", "--",
  ".github", "benchmarks", "cpp", "csharp", "experiments", "README.md"], { encoding: "utf8" });

for (const path of paths.split("\0")) {
  const limit = code.test(path) ? 1500 : documentation.test(path) ? 2500 : 0;
  if (limit === 0 || !lstatSync(path).isFile()) {
    continue;
  }
  const file = readFileSync(path, "utf8");
  const lines = file.split("\n").length - Number(file.endsWith("\n") || file === "");
  if (lines > limit) {
    console.error(`${JSON.stringify(path)} has ${lines} lines. The limit is ${limit}.`);
    process.exitCode = 1;
  }
}
