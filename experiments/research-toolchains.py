"""Capture compact primary-source evidence for compiler and interpreter releases."""

import json
from pathlib import Path
import tomllib
import urllib.request

OUTPUT = Path(__file__).resolve().parent / "dependency-registry"


def save(name, value):
    """Save one compact registry snapshot."""
    (OUTPUT / (name + ".json")).write_text(json.dumps(value, indent=2) + "\n")


url = "https://static.rust-lang.org/dist/channel-rust-stable.toml"
with urllib.request.urlopen(url) as response:
    rust = tomllib.loads(response.read().decode())
save("rust-stable", {"registry": url, "date": rust["date"],
                     "version": rust["pkg"]["rust"]["version"]})

url = ("https://www.python.org/api/v2/downloads/release/"
       "?is_published=true&name=Python%203.15.2")
with urllib.request.urlopen(url) as response:
    python = json.load(response)
save("python-release", {"registry": url, "releases": python})

sources = [
    ("gcc-releases", "https://gcc.gnu.org/releases.html", ["GCC 16.2"]),
    ("xcode-27-image", "https://raw.githubusercontent.com/actions/runner-images/"
     "main/images/macos/xcode-27-arm64-Readme.md", ["OS Version:", "| 27.2 "]),
]
for name, url, markers in sources:
    with urllib.request.urlopen(url) as response:
        body = response.read().decode()
    matches = [line.strip() for line in body.splitlines()
               if any(marker in line for marker in markers)]
    save(name, {"registry": url, "selected_release_evidence": matches})
