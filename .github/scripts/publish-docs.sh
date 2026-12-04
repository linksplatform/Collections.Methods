#!/usr/bin/env bash

# Publishes a validated documentation site to its directory on the gh-pages
# branch, whose landing page links to csharp/ and cpp/.
#
# Usage: publish-docs.sh SITE_DIRECTORY csharp|cpp
# GITHUB_REPOSITORY and GITHUB_TOKEN select the repository and authorize the push.

set -euo pipefail

if [[ -z ${GITHUB_REPOSITORY:-} || -z ${GITHUB_TOKEN:-} ]]; then
  echo "GITHUB_REPOSITORY and GITHUB_TOKEN are required." >&2
  exit 1
fi

site_directory=${1:?Usage: publish-docs.sh SITE_DIRECTORY csharp|cpp}
target=${2:?Usage: publish-docs.sh SITE_DIRECTORY csharp|cpp}
case "$target" in
  csharp)
    language="C#"
    required_files=(index.html Platform.Collections.Methods.pdf)
    ;;
  cpp)
    language="C++"
    required_files=(index.html annotated.html)
    ;;
  *)
    echo "The documentation target must be csharp or cpp, not $target." >&2
    exit 1
    ;;
esac

for file in "${required_files[@]}"; do
  if [[ ! -f "$site_directory/$file" ]]; then
    echo "$site_directory must contain ${required_files[*]}." >&2
    exit 1
  fi
done

site_directory=$(cd "$site_directory" && pwd)
deploy_directory=$(mktemp -d)

cleanup() {
  rm -rf "$deploy_directory"
}
trap cleanup EXIT

authorization=$(printf 'x-access-token:%s' "$GITHUB_TOKEN" | base64 -w0)
repository_url="https://github.com/${GITHUB_REPOSITORY}.git"
git -c http.extraheader="AUTHORIZATION: basic $authorization" clone \
  --branch gh-pages --depth 1 "$repository_url" "$deploy_directory"

destination="$deploy_directory/$target"
mkdir -p "$destination"
find "$destination" -mindepth 1 -delete
cp -a "$site_directory/." "$destination/"

git -C "$deploy_directory" config user.name linksplatform
git -C "$deploy_directory" config user.email linksplatformtechnologies@gmail.com
git -C "$deploy_directory" add --all

if git -C "$deploy_directory" diff --cached --quiet; then
  echo "$language documentation is already current."
  exit 0
fi

git -C "$deploy_directory" commit -m "Deploy $language documentation: ${GITHUB_SHA:-unknown}"
git -C "$deploy_directory" -c http.extraheader="AUTHORIZATION: basic $authorization" \
  push origin HEAD:gh-pages
