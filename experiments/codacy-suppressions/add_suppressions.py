"""Add type-level SuppressMessage attributes for the Codacy SonarC# findings."""
# Codacy compiles every C# file on its own, so it does not see the assembly-level
# suppressions of GlobalSuppressions.cs; an attribute on the type is seen. The
# script inserts the attribute before each listed declaration, keeps its
# indentation and adds the using directive of System.Diagnostics.CodeAnalysis.
# Run it from the repository root; it is idempotent.

import re
import sys

S3874 = ('[SuppressMessage("Major Code Smell", "S3874:\\"out\\" and \\"ref\\" parameters should not be used", '
         'Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]')
S3898 = ('[SuppressMessage("Major Code Smell", "S3898:Value types should implement \\"IEquatable<T>\\"", '
         'Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]')
S2933 = ('[SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \\"readonly\\"", '
         'Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]')

LIBRARY = 'csharp/Platform.Collections.Methods/'
TESTS = 'csharp/Platform.Collections.Methods.Tests/'
EDITS = {
    LIBRARY + 'Trees/SizedBinaryTreeAlgorithms.cs': [(r'public static class SizedBinaryTreeAlgorithms\b', S3874)],
    LIBRARY + 'Trees/SizedAndThreadedAVLBalancedTreeAlgorithms.cs': [(r'public static class SizedAndThreadedAVLBalancedTreeAlgorithms\b', S3874)],
    LIBRARY + 'Trees/ISizedBinaryTreeMethods.cs': [(r'public interface ISizedBinaryTreeMethods<', S3874)],
    LIBRARY + 'Trees/SizedBinaryTreeExtensions.cs': [(r'public static class SizedBinaryTreeExtensions\b', S3874)],
    LIBRARY + 'Trees/SizeBalancedTreeAlgorithms.cs': [(r'public static class SizeBalancedTreeAlgorithms\b', S3874)],
    LIBRARY + 'Trees/RecursionlessSizeBalancedTreeAlgorithms.cs': [(r'public static class RecursionlessSizeBalancedTreeAlgorithms\b', S3874)],
    LIBRARY + 'Trees/SizedBinaryTreeMethodsBase.cs': [
        (r'public abstract class SizedBinaryTreeMethodsBase<', S3874),
        (r'internal readonly struct Forwarder\b', S3898),
    ],
    LIBRARY + 'Trees/SizedAndThreadedAVLBalancedTreeMethods.cs': [(r'internal new readonly struct Forwarder\b', S3898)],
    TESTS + 'StructTrees.cs': [
        (r'public struct StructSizeBalancedTree\b', S3874),
        (r'public struct StructSizeBalancedTree\b', S3898),
        (r'public struct StructRecursionlessSizeBalancedTree\b', S3898),
        (r'public struct StructSizedAndThreadedAVLBalancedTree\b', S3898),
        (r'public static class StructTreeInspection\b', S3874),
    ],
    TESTS + 'UnbalancedTrees.cs': [
        (r'public class UnbalancedTree\b', S3874),
        (r'public readonly struct StructUnbalancedTree\b', S3874),
        (r'public readonly struct StructUnbalancedTree\b', S3898),
    ],
    TESTS + 'StructDoublyLinkedLists.cs': [
        (r'public struct Struct' + kind + r'DoublyLinkedList\b', S3898)
        for kind in ('AbsoluteCircular', 'AbsoluteOpen', 'RelativeCircular', 'RelativeOpen')
    ],
    'csharp/Platform.Collections.Methods.Benchmarks/DynamicStructures.cs': [
        (r'private Struct\w+ _storage;', S2933),
    ],
}
for kind in ('AbsoluteCircular', 'AbsoluteOpen', 'RelativeCircular', 'RelativeOpen'):
    EDITS[LIBRARY + 'Lists/' + kind + 'DoublyLinkedListExtensions.cs'] = [
        (r'public static class ' + kind + r'DoublyLinkedListExtensions\b', S3874)]
    EDITS[LIBRARY + 'Lists/' + kind + 'DoublyLinkedListMethods.cs'] = [(r'private readonly struct Forwarder\b', S3898)]
for kind in ('Absolute', 'Relative'):
    EDITS[LIBRARY + 'Lists/' + kind + 'DoublyLinkedListExtensions.cs'] = [
        (r'public static class ' + kind + r'DoublyLinkedListExtensions\b', S3874)]

USING = 'using System.Diagnostics.CodeAnalysis;'


def add_using(lines):
    """Add the using directive in the sorted block of System usings."""
    if any(line.strip() == USING for line in lines):
        return
    usings = [i for i, line in enumerate(lines) if line.startswith('using ')]
    for i in usings:
        if lines[i].startswith('using System') and lines[i].rstrip(';\n') > USING.rstrip(';'):
            lines.insert(i, USING + '\n')
            return
        if not lines[i].startswith('using System'):
            lines.insert(i, USING + '\n')
            return
    lines.insert(usings[-1] + 1 if usings else 0, USING + '\n')


def main():
    """Apply every edit and fail if a declaration is missing."""
    for path, edits in EDITS.items():
        with open(path, encoding='utf-8-sig') as file:
            text = file.read()
        bom = open(path, 'rb').read(3) == b'\xef\xbb\xbf'
        lines = text.splitlines(keepends=True)
        for pattern, attribute in edits:
            found = 0
            i = 0
            while i < len(lines):
                if re.search(pattern, lines[i]):
                    found += 1
                    indent = re.match(r'\s*', lines[i]).group(0)
                    j = i - 1
                    while j >= 0 and lines[j].strip().startswith('['):
                        j -= 1
                    if not any(lines[k].strip() == attribute for k in range(j + 1, i)):
                        lines.insert(i, indent + attribute + '\n')
                        i += 1
                i += 1
            if not found:
                sys.exit(f'{path}: no declaration matches {pattern}')
        add_using(lines)
        with open(path, 'w', encoding='utf-8-sig' if bom else 'utf-8', newline='') as file:
            file.write(''.join(lines))


main()
