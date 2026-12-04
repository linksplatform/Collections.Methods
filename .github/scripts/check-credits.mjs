#!/usr/bin/env node

/**
 * Checks that the original authors of the ideas and algorithms used by the
 * library stay credited in the files that use them and in README.md.
 *
 * Run with: node .github/scripts/check-credits.mjs
 */

import { readFileSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

const sizeBalancedTree = ["Chen Qifeng", "Size Balanced Tree", "2015-06-19-sbt-Qifeng-Chen"];
const avlTree = ["Georgy Adelson-Velsky", "Evgenii Landis"];
const threadedTree = ["Alan J. Perlis", "Charles Thornton", "10.1145/367177.367202"];
const avlSources = ["Thomas R. Lawrence", "programmatom/TreeLib", "Peter Mattis", "Spencer Kimball", "Josh MacDonald",
  "GNOME/glib", "Maurizio Monge"];
const dayStoutWarren = ["Quentin F. Stout", "Bette L. Warren", "10.1145/6592.6599", "A. Colin Day", "10.1093/comjnl/19.4.360"];
const relaxedBalancing = ["H. T. Kung", "Philip L. Lehman", "10.1145/320613.320619", "Otto Nurmi", "Eljas Soisalon-Soininen",
  "10.1007/BF03036462"];
const linkedList = ["Allen Newell", "Cliff Shaw", "Herbert A. Simon", "10.1145/1455567.1455606"];

/** The texts every file must contain: author names and links to the sources. */
export const credits = {
  "README.md": [...sizeBalancedTree, ...avlTree, ...threadedTree, ...avlSources, ...dayStoutWarren, ...relaxedBalancing,
    ...linkedList, "Konard/LinksPlatform"],
  "csharp/Platform.Collections.Methods/Trees/SizeBalancedTreeMethods.cs": [...sizeBalancedTree, ...avlTree],
  "csharp/Platform.Collections.Methods/Trees/RecursionlessSizeBalancedTreeMethods.cs": sizeBalancedTree,
  "csharp/Platform.Collections.Methods/Trees/PartiallyLockFreeSizeBalancedTreeMethods.cs": [...sizeBalancedTree, ...relaxedBalancing],
  "csharp/Platform.Collections.Methods/Trees/SizedAndThreadedAVLBalancedTreeMethods.cs": [...avlTree, ...threadedTree, ...avlSources],
  "csharp/Platform.Collections.Methods/Trees/SizedBinaryTreeMethodsBase.cs": [...avlTree, "Chen Qifeng", ...dayStoutWarren],
  "csharp/Platform.Collections.Methods/Lists/DoublyLinkedListMethodsBase.cs": linkedList,
  "cpp/Platform.Collections.Methods/Trees/SizeBalancedTreeMethods.h": [...sizeBalancedTree, ...avlTree],
  "cpp/Platform.Collections.Methods/Trees/RecursionlessSizeBalancedTreeMethods.h": sizeBalancedTree,
  "cpp/Platform.Collections.Methods/Trees/SizedAndThreadedAVLBalancedTreeMethods.h": [...avlTree, ...threadedTree, ...avlSources],
  "cpp/Platform.Collections.Methods/Trees/SizedBinaryTreeMethodsBase.h": [...avlTree, "Chen Qifeng", ...dayStoutWarren],
  "cpp/Platform.Collections.Methods/Lists/DoublyLinkedListMethodsBase.h": linkedList,
};

/** Returns the files that miss a credit, with the missing texts. */
export const findMissingCredits = (read) => {
  const problems = [];
  for (const [path, required] of Object.entries(credits)) {
    let contents = "";
    try {
      contents = read(path);
    } catch (error) {
      if (error?.code !== "ENOENT") {
        throw error;
      }
    }
    const missing = required.filter((text) => !contents.includes(text));
    if (missing.length > 0) {
      problems.push({ path, missing });
    }
  }
  return problems;
};

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const root = fileURLToPath(new URL("../../", import.meta.url));
  const problems = findMissingCredits((path) => readFileSync(join(root, path), "utf8"));
  for (const { path, missing } of problems) {
    console.error(`${path} must credit the original authors: ${missing.map((text) => JSON.stringify(text)).join(", ")} is missing.`);
  }
  if (problems.length > 0) {
    process.exitCode = 1;
  } else {
    console.log(`The original authors are credited in all ${Object.keys(credits).length} files.`);
  }
}
