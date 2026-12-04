#!/usr/bin/env bash
# Builds this experiment against the library of a worktree of main and of this
# repository, then times every list and tree (or the kinds given after the
# repeats) on both, one structure per process, alternating the trees. Needs a
# .NET 8 runtime, the runtime of the Benchmarks workflow:
#   bash experiments/csharp-list-forwarder-regression/run.sh <main worktree> <dotnet 8 root> [N] [repeats] [kind ...]
set -euo pipefail
main_tree=$1
dotnet8_root=$2
n=${3:-1000}
repeats=${4:-3}
shift $(( $# < 4 ? $# : 4 ))
kinds=("$@")
[ ${#kinds[@]} -gt 0 ] || kinds=(circular open relative-circular relative-open sbt recursionless avl)
here=$(cd "$(dirname "$0")" && pwd)
out=$(mktemp -d)
DOTNET_ROLL_FORWARD=Major dotnet build "$here" -c Release -p:LibraryRoot="$main_tree" -o "$out/main" > "$out/build-main.log"
DOTNET_ROLL_FORWARD=Major dotnet build "$here" -c Release -o "$out/head" > "$out/build-head.log"
for kind in "${kinds[@]}"; do
  for _ in $(seq "$repeats"); do
    for tree in main head; do
      printf '%-5s ' "$tree"
      DOTNET_ROOT=$dotnet8_root "$dotnet8_root/dotnet" "$out/$tree/csharp-list-forwarder-regression.dll" "$kind" "$n" 21
    done
  done
done
rm -rf "$out"
