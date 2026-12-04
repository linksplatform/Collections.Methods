"""Capture primary registry metadata for issue 121 without installing packages."""

import json
import pathlib
import re
import shutil
# All subprocesses use fixed read-only gh API arguments, never a shell.
import subprocess  # nosec B404

import requests

root = pathlib.Path(__file__).resolve().parents[1]
output = root / "experiments/dependency-registry"
output.mkdir(exist_ok=True)
GH = shutil.which("gh")
if GH is None:
    raise FileNotFoundError("gh is required for authenticated primary-source research")


def capture(name, url=None, api=None):
    """Save compact primary-source evidence without historical asset lists."""
    if api:
        if api == "repos/github/codeql-action/releases/latest":
            # Fixed API route and options; the executable was resolved above.
            pages = json.loads(subprocess.check_output([  # nosec B603
                GH, "api", "repos/github/codeql-action/releases", "--paginate", "--slurp"
            ], text=True))
            releases = [release for page in pages for release in page
                        if re.fullmatch(r"v\d+\.\d+\.\d+", release["tag_name"])
                        and not release["prerelease"] and not release["draft"]]
            value = max(releases, key=lambda release: tuple(map(int, release["tag_name"][1:].split("."))))
        else:
            # API routes are fixed release/commit paths declared below, not user input.
            value = json.loads(subprocess.check_output([GH, "api", api], text=True))  # nosec B603
    else:
        with requests.get(url, timeout=30) as response:
            response.raise_for_status()
            value = response.json()
    saved = value
    if name.startswith("pypi-"):
        saved = {"info": value["info"], "urls": value["urls"]}
    elif name.startswith("github-") and "tag_name" in value:
        saved = {key: value[key] for key in ("tag_name", "html_url", "published_at", "body", "target_commitish")}
        saved["assets"] = [{key: asset.get(key) for key in ("name", "digest", "browser_download_url")}
                           for asset in value.get("assets", []) if "linux" in asset["name"]]
    elif name in ("dotnet-10.0", "dotnet-11.0"):
        saved = {**value, "releases": value["releases"][:1]}
    elif name == "node-index":
        saved = value[:5]
    elif name == "rust-submodule":
        saved = {"sha": value["sha"], "html_url": value["html_url"], "commit": value["commit"]}
    (output / (name + ".json")).write_text(json.dumps(saved, indent=2) + "\n")
    return value


packages = [
    "benchmarkdotnet", "xunit.v3", "xunit.v3.mtp-v2",
    "microsoft.testing.extensions.codecoverage", "microsoft.testing.platform",
    "platform.numbers", "platform.diagnostics", "sonaranalyzer.csharp", "docfx",
    "platform.interfaces.templatelibrary", "microsoft.net.test.sdk",
    "xunit", "xunit.runner.visualstudio", "coverlet.collector", "coverlet.mtp",
    "microsoft.netframework.referenceassemblies",
]
for package in packages:
    value = capture("nuget-" + package,
                    url=f"https://api.nuget.org/v3-flatcontainer/{package}/index.json")
    stable = [version for version in value["versions"] if "-" not in version][-1]
    print("nuget", package, stable, flush=True)

repositories = [
    "actions/checkout", "actions/setup-dotnet", "actions/setup-node",
    "actions/upload-artifact", "actions/download-artifact", "NuGet/login",
    "dependabot/fetch-metadata", "github/codeql-action",
    "actions/dependency-review-action", "zizmorcore/zizmor-action",
    "tj-actions/changed-files", "google/googletest", "google/benchmark",
    "linksplatform/Interfaces", "doxygen/doxygen", "rhysd/actionlint",
    "zizmorcore/zizmor", "Kitware/CMake", "conan-io/conan",
    "actions/setup-python", "astral-sh/setup-uv", "astral-sh/uv", "llvm/llvm-project",
    "koalaman/shellcheck", "gpoore/fvextra", "gpoore/latex2pydata",
]
for repository in repositories:
    value = capture("github-" + repository.replace("/", "_"),
                    api=f"repos/{repository}/releases/latest")
    print("github", repository, value["tag_name"], flush=True)

# minted has independent Python and TeX release namespaces.
capture("github-gpoore_minted", api="repos/gpoore/minted/releases/tags/latex/v3.8.0")

for package in ["markdownlint-cli2", "secretlint", "@secretlint/secretlint-rule-preset-recommend", "npm"]:
    value = capture("npm-" + package.replace("/", "_"),
                    url=f"https://registry.npmjs.org/{package}/latest")
    print("npm", package, value["version"], flush=True)

for package in ["gcovr", "zizmor", "conan", "pre-commit", "pip-audit", "cmake", "latexminted", "pygments", "defusedxml", "requests"]:
    value = capture("pypi-" + package, url=f"https://pypi.org/pypi/{package}/json")
    print("pypi", package, value["info"]["version"], flush=True)

index = capture("dotnet-releases-index",
                url="https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json")
for channel in index["releases-index"]:
    if channel["channel-version"] in ("10.0", "11.0"):
        print("dotnet", channel["channel-version"], channel["latest-sdk"], flush=True)
        capture("dotnet-" + channel["channel-version"], url=channel["releases.json"])

node = capture("node-index", url="https://nodejs.org/dist/index.json")
print("node", next(release["version"] for release in node if "-" not in release["version"]), flush=True)
capture("rust-submodule", api="repos/linksplatform/trees-rs/commits/HEAD")
