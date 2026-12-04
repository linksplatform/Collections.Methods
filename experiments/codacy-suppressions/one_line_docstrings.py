"""Turn multi-line docstrings into a one-line summary followed by comments."""
# Codacy enables both pydocstyle D212 and D213, which ask for the summary of a
# multi-line docstring on its first and on its second line, so every multi-line
# docstring breaks one of them. The summary stays the docstring, and the rest of
# the text becomes comments right after it, as in the scripts on main.
# Usage: python3 one_line_docstrings.py <file> <summary> [<function name>]
import ast
import sys

path, summary = sys.argv[1], sys.argv[2]
name = sys.argv[3] if len(sys.argv) > 3 else None
source = open(path, encoding='utf-8').read()
lines = source.split('\n')
tree = ast.parse(source)
node = tree if name is None else next(
    item for item in ast.walk(tree) if isinstance(item, ast.FunctionDef) and item.name == name)
expression = node.body[0]
text = ast.get_docstring(node)
indent = ' ' * expression.col_offset
rest = text.split('\n')[1:]
while rest and not rest[0].strip():
    rest.pop(0)
comments = [indent + ('# ' + line if line.strip() else '#') for line in rest]
replacement = [f'{indent}"""{summary}"""'] + comments
lines[expression.lineno - 1:expression.end_lineno] = replacement
open(path, 'w', encoding='utf-8').write('\n'.join(lines))
