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

# Every parameter and return value description must show the English line and
# then the Russian line. Without doxygen-para-filter.mjs Doxygen joins the two
# paragraphs without a space and moves the Russian return description out of
# the Returns section.
shopt -s nullglob
pages=("$site"/class*.html)
# shellcheck disable=SC2016 # The single-quoted program is Perl, not shell.
perl -CSD -0777 -ne '
  my @descriptions = (
    /<td class="paramname">[^<]*<\/td><td>(.*?)<\/td>/gs,
    /<dl class="section return"><dt>Returns<\/dt><dd>(.*?)<\/dd>/gs,
  );
  for my $description (@descriptions) {
    next if $description =~ /\S.*?<br\b[^>]*>.*?\p{Cyrillic}/s;
    (my $text = $description) =~ s/\s+/ /g;
    print STDERR "Documentation description in $ARGV does not show an English and then a Russian line: $text\n";
    $failed = 1;
  }
  $count += @descriptions;
  END {
    if (!$failed && !$count) {
      print STDERR "Documentation class pages show no parameter or return value descriptions.\n";
      $failed = 1;
    }
    exit($failed ? 1 : 0);
  }
' "${pages[@]}" /dev/null

echo "Validated the Doxygen home page and the C++ class pages."
