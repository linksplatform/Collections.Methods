#!/usr/bin/env bash
# Runs Doxygen with the repository Doxyfile and fails when it reports any warning,
# such as an undocumented public or protected class or member, an undocumented parameter
# or return value, or a documentation error.
# Usage: DOXYGEN=/path/to/doxygen .github/scripts/check-doxygen-coverage.sh
set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
doxygen="${DOXYGEN:-doxygen}"
log="$repository_root/doxygen-warnings.log"

cd "$repository_root"
rm -f "$log"
"$doxygen" --version
"$doxygen" Doxyfile
rm -rf "$repository_root/doxygen-output"

if [[ -s "$log" ]]; then
  count="$(grep -c 'warning:' "$log" || true)"
  while IFS= read -r line; do
    if [[ "$line" =~ ^([^:]+):([0-9]+):\ warning:\ (.*)$ ]]; then
      file="${BASH_REMATCH[1]#"$repository_root"/}"
      if [[ "${GITHUB_ACTIONS:-}" == "true" ]]; then
        echo "::error file=$file,line=${BASH_REMATCH[2]}::${BASH_REMATCH[3]}"
      else
        echo "$file:${BASH_REMATCH[2]}: ${BASH_REMATCH[3]}"
      fi
    else
      echo "$line"
    fi
  done < "$log"
  echo "Doxygen reported $count documentation warning(s); see the lines above." >&2
  exit 1
fi
echo "Doxygen found every public and protected C# and C++ element documented."
