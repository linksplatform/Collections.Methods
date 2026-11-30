# Evidence index

- `github/issue.json` and `github/issues-119-*.json` contain the original issue,
  its timeline, its comments and its sub-issues.
- `github/pr-initial.json`, `github/issues-120-*.json` and
  `github/pulls-120-*.json` contain the PR's initial state, timeline,
  conversation, reviews and inline comments. Each comment endpoint was queried
  independently.
- `github/main-runs.json` lists baseline runs at the merge SHA.
  `github/pr-runs-initial.json` and `github/pr-runs-first-revision.json` retain
  the original draft and first implementation snapshots.
- `github/main-runs-after-pr-118.json` and the matching run IDs record the
  second occurrence of the release failures after the C# API repair merged.
- `github/code-scanning.json`, `github/dependabot-alerts.json` and
  `github/GHSA-*.json` retain GitHub's alert and advisory records.
- `runs/` contains raw compressed logs and separate job metadata. A skipped
  job or unavailable log has the GitHub CLI message saved in a
  corresponding stderr file. Read a baseline line range with
  `gzip -dc runs/46356163864.log.gz | sed -n '345,360p'`.
- `templates/*-tree.txt` lists all paths at the corresponding pinned revision.
  JSON inventories include object types and SHAs. The original handbook
  snapshot is compressed.
- `verification/` contains reproductions, local check output and Codacy's
  two findings for the first implementation revision. Its successful .NET
  solution build used the patched transitive dependency set.
- `github/*-report.url` links the two upstream reports.
- [Codacy restart](codacy-restart/) contains the failing check, its findings,
  the corresponding Actions logs and the Markdown lint reproduction.

The latest check and review state is available from [PR #120](https://github.com/linksplatform/Collections.Methods/pull/120)
and its [Actions list](https://github.com/linksplatform/Collections.Methods/actions?query=branch%3Aissue-119-5753d3bf192f).
