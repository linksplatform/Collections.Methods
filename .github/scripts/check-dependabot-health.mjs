import { execFileSync } from "node:child_process";
import { fileURLToPath } from "node:url";

const ageLimitDays = 14;
const day = 86_400_000;

export const overdueUpdates = (pages, now) => {
  if (!Array.isArray(pages) || pages.length === 0 || pages.some((page) => !Array.isArray(page))) {
    throw new Error("Expected paginated pull request results.");
  }
  const overdue = [];
  for (const pull of pages.flat()) {
    if (pull.state !== "open" || pull.user?.login !== "dependabot[bot]") {
      continue;
    }
    const age = (now - Date.parse(pull.created_at)) / day;
    if (!Number.isFinite(age) || !Number.isSafeInteger(pull.number)) {
      throw new Error("An open Dependabot pull request has invalid metadata.");
    }
    if (age > ageLimitDays) {
      overdue.push({ number: pull.number, age: Math.floor(age) });
    }
  }
  return overdue;
};

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  try {
    const repository = process.env.GITHUB_REPOSITORY;
    if (!/^[\w.-]+\/[\w.-]+$/.test(repository)) {
      throw new Error("Set GITHUB_REPOSITORY to owner/repository.");
    }
    const response = execFileSync("gh", ["api", "--paginate", "--slurp",
      `repos/${repository}/pulls?state=open&per_page=100`], { encoding: "utf8" });
    const updates = overdueUpdates(JSON.parse(response), Date.now());
    for (const { number, age } of updates) {
      console.error(`::error title=Overdue Dependabot update::PR #${number} has been open for ${age} days. Review it or close it if superseded. https://github.com/${repository}/pull/${number}`);
    }
    console.log(`${updates.length} open Dependabot updates older than ${ageLimitDays} days.`);
    process.exitCode = updates.length === 0 ? 0 : 1;
  } catch (error) {
    console.error(`Dependabot health check failed: ${error.message}`);
    process.exitCode = 1;
  }
}
