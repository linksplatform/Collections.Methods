"""Compare every resolved package to its primary registry's stable release."""

from concurrent.futures import ThreadPoolExecutor
import json
from pathlib import Path
import shutil
# Read-only Git commands below use argument lists, never a shell.
import subprocess  # nosec B404
import tomllib
from datetime import datetime, timezone

from defusedxml import ElementTree as ET
import requests

ROOT = Path(__file__).resolve().parents[1]
GIT = shutil.which("git")
if GIT is None:
    raise FileNotFoundError("git is required to read the original dependency manifests")
rows = set()
original = {}
# The command and revision are fixed; no shell or user input is involved.
for path in subprocess.check_output(  # nosec B603
    [GIT, "ls-tree", "-r", "--name-only", "7baee7d"], text=True
).splitlines():
    if path.endswith(".csproj"):
        # Paths come only from the fixed trusted Git revision and remain one argument.
        xml = subprocess.check_output([GIT, "show", f"7baee7d:{path}"])  # nosec B603
        tree = ET.fromstring(xml)
        for ref in tree.iter("PackageReference"):
            original[ref.attrib["Include"].lower()] = ref.attrib.get("Version", "unlocked")

for path in ROOT.glob("**/packages.lock.json"):
    if "node_modules" in path.parts or ".venv" in path.parts:
        continue
    for packages in json.loads(path.read_text())["dependencies"].values():
        for name, package in packages.items():
            if package["type"] != "Project":
                rows.add(("NuGet", name, package["resolved"]))
lock = json.loads((ROOT / "package-lock.json").read_text())
for path, package in lock["packages"].items():
    if path:
        rows.add(("npm", path.rsplit("node_modules/", 1)[-1], package["version"]))
for package in tomllib.loads((ROOT / "uv.lock").read_text())["package"]:
    if "registry" in package["source"]:
        rows.add(("PyPI", package["name"], package["version"]))
for package in tomllib.loads((ROOT / "rust/Cargo.lock").read_text())["package"]:
    if "source" in package:
        rows.add(("crates.io (submodule)", package["name"], package["version"]))


def query(row):
    """Resolve one locked dependency against its authoritative registry."""
    ecosystem, name, selected = row
    if ecosystem == "NuGet":
        url = f"https://api.nuget.org/v3-flatcontainer/{name.lower()}/index.json"
    elif ecosystem == "npm":
        url = f"https://registry.npmjs.org/{name}/latest"
    elif ecosystem == "PyPI":
        url = f"https://pypi.org/pypi/{name}/json"
    else:
        url = f"https://crates.io/api/v1/crates/{name}"
    with requests.get(url, headers={"User-Agent": "Collections.Methods dependency inventory"}, timeout=30) as response:
        response.raise_for_status()
        data = response.json()
    if ecosystem == "NuGet":
        latest = [v for v in data["versions"] if "-" not in v][-1]
    elif ecosystem == "npm":
        latest = data["version"]
    elif ecosystem == "PyPI":
        latest = data["info"]["version"]
    else:
        latest = data["crate"]["max_stable_version"]
    old = original.get(name.lower(), "unlocked")
    return dict(ecosystem=ecosystem, name=name, original=old,
                selected=selected, latest=latest, registry=url)


with ThreadPoolExecutor(max_workers=4) as executor:
    results = list(executor.map(query, sorted(rows)))
(ROOT / "experiments/locked-dependencies.json").write_text(json.dumps(results, indent=2) + "\n")
lines = [f"# Resolved dependency inventory ({datetime.now(timezone.utc).date()})", "",
         "Latest stable versions queried directly from NuGet, npm, PyPI and crates.io.",
         "The parent repository had no lockfiles for these ecosystems; unlocked",
         "transitives had no reproducible original version. Exceptions are explained",
         "in [the migration report](dependency-update-report.md).", ""]
for ecosystem in sorted({r["ecosystem"] for r in results}):
    lines += ["## " + ecosystem, "", "| Dependency | Original | Selected | Latest stable |",
              "| --- | --- | --- | --- |"]
    for row in results:
        if row["ecosystem"] == ecosystem:
            lines.append(f'| {row["name"]} | {row["original"]} | {row["selected"]} | {row["latest"]} |')
    lines.append("")
(ROOT / "experiments/locked-dependencies.md").write_text("\n".join(lines))
for row in results:
    if row["selected"] != row["latest"]:
        print(row["ecosystem"], row["name"], row["selected"], "->", row["latest"])
