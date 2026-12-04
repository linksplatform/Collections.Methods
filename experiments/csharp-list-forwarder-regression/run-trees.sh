#!/usr/bin/env bash
# Runs the TreeBenchmarks of a worktree of main and of this repository in process
# on a .NET 8 runtime (the runtime of the Benchmarks workflow), one benchmark
# method per process so that the PGO profiles of one tree do not mix with another:
#   bash experiments/csharp-list-forwarder-regression/run-trees.sh <main worktree> <dotnet 8 root> [filter]
set -euo pipefail
main_tree=$1
dotnet8_root=$2
group=${3:-TreeBenchmarks}
repo=$(cd "$(dirname "$0")/../.." && pwd)
for tree in "$main_tree" "$repo"; do
  DOTNET_ROLL_FORWARD=Major dotnet build "$tree/csharp/Platform.Collections.Methods.Benchmarks" -c Release > /dev/null
done
for method in SizeBalancedTree RecursionlessSizeBalancedTree SizedAndThreadedAVLBalancedTree; do
  for tree in "$main_tree" "$repo"; do
    name="main"
    [ "$tree" = "$repo" ] && name="head"
    work=$(mktemp -d)
    (cd "$work" && DOTNET_ROOT=$dotnet8_root "$dotnet8_root/dotnet" \
      "$tree/csharp/Platform.Collections.Methods.Benchmarks/bin/Release/net8/Platform.Collections.Methods.Benchmarks.dll" \
      --filter "*.$group.$method" --inProcess --job short > run.log 2>&1) || { cat "$work/run.log"; exit 1; }
    grep -E '^\| [A-Za-z]+ +\| +[0-9]' "$work/run.log" | sed "s/^/$name /"
    rm -rf "$work"
  done
done
