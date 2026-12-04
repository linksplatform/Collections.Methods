# Issue 79 continuation checklist

Objective: deliver every requirement of issue 79 and the PR 108 review comments
in this single pull request, including C++ and C# parity, static and dynamic
dispatch, reproducible proof, documentation, release metadata and passing CI.

## Plan and acceptance evidence

- [x] Read the issue and every issue comment, PR conversation, inline comment
  and review. No required sub-issues were identified. The requirements are
  inventoried in the adjacent README and the comments of December 3 and 4.
- [x] Inspect the recovery branch and previous execution log. Two useful
  commits were preserved only on recovery: `725cd2b` (measurements) and
  `efac2d1` (14 Codacy findings). Its final commit contains investigation logs.
- [x] Restore the useful commits without reverting later work; merge current
  main into the prepared branch.
- [ ] Recheck static/dynamic coverage, shared algorithms, override behavior,
  API parity and compiled dispatch evidence for all three trees and four lists.
- [x] Review the latest benchmark artifact against main; update stale results
  and document actual performance limits without claiming unsupported speedups.
- [x] Verify and fix the Codacy findings and both CodeQL review threads.
- [x] Check package versions and release notes for both languages.
- [x] Run focused local checks and the manual equivalents of pre-commit hooks;
  use existing CI for full suites, coverage and compiler/platform matrices.
- [x] Rewrite the PR title/body for its final scope, reproduction, tests,
  measurements and hook substitution; retain `Resolves #79`.
- [ ] Push only `issue-79-48a49142`, verify checks on the final SHA, mark ready,
  wait for review applications and address any findings.
- [ ] Read the complete PR diff, verify default-branch ancestry, clean worktree,
  no removed features and consistency of code, tests and documentation.

## Initial CI investigation

Recent workflow runs were checked against HEAD `ca7433d` and its commit time.
All Actions checks passed. The external Codacy check `145088984641` reports
14 new findings: eight Python D212 docstring findings, five JavaScript quote
findings and one nonliteral-file-name finding. These match the fixes preserved
in `efac2d1`. Current responses and downloaded logs are kept locally in
`ci-logs/`; they are not library sources.

The pre-commit executable is unavailable. Before commits, run
`node .github/scripts/check-file-sizes.mjs` and
`git diff --cached --check -- .github benchmarks cpp csharp experiments README.md`.
If a hook blocks a commit, bypass only after these checks and disclose it in
the PR description.

## Restored work and refreshed measurements

Fast-forwarded to the two useful recovery commits, retaining their history.
Merged main `7baee7d` in `f73394e`; no conflicts. The final recovery commit's
six diagnostic files contain no additional source changes and remain outside
the PR. Both CodeQL threads were already resolved, and the current CodeQL
check passes. Codacy verified its restored fixes on `249f5a2` and passes.

The completed [Benchmarks run 47346614151][benchmarks] measured the fixed C#
forwarder sites at `ca7433d`, but its results had not been committed. Copied
its complete report into `benchmarks/results.json`, regenerated the README
tables and recalculated every quoted selection range. It retains the C++
measurements from run 47325919529. The new C# run used an AMD EPYC runner;
earlier runs used Intel Xeon, so a cross-run ratio is not an isolated measure
of a code change. The same-run dispatch comparison finds C++ dynamic/static
ratios of 1.20–1.60 for trees and 2.50–2.60 for lists. C# ratios are
1.11–1.54 for trees and 0.70–1.59 for lists. The README explicitly records
the C# case where the class wins; no universal speedup is claimed.

The C# package version had remained 1.0.1 and the C++ package 0.4.0 despite
their new public APIs. Prepared 1.1.0 and 0.5.0 respectively; both release
notes already describe the new APIs. The consumer example's default 1.0.1
continues to demonstrate the oldest compatible class API, while CI passes
the package under test's actual version explicitly.

Local checks: all 210 script tests pass (including actual C++ NuGet package
restoration and compilation); XML documentation checks all 110 source files;
Python compilation and both changed JavaScript syntax checks pass; README
rendering matches the results. Full source suites remain covered by CI.

## Dispatch fallback regression found in the final review

The parser reused `k` for the number of loaded slots and then for the number
of added offsets. If no vtable-pointer rule matched, its fallback iterated over
the latter count and could omit loaded slots. Two objdump fixtures in
`experiments/check-dispatch-wide/fallback.test.mjs` reproduce it: an operation
with two loaded slots and zero or one added offsets reached only one or two
functions before the fix, instead of all three. Keeping `loadedCount` separate
makes both tests pass. They run in the existing C++ package CI job, without
compiling anything. All 18 focused dispatch/build/workflow tests pass locally.
The existing real GCC and Clang probes also run in CI on the corrected parser.

Codacy then reported a repeated-space regex and five nonliteral-file warnings
in the new regression test. The regex now uses an explicit count. Each file
warning has a narrow ESLint annotation: the source URL is constant and every
fixture path is constructed inside the test's private temporary directory,
with no external input. Both regression cases still pass.

The PR was marked ready after its title and description were rewritten. On
`249f5a2`, Codacy, CodeQL, C# tests/validation/coverage, all documentation and
workflow checks, C++ coverage/package checks and GCC/Clang/MSVC tests pass.
AppleClang and sanitizer validation were still running when the fallback fix
was prepared; final-SHA verification and the review window remain open.

[benchmarks]: https://github.com/linksplatform/Collections.Methods/actions/runs/47346614151
