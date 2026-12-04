"""Removes the never-compiled USEARRAYPOOL branches, keeping the #else branches."""
import sys

for path in sys.argv[1:]:
    raw = open(path, 'rb').read()
    bom = raw.startswith(b'\xef\xbb\xbf')
    lines = raw.decode('utf-8-sig').split('\n')
    out, state = [], None  # None, 'if', 'else'
    for line in lines:
        directive = line.strip()
        if directive == '#if USEARRAYPOOL':
            state = 'if'
            continue
        if state and directive == '#else':
            state = 'else'
            continue
        if state and directive == '#endif':
            state = None
            continue
        if state == 'if':
            continue
        out.append(line)
    data = '\n'.join(out).encode()
    open(path, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + data)
