# Replaces "/// <inheritdoc/>" in the given C# files with the full documentation of the member it implements.
#
# Doxygen does not follow <inheritdoc/> to an interface or to a base class in another project,
# so check-doxygen-coverage.sh reports such members as undocumented. This script copies the
# documentation of the member with the same name and parameter names from the library sources
# (and from IInspectableTree.cs of the tests), so the comments stay identical to their source.
# Members between "//! \cond" and "//! \endcond" are hidden from Doxygen and keep <inheritdoc/>.
#
# The sources depend on the type that declares the member: the class or the interface it derives from
# comes first, then the base class or interface of all trees, so an override of a size balanced tree
# never gets the comment of the AVL tree. A bare cref of a member of the source, such as
# <see cref="ClearNode"/>, does not resolve in another type, so it is qualified with the source type.
# A comment that is already a copy of a source comment is copied again, so the script can be re-run
# after the library documentation changes.
#
# Usage (from the repository root):
#   python3 experiments/csharp-static-polymorphism-migration/expand_inheritdoc.py FILE.cs [FILE.cs ...]
import re
import sys
from pathlib import Path

TREES = Path("csharp/Platform.Collections.Methods/Trees")
INSPECTABLE = Path("csharp/Platform.Collections.Methods.Tests/IInspectableTree.cs")
# The first family whose marker is in the base list of the declaring type gives its sources, most specific first.
FAMILIES = [
    ("RecursionlessSizeBalancedTree", ["RecursionlessSizeBalancedTreeMethods.cs", "SizedBinaryTreeMethodsBase.cs"],
     ["IRecursionlessSizeBalancedTreeMethods.cs", "ISizedBinaryTreeMethods.cs"]),
    ("SizedAndThreadedAVLBalancedTree", ["SizedAndThreadedAVLBalancedTreeMethods.cs", "SizedBinaryTreeMethodsBase.cs"],
     ["ISizedAndThreadedAVLBalancedTreeMethods.cs", "ISizedBinaryTreeMethods.cs"]),
    ("SizeBalancedTree", ["SizeBalancedTreeMethods.cs", "SizedBinaryTreeMethodsBase.cs"],
     ["ISizeBalancedTreeMethods.cs", "ISizedBinaryTreeMethods.cs"]),
    ("", ["SizedBinaryTreeMethodsBase.cs"], ["ISizedBinaryTreeMethods.cs"]),
]
# A type declaration: its name, its type parameters and its base list, without the constraints.
TYPE = re.compile(r"\b(?:class|struct|interface)\s+(\w+)\s*(<[^<>]*>)?\s*(?::\s*(.*?))?\s*(?:\bwhere\b.*)?$")
# A declaration with an access modifier: its name is the last identifier before the parameters, the initializer or the body.
DECLARATION = re.compile(r"^\s*(?:public|protected|private|internal)\b[^=(;{]*?\b(\w+)\s*(?:<[^<>()]*>)?\s*(?:[;=({]|$)")


def signature(declaration):
    """Returns the member name and the names of its parameters, or None for a declaration without parameters."""
    match = re.search(r"(\w+)\s*(?:<[^<>()]*>)?\s*\(([^()]*)\)", declaration)
    if not match:
        return None
    parameters = [part.split("=")[0].strip() for part in match.group(2).split(",") if part.strip()]
    return match.group(1), tuple(re.search(r"(\w+)$", part).group(1) for part in parameters)


