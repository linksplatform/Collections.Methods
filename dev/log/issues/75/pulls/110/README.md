# Credits audit for issue 75

See [issue #75][issue], [PR #110][pull] and the [review request][request] to
credit all original authors of all ideas and algorithms in all relevant
places.

## Sources checked

Each credit was checked against the primary source or its publisher record
(Crossref for the DOIs) before it was added.

| Idea or algorithm | Source | Where it is credited |
| --- | --- | --- |
| Size balanced tree | Chen Qifeng, "Size Balanced Tree", December 29, 2006 ([PDF][sbt]). The header names Zhongshan Memorial Middle School, Guangdong, China. | Both size balanced tree implementations in C# and C++, and the README. |
| Rotations, `Maintain`, `Maintain(t, flag)` | Sections 1.2, 3 and 3.2 of the same paper. | The same files. |
| Height bound, `f[h] = f[h-1] + f[h-2] + 1` | Section 6.1 of the paper. It is the AVL bound of Adelson-Velsky and Landis, Doklady Akademii Nauk SSSR 146, 263–266 (1962). | `GetMaximumBalancedHeight` in both languages. |
| AVL tree | Georgy Adelson-Velsky and Evgenii Landis (1962), [AVL tree][avl]. | The AVL implementation in both languages. |
| Threaded binary tree | Alan J. Perlis and Charles Thornton, "Symbol manipulation by threaded lists", CACM 3(4), 195–204 (1960), [doi][threads]. | The same files. |
| Threaded AVL tree code | [TreeLib][treelib] by Thomas R. Lawrence (2016), a port of [GLib gtree][gtree] by Peter Mattis, Spencer Kimball, Josh MacDonald and the GLib Team. TreeLib credits Maurizio Monge for the threaded AVL tree. | The same files. |
| Day–Stout–Warren rebuild | A. Colin Day, "Balancing a binary tree", Comput. J. 19(4) (1976), [doi][day]. Quentin F. Stout and Bette L. Warren, "Tree rebalancing in optimal time and space", CACM 29(9), 902–908 (1986), [doi][dsw]. | `RebuildComplete` in both languages. |
| Linked list | Allen Newell, Cliff Shaw and Herbert A. Simon, IPL (1955–1956). Allen Newell and J. C. Shaw, "Programming the logic theory machine" (1957), [doi][ipl]. | The doubly linked list in both languages. |

## Corrections

* The paper is dated December 29, 2006. The documentation said 2007, so the
  summaries and the test comments now say 2006.
* The previous Scribd link could not be verified because the site refuses
  automated requests. The Wikipedia pages and wcipeg did not resolve either.
  The PDF linked above contains the full 18 pages of the paper.
* The C# PDF documentation is built with pdflatex, which has no mapping for
  Chinese characters. So the C# sources write the author name as
  "Chen Qifeng". The C++ headers and the README also give "陈启峰".

## CI failures found on the way

Neither failure came from this change. Both would fail any pull request that
touches the workflows.

* The zizmor job ([run 47239148813][zizmor-run]) reported
  `ref-version-mismatch` for `actions/setup-node@949feb2… # v7` in
  `benchmarks.yml`, `readme-badges.yml` and `secrets.yml`. The pinned commit
  is `v7.1.0`, but the `v7` tag moved to `v7.2.0` on 2026-12-02. The comments
  now name `v7.1.0`. With the same zizmor 1.29.0 image, the old files exit
  with code 13 and three findings, and the new files report no findings.
* Since 2026-12-02 every `auto-merge` run ends in a startup failure. The run
  page explains why: "GitHub restricts `pull_request_target` on public
  repositories by default. To allow the event trigger, configure an Actions
  policy" ([docs][prt]). The run never starts a step, so it cannot say what
  to configure. The workflow now runs on `pull_request`. Dependabot pull
  requests receive Dependabot secrets there, so if the token is not a
  Dependabot secret, the job stops with an error saying where to add it.
  Other pull requests skip the job. GitHub runs `pull_request_target` from
  the default branch, so this pull request still shows one startup failure
  of the old workflow on `main`. It stops after the merge. A policy test
  keeps `pull_request_target` out of the workflows.

## Verification

* `node .github/scripts/check-credits.mjs` fails when any of the eleven files
  loses an author name or a source link. The `plan` job of
  `workflows.yml` runs it on every change, and its tests run with the other
  policy tests.
* `node --test .github/scripts/*.test.mjs` passed 169 tests.
* `dotnet build -c Release -warnaserror` of the library resolves every new
  `cref` with no warnings.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/75
[zizmor-run]: https://github.com/linksplatform/Collections.Methods/actions/runs/47239148813
[prt]: https://docs.github.com/en/actions/reference/security/securely-using-pull_request_target
[pull]: https://github.com/linksplatform/Collections.Methods/pull/110
[request]: https://github.com/linksplatform/Collections.Methods/pull/110#issuecomment-7395337679
[sbt]: https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf
[avl]: https://en.wikipedia.org/wiki/AVL_tree
[threads]: https://doi.org/10.1145/367177.367202
[treelib]: https://github.com/programmatom/TreeLib
[gtree]: https://github.com/GNOME/glib/blob/main/glib/gtree.c
[day]: https://doi.org/10.1093/comjnl/19.4.360
[dsw]: https://doi.org/10.1145/6592.6599
[ipl]: https://doi.org/10.1145/1455567.1455606
