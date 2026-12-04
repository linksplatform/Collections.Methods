# Performance of C# unchecked blocks

Removing the five `unchecked` blocks in the current C# AVL implementation
produces **identical compiled code** with the repository's Release settings.
The earlier claim of a 2–9% speedup is withdrawn. There is no demonstrated
performance reason to remove the blocks.

This rechecks [issue #10][issue] against `main` at `e71ca36`, including the
shared static and dynamic C# algorithms. The [PR feedback][feedback]
asks to remove `unchecked` across the latest C# code **if** the claimed
speedup is confirmed. That condition is not established, so the existing
blocks and overflow behavior are preserved.

## What unchecked does

`unchecked` controls integer overflow checking, not array bounds checking.
The [C# language documentation][language] states that the compiler option
`CheckForOverflowUnderflow` determines the default context for nonconstant
integer expressions; its default is unchecked. The repository confirms this:

```sh
dotnet msbuild csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj \
  -nologo -p:Configuration=Release \
  -getProperty:CheckForOverflowUnderflow,Optimize,TargetFrameworks
```

The overflow and optimization properties are `false` and `true`. The library
now targets `net10.0;net11.0` (`TargetFrameworks`); the recorded timing run used
`net8`. Removing an explicit block under these settings neither restores
overflow checking nor
changes array bounds checks. With `/checked+`, removal can change arithmetic
behavior; that is a different configuration and requires its own evaluation.

## Verification against current sources

The replacement experiment reads all current library C# sources, the
repository's plain array-backed AVL benchmark tree, and one shared workload.
A Roslyn syntax transformation removes unchecked statements and expressions
from a second compilation. There is no hand-maintained copy of the AVL
algorithm. Both variants use the same names, references and Release compiler
options.

The verification checks:

- All five library blocks are included: `AttachCore`, `Balance`,
  `LeftRotateWithBalance`, `RightRotateWithBalance` and `DetachCore`.
  A repository-wide C# audit found no other production blocks or expressions.
- All **375 method bodies** match byte for byte, including method headers,
  local signatures and exception regions. Metadata also matches, including
  the tables that give IL tokens their meaning; only the module GUID is
  excluded. The sole GUID heap entry is checked explicitly.
- The comparison includes both the class and struct APIs. Their five
  unchecked blocks are in `SizedAndThreadedAVLBalancedTreeAlgorithms.cs`,
  which supplies the shared AVL algorithms.
- Boundary probes show that both unchecked statements and expressions wrap
  `int.MaxValue + 1` to `int.MinValue` in both default compilations.
- Out-of-range array access still throws `IndexOutOfRangeException`.
- A negative control compiles the probe with overflow checks enabled.
  Removing `unchecked` then changes the emitted code and throws
  `OverflowException`, proving the comparison detects a real difference.
- Both AVL variants pass `ValidateTree` after every attach and detach of
  64 nodes in ascending, descending and seeded random order. This checks
  sizes, key order, balances and threads. Workload checksums also match.

The existing C# CI test job runs these checks with `--verify-only`. The CI
selector also selects C# checks when the comparison sources or project
change. Wall-clock timings are not a pass/fail condition.

## Timing experiment

The bounded timing run uses .NET 8.0.34, x64, Roslyn 4.11, Release compilation
and disabled tiered compilation. Each sample attaches 1024 nodes and then
detaches them, repeated 64 times: 131072 tree operations. Allocation, source
compilation, reflection, invariant validation and order generation occur
outside the timed interval. Each workload warms up for 16 repetitions first.
The timings use the existing class-backed adapter to those shared algorithms.

Each variant runs in two fresh processes, with 12 samples per process.
The process order is with / without / without / with to limit order bias.
Separate processes avoid comparing different generic instantiations and
code layouts within one process. Random orders use seed 10; insertion and
deletion orders differ but are identical between variants. All samples are
retained, including outliers.

The recorded [raw results][results] contain every sample in milliseconds:

| Order | With unchecked, mean ± sample SD (ms) | Without unchecked, mean ± sample SD (ms) |
| --- | ---: | ---: |
| Ascending | 50.444 ± 2.414 | 50.336 ± 2.066 |
| Descending | 50.968 ± 5.296 | 52.502 ± 5.913 |
| Random | 61.061 ± 11.734 | 60.109 ± 4.800 |

These are measurements in a shared container, not evidence that a source
keyword makes execution faster. Identical IL and metadata provide no
changed instruction sequence to explain a keyword-driven speedup. Timing
differences can reflect scheduling, runtime code layout and other process
effects; this experiment does not isolate those effects or claim a precise
equivalence margin. Do not turn the observed ratios into an optimization
recommendation.

## Why the original conclusion was unreliable

The original harness always measured the version with unchecked first,
used separately generated random workloads and timed the much larger test
helpers rather than isolated tree operations. It compared separately named
classes copied from an older source tree. The cited sequential difference
was 1334.8 ms while the reported standard deviations were 4221.8 ms and
2496.6 ms. Five noisy measurements did not establish the claimed gain.

The explanation about bounds checks, CPU pipelines and improved cache usage
had no supporting evidence. The assertion that removing `unchecked`
restores overflow checking was also incorrect for this build configuration.
The [historical logs][history] are retained as a record of the withdrawn
analysis, rather than as evidence for a speedup.

## Reproduce

Use the repository's .NET 11 SDK. The experiment now uses .NET 11 and Roslyn
5.12 with the same deterministic verification. The recorded .NET 8 timings
remain historical measurements and are not presented as .NET 11 results.

```sh
# Fast deterministic checks, also run in CI:
dotnet run --project experiments/UncheckedPerformanceComparison.csproj \
  --configuration Release -- --verify-only

# The same checks plus the finite performance comparison:
dotnet run --project experiments/UncheckedPerformanceComparison.csproj \
  --configuration Release

# CI selector regression tests:
node --test .github/scripts/plan-ci.test.mjs
```

The earlier experiment accidentally included every nested experiment C# file
through the SDK's default glob. The project now lists only its runner files,
so unrelated experiments cannot introduce duplicate entry points or stale
tree implementations. The removed copies remain available in Git history.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/10
[feedback]: https://github.com/linksplatform/Collections.Methods/pull/113#issuecomment-7417683795
[language]: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/checked-and-unchecked
[results]: experiments/unchecked/results-net8.txt
[history]: experiments/unchecked/historical/README.md
