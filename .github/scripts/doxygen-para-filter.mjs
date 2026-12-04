#!/usr/bin/env node

/**
 * Doxygen INPUT_FILTER for the HTML C++ API documentation (build-cpp-docs.sh).
 *
 * Doxygen renders the <para> paragraphs of <summary> and <remarks> as separate paragraphs, but
 * not those of <param>, <typeparam>, <returns>, <value> and <exception>: it joins the English
 * and the Russian parameter descriptions without even a space, and it moves the second paragraph
 * of <returns> out of the Returns section. In the `///` comments of a source this filter turns
 *
 *     <param name="x"><para>English.</para><para>Русский.</para></param>
 *
 * into `<param name="x">English.<br/>Русский.</param>`, so each description stays in its own
 * section with the languages on separate lines. It keeps every line, so Doxygen reports the
 * original line numbers, and it leaves code and other comments as they are.
 *
 * Usage (as Doxygen calls it): node .github/scripts/doxygen-para-filter.mjs SOURCE_FILE
 */

import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";

const documentationLine = /^\s*\/\/\/(?!\/)/;
const descriptions = /<(param|typeparam|returns|value|exception)\b[^>]*>[\s\S]*?<\/\1>/g;

/** Joins the paragraphs of one description element with line breaks. */
const joinParagraphs = (element) => {
  let first = true;
  return element
    .replace(/<para>/g, () => {
      const replacement = first ? "" : "<br/>";
      first = false;
      return replacement;
    })
    .replace(/<\/para>/g, "");
};

/** Rewrites the descriptions of every block of consecutive `///` lines of a source. */
export const filterSource = (source) => {
  const lines = source.split("\n");
  for (let start = 0; start < lines.length; start++) {
    if (!documentationLine.test(lines[start])) {
      continue;
    }
    let end = start;
    while (end < lines.length && documentationLine.test(lines[end])) {
      end++;
    }
    const block = lines.slice(start, end).join("\n").replace(descriptions, joinParagraphs).split("\n");
    lines.splice(start, end - start, ...block);
    start = end - 1;
  }
  return lines.join("\n");
};

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  process.stdout.write(filterSource(readFileSync(process.argv[2], "utf8")));
}
