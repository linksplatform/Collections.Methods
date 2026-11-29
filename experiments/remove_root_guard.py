"""
Remove the unreachable `root != 0` guard of LeftMaintain/RightMaintain.

A one-off refactoring helper. The position is never empty: it is on a path or a
child of a node that was just rotated. The helper also dedents the guarded body.
"""
import re, sys

def rewrite(path, guard):
    """
    Drop the guard line and its braces from both Maintain methods of a file.

    The body inside the braces is dedented by one level and the BOM is kept.
    """
    lines = open(path, encoding='utf-8-sig').read().split('\n')
    had_bom = open(path, 'rb').read(3) == b'\xef\xbb\xbf'
    out, i = [], 0
    while i < len(lines):
        line = lines[i]
        if re.search(r'(private|private:) void (Left|Right)Maintain\(', line):
            out.append(line); out.append(lines[i + 1])  # signature and '{'
            assert lines[i + 2].strip() == guard, (path, lines[i + 2])
            assert lines[i + 3].strip() == '{'
            indent = len(lines[i + 3]) - len(lines[i + 3].lstrip())
            j = i + 4
            body = []
            while not (lines[j].strip() == '}' and len(lines[j]) - len(lines[j].lstrip()) == indent):
                body.append(lines[j][4:] if lines[j].startswith(' ' * (indent + 4)) else lines[j])
                j += 1
            out.extend(body)
            i = j + 1
            continue
        out.append(line)
        i += 1
    data = '\n'.join(out)
    open(path, 'w', encoding='utf-8-sig' if had_bom else 'utf-8').write(data)

rewrite(sys.argv[1], sys.argv[2])
