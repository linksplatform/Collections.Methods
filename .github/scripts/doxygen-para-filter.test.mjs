#!/usr/bin/env node

/**
 * Tests for doxygen-para-filter.mjs.
 *
 * Run with: node --test .github/scripts/doxygen-para-filter.test.mjs
 */

import test from "node:test";
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { tmpdir } from "node:os";
import { fileURLToPath } from "node:url";
import { filterSource } from "./doxygen-para-filter.mjs";

const scriptPath = join(dirname(fileURLToPath(import.meta.url)), "doxygen-para-filter.mjs");

const source = [
  "    /// <summary>",
  "    /// <para>Attaches the node.</para>",
  "    /// <para>Присоединяет узел.</para>",
  "    /// </summary>",
  "    /// <param name=\"root\">",
  "    /// <para>The <see cref=\"TElement\"/> root.</para>",
  "    /// <para>Корень.</para>",
  "    /// </param>",
  "    /// <typeparam name=\"T\"><para>The type.</para><para>Тип.</para></typeparam>",
  "    /// <returns>",
  "    /// <para>The new root.</para>",
  "    /// <para>Новый корень.</para>",
  "    /// </returns>",
  "    void Attach(TElement* root); // <returns><para>a</para><para>b</para></returns>",
  "    // <param name=\"x\"><para>Not documentation.</para><para>Нет.</para></param>",
  "",
].join("\n");

test("joins the paragraphs of descriptions with line breaks and keeps the summary paragraphs", () => {
  assert.equal(
    filterSource(source),
    [
      "    /// <summary>",
      "    /// <para>Attaches the node.</para>",
      "    /// <para>Присоединяет узел.</para>",
      "    /// </summary>",
      "    /// <param name=\"root\">",
      "    /// The <see cref=\"TElement\"/> root.",
      "    /// <br/>Корень.",
      "    /// </param>",
      "    /// <typeparam name=\"T\">The type.<br/>Тип.</typeparam>",
      "    /// <returns>",
      "    /// The new root.",
      "    /// <br/>Новый корень.",
      "    /// </returns>",
      "    void Attach(TElement* root); // <returns><para>a</para><para>b</para></returns>",
      "    // <param name=\"x\"><para>Not documentation.</para><para>Нет.</para></param>",
      "",
    ].join("\n"),
  );
});

test("keeps the number of lines, so Doxygen reports the original line numbers", () => {
  assert.equal(filterSource(source).split("\n").length, source.split("\n").length);
});

test("does not join descriptions across separate comments", () => {
  const separate = ["/// <param name=\"a\"><para>A.</para>", "void F();", "/// <para>B.</para></param>"].join("\n");
  assert.equal(filterSource(separate), separate);
});

test("writes the filtered file to standard output, as Doxygen expects", (context) => {
  const directory = mkdtempSync(join(tmpdir(), "doxygen-para-filter-"));
  context.after(() => rmSync(directory, { recursive: true, force: true }));
  const file = join(directory, "Tree.h");
  writeFileSync(file, source);
  const result = spawnSync(process.execPath, [scriptPath, file], { encoding: "utf8" });
  assert.equal(result.status, 0);
  assert.equal(result.stdout, filterSource(source));
});
