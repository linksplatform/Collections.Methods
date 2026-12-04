# Shared brief for the XML documentation agents (issue #69, PR #111)

Repository: /tmp/gh-issue-solver-1796346573216 (branch issue-69-9254ea64).
Issue #69 asks for comments on all public classes and methods. The maintainer
asked that the entire codebase (C# and C++, library, tests, benchmarks, console
apps, examples) be fully and perfectly covered with XML documentation tags.

## Convention (LinksPlatform bilingual XML docs)

Every `///` comment uses XML tags, and the text of every `<summary>`,
`<remarks>`, `<param>`, `<typeparam>`, `<returns>`, `<value>` and `<exception>`
is split into `<para>` paragraphs: an English paragraph first and then a
Russian paragraph with the same meaning. Example:

```csharp
/// <summary>
/// <para>Attaches the node to the tree that starts at the root and rebalances the tree.</para>
/// <para>Присоединяет узел к дереву, которое начинается с корня, и перебалансирует дерево.</para>
/// </summary>
/// <typeparam name="TElement">
/// <para>The unsigned integer type of the node indices.</para>
/// <para>Беззнаковый целочисленный тип индексов узлов.</para>
/// </typeparam>
/// <param name="root">
/// <para>The reference to the root of the tree; it changes when the root changes.</para>
/// <para>Ссылка на корень дерева; она меняется, когда меняется корень.</para>
/// </param>
/// <returns>
/// <para>...English...</para>
/// <para>...Russian...</para>
/// </returns>
```

Rules:

- Write accurate, specific descriptions after READING the code. Replace vague
  placeholder text (e.g. "The element", "The ref element", "Gets the left using
  the specified node.") with real explanations of what the member does, its
  preconditions and its results. Russian must be a correct, natural translation
  (no transliteration, no empty `<para></para>`).
- Every generic class/method/C++ template that has a doc comment needs
  `<typeparam>` for each type parameter (C++ non-type template parameters such
  as `std::size_t N` count too; variadic `typename...` packs are skipped by the
  checker). Every parameter needs `<param>`, every non-void return needs
  `<returns>`.
- Every public and protected type and member must have a doc comment (private
  ones may keep plain `//` comments; documenting them is fine but not
  required). In C++, `public:`/`protected:` members of classes count; free
  functions and test functions in .cpp test files count too for Doxygen.
- Use `<see cref="..."/>`, `<paramref name="..."/>` and
  `<typeparamref name="..."/>` where helpful. Escape `<` as `&lt;` and `&` as
  `&amp;` inside text.
- Prefer `<inheritdoc/>` only for overrides/implementations whose base is
  documented.
- Do NOT change any code semantics; only comments (and, if strictly needed to
  silence a Doxygen parsing false positive, tiny non-semantic layout changes;
  explain them in your report).
- Keep files under 1500 lines (check-file-sizes). Keep existing line
  endings/BOMs and indentation style.
- Do not commit, push, or touch files outside your assigned set. Another agent
  works on other files in parallel in the same working tree.
- Privacy: do not do any geolocation, IP lookups, timezone/region probing; do
  not send the repository owner's personal data anywhere.

## Verification (only on your files; do not write logs into the repository root)

1. Content checker:
   `node .github/scripts/check-xml-docs.mjs YOUR_FILES_OR_DIRECTORIES`.
   It must print "Checked the XML documentation comments of N files." with no
   problems.
2. Doxygen coverage (the version 1.18.0 binary is at
   /tmp/doxygen-dl/doxygen-1.18.0/bin/doxygen). Run it with a private log and
   only your inputs in `INPUT`:

   ```bash
   cd /tmp/gh-issue-solver-1796346573216 && ( cat Doxyfile; \
     echo "INPUT = YOUR_SPACE_SEPARATED_DIRECTORIES_AND_FILES"; \
     echo "WARN_LOGFILE = /tmp/doxy-AGENT.log"; \
     echo "OUTPUT_DIRECTORY = /tmp/doxy-AGENT-out" ) \
     | /tmp/doxygen-dl/doxygen-1.18.0/bin/doxygen - ; cat /tmp/doxy-AGENT.log
   ```

   It must produce an empty log. When a C++ test class inherits a library
   template, Doxygen may need the library headers in `INPUT` to resolve `base`;
   you may add cpp/Platform.Collections.Methods to `INPUT`, then ignore
   warnings in files outside your set (another agent fixes those). Doxygen's
   C# parser has quirks: lines like
   `<SizeOf>:1: parameters of member ... are not documented` come from
   expression-bodied members or overrides; fix them by documenting the
   parameters, or use `<inheritdoc/>` only if Doxygen accepts it (verify!).
3. Build checks are listed per agent below.

Report at the end: the files you changed, the verification commands and their
final output, and any false positive you could not fix (with the exact warning
text).
