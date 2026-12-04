#!/usr/bin/env bash

set -euo pipefail

version="${1:?Usage: check-csharp-nuget-consumer.sh <version> [local package]}"
local_package="${2:-}"
repository_root=$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

cp "$repository_root/examples/NuGetConsumer/"{NuGetConsumer.csproj,CollectionMethods.cs} "$work"
if [[ -n "$local_package" ]]; then
  mkdir "$work/feed"
  cp "$local_package" "$work/feed/"
fi
cd "$work"

sources=(--source https://api.nuget.org/v3/index.json)
if [[ -n "$local_package" ]]; then
  cat > NuGet.Config <<'XML'
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="feed" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local">
      <package pattern="Platform.Collections.Methods" />
    </packageSource>
    <packageSource key="nuget.org">
      <package pattern="*" />
    </packageSource>
  </packageSourceMapping>
</configuration>
XML
  sources=(--configfile NuGet.Config)
fi

properties=(-p:CollectionsMethodsVersion="$version" -p:TargetFramework="${CONSUMER_FRAMEWORK:-net10.0}")
dotnet restore NuGetConsumer.csproj --nologo --packages "$work/packages" \
  -warnaserror -p:NuGetAuditMode=all -p:RestoreNoCache=true -p:RestoreNoHttpCache=true "${sources[@]}" "${properties[@]}"
dotnet build NuGetConsumer.csproj --nologo --no-restore --configuration Release -warnaserror "${properties[@]}"
