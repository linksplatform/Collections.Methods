#!/usr/bin/env bash

set -euo pipefail

repository_root=$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)
solution="$repository_root/csharp/Platform.Collections.Methods.sln"
test_project="$repository_root/csharp/Platform.Collections.Methods.Tests/Platform.Collections.Methods.Tests.csproj"
package_project="$repository_root/csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj"
package_output=$(mktemp -d)

cleanup() {
  rm -rf "$package_output"
}
trap cleanup EXIT

dotnet restore "$solution" --nologo -warnaserror -p:NuGetAuditMode=all
dotnet build "$solution" --configuration Release --no-restore --no-incremental --nologo -warnaserror
dotnet build "$repository_root/experiments/sonar" --configuration Release --nologo -warnaserror
for project in "$repository_root"/experiments/csharp-*/*.csproj; do
  dotnet build "$project" --configuration Release --nologo -warnaserror
done
for framework in net10.0 net11.0; do
  dotnet test --project "$test_project" --configuration Release --framework "$framework" --no-build --timeout 10m
done
"$repository_root/experiments/benchmark-smoke.sh"
dotnet pack "$package_project" --configuration Release --no-build --no-restore \
  --output "$package_output" --nologo -warnaserror

mapfile -t packages < <(find "$package_output" -maxdepth 1 -type f -name '*.nupkg' -print)
mapfile -t symbol_packages < <(find "$package_output" -maxdepth 1 -type f -name '*.snupkg' -print)

if [[ ${#packages[@]} -ne 1 ]]; then
  echo "Expected one .nupkg, found ${#packages[@]}." >&2
  exit 1
fi

if [[ ${#symbol_packages[@]} -ne 0 ]]; then
  echo "Expected embedded symbols instead of a separate .snupkg." >&2
  exit 1
fi

package_contents=$(unzip -Z1 "${packages[0]}")
for expected_file in README.md icon.png lib/net10.0/Platform.Collections.Methods.dll lib/net10.0/Platform.Collections.Methods.xml lib/net11.0/Platform.Collections.Methods.dll lib/net11.0/Platform.Collections.Methods.xml; do
  if ! grep -Fxq "$expected_file" <<< "$package_contents"; then
    echo "${packages[0]} is missing $expected_file." >&2
    exit 1
  fi
done

# nuget.org shows README.md, which carries the benchmark results.
if ! unzip -p "${packages[0]}" README.md | grep '<!-- benchmarks:start -->' > /dev/null; then
  echo "${packages[0]} has no benchmark results in README.md." >&2
  exit 1
fi

version=$(dotnet msbuild "$package_project" -nologo -getProperty:PackageVersion)
for framework in net10.0 net11.0; do
  CONSUMER_FRAMEWORK="$framework" "$repository_root/.github/scripts/check-csharp-nuget-consumer.sh" "$version" "${packages[0]}"
done

echo "Validated ${packages[0]} with embedded symbols."

if [ -n "${1:-}" ]; then
  mkdir -p -- "$1"
  cp -- "${packages[0]}" "$1/"
fi
