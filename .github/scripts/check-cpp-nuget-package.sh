#!/usr/bin/env bash
# Consume the packed C++ NuGet package the way a project does, so a package
# that packs but cannot be used fails before it is published. Adapted from
# link-foundation/cpp-ai-driven-development-pipeline-template
# (scripts/check-nuget-package.sh): push it to a local folder feed, let
# `dotnet restore` extract it through <PackageDownload> (which skips the TFM
# check that a native package fails in an SDK-style project), check the MSBuild
# targets and headers, then compile a program against the restored headers.
#
# Usage: check-cpp-nuget-package.sh <package.nupkg>
# Environment:
#   CXX        C++20 compiler for the consumer program (default: c++)
#   VERBOSE=1  or RUNNER_DEBUG=1 traces every command (off by default)
set -euo pipefail

if [ "${VERBOSE:-}" = 1 ] || [ "${RUNNER_DEBUG:-}" = 1 ]; then
  set -x
fi

package="${1:?Usage: check-cpp-nuget-package.sh <package.nupkg>}"
package="$(cd "$(dirname "$package")" && pwd)/$(basename "$package")"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

# <id>.<version>.nupkg; the version is the last three dot-separated fields.
name="$(basename "$package" .nupkg)"
version="$(printf '%s\n' "$name" | grep -oE '[0-9]+\.[0-9]+\.[0-9]+([-+].*)?$')"
id="${name%."$version"}"

# Native dependencies of the package, as "id version" lines. PackageDownload
# does not restore dependencies, so each one is downloaded from nuget.org.
dependencies="$(unzip -p "$package" "$id.nuspec" | grep -oE '<dependency id="[^"]+" version="[^"]+"' | sed -E 's/<dependency id="([^"]+)" version="([^"]+)"/\1 \2/' || true)"

mkdir -p "$work/feed" "$work/project"
dotnet nuget push "$package" --source "$work/feed"
downloads="<PackageDownload Include=\"$id\" Version=\"[$version]\" />"
while read -r dependency_id dependency_version; do
  [ -n "$dependency_id" ] || continue
  downloads+="<PackageDownload Include=\"$dependency_id\" Version=\"[$dependency_version]\" />"
done <<< "$dependencies"
cat > "$work/project/check.csproj" <<XML
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>netstandard2.0</TargetFramework><DisableImplicitNuGetFallbackFolder>true</DisableImplicitNuGetFallbackFolder><DisableImplicitFrameworkReferences>true</DisableImplicitFrameworkReferences></PropertyGroup>
  <ItemGroup>$downloads</ItemGroup>
</Project>
XML
# The package under test comes only from the local feed; its dependencies only from nuget.org.
cat > "$work/project/nuget.config" <<XML
<configuration>
  <packageSources><clear /><add key="local" value="$work/feed" /><add key="nuget.org" value="https://api.nuget.org/v3/index.json" /></packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="$id" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
dotnet restore "$work/project/check.csproj" --packages "$work/packages" -warnaserror -p:NuGetAuditMode=all

lowercase() { printf '%s' "$1" | tr '[:upper:]' '[:lower:]'; }
extracted="$work/packages/$(lowercase "$id")/$version"
include_flags=(-I "$extracted/lib/native/include")
while read -r dependency_id dependency_version; do
  [ -n "$dependency_id" ] || continue
  include_flags+=(-I "$work/packages/$(lowercase "$dependency_id")/$dependency_version/lib/native/include")
done <<< "$dependencies"
# nuget.org shows README.md, which carries the benchmark results.
if ! grep -q '<!-- benchmarks:start -->' "$extracted/README.md" 2>/dev/null; then
  echo "::error title=C++ NuGet package unusable::README.md with the benchmark results is missing"
  exit 1
fi
if [ ! -f "$extracted/build/native/$id.targets" ]; then
  echo "::error title=C++ NuGet package unusable::build/native/$id.targets is missing"
  exit 1
fi
if ! grep -q 'lib\\native\\include' "$extracted/build/native/$id.targets"; then
  echo "::error title=C++ NuGet package unusable::build/native/$id.targets does not add lib/native/include to the include path"
  exit 1
fi

# The nuspec tells users to include Platform.Collections.Methods.h only, so it
# has to pull in every header it needs from the package and its dependencies.
# The consumer builds a small size balanced tree with the restored headers.
cat > "$work/consumer.cpp" <<'CPP'
#include <cstdint>
#include <Platform.Collections.Methods.h>

using namespace Platform::Collections::Methods::Trees;

struct Tree : SizeBalancedTreeMethods<Tree, std::uint32_t>
{
    struct Node { std::uint32_t Left, Right, Size; } Nodes[8]{};
    std::uint32_t Root = 0;
    std::uint32_t* GetLeftReference(std::uint32_t node) { return &Nodes[node].Left; }
    std::uint32_t* GetRightReference(std::uint32_t node) { return &Nodes[node].Right; }
    std::uint32_t GetLeft(std::uint32_t node) { return Nodes[node].Left; }
    std::uint32_t GetRight(std::uint32_t node) { return Nodes[node].Right; }
    std::uint32_t GetSize(std::uint32_t node) { return Nodes[node].Size; }
    void SetLeft(std::uint32_t node, std::uint32_t left) { Nodes[node].Left = left; }
    void SetRight(std::uint32_t node, std::uint32_t right) { Nodes[node].Right = right; }
    void SetSize(std::uint32_t node, std::uint32_t size) { Nodes[node].Size = size; }
    bool FirstIsToTheLeftOfSecond(std::uint32_t first, std::uint32_t second) { return first < second; }
    bool FirstIsToTheRightOfSecond(std::uint32_t first, std::uint32_t second) { return first > second; }
    void ClearNode(std::uint32_t node) { Nodes[node] = {}; }
};

int main()
{
    Tree tree;
    for (std::uint32_t node = 1; node < 8; node++)
    {
        tree.Attach(&tree.Root, node);
    }
    // 1..7 attached in ascending order form the perfect tree of height 3 rooted at 4.
    return tree.Root == 4 && tree.GetSize(tree.Root) == 7 ? 0 : 1;
}
CPP
if ! "${CXX:-c++}" -std=c++20 "${include_flags[@]}" -o "$work/consumer" "$work/consumer.cpp"; then
  echo "::error title=C++ NuGet package unusable::A program that includes Platform.Collections.Methods.h from the restored package does not compile"
  exit 1
fi
if ! "$work/consumer"; then
  echo "::error title=C++ NuGet package unusable::A size balanced tree built with the restored headers has a wrong shape"
  exit 1
fi
echo "NuGet restore and use of $id $version: OK"