def documentation(path):
    """
    Map the signature of every documented member of the file to the lines of its comment.

    The bare crefs of the members of the file are qualified with the type of the file.
    """
    lines = path.read_text(encoding="utf-8-sig").splitlines()
    declared = next(TYPE.search(line) for line in lines if TYPE.search(line) and not line.strip().startswith("//"))
    type_cref = declared.group(1) + (declared.group(2) or "").replace("<", "{").replace(">", "}")
    result = {}
    index = 0
    while index < len(lines):
        if not lines[index].strip().startswith("///"):
            index += 1
            continue
        start = index
        while index < len(lines) and lines[index].strip().startswith("///"):
            index += 1
        comment = [line.strip() for line in lines[start:index]]
        declaration = index
        while declaration < len(lines) and lines[declaration].strip().startswith("["):
            declaration += 1
        if declaration < len(lines) and comment != ["/// <inheritdoc/>"]:
            key = signature(lines[declaration])
            if key and key not in result:
                result[key] = comment
    # Every member declared in the file: methods, fields, properties and nested types.
    members = {match.group(1) for line in lines if not line.strip().startswith("//")
               for match in [DECLARATION.match(line)] if match} - {declared.group(1)}
    members |= {name for name, _ in result}  # The members of an interface have no access modifiers.

    def qualify(match):
        name = match.group(1)
        return f'cref="{type_cref}.{name}"' if name in members else match.group(0)

    qualified = {key: [re.sub(r'cref="(\w+)"', qualify, line) for line in comment] for key, comment in result.items()}
    return qualified, result


def load(path, cache):
    """Returns the qualified and the raw documentation of the file, parsing it once."""
    if path not in cache:
        cache[path] = documentation(path)
    return cache[path]


def sources_of(bases, cache):
    """Returns the class and the interface sources for a type with the given base list."""
    for marker, classes, interfaces in FAMILIES:
        if marker in bases:
            return ([load(TREES / name, cache)[0] for name in classes],
                    [load(TREES / name, cache)[0] for name in interfaces] + [load(INSPECTABLE, cache)[0]])
    raise AssertionError("the last family matches every type")


def comment_block(lines, index):
    """Returns the end of the documentation comment that starts at the index."""
    end = index
    while end < len(lines) and lines[end].strip().startswith("///"):
        end += 1
    return end


def expand(path, cache):
    lines = path.read_text(encoding="utf-8").splitlines(keepends=True)
    # A comment copied before is equal to a qualified or a raw comment of some source.
    paths = {TREES / name for _, classes, interfaces in FAMILIES for name in classes + interfaces} | {INSPECTABLE}
    every_source = [source for source_path in sorted(paths) for source in load(source_path, cache)]
    hidden = False
    classes, interfaces = sources_of("", cache)
    missing = []
    result = []
    index = 0
    while index < len(lines):
        line = lines[index]
        stripped = line.strip()
        if stripped == "//! \\cond":
            hidden = True
        elif stripped == "//! \\endcond":
            hidden = False
        declared = TYPE.search(line) if not stripped.startswith("//") else None
        if declared:
            classes, interfaces = sources_of(declared.group(3) or "", cache)
        if hidden or not stripped.startswith("///"):
            result.append(line)
            index += 1
            continue
        end = comment_block(lines, index)
        comment = [text.strip() for text in lines[index:end]]
        declaration_index = end
        while declaration_index < len(lines) and lines[declaration_index].strip().startswith("["):
            declaration_index += 1
        declaration = lines[declaration_index] if declaration_index < len(lines) else ""
        key = signature(declaration)
        copied = comment == ["/// <inheritdoc/>"] or (key and any(source.get(key) == comment for source in every_source))
        if not copied:
            result.extend(lines[index:end])
            index = end
            continue
        sources = (classes + interfaces) if " override " in declaration else (interfaces + classes)
        replacement = next((source[key] for source in sources if key in source), None)
        if replacement is None:
            missing.append(f"{path}:{declaration_index + 1}: {declaration.strip()}")
            result.extend(lines[index:end])
        else:
            indent = line[: len(line) - len(line.lstrip())]
            result.extend(f"{indent}{text}\n" for text in replacement)
        index = end
    path.write_text("".join(result), encoding="utf-8")
    return missing


def main(paths):
    cache = {}
    missing = [problem for path in paths for problem in expand(Path(path), cache)]
    for problem in missing:
        print("No documentation found for", problem)
    return 1 if missing else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
