# Historical unchecked measurements

These are the original logs from the September 2025 comparison in
[PR #113](https://github.com/linksplatform/Collections.Methods/pull/113).
They are retained for auditability. Their conclusions about overflow and
array bounds checks are incorrect, and they do not establish a performance
improvement from removing unchecked blocks.

See the corrected [analysis](../../../PERFORMANCE_ANALYSIS.md) and the
replacement [results](../results-net8.txt). The old runners and copied tree
implementations remain in Git history at `0af4a69`.

Two Summary heading underlines use hyphens so Git does not mistake the original
seven equals signs for merge-conflict markers. All measurement data is retained.
