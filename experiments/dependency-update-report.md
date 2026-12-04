# Dependency update and migration report (2026-12-04)

This report covers issue [121](https://github.com/linksplatform/Collections.Methods/issues/121)
and PR [122](https://github.com/linksplatform/Collections.Methods/pull/122).
“Original” means the issue's starting main commit `7baee7d`; main subsequently
advanced through `e71ca36` to `f9909a1`; both the polymorphism changes and the
unchecked-performance investigation were merged without dropping functionality.
“Latest” means the latest stable release reported by the primary registry on
2026-12-04. Preview releases are excluded deliberately.

The [resolved inventory](locked-dependencies.md) lists **every resolved package**:
85 NuGet, 110 npm, 52 PyPI and three external crates.io packages. Its
[JSON](locked-dependencies.json) includes the registry URL for every row.
The original repository had no corresponding reproducible transitive locks;
“unlocked” records that fact rather than inventing historical resolutions.
Ten NuGet locks, `package-lock.json`, `uv.lock`, and the Rust submodule's own
immutable lock now describe the selected trees.

[research-dependencies.py](research-dependencies.py) captures primary release
metadata in [dependency-registry](dependency-registry/).
[research-toolchains.py](research-toolchains.py) captures compiler and interpreter
release evidence from their official sources.
[lockfile-inventory.py](lockfile-inventory.py) independently compares every
resolved package with its registry. Both scripts perform read-only queries;
the inventory uses four bounded workers and installs nothing.

Research scripts use defusedxml for manifests and requests for HTTPS registry
reads with finite network waits. Their fixed, read-only Git/GitHub CLI calls
resolve executables to full paths and never use a shell or accept commands from
user input. Targeted Bandit B404/B603 annotations document those reviewed calls;
other security checks remain active.

## .NET packages and runtime

The complete active direct/transitive table is in the resolved inventory.
These rows explain direct dependencies that moved, were replaced or removed:

| Dependency | Original | Selected | Latest stable |
| --- | --- | --- | --- |
| BenchmarkDotNet | 0.14.0 | 0.15.8 | 0.15.8 |
| Microsoft.CodeAnalysis.CSharp | 4.11.0 in newly merged unchecked experiment | 5.12.0 | 5.12.0 |
| Platform.Numbers | 0.9.0 | 0.9.0 | 0.9.0 |
| Platform.Diagnostics | 0.1.0 | 0.1.0 | 0.1.0 |
| SonarAnalyzer.CSharp | 10.4.0.108396 | 10.38.0.16364 | 10.38.0.16364 |
| xunit | 2.9.3 | Replaced by xunit.v3 | 2.9.3 |
| xunit.v3 / xunit.v3.mtp-v2 | Absent | 4.0.4 | 4.0.4 |
| Microsoft.Testing.Platform | Absent | 2.5.3 | 2.5.3 |
| xunit.runner.visualstudio | 2.8.2 | Removed; native MTP runner | 4.0.1 |
| Microsoft.NET.Test.Sdk | 17.14.1 | Removed; native MTP runner | 18.12.0 |
| coverlet.collector | 3.1.2 | Replaced by coverlet.MTP | 10.1.1 |
| coverlet.MTP | Absent | 10.1.1 | 10.1.1 |
| Microsoft.NETFramework.ReferenceAssemblies | 1.0.2 | Removed inactive .NET Framework condition | 1.0.3 |
| DocFX tool | 2.80.1 | 2.82.0 | 2.82.0 |
| Platform.Interfaces.TemplateLibrary (C++ package) | 0.3.41 | 0.3.41 | 0.3.41 published |

| Toolchain / contract | Original | Selected | Latest stable |
| --- | --- | --- | --- |
| .NET SDK | 8.0.x | 11.0.100 | 11.0.100 |
| Compatibility SDK | 8.0.x | 10.0.404 | 10.0.404 LTS channel |
| Library targets | net8.0 | net10.0;net11.0 | .NET 11 current, 10 LTS |
| Benchmark runtime | net8.0 | net10.0 | .NET 11; exception below |
| C# package release | 1.0.1 at issue start | 2.0.0 | Prepared new major |

The .NET 8 and 9 support periods ended in November 2026. Package 2.0.0 raises
the supported baseline to .NET 10 LTS and includes .NET 11 assets. Historical
benchmark results retain the SDK/package versions that actually measured them.
Those records are measurements, not active dependency constraints.

Migration sources and resulting changes:

- [.NET 11 compatibility](https://learn.microsoft.com/en-us/dotnet/core/compatibility/11.0)
  and [support lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core):
  compile and test both supported targets, install both exact SDKs in CI, and
  pack/consume the two framework assets independently.
- [xUnit v3 migration](https://xunit.net/docs/getting-started/v3/migration)
  and [MTP integration](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform):
  executable test projects, the v3 output-helper namespace and MTP v2 package;
  use the SDK's native MTP runner. Runner build assets must not flow into
  benchmark/console entry points, so their private asset selection is explicit.
- [Coverlet MTP](https://github.com/coverlet-coverage/coverlet/blob/master/Documentation/MicrosoftTestingPlatformIntegration.md):
  replace the VSTest collector and the custom coverage XML parser with Coverlet's
  own coverage and 100% line threshold. A focused negative probe exits 14 below
  the threshold; full CI reaches 100%. No coverage requirement was relaxed.
- [Sonar release notes](dependency-registry/nuget-sonaranalyzer.csharp.json):
  run the current analyzer with warnings as errors, group overloads, and keep
  narrow suppressions for existing published AVL names and ref storage contracts.
  Renaming public types or removing required abstractions would break consumers.
- [Central package management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management):
  use native central transitive pinning and locked restores. The isolated NuGet
  consumer deliberately resolves the just-packed version from a temporary feed;
  its generated lock lives in that temporary directory rather than the repository.

## Python and JavaScript

These languages provide development/CI tools, not application distributions.
Their new private/development manifests describe that role honestly. Python has
no runtime dependencies; npm is private. All resolved transitives are enumerated
in the inventory, including dependency overrides across major versions.

| Direct tool | Original | Selected | Latest stable |
| --- | --- | --- | --- |
| Python | Hosted runner default | 3.15.2 | 3.15.2 |
| uv | Absent | 0.13.13 | 0.13.13 |
| cmake (PyPI binary distribution) | Runner default | 4.5.1 | 4.5.1 |
| conan | Unlocked pip install | 2.35.0 | 2.35.0 |
| defusedxml | No development manifest | 0.7.1 | 0.7.1 |
| gcovr | Unlocked pip install | 8.9 | 8.9 |
| latexminted | Ubuntu's 0.6.0 on the new image | 0.7.1 | 0.7.1 |
| Pygments | Unlocked apt package | 2.21.0 | 2.21.0 |
| pip-audit | Absent | 2.10.1 | 2.10.1 |
| pre-commit | Unavailable locally initially | 4.7.0 | 4.7.0 |
| requests | No development manifest | 2.34.2 | 2.34.2 |
| zizmor | 1.29.0 | 1.33.1 | 1.33.1 |
| Node.js | 24 | 26.14.0 | 26.14.0 |
| npm | Runner default | 12.2.3 | 12.2.3 |
| markdownlint-cli2 | Unlocked npx install | 0.24.2 | 0.24.2 |
| secretlint | Unlocked npx install | 14.1.0 | 14.1.0 |
| @secretlint/secretlint-rule-preset-recommend | Unlocked npx install | 13.1.0 | 13.1.0 |

- [Python 3.15 changes](https://docs.python.org/3.15/whatsnew/3.15.html),
  [uv environment activation](https://github.com/astral-sh/setup-uv#activate-environment):
  exact interpreter/uv pins, current Python floor, hashed lock, and uv's native
  activation replace custom path manipulation. Compile all Python experiments.
- [Node 26 release notes](https://nodejs.org/en/blog/release/v26.14.0)
  and [native import.meta.main](https://nodejs.org/api/esm.html#importmetamain):
  remove ten hand-written entry-point URL comparisons. CI and fresh installs use
  the same current engine floors, npm version and lock.
- [Secretlint 14 release notes](dependency-registry/npm-secretlint.json):
  current Node engine, locked CLI/preset pair; a planted-token regression proves
  that the secret scan still detects secrets after the major upgrade.
- [KaTeX release notes](https://github.com/KaTeX/KaTeX/releases):
  override the stale markdown math dependency to 0.19.1, removing four low-severity
  advisory entries. Exercise inline and display math through markdownlint's real
  parser, including the ESM dependency overrides. Do not equate the advisories
  with an established untrusted-Markdown exploit; see the upstream discussion.

## GitHub Actions

All external action references use immutable commit hashes matching these
releases, including composite actions and reusable workflows. An original
major-only annotation below already pointed to the same current hash unless a
specific older version is shown.

| Action | Original annotation | Selected release | Latest stable |
| --- | --- | --- | --- |
| actions/checkout | v7 | v7.0.1 | v7.0.1 |
| actions/setup-dotnet | v6 | v6.1.0 | v6.1.0 |
| actions/setup-node | v7.1.0 | v7.2.0 | v7.2.0 |
| actions/setup-python | Absent | v7.1.0 | v7.1.0 |
| actions/upload-artifact | v7 | v7.0.2 | v7.0.2 |
| actions/download-artifact | v8 | v8.0.2 | v8.0.2 |
| actions/dependency-review-action | v5 | v5.0.1 | v5.0.1 |
| github/codeql-action (init/analyze) | v4 | v4.39.5 | v4.39.5 |
| NuGet/login | v1.2.0 | v1.2.0 | v1.2.0 |
| dependabot/fetch-metadata | v3.1.0 | v3.1.0 | v3.1.0 |
| zizmorcore/zizmor-action | v0.9.2 | v0.9.2 | v0.9.2 |
| astral-sh/setup-uv | Absent | v10.4.2 | v10.4.2 |
| tj-actions/changed-files | Removed before issue; PR 107 proposed 41 | Replaced by local ci-plan | v47.0.6; unused |
| Local actions / reusable cpp-test | Local source | Native self-repository syntax | Repository commit |

Read the corresponding [primary release notes](dependency-registry/), including
new Node runtimes and current runner requirements. CodeQL's `releases/latest`
can name a CLI bundle release instead of an action release; the research script
selects the highest stable `vN.N.N` action tag across all paginated releases.

The latest CodeQL includes the upstream empty-feed fix
[github/codeql#22774](https://github.com/github/codeql/pull/22774).
Remove `CODEQL_EXTRACTOR_CSHARP_BUILDLESS_NUGET_FEEDS_CHECK=false` and verify
analysis with normal feed checking. Rechecking unused-variable analysis exposed
one false positive on the console's used static constant, not the previously
documented benchmark case. Declare that compile-time count as `constexpr` and
remove the entire unused-static-variable query exclusion. The C++ unity layout
still excludes `cpp/include-non-header`; including implementation files is a
project convention, not a dependency bug.

## Native dependencies, toolchains and infrastructure

| Dependency / tool | Original | Selected | Latest stable |
| --- | --- | --- | --- |
| CMake minimum | 3.16 | 4.5 | 4.5.1 installed |
| GoogleTest (CMake / Conan) | 1.15.2 / cci.20210126 | 1.18.0 / 1.18.0 | 1.18.0 |
| Google Benchmark (CMake / Conan) | 1.9.1 / 1.6.0 | 1.10.0 / 1.10.0 | 1.10.0 |
| Platform.Interfaces source | cpp_0.3.41 | cpp_0.4.1 | cpp_0.4.1 |
| Platform.Interfaces NuGet / Conan | 0.3.41 | 0.3.41 | 0.3.41 published |
| linksplatform/conan-center-index | Mutable master | 435ad91f44d2fd40c4e4be366163f97333013d65 | Current main commit |
| C++ package release | 0.4.0 at issue start; 0.5.0 on merged main | 0.5.1 | Prepared patch |
| GCC | Ubuntu 24 runner default | 16.2.0, immutable container digest | 16.2.0 |
| LLVM / Clang | Ubuntu 24 runner default | 23.1.7, clang-23 repository | 23.1.7 |
| MSVC project toolset | v142 / Visual Studio 16 | v145 / Visual Studio 18 | VS 2026 continuous 18.12 |
| Ubuntu runner | 24.04 | 26.04 | 26.04 |
| macOS runner | 15 | xcode-27 (macOS 27) | Xcode 27 image |
| Xcode / AppleClang | macOS 15 default | Xcode 27.2 | 27.2 installed stable |
| Windows runner | 2025 | windows-2025, current VS image | Windows Server 2025 |
| Doxygen | 1.18.0 | 1.18.0 | 1.18.0 |
| minted TeX | Ubuntu image package | 3.8.0 | 3.8.0 |
| fvextra TeX | Ubuntu image package | 1.14.0 | 1.14.0 |
| latex2pydata TeX | Ubuntu image package | 0.7.0 | 0.7.0 |
| actionlint | 1.7.12 container | 1.7.12 binary | 1.7.12 |
| ShellCheck | 0.11.0 bundled in actionlint image | 0.12.0 binary | 0.12.0 |
| Rust toolchain used for validation | Runner toolchain | 1.100.1 | 1.100.1 |
| Rust gitlink | 2b6374c | 0b814aed12496a0832aab332d68cbd45232ef105 | Current upstream HEAD |
| pre-commit hook revisions | Local hooks only | Local hooks only | No external revisions |

CMake, GTest, Benchmark and Interfaces use immutable source commits. The GCC
image is pinned by digest. Standalone linter/Doxygen archives and the three TeX
styles are verified by SHA-256; TeX styles also use immutable source commits.
Other operating-system tools (TeX Live, Ghostscript, unzip, platform compilers)
come from the selected current hosted image/distribution and its package
updates. They are managed image contents, not independently frozen old pins.
GCC 15 remains an additional supported-platform test alongside required GCC 16.
Rust's upstream `rust-version = 1.85` is an edition/MSRV compatibility contract;
validation uses current stable rather than treating that minimum as a toolchain.

Migration sources and behavior:

- [CMake 4 migration](https://cmake.org/cmake/help/latest/release/4.0.html)
  and [4.5 release](dependency-registry/github-Kitware_CMake.json): raise the
  policy floor, remove `CONAN_DISABLE_CHECK_COMPILER`, and use native CTest
  timeouts with bounded build parallelism.
- [Conan 2 migration](https://docs.conan.io/2/whatsnew.html): retain native
  CMakeDeps/CMakeToolchain, current recipes and current test/benchmark versions;
  pin the local Interfaces recipe source rather than mutable master.
- [GoogleTest](dependency-registry/github-google_googletest.json)
  and [Google Benchmark](dependency-registry/github-google_benchmark.json):
  both dependency acquisition paths select the same release; compile all
  benchmark entry points and run the test matrix and dispatch checks.
- [Xcode 27 GA](https://github.com/actions/runner-images/issues/15397): use the
  supported `xcode-27` label and explicitly select installed Xcode 27.2 instead
  of the image's older 27.1 default.
  [Windows consolidation](https://github.com/actions/runner-images/issues/15373#issuecomment-7394932931):
  avoid the deprecated `windows-2025-vs2026` suffix. The planned VS 2027 rename
  was paused; current VS 2026 still uses the v145 toolset.
- [minted 3.8](dependency-registry/github-gpoore_minted.json): the latest
  latexminted executable requires the matching current TeX styles. Updating the
  executable alone fails PDF generation. Install all three matching styles into
  the documentation work directory, ahead of the older distro copies.
- [ShellCheck 0.12](dependency-registry/github-koalaman_shellcheck.json):
  use its native `--files-from` option; fix SC2337 by consuming the entire grep
  input while preserving unzip errors under `pipefail`, and use portable `cp -R`
  for SC2336. Run workflow inline scripts against this same current ShellCheck.

## Explicit compatibility exceptions and upstream reports

Only four resolved-package rows differ from today's stable registry release.
Each has a reproduced compatibility limit and an upstream report:

| Locked dependency | Selected | Latest | Reason / removal condition |
| --- | --- | --- | --- |
| Perfolizer | 0.6.1 | 0.7.5 | BenchmarkDotNet 0.15.8 runtime assembly contract |
| Pragmastat | 3.2.4 | 14.0.1 | Same BenchmarkDotNet-compatible statistics pair |
| glob-parent | 5.1.2 | 7.0.0 | fast-glob 3.3.3 invokes its CommonJS function API |
| autocfg (Rust submodule) | 1.5.0 | 1.5.1 | Lock is owned by immutable upstream gitlink |

All reports below include affected versions, a small reproduction, the local
workaround and a proposed code or feature change:

1. [BenchmarkDotNet runtime statistics compatibility](https://github.com/dotnet/BenchmarkDotNet/issues/3316#issuecomment-7418470520).
   Forcing the latest pair compiles but fails a real benchmark with
   `FileNotFoundException`. Restoring the supported pair passes all 14 dry smoke
   cases. .NET 11 runtime recognition is already merged in
   [upstream PR 2911](https://github.com/dotnet/BenchmarkDotNet/pull/2911).
   It is released only in 0.16 previews, so stable runs on .NET 10 LTS.
2. [Markdown math / KaTeX dependency](https://github.com/micromark/micromark-extension-math/issues/16#issuecomment-7418471322).
   Keep the KaTeX override and inline/display regression until upstream updates
   the dependency and tests its supported major.
3. [fast-glob / glob-parent 7](https://github.com/mrmlnc/fast-glob/issues/482#issuecomment-7418472079).
   Forcing 7 produces `TypeError` in `getBaseDirectory`; keep 5.1.2. Proposed
   replacement uses the already-installed picomatch parser.
4. [Interfaces publication](https://github.com/linksplatform/Interfaces/issues/150#issuecomment-7418472966).
   Source cpp_0.4.1 exists, but its publishing job failed because apt no longer
   provides the expected `nuget` package. NuGet and Conan therefore use the
   latest actually published 0.3.41; CMake validates current source 0.4.1.
   Both package and source consumers are tested rather than inventing a version.
5. [actionlint native self-repository syntax](https://github.com/rhysd/actionlint/issues/711#issuecomment-7418473688),
   [implementation PR 732](https://github.com/rhysd/actionlint/pull/732),
   [concurrency queue support](https://github.com/rhysd/actionlint/issues/657),
   and [runner labels](https://github.com/rhysd/actionlint/issues/742).
   The latest release still rejects these valid GitHub features. Narrow ignores
   cover only the exact local action/workflow paths and queue key; recognized
   hosted labels are explicitly declared. All other diagnostics still fail CI.
6. [Rust upstream lock refresh](https://github.com/linksplatform/trees-rs/issues/34).
   The submodule cannot be edited without publishing a new upstream commit.
   Request `cargo update -p autocfg` plus locked tests; retain its latest HEAD
   and test/audit that immutable tree in the meantime.
7. [Codacy TSLint JSON classification](https://github.com/codacy/codacy-analysis-cli/issues/568).
   Valid package/registry JSON was parsed as TypeScript, generating invalid
   “missing semicolon/trailing comma” recommendations. Exclude JSON from that
   engine alone, leaving other engines active. The dedicated engine repository
   disables issues, so the report requests routing from Codacy's CLI tracker.
8. [Doxygen XML paragraph handling](https://github.com/doxygen/doxygen/issues/12479).
   The latest 1.18.0 concatenates parameter paragraphs and ends a returns section
   too early. The [unfiltered fixture](doxygen-paragraphs/repro.h) reproduces it.
   Retain the tested XML input filter until native paragraph handling is fixed.
9. [CodeQL buildless constant usage](https://github.com/github/codeql/issues/23367).
   A fresh run with CLI 2.27.6 identifies the used console count as an unused
   static variable. The report links the tested repository revision, a reduced
   source excerpt, affected versions and a proposed extractor regression.
   Using a native `constexpr` count permits removing the broad query exclusion.

The Python argparse `color` failure in latexminted 0.6.0 was already fixed
upstream ([minted 463](https://github.com/gpoore/minted/issues/463),
[464](https://github.com/gpoore/minted/issues/464)). Use 0.7.1 rather than adding
a shim; `latexminted batch --help` fails before and passes after the update.
The fixed CodeQL empty-feed warning similarly permits deleting its workaround.
Imported upstream release-note archives are excluded from Markdown style lint;
authored documentation continues to be linted.

## Update automation and superseded pull requests

Dependabot covers NuGet central versions plus all eleven project directories,
Python, npm, GitHub Actions, and git submodules weekly with seven-day cooldowns.
The four new experiment projects from the latest main are included and their
locks were regenerated. PR 113's newly merged unchecked comparison also uses
.NET 11, central Roslyn 5.12 and its own lock; its deterministic verification
remains in CI. Historical .NET 8 timing data is retained as measured.
Local pre-commit hooks have no remote revs, so an
unsupported pre-commit Dependabot ecosystem entry is unnecessary.

Dependabot does not update arbitrary CMake source hashes, Conan recipe commits,
standalone downloaded tool hashes or hosted image labels. Their current values
are documented above; rerun the registry scripts and verify those source pins
when applying future grouped updates.

PR [107](https://github.com/linksplatform/Collections.Methods/pull/107) is
**superseded**: the obsolete changed-files action had already been replaced with
the tested local Git diff selector. The PR is closed. Preserve the newer native
implementation instead of reintroducing that dependency. PR
[117](https://github.com/linksplatform/Collections.Methods/pull/117)'s zizmor
0.9.2 update remains intact. Its original auto-merge log records HTTP 401
(`ci-logs/auto-merge-117-original.log:72`), followed by a misleading disabled-setting
error. Guard the GitHub API request before interpreting its response: failed
authentication and service errors now retain their actual cause and point to
the Dependabot secret/API availability; only a successful `false` response
reports the disabled setting. Five mocked CLI regressions cover HTTP 401/503,
disabled/enabled settings and a missing token; the first two fail before the fix.
Repository auto-merge is currently disabled; its explicit owner configuration
diagnostic remains in place.
[Fresh Dependabot Health on main](https://github.com/linksplatform/Collections.Methods/actions/runs/47381251984)
passes.

## Verification and release limitation

Local checks include 212 Node tests; focused C# rotation tests; warning-free
solution, analyzer and four experiment builds; 14 BenchmarkDotNet dry cases;
Rust unit/integration/doc tests on 1.100.1; CMake configuration; actionlint,
ShellCheck, zizmor normal/pedantic checks; Markdown, math and secret lint; and
Python syntax. Negative probes prove both the coverage threshold and secret
scanner fail when required. NuGet, npm, pip and Cargo audits report no advisories.

Hosted CI runs the full .NET test suites for both targets, self-validating trees,
100% line coverage, package consumers, documentation/PDF, C++ compiler matrix,
sanitizers, C++ 100% coverage, package consumer, current GCC and LLVM, dispatch
checks, CodeQL, dependency review, workflow lint, Python audit and syntax,
pre-commit, Markdown, secrets and XML documentation checks. Final run links are
recorded in the PR description. All checks use the current PR head, not an older
successful run.

The environment initially lacked pre-commit. It is now installed from the
locked development environment. The two local hooks and their manual
checks (file sizes and staged whitespace) ran before each commit; normal commit
hooks also passed. **No hooks were bypassed.**

Main advanced while this PR was being completed. On current main `e71ca36`,
[C# release preflight](https://github.com/linksplatform/Collections.Methods/actions/runs/47385315600)
and [C++ release preflight](https://github.com/linksplatform/Collections.Methods/actions/runs/47385315688)
fail because nuget.org rejects `NUGET_TOKEN` with HTTP 403 and `NUGET_USER` is
empty. Preserved logs identify the actual errors at lines 3754 and 385,
respectively. Repository owners must renew the API key with package push scope,
or configure NuGet trusted publishing and `NUGET_USER`. Existing preflight
already fails main with this explicit action and PR validation does not require
publishing credentials. No release credential is weakened or bypassed here.
Publication remains externally blocked until the owner repairs that credential;
the PR remains unmerged.

After the second main merge, the latest main `f9909a1` confirms the same
credential failure in [C# run 47390312532](https://github.com/linksplatform/Collections.Methods/actions/runs/47390312532)
(preserved log line 2663) and the C++ release preflight in
[run 47390312669](https://github.com/linksplatform/Collections.Methods/actions/runs/47390312669).
