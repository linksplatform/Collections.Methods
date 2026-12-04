#!/usr/bin/env bash
set -euo pipefail

git clone --filter=blob:none --no-checkout https://github.com/linksplatform/conan-center-index
git -C conan-center-index checkout --detach 435ad91f44d2fd40c4e4be366163f97333013d65
cd conan-center-index && cd recipes
conan create platform.interfaces/all --version 0.3.41
