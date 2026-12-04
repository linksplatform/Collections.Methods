#!/usr/bin/env bash
# Proves in the compiled code that the static (CRTP) trees and lists make no
# virtual calls, and shows how many the dynamic versions of the same code make.
#
# Platform.Collections.Methods.Dispatch/DispatchProbe.cpp exports one function
# per tree and list operation. The script compiles it twice with the same
# optimization, once on the static and once on the dynamic methods, then counts
# in the disassembly the indirect calls and jumps (x86-64 "call *"/"jmp *",
# AArch64 "blr"/"br") that each operation reaches through direct calls. It fails
# unless no static operation reaches any and every dynamic operation reaches
# some, so the check cannot pass by accident when the probe stops exercising
# virtual calls.
#
# Usage: cpp/check-dispatch.sh [build directory with the fetched dependencies]
# Environment:
#   CXX                          compiler (default: c++)
#   OPTIMIZATION                 optimization flags (default: -O2)
#   PLATFORM_INTERFACES_INCLUDE  directory of Platform.Interfaces.h (default:
#                                the copy that CMake fetched into the build directory)
#   GITHUB_STEP_SUMMARY          the report is appended to it when it is set
#   VERBOSE=1                    or RUNNER_DEBUG=1 traces every command (off by default)
set -euo pipefail

if [ "${VERBOSE:-}" = 1 ] || [ "${RUNNER_DEBUG:-}" = 1 ]; then
  set -x
fi

cd "$(dirname "$0")"
build_dir="${1:-build}"
cxx="${CXX:-c++}"
optimization="${OPTIMIZATION:--O2}"
include="${PLATFORM_INTERFACES_INCLUDE:-$build_dir/_deps/platforminterfaces-src/cpp/Platform.Interfaces}"
if [ ! -f "$include/Polymorph.h" ]; then
  echo "::error::Platform.Interfaces headers are not found in $include; build the tests first or set PLATFORM_INTERFACES_INCLUDE." >&2
  exit 1
fi

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
indirect_pattern='[[:space:]](callq?|jmpq?)[[:space:]]+[*]|[[:space:]]bl?r[[:space:]]+x[0-9]+'

operations="$(grep -oE '^ +(void|bool) [A-Za-z]+\(' Platform.Collections.Methods.Dispatch/DispatchProbe.cpp | sed -E 's/^ +(void|bool) //; s/\($//' | tr '\n' ' ')"

for dispatch in static dynamic; do
  if [ "$dispatch" = dynamic ]; then dynamic=1; else dynamic=0; fi
  # shellcheck disable=SC2086 # OPTIMIZATION is a list of flags.
  "$cxx" -std=c++20 $optimization -c -DDISPATCH_DYNAMIC="$dynamic" \
    -I Platform.Collections.Methods -I "$include" \
    Platform.Collections.Methods.Dispatch/DispatchProbe.cpp -o "$work/$dispatch.o"
  # -r shows the relocations, which name the functions that an object file calls.
  objdump -dr --no-show-raw-insn "$work/$dispatch.o" > "$work/$dispatch.asm"
  { grep -cE "$indirect_pattern" "$work/$dispatch.asm" || true; } > "$work/$dispatch.indirect"
  # For every operation: the functions it reaches through direct calls and
  # tail jumps, and the indirect calls and jumps in all of them.
  awk -v pattern="$indirect_pattern" -v operations="$operations" '
    /^[0-9a-f]+ <.*>:$/ { name = $2; gsub(/^<|>:$/, "", name); defined[name] = 1; own[name] += 0; next }
    $0 ~ pattern { own[name]++; next }
    /^[[:space:]]+[0-9a-f]+: R_/ { target = $3; sub(/[+-]0x[0-9a-f]+$/, "", target); calls[name] = calls[name] " " target }
    END {
      count = split(operations, roots, " ")
      for (r = 1; r <= count; r++) {
        root = roots[r]
        if (!(root in defined) && (("_" root) in defined)) root = "_" root  # macOS prefixes C symbols.
        delete seen; queue[1] = root; head = 1; tail = 1; seen[root] = 1; functions = 0; indirect = 0
        while (head <= tail) {
          current = queue[head++]
          if (!(current in defined)) continue
          functions++; indirect += own[current]
          n = split(calls[current], targets, " ")
          for (t = 1; t <= n; t++) if (!(targets[t] in seen)) { seen[targets[t]] = 1; queue[++tail] = targets[t] }
        }
        print roots[r], (root in defined) ? indirect : "?", functions
      }
    }' "$work/$dispatch.asm" > "$work/$dispatch.reached"
done

report="$work/report.md"
{
  echo "### Virtual calls in the compiled trees and lists"
  echo
  echo "\`$("$cxx" --version | head -n 1)\`, \`$optimization\`. Indirect call and jump instructions (virtual call sites) in the code of each exported operation and of every function that it reaches through direct calls."
  echo
  echo "| Operation | Static (CRTP) | Dynamic (virtual) |"
  echo "| --- | ---: | ---: |"
  for operation in $operations; do
    static="$(awk -v name="$operation" '$1 == name { print $2 " in " $3 ($3 == 1 ? " function" : " functions") }' "$work/static.reached")"
    dynamic="$(awk -v name="$operation" '$1 == name { print $2 " in " $3 ($3 == 1 ? " function" : " functions") }' "$work/dynamic.reached")"
    echo "| $operation | $static | $dynamic |"
  done
  echo "| **Whole object file** | **$(cat "$work/static.indirect")** | **$(cat "$work/dynamic.indirect")** |"
} > "$report"

cat "$report"
if [ -n "${GITHUB_STEP_SUMMARY:-}" ]; then
  cat "$report" >> "$GITHUB_STEP_SUMMARY"
fi

# Every operation of the static build must reach no indirect call, and every
# operation of the dynamic build must reach one, or the probe compares nothing.
failed=0
for operation in $operations; do
  static="$(awk -v name="$operation" '$1 == name { print $2 }' "$work/static.reached")"
  dynamic="$(awk -v name="$operation" '$1 == name { print $2 }' "$work/dynamic.reached")"
  if [ "$static" != 0 ]; then
    echo "::error::The static (CRTP) $operation compiled to ${static} indirect calls; it must make none." >&2
    failed=1
  fi
  if [ "$dynamic" = 0 ] || [ "$dynamic" = "?" ]; then
    echo "::error::The dynamic $operation compiled without virtual calls, so the probe no longer compares static and dynamic dispatch." >&2
    failed=1
  fi
done
if [ "$(cat "$work/static.indirect")" != 0 ]; then
  echo "::error::The static (CRTP) object file has indirect calls." >&2
  failed=1
fi
if [ "$failed" = 0 ]; then
  echo "The static (CRTP) trees and lists make no virtual calls; their dynamic versions make $(cat "$work/dynamic.indirect")."
fi
exit "$failed"
