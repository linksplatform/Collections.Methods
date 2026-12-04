#!/usr/bin/env bash
# Checks that the concurrent stress tests detect broken synchronization in PartiallyLockFreeSizeBalancedTreeMethods.
# Every mutation removes one synchronization mechanism from a temporary copy of the repository,
# a mutation is "killed" when the stress tests fail. Usage: experiments/mutation-check/run.sh
set -u
export DOTNET_ROLL_FORWARD=Major DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
REPO="$(cd "$(dirname "$0")/../.." && pwd)"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
FILE=csharp/Platform.Collections.Methods/Trees/PartiallyLockFreeSizeBalancedTreeMethods.cs
FILTER="FullyQualifiedName~PartiallyLockFreeSizeBalancedTreeTests.Concurrent"

declare -a NAMES=(
  "baseline (no mutation)"
  "plain write instead of compare-and-swap when publishing a node"
  "non-atomic reservation of pending slots"
  "balancing does not wait for in-flight attaches and reads"
  "attaches and reads do not wait for balancing"
  "attached node is not recorded for balancing"
)
declare -a SCRIPTS=(
  ''
  's/if (AtomicElement<TElement>.CompareExchange(ref slot, node, TElement.Zero) == TElement.Zero)/if (Volatile.Read(ref _exclusive) >= 0) { Thread.SpinWait(20); slot = node; }\n                    if (true)/'
  's/var original = Interlocked.CompareExchange(ref _pendingNodesCount, count + 1, count);/var original = count; Thread.SpinWait(20); _pendingNodesCount = count + 1;/'
  's/while (Volatile.Read(ref _readers\[i\].Value) != 0)/while (false)/'
  's/if (Volatile.Read(ref _exclusive) == 0 \&\& /if (/'
  's/_pendingNodes\[pendingSlot\] = node;//'
)

for i in "${!NAMES[@]}"; do
  rm -rf "$WORK/repo"; mkdir -p "$WORK/repo"
  cp -r "$REPO/csharp" "$WORK/repo/"
  rm -rf "$WORK"/repo/csharp/*/bin "$WORK"/repo/csharp/*/obj
  if [ -n "${SCRIPTS[$i]}" ]; then
    before="$(md5sum "$WORK/repo/$FILE")"
    sed -i "${SCRIPTS[$i]}" "$WORK/repo/$FILE"
    [ "$before" = "$(md5sum "$WORK/repo/$FILE")" ] && { echo "MUTATION NOT APPLIED: ${NAMES[$i]}"; continue; }
  fi
  (cd "$WORK/repo/csharp" && dotnet test -c Release -f net8 Platform.Collections.Methods.Tests --filter "$FILTER" > "$WORK/log.txt" 2>&1)
  summary="$(grep -E 'Passed!|Failed!| error ' "$WORK/log.txt" | head -1)"
  echo "${NAMES[$i]}: $summary"
done
