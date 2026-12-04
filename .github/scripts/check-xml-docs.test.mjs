#!/usr/bin/env node

/**
 * Tests for check-xml-docs.mjs.
 *
 * Run with: node --test .github/scripts/check-xml-docs.test.mjs
 */

import test from "node:test";
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, mkdirSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { tmpdir } from "node:os";
import { fileURLToPath } from "node:url";
import { checkComment, findComments, findTypeParameters, listSources } from "./check-xml-docs.mjs";

const scriptPath = join(dirname(fileURLToPath(import.meta.url)), "check-xml-docs.mjs");

const bilingual = (tag, english, russian, attributes = "") =>
  `<${tag}${attributes}>\n<para>${english}</para>\n<para>${russian}</para>\n</${tag}>`;

const summary = bilingual("summary", "Attaches the node.", "Присоединяет узел.");

const check = (text, declaration = "public void Attach(ref TElement root, TElement node)") => checkComment({ text, declaration });

test("accepts a complete bilingual comment", () => {
  const text = [
    summary,
    bilingual("param", "The root.", "Корень.", ' name="root"'),
    bilingual("returns", "The <see cref=\"TElement\"/> node.", "Узел <see cref=\"TElement\"/>."),
  ].join("\n");
  assert.deepEqual(check(text), []);
});

test("accepts <inheritdoc/> without a summary", () => {
  assert.deepEqual(check("<inheritdoc/>"), []);
});

test("requires a summary", () => {
  assert.deepEqual(check(bilingual("remarks", "A note.", "Заметка.")), [
    "The XML documentation comment must have exactly one <summary>.",
  ]);
});

test("requires an English and a Russian paragraph, English first", () => {
  assert.deepEqual(check("<summary>\n<para>Attaches the node.</para>\n<para></para>\n</summary>"), [
    "<summary> must have a paragraph in Russian.",
    "The XML documentation comment has an empty <para>.",
  ]);
  assert.deepEqual(check(bilingual("summary", "Присоединяет узел.", "Attaches the node.")), [
    "<summary> must have its English paragraphs before the Russian ones.",
  ]);
  assert.deepEqual(check(`${summary}\n<param name="root"><para>Корень.</para></param>`), [
    '<param name="root"> must have a paragraph in English.',
  ]);
});

test("requires the text to be in paragraphs", () => {
  assert.deepEqual(check("<summary>Attaches the node. Присоединяет узел.</summary>"), [
    "<summary> must keep all of its text in <para> paragraphs.",
    "<summary> must have a paragraph in English.",
    "<summary> must have a paragraph in Russian.",
  ]);
  assert.deepEqual(check(`${summary}\nloose text`), ['Text outside of a tag: "loose text".']);
});

test("reports malformed XML", () => {
  assert.deepEqual(check("<summary><para>Left</summary>"), [
    "The XML documentation comment closes <summary> while <para> is open.",
  ]);
  assert.deepEqual(check("<summary>"), ["The XML documentation comment does not close <summary>."]);
  assert.deepEqual(check("<summary><para>a < b</para><para>а < б</para></summary>"), [
    "The XML documentation comment contains '<' that does not start a valid tag; write &lt; instead.",
  ]);
});

test("requires a <typeparam> for each generic parameter and no extra ones", () => {
  const declaration = "public abstract class SizedBinaryTreeMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>";
  assert.deepEqual(check(summary, declaration), ['The type parameter TElement has no <typeparam name="TElement">.']);
  const typeParameter = bilingual("typeparam", "The node type.", "Тип узла.", ' name="TElement"');
  assert.deepEqual(check(`${summary}\n${typeParameter}`, declaration), []);
  assert.deepEqual(check(`${summary}\n${typeParameter}`, "public void Attach()"), [
    '<typeparam name="TElement"> describes no type parameter of: public void Attach()',
  ]);
});

