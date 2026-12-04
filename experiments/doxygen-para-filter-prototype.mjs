#!/usr/bin/env node
// Prototype of a Doxygen INPUT_FILTER: inside <param>, <typeparam>, <returns>, <value> and <exception>
// it turns <para>English</para><para>Russian</para> into English<br/>Russian, keeping every line.
// Usage: node experiments/doxygen-para-filter-prototype.mjs < SOURCE_FILE
import { readFileSync } from "node:fs";
const elements = /<(param|typeparam|returns|value|exception)\b[^>]*>[\s\S]*?<\/\1>/g;
const source = readFileSync(0, "utf8");
process.stdout.write(source.replace(elements, (element) => {
  let first = true;
  return element
    .replace(/<para>/g, () => (first ? ((first = false), "") : "<br/>"))
    .replace(/<\/para>/g, "");
}));
