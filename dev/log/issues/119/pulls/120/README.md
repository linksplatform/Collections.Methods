# CI/CD audit for issue 119

See [issue #119][issue] and [PR #120][pull].
The original issue contained no comments or sub-issues. The draft PR initially
contained only a task placeholder. Its conversation comments, inline review
comments and reviews were fetched separately. These snapshots, timelines, check
metadata, advisories and related PRs are under [github/](github/). Each
available Actions run log is named by run ID under [runs/](runs/) with its job
metadata alongside it. References below use one-based line numbers in the
decompressed logs.

## Timeline (UTC, 2026-11-30)

| Time | Event |
| --- | --- |
| 04:54:23 | PR [#116](https://github.com/linksplatform/Collections.Methods/pull/116) merged as `6debaab`, requesting publication of C# 0.8.0 and C++ 0.4.0. |
| 04:54:26–29 | Nine workflows started on that commit. Eight were listed in the issue. The additional one was the separate GitHub Actions Dependabot update. |
| 04:54:40 | C# release preflight reported that NuGet rejected the credential and stopped the jobs that depended on it. |
| 04:54:53–04:56:08 | Both managed Dependabot updaters logged a trust-store warning. Dependabot opened [#117](https://github.com/linksplatform/Collections.Methods/pull/117). Its auto-merge job failed because the repository disables auto-merge. |
| 04:55:19–04:55:37 | AppleClang linked a duplicate GoogleTest library. CMake reported an unused option under the Windows multi-config generator. Both warnings occurred in both copies of the test matrix. |
| 04:57:35 | C# aggregate status surfaced the preflight failure, skipped mirror, skipped public push and skipped GitHub release. |
| 04:58:40 | C++ release preflight failed after the reusable test workflow had passed. |
| 05:54:24 | [#118](https://github.com/linksplatform/Collections.Methods/pull/118) opened to restore the public C# API for the separate issue [#114](https://github.com/linksplatform/Collections.Methods/issues/114). |
| 06:01:37–06:02:18 | Issue #119 and draft PR #120 opened. The placeholder tip `b0c6bca` only triggered CodeQL, Secrets and an intentionally skipped auto-merge check. |
| 06:20:06 | The first implementation tip `1241647` triggered both languages, documentation, workflow lint, README checks and CodeQL. The stricter audit found four transitive vulnerabilities. Hosted lint exposed a Docker argument-quoting defect and two Markdown emphasis violations. Codacy independently confirmed those same two README violations. |
| 06:24:50 | The next implementation runs on `9c1728f` passed all six validation workflows. No duplicate GoogleTest or unused CMake option warning appeared in the C++ job logs. |
| 06:30:54 | PR #120 went ready for review. The hosted validation on `3f2819a` passed, including Codacy. |
| 06:32:33 | PR #118 merged as `1ceb588`. It restored the C# package API at version 1.0.1 and added an isolated consumer check, registry listing verification and OIDC scope preflight. |
| 06:32:45–52 | The C# and C++ release jobs on `1ceb588` rejected the repository API key again. PR #120 incorporates the new main commit, its consumer checks and its C# version. |

## Findings and requirements

| Requirement or finding | Root cause and evidence | Resolution and verification |
| --- | --- | --- |
| C# and C++ publication errors | [C# main run](https://github.com/linksplatform/Collections.Methods/actions/runs/46356163864), lines 354 and 4154–4158, and [C++ main run](https://github.com/linksplatform/Collections.Methods/actions/runs/46356163976), lines 2085–2089. `NUGET_USER` was empty. The old preflight collapsed errors from two endpoints into one message. A named secret exists, but its expiry, ownership and scope are visible only to its issuer. | The original API key is checked against an existing package version without deriving a new scope. An optional OIDC exchange preflights a trusted publisher. The actual push obtains a fresh token and can fall back to the configured scoped key. Mock tests exercise credential selection, rejected keys, registry failures and skipped duplicates. Live publishing remains blocked on authorized NuGet credentials. |
| False-positive or false-negative release state | The symbols endpoint mints a temporary credential scoped to the requested ID and defers owner validation. A successful check against that credential could miss a wrong original package glob. The C# GitHub mirror was also skipped after a public NuGet failure. | Probe the original credential with `GET /api/v2/verifykey/{id}/{version}` when an existing version can be checked. Use anonymous visibility to decide whether a public push is needed and to verify the outcome afterward. A 2xx from this probe covers an existing ID and scope. The actual push still decides permission for the requested version. Both registries consume the validated C# artifact, with GitHub Packages independent of NuGet.org. GitHub releases require verified public visibility and target the tested commit. |
| Checks silently absent | GitHub path filters can consider only the first 300 changed files. Entire language workflows could be absent when the relevant path fell outside the evaluated set. Filtering and check jobs on the old C# workflow also used different selectors. | Both languages, README/benchmark checks and workflow lint use one full Git diff against the push or merge base. Pull requests and merge groups check their merge result. Missing history runs all checks, with an explicit selection notice and opt-in path tracing. Tests include an actual Git diff with over 300 paths, cross-language paths, rename/delete, and UTF-8 or whitespace in filenames. C# and C++ aggregate checks distinguish intentional skips from failed validation. |
| C++ warnings on both CI entry points | [Test matrix](https://github.com/linksplatform/Collections.Methods/actions/runs/46356163893), line 1164 and lines 1579–1582. [Deploy matrix](https://github.com/linksplatform/Collections.Methods/actions/runs/46356163976), lines 689–694 and 1405. `GTest::gtest_main` already links `GTest::gtest`, and the multi-config generator did not consume the requested build type. | Use the imported GoogleTest main target once and validate a supplied build type against the multi-config generator's configurations. The hosted macOS and Windows runs exercise both paths. Main now runs the shared matrix once through the release workflow. PRs, merge queue and manual runs retain the standalone validation entry points. The template uses a different CMake layout. The matching NuGet scope defect was reported in [C++ template #48](https://github.com/link-foundation/cpp-ai-driven-development-pipeline-template/issues/48). |
| Static-analysis false negatives | [CodeQL](https://github.com/linksplatform/Collections.Methods/actions/runs/46356163821) was green while the alerts API listed four redundant self-casts, an undocumented XML member and one poorly documented C++ function. The original PR rollup showed zero new alerts because the draft changed no analyzed code. | Fix the six baseline findings and require a complete zero-finding SARIF report for Actions, C++ and C#. Validate the JSON gate against missing, invalid and positive reports. Keep the existing C++ unity-build and C# feed-probe workarounds tied to their recorded reproductions. [C# upstream feed-probe issue](https://github.com/github/codeql/issues/22766). |
| Dependency audit false negatives | Ordinary restores missed vulnerable transitives. [First strict restore](https://github.com/linksplatform/Collections.Methods/actions/runs/46365577131/job/141670472882), lines 177–189. The explicit Source Link 8.0.0 reference introduced Microsoft.Build.Tasks.Git. The test packages introduced legacy Newtonsoft.Json and .NET Standard assets. Console tests and benchmarks reference the same project. | Use the serviced SDK's bundled Source Link. Update the xUnit v2 stack and test SDK across its shared project. Enforce transitive restore auditing both in C# solution validation and in the SDK-style C++ package consumer smoke test. [Before](verification/nuget-restore-baseline.log), [after](verification/nuget-restore-fixed.log), [solution build](verification/csharp-build.log). |
| Workflow, shell and Markdown warnings | Workflow lint did not scan standalone shell scripts. README badge checks did not run Markdown lint. Docker action argument parsing split a single-quoted regular expression, leaving `.queue.` as a supposed input file. README emphasis triggered MD050 and Codacy. | Execute the pinned actionlint image with shell arguments preserved, and run its ShellCheck against tracked shell scripts. Regression tests enforce pinned actions, bounded jobs, concurrency and release dependencies. Run Markdown lint before badge checking and use the existing README emphasis style. The C# template uses double-quoted Docker inputs and its [same-revision run](https://github.com/link-foundation/csharp-ai-driven-development-pipeline-template/actions/runs/45224048535) passed. |
| Pending release and documentation runs | Protecting an active job with `cancel-in-progress: false` still permits a newer run to replace a pending run in the default single-entry queue. | Keep each main commit eligible. Queue C# publishing and documentation jobs and C++ deployment with GitHub's multi-entry queue. The Pages writer checks for newer documentation inputs before copying its artifact. PR checks still cancel stale superseded runs. Tests inspect the writers' policies. |
| Managed Dependabot warning | Both GitHub-managed updaters log `rehash: warning: skipping ca-certificates.crt,it does not contain exactly one certificate or CRL` (lines 68–69 in runs [46356167171](https://github.com/linksplatform/Collections.Methods/actions/runs/46356167171) and [46356167176](https://github.com/linksplatform/Collections.Methods/actions/runs/46356167176)). OpenSSL expects one PEM object per file in a rehashed directory, and the managed runner supplies this CA bundle. | Added reproduction, workaround and code suggestion to [Dependabot upstream](https://github.com/dependabot/dependabot-core/issues/16738#issuecomment-7270401950). Repository workflows have no control over the updater image. |
| Green Dependabot run with stalled work | The updater completed successfully, while [#117's auto-merge](https://github.com/linksplatform/Collections.Methods/actions/runs/46356258316) failed at line 73. The repository settings API confirmed `allow_auto_merge: false`. The much older [#107](https://github.com/linksplatform/Collections.Methods/pull/107) only updates an action already removed from main. | Compare open PR ages daily and on demand using the C++ and Python template pattern. A [live read-only run](verification/dependabot-health.log) names #107. Tests cover paginated results and the cutoff. The explicit settings error remains, and the repository owner can enable auto-merge with required validation configured. #107 still needs repository-side triage. |
| Audit all three templates and report reproduced issues | Recursive GitHub trees and release histories were pinned and compared by role, including scripts outside `.github`. | [Full comparison and option analysis](template-comparison.md), [complete trees](templates/), [evidence index](evidence.md). The issue and all three PR comment types were checked. No required sub-issue was linked. |

## Repository and publisher actions still required

- A NuGet package owner must configure trusted-publishing policies for both
  `csharp.yml` and `deploy-cpp.yml` and supply the creating account through
  `NUGET_USER`, or rotate the repository's scoped `NUGET_TOKEN`. To finish
  external validation, dispatch the relevant workflow on `main` after the fix is
  present there, select the publishing input, and confirm the package version
  and GitHub tag. PR #118 superseded the pending C# version 0.8.0 with 1.0.1.
  C++ remains at 0.4.0. Main still rejected the key after that change in
  [C# run 46367078629](https://github.com/linksplatform/Collections.Methods/actions/runs/46367078629)
  at lines 1124–1129 and in
  [C++ run 46367078652](https://github.com/linksplatform/Collections.Methods/actions/runs/46367078652)
  at lines 164–169. The anonymous registry indexed neither current target version.
- GitHub owns the Dependabot updater image. The CA-bundle warning remains
  reproducible upstream.
- The repository controls automatic merging. The separate Dependabot PRs still
  need repository-level triage and explicit validation requirements before
  automatic merging is enabled.

[NuGet Gallery
verifier](https://github.com/NuGet/NuGetGallery/blob/2fb3ae197869c9d238816d88578dd338892b14ad/src/NuGetGallery/Controllers/ApiController.cs)
· [NuGet trusted
publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) ·
[GitHub workflow syntax and path
limits](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)

[issue]: https://github.com/linksplatform/Collections.Methods/issues/119
[pull]: https://github.com/linksplatform/Collections.Methods/pull/120