test("finds the type parameters of C# and C++ declarations", () => {
  assert.deepEqual(findTypeParameters("public class X<TFirst, TSecond> : Y<TFirst>"), ["TFirst", "TSecond"]);
  assert.deepEqual(findTypeParameters("public static T Max<T>(T first, T second)"), ["T"]);
  assert.deepEqual(findTypeParameters("public Dictionary<int, int> Build(List<int> values)"), []);
  assert.deepEqual(findTypeParameters("private readonly TElement[] _path = Algorithms.CreatePath<TElement>()"), []);
  assert.deepEqual(findTypeParameters("public static T Max<T>(T first, T second = default)"), ["T"]);
  assert.deepEqual(findTypeParameters("public static bool operator ==(X first, X second)"), []);
  assert.deepEqual(findTypeParameters("template <typename TSelf, typename TElement> class X<TSelf, TElement> : public Y"), ["TSelf", "TElement"]);
  assert.deepEqual(
    findTypeParameters("template <template <typename, std::size_t, typename> typename TTree, std::size_t N, typename TElement> class InspectableTree : public Base"),
    ["TTree", "N", "TElement"],
  );
  assert.deepEqual(findTypeParameters("template <typename ...> class X"), []);
  assert.deepEqual(findTypeParameters("template <typename TFirst, typename... TRest> class X"), ["TFirst"]);
  assert.deepEqual(
    findTypeParameters("template <template <typename, std::size_t, typename, typename...> typename TTree, std::size_t N> class InspectableTree : public Base"),
    ["TTree", "N"],
  );
  assert.deepEqual(findTypeParameters("template <std::size_t N, std::size_t Heads> using DynamicList = RelativeList<Methods<std::uint32_t>, N, Heads>;"), ["N", "Heads"]);
  assert.deepEqual(findTypeParameters("template <typename TList> void Check(TList& list)"), ["TList"]);
  assert.deepEqual(
    findTypeParameters("template <template <std::size_t, typename> typename TTree> void RegisterTree(const std::string& name)"),
    ["TTree"],
  );
  assert.deepEqual(findTypeParameters("public: template <typename impl_t, typename TElement> static void Test(impl_t& tree)"), ["impl_t", "TElement"]);
});

test("pairs each comment with the declaration after it", () => {
  const source = [
    "/// <summary>",
    "/// <para>A.</para>",
    "/// </summary>",
    "[MethodImpl(MethodImplOptions.AggressiveInlining)]",
    "public static T Max<T>(T first,",
    "    T second) => first;",
    "//// Not documentation.",
  ].join("\n");
  assert.deepEqual(findComments(source), [
    { line: 1, text: "<summary>\n<para>A.</para>\n</summary>", declaration: "public static T Max<T>(T first, T second)" },
  ]);
});

test("reports each problem with its file and line and fails", (context) => {
  const directory = mkdtempSync(join(tmpdir(), "xml-docs-"));
  context.after(() => rmSync(directory, { recursive: true, force: true }));
  mkdirSync(join(directory, "obj"));
  writeFileSync(join(directory, "obj", "Generated.cs"), "/// <summary>Ignored</summary>\nclass G {}\n");
  writeFileSync(join(directory, "Good.h"), `${summary.replace(/^/gm, "/// ")}\nvoid Attach();\n`);
  writeFileSync(join(directory, "Bad.cs"), "namespace N\n{\n    /// <summary><para>Only English.</para></summary>\n    public class Bad { }\n}\n");
  assert.deepEqual(listSources([directory]).map((file) => file.slice(directory.length + 1)), ["Bad.cs", "Good.h"]);

  const failure = spawnSync(process.execPath, [scriptPath, directory], { encoding: "utf8", env: { ...process.env, GITHUB_ACTIONS: "" } });
  assert.equal(failure.status, 1);
  assert.match(failure.stderr, /Bad\.cs:3: <summary> must have a paragraph in Russian\./);
  assert.match(failure.stderr, /1 XML documentation problem\(s\) found in 2 files\./);

  const annotation = spawnSync(process.execPath, [scriptPath, join(directory, "Bad.cs")], { encoding: "utf8", env: { ...process.env, GITHUB_ACTIONS: "true" } });
  assert.match(annotation.stdout, /^::error file=.*Bad\.cs,line=3::<summary> must have a paragraph in Russian\.$/m);

  const success = spawnSync(process.execPath, [scriptPath, join(directory, "Good.h")], { encoding: "utf8" });
  assert.equal(success.status, 0);
  assert.match(success.stdout, /Checked the XML documentation comments of 1 files\./);
});
