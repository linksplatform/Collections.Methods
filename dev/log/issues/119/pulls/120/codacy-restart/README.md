# Codacy regression after the development-log upload

## Timeline

| UTC, 2026-11-30 | Event |
| --- | --- |
| 06:32:37 | The latest `main` commit `1ceb588` triggered both release workflows. NuGet rejected the publisher credential in each preflight. |
| 06:42:22 | Codacy passed on PR commit `ed46def`. |
| 07:05:07 | Commit `45956a3` added the development log. Its changes were confined to this case study directory. |
| 07:06:03 | Codacy returned `action_required` for 24 new issues. The findings were all in `final/nuget-scoped-keys.md`. |
| 07:13:08 | The [restart comment][restart] identified the Codacy check. The PR was returned to draft at 07:13:10. |

The [check response](baseline-check.json), [analysis](baseline-analysis.json)
and [line-level findings](baseline-findings.json) identify the same commit.
Codacy found 23 lines over 80 columns (MD013) and a duplicate top-level
title from the copied front matter and first heading (MD025). The
[Microsoft source][article] and the original local copy had the same Git
blob ID, `ea0536067858ff5aacbfa3cebc30f945dcc9820d`.

The existing Markdown job ran on README and never linted the evidence
note. The pinned CLI reproduced all 24 findings in the
[baseline run](markdownlint-before.log). The corrected note states the
repository-specific evidence and links the original guidance. The
existing workflow now lints evidence Markdown and the selector tests
cover evidence-only changes. [Codacy Markdownlint][codacy-markdownlint] ·
[Markdownlint CLI][cli] · [CI/CD handbook][handbook]

Reflowing the copy would resolve the style findings while retaining a
second copy of the upstream page. Codacy also supports excluding files
from analysis. The linked note avoids duplicating the source and keeps
both checks active for the repository's own evidence.
[Codacy file configuration][codacy-files]

## Reproduction and acceptance

Run the same checks locally as on the hosted branch:

```sh
npx --yes markdownlint-cli2@0.22.0 README.md 'dev/log/**/*.md'
node --test .github/scripts/plan-ci.test.mjs
```

| Requirement | Evidence |
| --- | --- |
| Fix the failed PR check and retain Codacy's existing quality gate | The [before](markdownlint-before.log) and [after](markdownlint-after.log) runs exercise both rules. The [PR check][pr-checks] records Codacy's decision for each head. |
| Keep credential-free C# and C++ validation available on the PR | Both selected pipelines build and use the NuGet packages and report why the release jobs are skipped. |
| Fail explicitly when publishing on `main` requires a working credential | The release preflight names the trusted-publishing variable and the API key secret and explains how to configure them. The original [C#][csharp-main] and [C++][cpp-main] failures are archived in the parent run directory. |
| Audit the original CI failures, compare the complete template trees and report matching defects upstream | The [original audit](../README.md) and [template comparison](../template-comparison.md) cover the original requirements and link the [C++ template report][cpp-template] and [Dependabot report][dependabot]. The Codacy findings stemmed from the contents of the development log, with the tool working as configured. |
| Include current `main` and review all feedback in PR #120 | The current `main` tip `1ceb588` is an ancestor. Issue #119 has no comments or sub-issues. The PR has a working summary, a log upload and the restart comment, with no inline comments or submitted reviews on the failing head. |

The [Actions run list](baseline-runs.json) and [archived run logs](runs/)
contain the workflow results from the same head as the failed Codacy
check. GitHub gives the skipped auto-merge run a status with no step log.

[article]: https://github.com/NuGet/docs.microsoft.com-nuget/blob/c6340daf6b80475dc1eedddd5363cc323ac25479/docs/nuget-org/scoped-api-keys.md
[codacy-files]: https://docs.codacy.com/repositories-configure/ignoring-files/
[codacy-markdownlint]: https://github.com/codacy/codacy-markdownlint
[cli]: https://github.com/DavidAnson/markdownlint-cli2
[handbook]: https://github.com/link-assistant/hive-mind/blob/main/docs/CI-CD-BEST-PRACTICES.md
[restart]: https://github.com/linksplatform/Collections.Methods/pull/120#issuecomment-7271486806
[pr-checks]: https://github.com/linksplatform/Collections.Methods/pull/120/checks
[csharp-main]: https://github.com/linksplatform/Collections.Methods/actions/runs/46367078629
[cpp-main]: https://github.com/linksplatform/Collections.Methods/actions/runs/46367078652
[cpp-template]: https://github.com/link-foundation/cpp-ai-driven-development-pipeline-template/issues/48
[dependabot]: https://github.com/dependabot/dependabot-core/issues/16738#issuecomment-7270401950
