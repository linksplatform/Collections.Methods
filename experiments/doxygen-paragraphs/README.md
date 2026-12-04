# Doxygen XML paragraph reproduction

With Doxygen 1.18.0, run this from the repository root:

```sh
doxygen experiments/doxygen-paragraphs/Doxyfile
```

Open `/tmp/collections-doxygen-paragraphs/html/structParagraphExample.html`.
The parameter description reads `English parameter.Russian parameter.` with
no separator. The second result paragraph appears outside the Returns section.
Both descriptions should contain two separate paragraphs in their sections.

This deliberately omits the repository's XML input filter so it demonstrates
[doxygen/doxygen#12479](https://github.com/doxygen/doxygen/issues/12479).
The production filter's four regressions are in
[the Node test suite](../../.github/scripts/doxygen-para-filter.test.mjs).
