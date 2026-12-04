// Regression for the KaTeX override required by micromark-extension-math#16.
import assert from "node:assert/strict";
import { lint } from "markdownlint/promise";

const results = await lint({
  strings: {
    math: "# Math\n\nInline $x^2$.\n\n$$\ny = \\sqrt{x}\n$$\n",
  },
});
assert.deepEqual(results.math, []);
process.stdout.write("Inline and display math parse with the patched KaTeX release.\n");
