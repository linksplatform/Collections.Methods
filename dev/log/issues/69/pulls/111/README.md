# XML documentation for issue 69

See [issue #69][issue], [PR #111][pull] and the [review request][request].
The request asks for four things:

* check that automated documentation generation works;
* compare it with the [C# pipeline template][template], reuse its best
  practices and report its gaps;
* cover the whole codebase with XML documentation;
* validate, test, document and log every change.

## Requirements and evidence

| Requirement | Where it is met | How it is verified |
| --- | --- | --- |
| Document the trees of issue #69: `RecursionlessSizeBalancedTreeMethods`, `SizeBalancedTreeMethods`, `SizedAndThreadedAVLBalancedTreeMethods`, `SizedBinaryTreeMethodsBase`. | `csharp/Platform.Collections.Methods/Trees/*.cs` and `cpp/Platform.Collections.Methods/Trees/*.h`. | `check-xml-docs.mjs`, `check-doxygen-coverage.sh` and `dotnet build -warnaserror` (CS1591). |
| Document the lists of issue #69: `CircularDoublyLinkedListMethods`, `DoublyLinkedListMethodsBase`, `OpenDoublyLinkedListMethods`. | `csharp/Platform.Collections.Methods/Lists/*.cs` and `cpp/Platform.Collections.Methods/Lists/*.h`. | The same checks. |
| Document `GenericCollectionMethodsBase`. | Only the C++ library has it: `cpp/Platform.Collections.Methods/GenericCollectionMethodsBase.h`. The C# file linked from the issue no longer exists. | The same checks. Its class page is required by `validate-cpp-docs.sh`. |
| Cover the whole codebase. | Every C# and C++ library source, test, benchmark, console app and the NuGet consumer example (69 files). Every C# project sets `GenerateDocumentationFile`. | `check-xml-docs.mjs` checks every `///` comment, and Doxygen fails on any undocumented public or protected element, parameter or return value. |
| Check that documentation generation works. | The C# DocFX site and PDFs (`csharp.yml`) and the new C++ Doxygen site (`xml-docs.yml`). | DocFX 2.80.1 builds with `--warningsAsErrors` and 0 warnings. `build-cpp-docs.sh` fails on any Doxygen warning, and `validate-cpp-docs.sh` checks the pages before upload and after download. |
| Show the English and Russian descriptions correctly. | `doxygen-para-filter.mjs` (Doxygen `INPUT_FILTER`). | `validate-cpp-docs.sh` requires an English line and then a Russian line in all 151 parameter and return value descriptions of the class pages. Without the filter, all 151 fail. |
| Reuse the template's practices and report its gaps. | The template builds DocFX in `docs.yml` but suppresses CS1591, does not pass `--warningsAsErrors` and does not generate documentation for tests and examples. | Reported as [template issue #124][template-issue]. This repository already applies all three fixes. |
| Keep the original authors credited after merging `main`. | The credits of PR #110 are merged into the new comments of the trees and lists in both languages. | `node .github/scripts/check-credits.mjs` reports all 11 files credited. |
| Log and test every change. | This file, `ci-logs/` (local only), the script tests and the screenshots in `docs/screenshots/`. | `node --test .github/scripts/*.test.mjs` passes 206 tests. |

## Bilingual parameter descriptions in Doxygen

The comments follow the LinksPlatform style: one English `<para>` and then one
Russian `<para>`. DocFX shows each paragraph separately everywhere. Doxygen
1.18.0 does so only in `<summary>` and `<remarks>`:

* in `<param>` and `<typeparam>` it joins the two paragraphs without a space,
  for example "The node whose key is searched for.Узел, ключ которого ищется.";
* in `<returns>` it moves the Russian paragraph out of the Returns section.

The `<p>` and `<br/>` variants inside `<para>` did not help (see
`experiments/doxygen-para-filter-prototype.mjs`). The filter removes the
`<para>` tags of `<param>`, `<typeparam>`, `<returns>`, `<value>` and
`<exception>` in `///` comments and joins the paragraphs with `<br/>`. It keeps
the line count, so warnings still point at the right lines. The sources stay
unchanged, so `check-xml-docs.mjs` and DocFX still see two paragraphs.

Before the filter:

![Before](../../../../../../docs/screenshots/cpp-sized-binary-tree-details-before-filter.png)

After the filter:

![After](../../../../../../docs/screenshots/cpp-sized-binary-tree-details.png)

## Publication

The landing page of `gh-pages` already links to `cpp/`, but that page
returned 404 when checked on 2026-12-04. `xml-docs.yml` now publishes the C++
site there from `main`. It shares the `gh-pages` concurrency group with the C#
publication, so the two pushes to `gh-pages` never race.

## PDF rendering timeout of the C# documentation

The `csharp` run of commit `171ef2f` failed in `buildDocumentation` with
`warning: Timeout waiting for page to load, generated PDF page may be
incomplete: .../README.html`, and `--warningsAsErrors` made DocFX exit with
255. The same sources had passed on the previous commit. DocFX 2.80.1
(`PdfBuilder.cs`) renders each page with Playwright, waits for the network to
be idle and only warns when the 30 s default timeout runs out. The README page
loads eight external badge images, so one slow badge service is enough. In the
log the warning comes 24 s after the other pages had finished.

`experiments/docfx-pdf-slow-image.sh` adds a badge served after 40 s to a copy
of the README. With the default timeout it reproduces the warning and exit
code 255. With `DOCFX_PDF_TIMEOUT=120000`, which DocFX passes to Playwright's
`SetDefaultTimeout`, it builds with 0 warnings. The `Build API documentation`
step now sets that variable, and `csharp-workflow-policy.test.mjs` checks it.

## Verification

All commands ran on the final tree of this pull request.

* `node .github/scripts/check-xml-docs.mjs`: 69 files checked, no errors.
* `.github/scripts/check-doxygen-coverage.sh` with Doxygen 1.18.0: every
  public and protected C# and C++ element is documented.
* `.github/scripts/build-cpp-docs.sh` and `.github/scripts/validate-cpp-docs.sh`:
  no warnings, validation passed.
* `docfx docfx.json` (2.80.1) in `csharp/`: 0 warnings, 0 errors. With a
  40 s badge, 0 warnings with `DOCFX_PDF_TIMEOUT=120000` and the CI warning
  without it.
* `dotnet test` of the C# tests: 86 passed.
* `node --test .github/scripts/*.test.mjs`: 206 passed.
* actionlint, shellcheck and zizmor 1.29.0 with online audits: no findings.
  The first CI run of this branch found a `ref-version-mismatch` in
  `xml-docs.yml`, which an offline zizmor run does not check. The
  `actions/setup-node` pin is commit `949feb2`, which is `v7.1.0`, and the
  other workflows already said so. Its comment now says `v7.1.0` too.
* `markdownlint-cli2` on the README, `dev/log` and `experiments`: 0 errors.
* Codacy reported 51 new issues on this pull request, all in three files of
  `experiments/`: long lines and bare XML tags in the agent brief, and
  `console.log`, missing braces, a literal byte order mark and file reads with
  computed paths in the two scripts. The brief now follows `.markdownlint.json`,
  the comparison script reads both revisions through `git show`, and the filter
  prototype reads standard input. ESLint with the same rules reports nothing.
* `experiments/compare-code-without-comments.mjs`: 21 of 64 changed sources
  differ outside `///` comments. These are the `GenerateDocumentationFile`
  project settings, the test constructors with block bodies needed for their
  comments, and the `MovedRoots` tuple alias of the NuGet consumer example.

## Out of scope and blocked

* The `rust` submodule is a separate repository and has no XML documentation.
* `experiments/sonar/Sonar.csproj` (from `main`) lists `CS1591` in `NoWarn`.
  This has no effect, because the project does not set
  `GenerateDocumentationFile`. It compiles the library sources, which are
  fully documented.
* Both of these need a maintainer:
  * NuGet publishing needs a new `NUGET_TOKEN`.
  * Dependabot PR #107 is superseded and should be closed.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/69
[pull]: https://github.com/linksplatform/Collections.Methods/pull/111
[request]: https://github.com/linksplatform/Collections.Methods/pull/111#issuecomment-7395387888
[template]: https://github.com/link-foundation/csharp-ai-driven-development-pipeline-template
[template-issue]: https://github.com/link-foundation/csharp-ai-driven-development-pipeline-template/issues/124
