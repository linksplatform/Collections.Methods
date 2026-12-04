#!/usr/bin/env bash

# Builds the HTML API documentation of the C++ header library with Doxygen.
# The repository Doxyfile is the base, so the site documents exactly the
# elements that check-doxygen-coverage.sh requires to be documented, and the
# README is the main page as on the C# DocFX site. Any Doxygen warning fails
# the build. doxygen-para-filter.mjs keeps the English and the Russian
# descriptions of parameters and return values on separate lines, because
# Doxygen joins their <para> paragraphs.
#
# Usage: .github/scripts/build-cpp-docs.sh [SITE_DIRECTORY]   (default: _site-cpp)
# DOXYGEN selects the Doxygen binary (default: doxygen).

set -euo pipefail

repository=$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)
site=$(realpath -m "${1:-_site-cpp}")
doxygen=${DOXYGEN:-doxygen}
work=$(mktemp -d)

cleanup() {
  rm -rf "$work"
}
trap cleanup EXIT

cd "$repository"
"$doxygen" --version
{
  cat Doxyfile
  echo "INPUT = cpp/Platform.Collections.Methods README.md"
  echo "USE_MDFILE_AS_MAINPAGE = README.md"
  echo "STRIP_FROM_PATH = cpp"
  echo "INPUT_FILTER = \"node $repository/.github/scripts/doxygen-para-filter.mjs\""
  echo "GENERATE_HTML = YES"
  echo "HTML_OUTPUT = html"
  echo "GENERATE_TREEVIEW = YES"
  echo "OUTPUT_DIRECTORY = $work"
  echo "WARN_LOGFILE = $work/warnings.log"
  echo "WARN_AS_ERROR = FAIL_ON_WARNINGS"
} | "$doxygen" -

if [[ -s "$work/warnings.log" ]]; then
  cat "$work/warnings.log" >&2
  echo "Doxygen reported warnings while building the C++ documentation." >&2
  exit 1
fi

rm -rf "$site"
mkdir -p "$(dirname "$site")"
mv "$work/html" "$site"
echo "Built the C++ API documentation in $site."
