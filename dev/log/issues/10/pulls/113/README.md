# Recheck unchecked performance for issue 10

The [issue][issue] requests a performance comparison with and without
`unchecked`. The [maintainer's comment][feedback] asks to double-check the
original speedup and remove unchecked throughout the latest C# code if it
is confirmed. There are no required sub-issues. The subsequent CodeQL review
found eight issues in the experiment harness, described below.

| Requirement | Implementation and evidence |
| --- | --- |
| Use the latest default branch. | Merged `main` at `7baee7d`, then `e71ca36` when PR #108 landed during final verification, preserving history and the new static and dynamic APIs. |
| Audit all C# code. | Five production unchecked statements, all in the AVL implementation; no other production statements or expressions. The compiler experiment reads every library source file. |
| Double-check the speedup. | Current-source Roslyn transformation; 375 identical method bodies and matching metadata except the module GUID; default overflow and array bounds probes; checked-mode negative control. |
| Compare tree performance. | Ascending, descending and seed-10 random attach/detach workloads; 1024 nodes, 64 repetitions, 24 samples per variant across fresh processes; raw results retained. |
| Remove unchecked everywhere if the speedup is true. | The claimed improvement is not substantiated. Preserve existing blocks and withdraw the earlier recommendation. |
| Reproducible automated verification. | Existing C# CI job runs `--verify-only`; checks every intermediate tree state on small workloads and matching checksums. CI selection regression tests cover changes to the experiment. |
| Preserve existing features and prepare release. | No algorithms or APIs removed. Prepare C# 1.1.1 after main's 1.1.0, retaining both release notes and a README link to the corrected analysis. |

## Validation

- Release experiment builds with warnings treated as errors.
- .NET 8.0.34 verification passes, including the overflow negative control.
- The finite timing run and all raw samples are in
  [results-net8.txt][results]. Observed wall-clock differences between
  identical compilations are not attributed to the keyword.
- The focused CI selector tests and workflow policy tests pass (70 tests).
- Hosted validation, coverage, package consumer and analysis results are
  available in the [PR checks][checks] for the latest pushed commit.

The [corrected report][report] explains the original methodology problems
and how to reproduce the replacement experiment. Original raw logs are
retained under `experiments/unchecked/historical/`; obsolete runners and
copied trees are preserved in Git history.

## Latest main refresh

PR #108 merged during the final fetch and moved the five unchecked blocks
into `SizedAndThreadedAVLBalancedTreeAlgorithms.cs`. The comparison reads
all 37 current sources, including both class and struct APIs. The refreshed
375-body comparison, boundary probes, invariant checks and finite timing
run all complete successfully. The package conflict retains main's static
polymorphism notes and appends the unchecked result, with version 1.1.1.

## CodeQL review

The first hosted [CodeQL run][codeql] tested `d3bb04d`, after the latest
implementation commit. The failed C# job reported eight findings in lines
7409–7418 of the [preserved log][codeql-log]: one `cs/local-not-disposed`
in `Compilation.cs:100` and seven `cs/path-combine` findings in
`Compilation.cs:22,26,28` and `Program.cs:74,181,182,194`.

The assembly-loading stream now has a `using` declaration, so it is disposed
after `LoadFromStream` copies the assembly. All seven path constructions now
use `Path.Join`, which retains earlier components when a later argument is
rooted. The Release build and the focused .NET 8 verification pass after
these changes. The current-commit CodeQL check verifies their analysis.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/10
[feedback]: https://github.com/linksplatform/Collections.Methods/pull/113#issuecomment-7417683795
[checks]: https://github.com/linksplatform/Collections.Methods/pull/113/checks
[report]: ../../../../../../PERFORMANCE_ANALYSIS.md
[results]: ../../../../../../experiments/unchecked/results-net8.txt
[codeql]: https://github.com/linksplatform/Collections.Methods/actions/runs/47381584797
[codeql-log]: CodeQL-47381584797.log.gz
