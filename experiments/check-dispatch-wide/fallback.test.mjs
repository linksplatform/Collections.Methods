#!/usr/bin/env node

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import test from "node:test";

// Reproduce skipped fallback slots in the real parser without compiling C++.
// The source URL is fixed; fixture paths below belong to a private temporary directory.
// eslint-disable-next-line security/detect-non-literal-fs-filename
const script = readFileSync(new URL("../../cpp/check-dispatch.sh", import.meta.url), "utf8");
const [, program] = script.match(/ {2}awk -v pattern=.*? '\n([\s\S]+?)' "\$work\/\$dispatch\.symbols"/);

for (const addedInstruction of ["", " c: add %r10,%r11\n"]) {
  test(`follows every loaded slot in the fallback with ${addedInstruction ? "one" : "no"} added offset`, { timeout: 10_000 }, () => {
    const directory = mkdtempSync(join(tmpdir(), "dispatch-slots-"));
    try {
      const symbols = join(directory, "symbols");
      const relocations = join(directory, "relocations");
      const assembly = join(directory, "assembly");
      const trace = join(directory, "trace");
      // eslint-disable-next-line security/detect-non-literal-fs-filename
      writeFileSync(symbols, "0000000000000000  w O .data.rel.ro.vtable\t0000000000000030 vtable\n");
      // eslint-disable-next-line security/detect-non-literal-fs-filename
      writeFileSync(relocations, [
        "RELOCATION RECORDS FOR [.data.rel.ro.vtable]:",
        "0000000000000008 R_X86_64_64 typeInfo",
        "0000000000000018 R_X86_64_64 firstSlot",
        "0000000000000020 R_X86_64_64 secondSlot",
        "",
      ].join("\n"));
      // No instruction identifies %r9 as a vtable pointer. The register call
      // must therefore visit both loaded slots, regardless of added offsets.
      // eslint-disable-next-line security/detect-non-literal-fs-filename
      writeFileSync(assembly, [
        "0000000000000000 <ProbeVtable>:",
        " 0: R_X86_64_PC32 vtable-0x4",
        "0000000000000010 <ProbeAttach>:",
        " 0: mov 0x8(%r9),%rax",
        " 4: mov 0x10(%r9),%rax",
        addedInstruction + " 10: call *%rax",
        "0000000000000020 <firstSlot>:",
        " 0: call *%rax",
        "0000000000000030 <secondSlot>:",
        " 0: call *%rax",
        "",
      ].join("\n"));
      const result = spawnSync("awk", [
        "-v", "pattern=[[:space:]]call[[:space:]]+[*]",
        "-v", "operations=ProbeAttach",
        "-v", `trace=${trace}`,
        program, symbols, relocations, assembly,
      ], { encoding: "utf8" });
      assert.equal(result.status, 0, result.stderr);
      assert.equal(result.stdout.trim(), "ProbeAttach 3 3");
      // eslint-disable-next-line security/detect-non-literal-fs-filename
      const reached = readFileSync(trace, "utf8");
      assert.match(reached, /ProbeAttach: 1 in firstSlot/);
      assert.match(reached, /ProbeAttach: 1 in secondSlot/);
    } finally {
      rmSync(directory, { recursive: true, force: true });
    }
  });
}
