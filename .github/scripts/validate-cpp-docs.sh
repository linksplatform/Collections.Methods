#!/usr/bin/env bash

# Checks the Doxygen site that build-cpp-docs.sh writes before it is uploaded
# and again after it is downloaded for publication to gh-pages/cpp.

set -euo pipefail

site=${1:?Usage: validate-cpp-docs.sh SITE_DIRECTORY}
prefix=classPlatform_1_1Collections_1_1Methods
template=_3_01TSelf_00_01TElement_01_4.html

for file in \
  index.html \
  annotated.html \
  files.html \
  "${prefix}_1_1GenericCollectionMethodsBase${template}" \
  "${prefix}_1_1Lists_1_1AbsoluteCircularDoublyLinkedListMethods${template}" \
  "${prefix}_1_1Lists_1_1RelativeOpenDoublyLinkedListMethods${template}" \
  "${prefix}_1_1Trees_1_1SizedBinaryTreeMethodsBase${template}" \
  "${prefix}_1_1Trees_1_1SizeBalancedTreeMethods${template}" \
  "${prefix}_1_1Trees_1_1RecursionlessSizeBalancedTreeMethods${template}" \
  "${prefix}_1_1Trees_1_1SizedAndThreadedAVLBalancedTreeMethods${template}"; do
  if [[ ! -s "$site/$file" ]]; then
    echo "Documentation site is missing $site/$file." >&2
    exit 1
  fi
done

if ! grep -Fq 'Platform.Collections.Methods' "$site/index.html"; then
  echo "Documentation home page does not show the README: $site/index.html." >&2
  exit 1
fi

# Every class page must show both the English and the Russian paragraphs.
page="$site/${prefix}_1_1Trees_1_1SizeBalancedTreeMethods${template}"
if ! grep -Fq 'size balanced tree' "$page" || ! grep -Fq 'сбалансированн' "$page"; then
  echo "Documentation page lacks its English or Russian description: $page." >&2
  exit 1
fi

echo "Validated the Doxygen home page and the C++ class pages."
