#!/usr/bin/env bash
# Proves in the compiled code that the static (CRTP) trees and lists make no
# virtual calls, and shows how many the dynamic versions of the same code make.
#
# Platform.Collections.Methods.Dispatch/DispatchProbe.cpp exports one function
# per tree and list operation. The script compiles it twice with the same
# optimization, once on the static and once on the dynamic methods, then counts
# in the disassembly the indirect calls and jumps (x86-64 "call *"/"jmp *",
# AArch64 "blr"/"br") that each operation reaches. It fails unless no static
# operation reaches any and every dynamic operation reaches some, so the check
# cannot pass by accident when the probe stops exercising virtual calls.
#
# An operation reaches the functions that it calls directly and, through its
# virtual calls, the functions in the called slots of the virtual tables of its
# structure. The probe's "<Structure>Vtable" function constructs the structure,
# which makes the compiler emit those tables, and the relocations of each table
# name the function in every slot. Without the tables clang leaves the bodies of
# the virtual AttachCore and DetachCore out of the object file, and the count of
# a dynamic tree operation would stop at its first virtual call.
#
# The slot of a virtual call comes from the call itself ("call *0xa8(%rax)";
# "call *0x10(%rax,%rcx,8)" chooses one of two neighboring slots by a bool)
# or, for a call through a register ("call *%rdx", "call *(%rcx)",
# "call *(%rax,%r8,1)", "blr x8"), from what its function does with a register
# that holds a vtable pointer: it loads a slot ("mov 0xa8(%rax),%rdx",
# "ldr x8, [x8, #168]"), adds an offset to it ("add $0x20,%rcx",
# "sub $0xffffffffffffff80,%rcx", "add %r15,%rcx" after "mov $0x88,%r15d") or
# indexes it with an offset chosen from constants. The rules ignore the order
# of the instructions, so a count may include a slot too many (the reached
# functions may list a destructor) but never misses one; a register call
# without any such slot falls back to every slot that its function loads and
# prints a warning. experiments/check-dispatch-wide compares the result with
# that fallback applied to every function.
#
# Usage: cpp/check-dispatch.sh [build directory with the fetched dependencies]
# Environment:
#   CXX                          compiler (default: c++)
#   OPTIMIZATION                 optimization flags (default: -O2)
#   PLATFORM_INTERFACES_INCLUDE  directory of Platform.Interfaces.h (default:
#                                the copy that CMake fetched into the build directory)
#   GITHUB_STEP_SUMMARY          the report is appended to it when it is set
#   VERBOSE=1                    or RUNNER_DEBUG=1 traces every command and lists the
#                                functions that each operation reaches (off by default)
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
  # -r shows the relocations, which name the functions that an object file
  # calls, and the functions in the slots of its virtual tables; -t shows where
  # each virtual table starts and how long it is.
  objdump -dr --no-show-raw-insn "$work/$dispatch.o" > "$work/$dispatch.asm"
  objdump -t "$work/$dispatch.o" > "$work/$dispatch.symbols"
  objdump -r "$work/$dispatch.o" > "$work/$dispatch.relocations"
  { grep -cE "$indirect_pattern" "$work/$dispatch.asm" || true; } > "$work/$dispatch.indirect"
  # For every operation: the functions it reaches through direct calls, tail
  # jumps and virtual calls, and the indirect calls and jumps in all of them.
  awk -v pattern="$indirect_pattern" -v operations="$operations" -v trace="$work/$dispatch.functions" '
    function number(text,    digits, value, i) {
      # Hexadecimal with 0x, decimal otherwise; mawk has no strtonum.
      if (text !~ /^0x/) return text + 0
      digits = substr(tolower(text), 3); value = 0
      for (i = 1; i <= length(digits); i++) value = value * 16 + index("0123456789abcdef", substr(digits, i, 1)) - 1
      return value
    }
    function negated(digits,    value, i) {
      # The 16 hexadecimal digits of a negative 64-bit number, negated.
      value = 0
      for (i = 1; i <= length(digits); i++) value = value * 16 + 16 - index("0123456789abcdef", substr(digits, i, 1))
      return value + 1
    }
    FNR == 1 { file++ }
    # objdump -t: "VALUE FLAGS SECTION<TAB>SIZE NAME"; O marks data objects.
    file == 1 && /\t/ {
      split($0, halves, "\t"); left = halves[1]
      if (left !~ /[[:space:]]O[[:space:]]/) next
      fields = split(left, parts, /[[:space:]]+/); section = parts[fields]
      split(halves[2], right, /[[:space:]]+/)
      objects[section] = objects[section] " " right[2]; start[right[2]] = number("0x" parts[1]); size[right[2]] = number("0x" right[1])
      next
    }
    file == 1 { next }
    # objdump -r: the relocations of every section, which put a function into
    # each slot of a virtual table.
    file == 2 && /^RELOCATION RECORDS FOR \[/ { section = $0; sub(/^RELOCATION RECORDS FOR \[/, "", section); sub(/\]:$/, "", section); next }
    file == 2 && /^[0-9a-f]+[[:space:]]/ {
      offset = number("0x" $1); target = $3; sub(/[+-]0x[0-9a-f]+$/, "", target)
      n = split(objects[section], names, " ")
      for (i = 1; i <= n; i++) if (offset >= start[names[i]] && offset < start[names[i]] + size[names[i]]) entry[names[i], offset - start[names[i]]] = target
      next
    }
    file == 2 { next }
    # objdump -dr: the functions, their indirect calls with the slots they call,
    # and the relocations of their direct calls and references.
    /^[0-9a-f]+ <.*>:$/ { name = $2; gsub(/^<|>:$/, "", name); defined[name] = 1; own[name] += 0; next }
    # A register that holds a vtable pointer: the target of a 64-bit load
    # without an offset, "mov (%rdi),%rax", "mov 0x0(%r13),%rax" or "ldr x8, [x0]",
    # or with a negative one from a pointer to a base class, "mov -0x8(%rdi),%rax".
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+mov[q]?[[:space:]]+(0x0|-0x[0-9a-f]+)?\(%r([a-z]+|[0-9]+)\),%r([a-z]+|[0-9]+)$/ {
      register = $NF; sub(/^.*,/, "", register); vtables[name] = vtables[name] " " register; next
    }
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+ldr[[:space:]]+x[0-9]+, \[x[0-9]+\]$/ {
      register = $(NF - 1); sub(/,$/, "", register); vtables[name] = vtables[name] " " register; next
    }
    # A slot that a function loads from a register, "mov 0xa8(%rax),%rdx" or
    # "ldr x8, [x8, #168]", or whose address it computes from a register,
    # "add $0x20,%rcx" before "call *(%rcx)"; it counts when the register holds
    # a vtable pointer anywhere in the function.
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+mov[q]?[[:space:]]+0x[0-9a-f]+\(%r([a-z]+|[0-9]+)\),%r([a-z]+|[0-9]+)$/ {
      slot = $NF; register = slot; sub(/\(.*$/, "", slot); sub(/^[^(]*\(/, "", register); sub(/\).*$/, "", register)
      loaded[name] = loaded[name] " " register ":" number(slot); next
    }
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+ldr[[:space:]]+x[0-9]+, \[x[0-9]+, #[0-9]+\]$/ {
      slot = $NF; sub(/^#/, "", slot); sub(/\]$/, "", slot); register = $(NF - 1); sub(/^\[/, "", register); sub(/,$/, "", register)
      loaded[name] = loaded[name] " " register ":" (slot + 0); next
    }
    # A constant that a function moves into a register, the offset of a slot
    # for a call such as "call *(%rax,%r8,1)".
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+mov[lq]?[[:space:]]+[$]0x[0-9a-f]+,%[a-z0-9]+$/ {
      constant = $NF; sub(/^[$]/, "", constant); sub(/,.*$/, "", constant); constants[name] = constants[name] " " number(constant); next
    }
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+add[q]?[[:space:]]+[$]0x[0-9a-f]+,%r([a-z]+|[0-9]+)$/ {
      slot = $NF; register = slot; sub(/^[$]/, "", slot); sub(/,.*$/, "", slot); sub(/^.*,/, "", register)
      loaded[name] = loaded[name] " " register ":" number(slot); next
    }
    # "sub $0xffffffffffffff80,%rcx" adds 0x80 with a shorter encoding.
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+sub[q]?[[:space:]]+[$]0xf{8}[0-9a-f]{8},%r([a-z]+|[0-9]+)$/ {
      slot = $NF; register = slot; sub(/^[$]0x/, "", slot); sub(/,.*$/, "", slot); sub(/^.*,/, "", register)
      loaded[name] = loaded[name] " " register ":" negated(slot); next
    }
    # "add %r15,%rcx" adds an offset that the function chose from its constants
    # ("mov $0x88,%r15d") to a register.
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+add[q]?[[:space:]]+%r([a-z]+|[0-9]+),%r([a-z]+|[0-9]+)$/ {
      register = $NF; sub(/^.*,/, "", register); added[name] = added[name] " " register; next
    }
    /^[[:space:]]+[0-9a-f]+:[[:space:]]+add[[:space:]]+x[0-9]+, x[0-9]+, #[0-9]+$/ {
      slot = $NF; sub(/^#/, "", slot); register = $(NF - 1); sub(/,$/, "", register)
      loaded[name] = loaded[name] " " register ":" (slot + 0); next
    }
    $0 ~ pattern {
      own[name]++; operand = $NF
      # "call *0xa8(%rax)" names its slot; "call *(%rcx)" calls a slot whose
      # address the function computed, so it counts as a call through a register.
      if (operand ~ /^[*]0x[0-9a-f]+\(%[a-z0-9]+\)$/) { slot = operand; sub(/^[*]/, "", slot); sub(/\(.*$/, "", slot); slots[name] = slots[name] " " number(slot) }
      # "call *0x10(%rax,%rcx,8)" calls one of two neighboring slots chosen by a
      # bool, as Rotate(..., bool) chooses between GetLeft and GetRight.
      else if (operand ~ /^[*](0x[0-9a-f]+)?\(%[a-z0-9]+,%[a-z0-9]+,8\)$/) {
        slot = operand; sub(/^[*]/, "", slot); sub(/\(.*$/, "", slot)
        slot = (slot == "") ? 0 : number(slot); slots[name] = slots[name] " " slot " " (slot + 8)
      }
      # "call *(%rax,%r8,1)" calls the slot at an offset that the function
      # chose from constants: "mov $0x38,%ecx", "mov $0x50,%r8d", "cmove %rcx,%r8".
      else if (operand ~ /^[*](0x[0-9a-f]+)?\(%[a-z0-9]+,%[a-z0-9]+,1\)$/) {
        slot = operand; sub(/^[*]/, "", slot); sub(/\(.*$/, "", slot)
        chosen[name] = chosen[name] " " ((slot == "") ? 0 : number(slot))
      }
      else unresolved[name] = 1
      next
    }
    /^[[:space:]]+[0-9a-f]+: R_/ { target = $3; sub(/[+-]0x[0-9a-f]+$/, "", target); calls[name] = calls[name] " " target }
    END {
      count = split(operations, roots, " ")
      for (r = 1; r <= count; r++) {
        root = roots[r]
        prefix = ""
        if (!(root in defined) && (("_" root) in defined)) { root = "_" root; prefix = "_" }  # macOS prefixes C symbols.
        # The virtual tables of the structure: those that its constructor reaches.
        structure = roots[r]; sub(/(AttachAsLast|Attach|Detach|Contains)$/, "", structure)
        delete seen; delete tables; queue[1] = prefix structure "Vtable"; head = 1; tail = 1; seen[queue[1]] = 1
        while (head <= tail) {
          current = queue[head++]
          if ((current, 8) in entry || (current, 16) in entry) { tables[current] = 1; continue }
          if (!(current in defined)) continue
          n = split(calls[current], targets, " ")
          for (t = 1; t <= n; t++) if (!(targets[t] in seen)) { seen[targets[t]] = 1; queue[++tail] = targets[t] }
        }
        delete seen; queue[1] = root; head = 1; tail = 1; seen[root] = 1; functions = 0; indirect = 0
        while (head <= tail) {
          current = queue[head++]
          if (!(current in defined)) continue
          functions++; indirect += own[current]
          print roots[r] ": " own[current] " in " current > trace
          n = split(calls[current], targets, " ")
          # The vtable pointer points past the offset to the top and the type information.
          # A call through a register ("call *%rdx", "blr x8") calls one of the
          # slots that its function loads: gcc loads a slot, compares it with the
          # function that it expects there and calls that one directly or, if it
          # differs, calls the loaded one through the register.
          m = split(slots[current], called, " ")
          k = split(chosen[current], bases, " "); l = split(constants[current], offsets, " ")
          # "mov $0x0,%ecx" clears a register rather than choosing slot 0, the
          # destructor, which no operation calls.
          for (c = 1; c <= k; c++) for (o = 1; o <= l; o++) if (offsets[o] > 0 && offsets[o] % 8 == 0) called[++m] = bases[c] + offsets[o]
          if (current in unresolved) {
            delete holds; k = split(vtables[current], registers, " ")
            for (c = 1; c <= k; c++) holds[registers[c]] = 1
            loadedCount = split(loaded[current], candidates, " ")
            found = m
            for (c = 1; c <= loadedCount; c++) { split(candidates[c], pair, ":"); if (pair[1] in holds) called[++m] = pair[2] }
            k = split(added[current], registers, " ")
            for (c = 1; c <= k; c++) if (registers[c] in holds) for (o = 1; o <= l; o++) if (offsets[o] > 0 && offsets[o] % 8 == 0) called[++m] = offsets[o]
            # Without a slot loaded from a vtable pointer, any loaded slot.
            if (m == found) for (c = 1; c <= loadedCount; c++) { split(candidates[c], pair, ":"); called[++m] = pair[2] }
            if (m == found) print "warning: no slot found for the calls through a register in " current > "/dev/stderr"
          }
          for (v in tables) for (c = 1; c <= m; c++) if ((v, called[c] + 16) in entry) targets[++n] = entry[v, called[c] + 16]
          for (t = 1; t <= n; t++) if (!(targets[t] in seen)) { seen[targets[t]] = 1; queue[++tail] = targets[t] }
        }
        print roots[r], (root in defined) ? indirect : "?", functions
      }
    }' "$work/$dispatch.symbols" "$work/$dispatch.relocations" "$work/$dispatch.asm" > "$work/$dispatch.reached"
done

report="$work/report.md"
{
  echo "### Virtual calls in the compiled trees and lists"
  echo
  echo "\`$("$cxx" --version | head -n 1)\`, \`$optimization\`. Indirect call and jump instructions (virtual call sites) in the code of each exported operation and of every function that it reaches through direct calls and, through its virtual calls, in the called slots of the virtual tables of its structure."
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
if [ "${VERBOSE:-}" = 1 ] || [ "${RUNNER_DEBUG:-}" = 1 ]; then
  # The functions that each operation reaches, with their indirect calls.
  for dispatch in static dynamic; do
    echo "Functions reached by the $dispatch operations:"
    if command -v c++filt > /dev/null; then c++filt < "$work/$dispatch.functions"; else cat "$work/$dispatch.functions"; fi
  done
fi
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
