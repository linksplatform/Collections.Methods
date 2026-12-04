#!/usr/bin/env bash
# Runs MaximumThresholdSortedAttachesFitIntoSmallStackTest alone, so the first balancing
# is the 8192 deep recursion of MaintainPaths on a thread with a 1 MB stack.
# Without [MethodImpl(MethodImplOptions.AggressiveOptimization)] on MaintainPaths the
# recursion runs in tier 0 code and the test host crashes with a stack overflow, while
# with DOTNET_TieredCompilation=0 (or with the attribute) the test passes.
# In the full suite other tests make the JIT optimize MaintainPaths first, which hid this.
set -eu
cd "$(dirname "$0")/../../csharp" || exit
filter="FullyQualifiedName~MaximumThresholdSortedAttachesFitIntoSmallStackTest"
for tiered in 1 0; do
  if DOTNET_TieredCompilation=$tiered dotnet test Platform.Collections.Methods.Tests \
      --configuration Release --framework net8 --nologo --filter "$filter" > /dev/null 2>&1; then
    echo "TieredCompilation=$tiered: passed"
  else
    echo "TieredCompilation=$tiered: failed"
  fi
done
