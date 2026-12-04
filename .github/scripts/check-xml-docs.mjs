#!/usr/bin/env node

/**
 * Checks the content of the XML documentation comments (`///`) in the C# and C++ sources.
 *
 * The C# compiler (CS1591 with -warnaserror) and Doxygen (.github/scripts/check-doxygen-coverage.sh)
 * prove that every public and protected member is documented and that every parameter and return
 * value is described. They accept placeholder text, though, so this script checks what they cannot:
 *
 * - every comment is well-formed and has a <summary> (or <inheritdoc/>);
 * - <summary>, <remarks>, <param>, <typeparam>, <returns>, <value> and <exception> consist of
 *   <para> paragraphs, in English first and then in Russian, as in all LinksPlatform libraries;
 * - no <para> is empty;
 * - every generic type parameter of a documented class, method or C++ template is described
 *   with <typeparam>, and no <typeparam> names a parameter that does not exist.
 *
 * Usage: node .github/scripts/check-xml-docs.mjs [file or directory ...]
 * Without arguments it checks csharp/, cpp/ and examples/ of this repository.
 * VERBOSE=1 prints every checked comment.
 */

import { readdirSync, readFileSync, statSync } from "node:fs";
import { extname, join, relative, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const repositoryRoot = resolve(fileURLToPath(new URL("../../", import.meta.url)));
const sourceExtensions = new Set([".cs", ".h", ".hpp", ".cpp"]);
const skippedDirectories = new Set(["bin", "obj", "build", "node_modules", ".git"]);
const bilingualElements = new Set(["summary", "remarks", "param", "typeparam", "returns", "value", "exception"]);
const cyrillic = /[\u0400-\u04FF]/;
const latin = /[A-Za-z]/;
const verbose = process.env.VERBOSE === "1";

/** Lists the source files of the given files and directories. */
export const listSources = (paths) =>
  paths.flatMap((path) => {
    if (statSync(path).isDirectory()) {
      return readdirSync(path, { withFileTypes: true })
        .filter((entry) => !(entry.isDirectory() && skippedDirectories.has(entry.name)))
        .sort((first, second) => first.name.localeCompare(second.name))
        .flatMap((entry) => listSources([join(path, entry.name)]));
    }
    return sourceExtensions.has(extname(path)) ? [path] : [];
  });

/** Splits a source into its `///` comments, each with the declaration that follows it. */
export const findComments = (source) => {
  const lines = source.split(/\r?\n/);
  const comments = [];
  for (let index = 0; index < lines.length; index++) {
    if (!/^\s*\/\/\/(?!\/)/.test(lines[index])) {
      continue;
    }
    const start = index;
    const text = [];
    while (index < lines.length && /^\s*\/\/\/(?!\/)/.test(lines[index])) {
      text.push(lines[index].replace(/^\s*\/\/\/ ?/, ""));
      index++;
    }
    comments.push({ line: start + 1, text: text.join("\n"), declaration: readDeclaration(lines, index) });
    index--;
  }
  return comments;
};

/** Reads the declaration after a comment, up to its body, initializer or terminating semicolon. */
const readDeclaration = (lines, index) => {
  const parts = [];
  let depth = 0;
  for (; index < lines.length && parts.length < 20; index++) {
    const line = lines[index].replace(/\/\/.*$/, "").trim();
    if (line === "" || (parts.length === 0 && /^\[.*\]$/.test(line))) {
      continue;
    }
    let end = -1;
    for (let position = 0; position < line.length && end < 0; position++) {
      const character = line[position];
      if (character === "(") depth++;
      else if (character === ")") depth--;
      else if (depth === 0 && (character === "{" || character === ";" || line.startsWith("=>", position))) end = position;
    }
    parts.push(end < 0 ? line : line.slice(0, end));
    if (end >= 0) {
      break;
    }
  }
  return parts.join(" ").trim();
};

/** Parses the XML of a comment into a tree of elements and text nodes. */
export const parseXml = (text) => {
  const root = { name: "#root", attributes: {}, children: [] };
  const stack = [root];
  const pattern = /<!--[\s\S]*?-->|<(\/?)([A-Za-z][\w-]*)((?:\s+[\w-]+\s*=\s*(?:"[^"]*"|'[^']*'))*)\s*(\/?)>|<|[^<]+/g;
  for (const match of text.matchAll(pattern)) {
    const [token, closing, name, attributeText, selfClosing] = match;
    const parent = stack.at(-1);
    if (token.startsWith("<!--")) {
      continue;
    }
    if (token === "<") {
      throw new Error("contains '<' that does not start a valid tag; write &lt; instead");
    }
    if (name === undefined) {
      parent.children.push({ text: token });
    } else if (closing) {
      if (parent.name !== name) {
        throw new Error(`closes <${name}> while <${parent.name}> is open`);
      }
      stack.pop();
    } else {
      const attributes = Object.fromEntries(
        [...attributeText.matchAll(/([\w-]+)\s*=\s*(?:"([^"]*)"|'([^']*)')/g)].map(([, key, double, single]) => [key, double ?? single]),
      );
      const element = { name, attributes, children: [] };
      parent.children.push(element);
      if (!selfClosing) {
        stack.push(element);
      }
    }
  }
  if (stack.length > 1) {
    throw new Error(`does not close <${stack.at(-1).name}>`);
  }
  return root;
};

/** Returns the text of a node, including the names that <see>, <paramref> and similar tags refer to. */
const textOf = (node) =>
  node.text ??
  [node.attributes.cref, node.attributes.name, node.attributes.langword, node.attributes.href]
    .filter(Boolean)
    .concat(node.children.map(textOf))
    .join(" ");

const elementsOf = (node, name) => node.children.filter((child) => child.name === name);

/** Lists every element of a tree, depth first. */
const descendants = (node) => (node.children ?? []).flatMap((child) => (child.name ? [child, ...descendants(child)] : []));

/** Finds the generic type parameters that a declaration introduces. */
export const findTypeParameters = (declaration) => {
  const names = (list) =>
    splitTopLevel(list)
      .map((parameter) => parameter.replace(/=.*$/, "").trim())
      // A parameter pack has no name to describe; a "..." nested in the
      // parameter list of a template template parameter is not a pack.
      .filter((parameter) => !parameter.replace(/<(?:[^<>]|<[^<>]*>)*>/g, "").includes("..."))
      .map((parameter) => /(\w+)$/.exec(parameter)?.[1])
      .filter(Boolean);
  const template = /^(?:(?:public|protected|private)\s*:\s*)?template\s*<((?:[^<>]|<[^<>]*>)*)>\s*(?:class|struct|union|using\s+\w+\s*=|[\w:<>,\s*&]+\()/.exec(declaration);
  if (template) {
    return names(template[1]);
  }
  const csharpType = /\b(?:class|struct|interface|record|delegate\s+[\w.<>?,\s]+?)\s+\w+\s*<([^<>]*(?:<[^<>]*>[^<>]*)*)>/.exec(declaration);
  if (csharpType) {
    return names(csharpType[1]);
  }
  // The initializer of a field may call a generic method, as in "T[] _path = Create<T>()":
  // the declaration ends at an assignment that comes before any parameter list.
  const initializer = /^[^(]*?[^=!<>]=(?![=>])/.exec(declaration);
  const signature = initializer ? declaration.slice(0, initializer[0].length - 1) : declaration;
  const csharpMethod = /\b\w+\s*<([^<>()]*(?:<[^<>()]*>[^<>()]*)*)>\s*\(/.exec(signature);
  if (csharpMethod && !/^template\b/.test(declaration)) {
    return names(csharpMethod[1]);
  }
  return [];
};

/** Splits a parameter list on the commas that are not nested in brackets. */
const splitTopLevel = (list) => {
  const parts = [""];
  let depth = 0;
  for (const character of list) {
    if ("<([".includes(character)) depth++;
    if (">)]".includes(character)) depth--;
    if (character === "," && depth === 0) parts.push("");
    else parts[parts.length - 1] += character;
  }
  return parts.filter((part) => part.trim() !== "");
};

/** Checks one comment and returns the problems it has. */
export const checkComment = ({ text, declaration }) => {
  let tree;
  try {
    tree = parseXml(text);
  } catch (error) {
    return [`The XML documentation comment ${error.message}.`];
  }
  const problems = [];
  const all = descendants(tree);
  if (elementsOf(tree, "inheritdoc").length > 0) {
    return problems;
  }
  if (elementsOf(tree, "summary").length !== 1) {
    problems.push("The XML documentation comment must have exactly one <summary>.");
  }
  for (const node of tree.children) {
    if (node.text !== undefined && node.text.trim() !== "") {
      problems.push(`Text outside of a tag: "${node.text.trim().slice(0, 40)}".`);
    }
  }
  for (const element of tree.children.filter((child) => bilingualElements.has(child.name))) {
    const label = element.attributes.name ? `<${element.name} name="${element.attributes.name}">` : `<${element.name}>`;
    const paragraphs = elementsOf(element, "para");
    const loose = element.children.filter((child) => child.name !== "para" && textOf(child).trim() !== "");
    if (loose.length > 0) {
      problems.push(`${label} must keep all of its text in <para> paragraphs.`);
    }
    const texts = paragraphs.map((paragraph) => textOf(paragraph).trim());
    const englishIndex = texts.findIndex((value) => latin.test(value) && !cyrillic.test(value));
    const russianIndex = texts.findIndex((value) => cyrillic.test(value));
    if (englishIndex < 0) {
      problems.push(`${label} must have a paragraph in English.`);
    }
    if (russianIndex < 0) {
      problems.push(`${label} must have a paragraph in Russian.`);
    }
    if (englishIndex >= 0 && russianIndex >= 0 && russianIndex < englishIndex) {
      problems.push(`${label} must have its English paragraphs before the Russian ones.`);
    }
  }
  if (all.some((element) => element.name === "para" && textOf(element).trim() === "")) {
    problems.push("The XML documentation comment has an empty <para>.");
  }
  const declared = findTypeParameters(declaration);
  const documented = elementsOf(tree, "typeparam").map((element) => element.attributes.name);
  for (const name of declared.filter((parameter) => !documented.includes(parameter))) {
    problems.push(`The type parameter ${name} has no <typeparam name="${name}">.`);
  }
  for (const name of documented.filter((parameter) => !declared.includes(parameter))) {
    problems.push(`<typeparam name="${name}"> describes no type parameter of: ${declaration.slice(0, 120)}`);
  }
  return problems;
};

/** Checks the files and returns every problem with its location. */
export const checkFiles = (files, root = repositoryRoot) =>
  files.flatMap((file) =>
    findComments(readFileSync(file, "utf8")).flatMap((comment) => {
      const problems = checkComment(comment);
      if (verbose) {
        console.log(`${relative(root, file)}:${comment.line}: ${problems.length === 0 ? "ok" : "failed"} ${comment.declaration}`);
      }
      return problems.map((message) => ({ file: relative(root, file), line: comment.line, message }));
    }),
  );

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const arguments_ = process.argv.slice(2);
  const paths = arguments_.length > 0
    ? arguments_.map((path) => resolve(path))
    : ["csharp", "cpp", "examples"].map((path) => join(repositoryRoot, path));
  const files = listSources(paths);
  const problems = checkFiles(files);
  for (const { file, line, message } of problems) {
    if (process.env.GITHUB_ACTIONS === "true") {
      console.log(`::error file=${file},line=${line}::${message.replaceAll("%", "%25").replaceAll("\n", "%0A")}`);
    } else {
      console.error(`${file}:${line}: ${message}`);
    }
  }
  if (problems.length > 0) {
    console.error(`${problems.length} XML documentation problem(s) found in ${files.length} files.`);
    process.exitCode = 1;
  } else {
    console.log(`Checked the XML documentation comments of ${files.length} files.`);
  }
}
