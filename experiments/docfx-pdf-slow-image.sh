#!/usr/bin/env bash

# Reproduces the intermittent "Timeout waiting for page to load, generated PDF
# page may be incomplete: .../README.html" warning of the csharp workflow.
#
# DocFX 2.80.1 renders each PDF page with Playwright and waits for the network
# to be idle. The default Playwright timeout is 30 s, so one README badge that
# takes longer than that produces the warning, and --warningsAsErrors turns it
# into a failure. DOCFX_PDF_TIMEOUT (milliseconds) raises that timeout.
#
# Usage: experiments/docfx-pdf-slow-image.sh DOCFX [DELAY_SECONDS] [DOCFX_PDF_TIMEOUT]
# Example: experiments/docfx-pdf-slow-image.sh /tmp/docfx/docfx 40
#          experiments/docfx-pdf-slow-image.sh /tmp/docfx/docfx 40 120000

set -euo pipefail

docfx=${1:?Usage: docfx-pdf-slow-image.sh DOCFX [DELAY_SECONDS] [DOCFX_PDF_TIMEOUT]}
delay=${2:-40}
timeout=${3:-}
repository=$(cd "$(dirname "$0")/.." && pwd)
work=$(mktemp -d)
trap 'kill "$server" 2>/dev/null || true; rm -rf "$work"' EXIT

mkdir "$work/csharp"
cp -r "$repository/csharp/Platform.Collections.Methods" "$repository/csharp/docfx.json" \
  "$repository/csharp/filter.yml" "$repository/csharp/toc.yml" "$work/csharp/"
rm -rf "$work/csharp/Platform.Collections.Methods/bin" "$work/csharp/Platform.Collections.Methods/obj"

# An image server that answers only after the delay, like a slow badge service.
python3 -I -c '
import http.server, sys, time
class Slow(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        time.sleep(float(sys.argv[1]))
        body = b"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1\" height=\"1\"/>"
        self.send_response(200)
        self.send_header("Content-Type", "image/svg+xml")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)
    def log_message(self, *args):
        pass
http.server.ThreadingHTTPServer(("127.0.0.1", 8766), Slow).serve_forever()
' "$delay" &
server=$!

{ cat "$repository/README.md"; printf '\n![Slow badge](http://127.0.0.1:8766/badge.svg)\n'; } > "$work/README.md"

cd "$work/csharp"
if [[ -n "$timeout" ]]; then
  export DOCFX_PDF_TIMEOUT=$timeout
fi
DOTNET_ROLL_FORWARD=Major "$docfx" docfx.json --warningsAsErrors
