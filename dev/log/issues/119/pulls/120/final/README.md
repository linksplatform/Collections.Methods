# Final verification of PR 120

The ready PR [#120](https://github.com/linksplatform/Collections.Methods/pull/120)
uses head `ed46def9de97cde5a692429dd638a827d352788c` and includes
`main` at `1ceb58862ab48224e953ffd3841741fa913027ca`.

The [check rollup](checks.json) records 30 passes and six intentional skips
for publishing and bot-only work. The [run history](branch-runs.json)
identifies each workflow by head SHA. Each retained run has job metadata
and an available log under [runs/](runs/).

- C# built and validated version 1.0.1, including its isolated NuGet consumer.
  The package test ran 86 tests and the build and consumer emitted no warnings.
  [Run 46368174891](https://github.com/linksplatform/Collections.Methods/actions/runs/46368174891)
- C++ completed the full compiler and sanitizer matrix, line coverage and
  the package consumer for 0.4.0. No CMake or duplicate-library warning
  was found. [Run 46368174561](https://github.com/linksplatform/Collections.Methods/actions/runs/46368174561)
- CodeQL reported zero findings for Actions, C++ and C#.
  [Run 46368174611](https://github.com/linksplatform/Collections.Methods/actions/runs/46368174611)
- The [local regression suite](node-regression.log) passed all 163 tests.
  [Credential-free preflight checks](readonly-release-smoke.log) found
  neither requested version in the public NuGet index.

Both failed main runs after #118 still reported an unauthorized key.
GitHub reports a configured `NUGET_TOKEN` metadata entry last updated in
2022 and no `NUGET_USER` variable. An authorized NuGet policy or a working
scoped token is required to verify live publishing. The repository also
has auto-merge disabled.
