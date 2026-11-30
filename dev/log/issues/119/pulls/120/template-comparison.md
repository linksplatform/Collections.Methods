# Template comparison

The full Git trees and recent merged PRs are recorded in
[templates/](templates/).
The comparison used the actual workflow, action and script files at each commit,
including the language toolchain helpers, security fixtures, tests and packaging
scripts outside `.github`. The template repos differ in package formats and
runner and service requirements.

| Template | Pinned revision | Relevant patterns |
| --- | --- | --- |
| [C#](https://github.com/link-foundation/csharp-ai-driven-development-pipeline-template) | `10edf2e5268f62d905fe116d28d9ad6662a23d25` | NuGet credential preflight and anonymous smoke tests, merge-result detection, SARIF and pipeline gates, Action SHA pins, DocFX, scoped artifact publication. |
| [C++](https://github.com/link-foundation/cpp-ai-driven-development-pipeline-template) | `c1c60fb39ee5d697eef6875a61e2ae61cf4ecdfa` | CMake matrix, consumer installation checks, native dependency audits, release archive validation, credential preflight, workflow lint and Dependabot health. |
| [Python](https://github.com/link-foundation/python-ai-driven-development-pipeline-template) | `7a05d0515fac2966885b272302c1055985bc948b` | Paginated Dependabot health, docs and artifact integrity, zero-finding security gates, full change detection, release recovery with bounded polling. |

## Workflow and helper inventory

| Repository area | Comparison and decision |
| --- | --- |
| `csharp.yml` and C# coverage, package, PDF, docs and aggregate status helpers | The C# template splits package release and docs. This repository's language workflow keeps its existing entry point, uses read-only validation until writer jobs, publishes the built artifact and applies the existing full line coverage and tree-invariant tests. The docs writer has its own queue. |
| `cpp-test.yml`, `deploy-cpp.yml`, `pack-cpp-nuget`, `check-cpp-nuget-package`, `cpp/build-and-test.sh` and the Conan setup helper | Compare the C++ template's split version/release jobs, CMake presets, package smokes and archive scripts. Share the actual hosted matrix with deployment, verify packaged consumer compilation and public publication. Official CMake fallbacks already pin GoogleTest, Google Benchmark and Platform.Interfaces to SHAs. The local Conan helper creates the existing optional Interfaces recipe. |
| `preflight-nuget-release` and `push-nuget-package` | Compare both NuGet templates' lookup, key handling, push and recovery scripts. The C# template deliberately reports package scope unknown after deriving a verification key. Use direct verification here. Python's publishing helper uses PyPI and has no matching NuGet path. |
| `codeql.yml`, its config and SARIF parser | Use the C# and Python security pattern of reading SARIF for all analyzed languages. Repo-specific query exclusions are documented in the config. GitHub dependency review remains a separate check. |
| `secrets.yml` and scanner fixture | Preserve the existing pinned Secretlint runner and repository-wide scan. The three templates use the same fail-closed security approach. |
| `workflows.yml`, `ci-plan`, policy tests and size checks | Use the shared template checks for pinned tooling, shell lint, bounded jobs, source size and merge-result selection. Policy and process tests cover this repository's separate workflow structure. The checks run with one full-history checkout per planning job. |
| `readme-badges.yml`, badge checker, renderer and benchmark data | Match template docs-check ordering with Markdown lint and static badge, target and benchmark-data validation. C# DocFX checks internal references and required output. A live checker such as [Lychee](https://github.com/lycheeverse/lychee) can test third-party destinations, with archived URL exceptions and service-dependent output. |
| `benchmarks.yml` and language benchmark programs | The original manual runner, results artifacts and explicit commit option are repository-specific. Both languages keep their normal benchmark targets and pinned runners. No hosted performance threshold was added. |
| `AutoMerge.yml`, `dependabot.yml` and `dependabot-health.yml` | Use Python/C++ staleness detection alongside the existing patch/minor auto-merge entry point. Each configured ecosystem exists. The GitHub-managed warning is upstream and the repository setting is captured in the audit. |
| `.pre-commit-config.yaml` | Optional local execution of the same file limits, plus staged whitespace validation. CI remains mandatory regardless of a developer's local hooks. |
| Python, Rust and container tooling | Python files here are standalone analysis experiments with no Python package or manifest. The Rust directory is a Git submodule with its own project. None of the release artifacts is a container image. The templates' pytest, Ruff, pip-audit, PyPI, architecture-native image building and registry dispatch workflows apply to their own deliverables. |

## Handbook decisions and options

| Practice | Application |
| --- | --- |
| Relevant changes and actual merge result | Complete Git diff, merge-group triggers, explicit plans and intentional skip handling. GitHub's workflow path filter has a changed-file cap. |
| File limits and formatting | Enforce 1,500 source lines and 2,500 documentation lines for tracked code/docs. The largest audited source was 1,021 lines. Markdown lint, ShellCheck and actionlint enforce the existing formats. Bulk `dotnet format`, `clang-format` or Python format migrations would introduce a separate repository-wide baseline change. |
| Static analysis and secrets | Use existing CodeQL, dependency review and Secretlint with strict results, and retain compiler warnings as errors. A separate Codecov service is unnecessary for the existing hard local coverage gates. |
| Fail early, bound jobs and keep diagnostics | Preflight runs alongside validation. Checks report missing artifacts and gate dependent writers. Registry calls are bounded. Debug output is opt-in and reports selection, endpoint and status without credentials. Existing jobs have finite timeouts. |
| Changeset versioning and releases | [Changesets](https://github.com/changesets/changesets) and the C++/Python fragment scripts can drive automated version bumps. This repository already tracks version and release notes separately in its two package manifests. It retains those release identities and uses explicit dispatch for recovery. The separate C# API repair owns its own bump. |
| Concurrency | Cancellable PR runs are separated from non-cancelling writers. Queue pending releases and docs jobs using GitHub's documented multi-entry policy. |
| Documentation | Validate required generated DocFX pages and PDF, README syntax and canonical benchmark output on PR/merge queue before the main writer. |
| Dependency audit | Audit direct and transitive NuGet dependencies during package validation. Prefer updated top-level dependencies over direct version pins for each formerly vulnerable transitive. Keep third-party action and CMake fallback source revisions pinned. |
| Publish preflight and changed external state | Prefer official `NuGet/login` to a durable API key. Check original key scope if fallback is required. Use idempotent push, bounded public-index polling and a commit-bound GitHub release. Routine PR checks require no publisher credentials. |
| Operational checks | Keep explicit Dependabot health and credential diagnostics. C# and C++ templates also offer a helper that retries a narrowly recognized unacquired runner. The captured failures ran on assigned runners and had application diagnostics, so retrying them would only repeat the same failure. |

The initial baseline shows both C++ warning classes, the CodeQL false
negatives, the NuGet blockage and a managed Dependabot warning. The matching
C++ template and Dependabot reports contain reproductions, mitigations and
suggested changes. The C# template's own hosted workflow lint run confirmed
its Docker argument quoting. Its different NuGet verification semantics and
Python's different registry provided no equivalent failure to report.

[CI/CD
handbook](https://github.com/link-assistant/hive-mind/blob/main/docs/CI-CD-BEST-PRACTICES.md)
· [Official NuGet login](https://github.com/NuGet/login) · [CMake build
configurations](https://cmake.org/cmake/help/latest/manual/cmake-buildsystem.7.html#build-configurations)
