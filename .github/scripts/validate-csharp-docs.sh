#!/usr/bin/env bash

set -euo pipefail

site=${1:?Usage: validate-csharp-docs.sh SITE_DIRECTORY}

for file in \
  index.html \
  api/Platform.Collections.Methods.Lists.html \
  api/Platform.Collections.Methods.Trees.html \
  api/Platform.Collections.Methods.Trees.SizeBalancedTreeMethods-1.html \
  api/Platform.Collections.Methods.Trees.RecursionlessSizeBalancedTreeMethods-1.html \
  Platform.Collections.Methods.Documentation.pdf \
  xrefmap.yml; do
  if [[ ! -s "$site/$file" ]]; then
    echo "Documentation site is missing $site/$file." >&2
    exit 1
  fi
done

if [[ $(head -c 5 "$site/Platform.Collections.Methods.Documentation.pdf") != '%PDF-' ]]; then
  echo "Documentation PDF is invalid: $site/Platform.Collections.Methods.Documentation.pdf." >&2
  exit 1
fi

if ! grep -Fq 'Platform.Collections.Methods.Documentation.pdf' "$site/index.html"; then
  echo "Documentation home page is missing its PDF link: $site/index.html." >&2
  exit 1
fi

echo "Validated DocFX home page, API pages, documentation PDF, and cross-reference map."
