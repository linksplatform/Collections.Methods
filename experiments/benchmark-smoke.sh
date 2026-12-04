#!/usr/bin/env bash
set -euo pipefail

# Exercise dependency binding and the statistical API with bounded dry runs.
# A successful build alone did not catch incompatible Perfolizer/Pragmastat.
repository_root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
dotnet run --no-build --configuration Release \
  --project "$repository_root/csharp/Platform.Collections.Methods.Benchmarks" \
  -- --filter '*StorageBenchmarks*' --job Dry --inProcess \
  --artifacts "${RUNNER_TEMP:-/tmp}/collections-benchmark-smoke"
