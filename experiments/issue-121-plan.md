# Issue 121 execution plan

Objective: deliver every dependency update and required migration in PR 122,
with current registry evidence, reproducible tests, passing CI and review.

- [x] Read issue, comments, PR conversations, inline comments and reviews.
  No required sub-issues were returned by the GitHub API.
- [x] Inspect recovery commit 17a19790 and previous session's authenticated gist.
- [x] Inventory every dependency, toolchain, action and submodule; record original,
  latest stable and selected versions plus migration sources and exceptions.
- [x] Restore and complete .NET/xUnit migration, coverage, package consumer,
  documentation and benchmark integration; prepare a new package version.
- [x] Update Python/JavaScript tooling and add honest manifests/locks where needed.
- [x] Update actions, C++ dependencies, infrastructure and updater coverage;
  supersede Dependabot PR 107 without reverting PR 117.
- [x] Replace duplicated compatibility logic with current upstream features;
  report actual upstream defects with reproductions and retained workarounds.
- [x] Run focused local regressions and manual pre-commit equivalents before
  each commit; use CI for full resource-intensive builds and suites.
- [x] Audit resulting dependencies for security advisories.
- [ ] Investigate CI: list recent runs with timestamps/SHA, preserve failed logs,
  read actual errors with line numbers, fix and verify the current commit.
  Initial PR failure: markdownlint checks imported upstream registry documents
  in dev/log (ci-logs/readme-badges-47350144419.log:892-915).
  Later PDF failures reproduced old latexminted's Python argparse incompatibility
  and mismatched TeX styles; current Python/TeX versions pass full PDF generation.
  Removing the broad CodeQL exclusion exposed one false positive; a native
  constexpr declaration passes analysis with the query enabled.
  Re-reading PR 117's original log found HTTP 401 masked as a disabled setting;
  five mocked GitHub CLI regressions verify the corrected API error handling.
- [ ] Fetch/merge main, review complete PR diff for removals and regressions,
  commit and push only issue-121-c71a3f60cd9b, update PR title/body with Fixes #121,
  test evidence, superseded PRs and hook handling; ensure working tree is clean.
- [ ] Mark ready, wait up to 15 minutes for review apps, address all findings,
  verify every check and acceptance criterion; keep unmerged if truly blocked.

## Requirement evidence

| Requirement | Implementation / verification |
| --- | --- |
| Every direct/transitive dependency and toolchain | [Migration report](dependency-update-report.md), [250-package inventory](locked-dependencies.md), primary registry JSON and reproducible research scripts |
| .NET major migrations and next release | SDK 11 plus SDK 10 LTS; package 2.0.0; ten NuGet locks; native MTP/xUnit v3/Coverlet; both-target hosted tests, 100% coverage and isolated package consumers |
| Python/JavaScript manifests and migrations | Private development manifests, hashed locks, current interpreter/Node pins; Python audit/syntax, npm audit, math and secret regressions |
| C++ and infrastructure | Current CMake/GTest/Benchmark/Interfaces source; pinned GCC 16 and LLVM 23; Windows and Xcode 27.2 matrix; hosted sanitizers, coverage, package and dispatch checks |
| Native upstream replacements | Removed custom coverage parser, entry-point comparisons and CodeQL feed/query workarounds; uv activation and GitHub self-repository syntax |
| Retained compatibility constraints | Four package exceptions; nine upstream reports linked with evidence in migration report; focused benchmark, math and Doxygen regressions |
| Update coverage and earlier PRs | Dependabot covers all manifests, actions and gitlinks; experiment path-selection regression; supersede 107, preserve 117; main Dependabot Health passes |
| Security and hooks | NuGet/npm/PyPI/Cargo audits report zero advisories; secret negative probe passes; normal installed pre-commit hooks, no bypass |
| Preserve new main functionality | Merge e71ca36 and f9909a1; retain static/dynamic polymorphism and unchecked investigation; compile four polymorphism experiments, run unchecked verification and preserve all algorithm bodies |

Final publication/review status is recorded in
[PR 122](https://github.com/linksplatform/Collections.Methods/pull/122), where
run links can name the final commit without another documentation-only push.
Current main's two release jobs require owner repair of an invalid NuGet API
key (HTTP 403). Existing preflight states the corrective action and fails main;
PR validation needs no publishing credentials. This external release blocker
must remain explicit and the PR must remain unmerged.

Resource policy: sequential heavy builds, one compiler where possible; preserve
logs, avoid redundant full local builds and bound any stack/memory probes.
