#!/usr/bin/env bash
# Cross-checks the slot resolution of cpp/check-dispatch.sh.
#
# The checker resolves the slot of a virtual call through a register from the
# instructions that use a register holding a vtable pointer, and falls back to
# every slot its function loads or adds only when none is found. This script
# runs a "wide" copy of the checker that applies the fallback to every function
# (every loaded slot, every added offset and every constant counts), lists the
# functions that each dynamic operation reaches in both modes, and prints the
# difference. The precise mode is correct when it reaches nothing that the wide
# mode misses; the script fails otherwise. Every function that only the wide
# mode reaches has to be checked against the source by hand. g++.txt and
# clang++.txt next to this script list them for g++ 13.3 and clang 21: virtual
# destructors and members that the operation never calls, such as AttachCore,
# BeforeAttach and PrintNode from a detach, DetachCore from an attach, the
# attach-only helpers of the recursionless tree from a detach, GetLast from the
# Detach of an open list and GetPrevious (which only the AVL tree calls) from
# the Detach of the size balanced tree.
#
# Usage: experiments/check-dispatch-wide/compare.sh [build directory]
# Environment: CXX and the other variables of cpp/check-dispatch.sh.
set -euo pipefail

root="$(cd "$(dirname "$0")/../.." && pwd)"
build_dir="${1:-build}"
wide="$root/cpp/.check-dispatch-wide.sh"
work="$(mktemp -d)"
trap 'rm -rf "$work" "$wide"' EXIT

# The three places that restrict the candidates to vtable registers and to
# functions whose register calls the call instructions did not resolve.
sed -e 's/if (pair\[1\] in holds) called/if (1) called/' \
    -e 's/if (registers\[c\] in holds) for/if (1) for/' \
    -e 's/if (current in unresolved) {/if (1) {/' \
    "$root/cpp/check-dispatch.sh" > "$wide"
if [ "$(diff "$root/cpp/check-dispatch.sh" "$wide" | grep -c '^>')" != 3 ]; then
  echo "The wide copy does not change the three rules; update the patterns." >&2
  exit 1
fi

# The "<operation>: <function>" lines of the dynamic operations. VERBOSE lists
# them and also traces every command to stderr, which is dropped.
list() {
  VERBOSE=1 bash "$1" "$build_dir" > "$work/out" 2> "$work/err" || {
    cat "$work/out" "$work/err" >&2
    return 1
  }
  awk '/^Functions reached by the dynamic operations:/ { on = 1; next } on && /: [0-9]+ in / { sub(/: [0-9]+ in /, ": "); print }' \
    "$work/out" | sort -u
}

list "$root/cpp/check-dispatch.sh" > "$work/precise"
list "$wide" > "$work/wide"
echo "Reached by the dynamic operations: $(wc -l < "$work/precise") precise, $(wc -l < "$work/wide") wide."
echo "Reached only in the wide mode (check each against the source):"
comm -13 "$work/precise" "$work/wide" | sed 's/^/  /'
comm -23 "$work/precise" "$work/wide" > "$work/missing"
if [ -s "$work/missing" ]; then
  echo "Reached only in the precise mode, which the wide mode must include:" >&2
  sed 's/^/  /' "$work/missing" >&2
  exit 1
fi
