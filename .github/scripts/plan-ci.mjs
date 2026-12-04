import { execFileSync } from "node:child_process";
import { appendFileSync } from "node:fs";
import { fileURLToPath } from "node:url";

const root = fileURLToPath(new URL("../../", import.meta.url));

export const selectChecks = (paths) => {
  const workflow = (path) => path.startsWith(".github/");
  const shared = (path) =>
    path === "README.md" || path === "global.json" || path === "Directory.Build.props" || path === "Directory.Packages.props" ||
    path.startsWith(".github/actions/ci-plan/") ||
    path === ".github/scripts/pack-cpp-nuget.mjs" ||
    /^\.github\/scripts\/plan-ci(?:\.test)?\.mjs$/.test(path) ||
    /^\.github\/scripts\/[^/]*nuget-(?:release|package)/.test(path);
  return {
    csharp: paths.some((path) =>
      shared(path) || path.startsWith("csharp/") ||
      path === "experiments/benchmark-smoke.sh" || path.startsWith("experiments/sonar/") ||
      path.startsWith("experiments/csharp-") ||
      path.startsWith("experiments/unchecked/") ||
      path === "experiments/UncheckedPerformanceComparison.csproj" ||
      path.startsWith("examples/NuGetConsumer/") ||
      path === ".github/workflows/csharp.yml" ||
      /^\.github\/scripts\/[^/]*csharp/.test(path)),
    cpp: paths.some((path) =>
      shared(path) || path.startsWith("cpp/") ||
      ["pyproject.toml", "uv.lock", ".python-version"].includes(path) ||
      path.startsWith(".github/actions/setup-tools/") ||
      /^\.github\/workflows\/(cpp-test|deploy-cpp)\.yml$/.test(path) ||
      /^\.github\/scripts\/(?:cpp-|[^/]*cpp-nuget)/.test(path)),
    documentation: paths.some((path) =>
      path === "README.md" || path === ".github/workflows/csharp.yml" ||
      ["pyproject.toml", "uv.lock", ".python-version"].includes(path) ||
      path.startsWith(".github/actions/setup-tools/") ||
      path === ".github/scripts/publish-docs.sh" ||
      /^\.github\/scripts\/[^/]*csharp/.test(path) ||
      /^(?:csharp\/[^/]+\.ya?ml|csharp\/docfx\.json|csharp\/[\s\S]*\.cs(?:proj)?)$/.test(path)),
    workflows: paths.some((path) => workflow(path) || path.endsWith(".sh") ||
      [".secretlintrc.json", ".markdownlint.json", ".markdownlint-cli2.jsonc", ".pre-commit-config.yaml", "package.json", "package-lock.json", "pyproject.toml", "uv.lock", ".python-version", ".nvmrc", ".gitmodules", "global.json", "Directory.Build.props", "Directory.Packages.props"].includes(path)),
    badges: paths.some((path) =>
      path === "README.md" || path === ".markdownlint.json" ||
      ["package.json", "package-lock.json", ".nvmrc", ".markdownlint-cli2.jsonc"].includes(path) ||
      path === "experiments/verify-math-lint.mjs" ||
      (path.startsWith("experiments/") && path.endsWith(".md")) ||
      (path.startsWith("dev/log/") && path.endsWith(".md")) ||
      path.startsWith("benchmarks/") || workflow(path)),
    xmlDocs: paths.some((path) =>
      shared(path) || path === "Doxyfile" ||
      ["pyproject.toml", "uv.lock", ".python-version"].includes(path) ||
      path.startsWith("csharp/") || path.startsWith("cpp/") || path.startsWith("examples/") ||
      path === ".github/workflows/xml-docs.yml" ||
      /^\.github\/scripts\/(?:check-(?:xml-docs|doxygen-coverage)|(?:build|validate)-cpp-docs|doxygen-para-filter|publish-docs)/.test(path)),
  };
};

const allChecks = { csharp: true, cpp: true, documentation: true, workflows: true, badges: true, xmlDocs: true };

export const plan = ({ base, head, git = execFileSync }) => {
  if (!base || !head || /^0+$/.test(base)) {
    return { checks: allChecks, reason: "A comparison commit is unavailable. Running all checks." };
  }
  try {
    const paths = git("git", ["diff", "--no-renames", "--name-only", "-z", base, head, "--"], {
      cwd: root,
      encoding: "utf8",
      maxBuffer: 16 * 1024 * 1024,
      stdio: ["ignore", "pipe", "pipe"],
    }).split("\0").filter(Boolean);
    return { checks: selectChecks(paths), paths, reason: `Compared ${paths.length} changed paths.` };
  } catch {
    return { checks: allChecks, reason: "Git could not compare the commits. Running all checks." };
  }
};

if (import.meta.main) {
  const { checks, paths, reason } = plan({ base: process.env.BASE_SHA, head: process.env.GITHUB_SHA });
  const output = Object.entries(checks).map(([name, result]) => `${name}=${result}`).join("\n");
  console.log(`::notice title=CI selection::${reason} ${output.replaceAll("\n", ", ")}`);
  if (process.env.VERBOSE === "1" || process.env.RUNNER_DEBUG === "1") {
    console.log(JSON.stringify(paths ?? []));
  }
  if (process.env.GITHUB_OUTPUT) {
    appendFileSync(process.env.GITHUB_OUTPUT, `${output}\n`);
  }
}
