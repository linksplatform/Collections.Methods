#!/usr/bin/env python3
"""Copy the documented protected abstract members into interfaces (one-off migration)."""
# Copies the documented protected abstract members of the C# abstract classes
# into interfaces that structures implement for static polymorphism.
#
# Usage: python3 interfaces.py <repository root>
import re
import sys
from pathlib import Path

ROOT = Path(sys.argv[1])
LIBRARY = ROOT / "csharp/Platform.Collections.Methods"
MEMBER = re.compile(r"((?:        ///[^\n]*\n)+)(?:        \[MethodImpl\(MethodImplOptions\.AggressiveInlining\)\]\n)?        protected abstract ([^;]*);\n")
CONSTRAINT = "where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>"


def members(path, names=None):
    result = []
    for docs, declaration in MEMBER.findall((LIBRARY / path).read_text()):
        name = re.search(r"(\w+)\(", declaration).group(1)
        if names is None or name in names:
            result.append(docs + f"        {declaration};\n")
    return result


def write(path, usings, namespace, docs, declaration, body):
    text = "".join(f"using {u};\n" for u in usings) + f"\nnamespace {namespace}\n{{\n" + docs + f"    {declaration}\n    {{\n" + "\n".join(body) + "    }\n}\n"
    (LIBRARY / path).write_text(text)


ELEMENT = (
    '    /// <typeparam name="TElement">\n'
    "    /// <para>{0}</para>\n"
    "    /// <para>{1}</para>\n"
    "    /// </typeparam>\n"
)

lists = "Platform.Collections.Methods.Lists"
write(
    "Lists/IDoublyLinkedListMethods.cs", ["System.Numerics"], lists,
    "    /// <summary>\n"
    "    /// <para>Defines the accessors of the links of a doubly linked list stored by a structure, for the methods of the lists with static polymorphism.</para>\n"
    "    /// <para>Определяет методы доступа к ссылкам двусвязного списка, который хранит структура, для методов списков со статическим полиморфизмом.</para>\n"
    "    /// </summary>\n"
    "    /// <remarks>\n"
    "    /// <para>A structure implements the accessors as public methods, and the generic extension methods call them directly, so they can be inlined; <see cref=\"DoublyLinkedListMethodsBase{TElement}\"/> declares the same accessors as abstract methods for dynamic polymorphism.</para>\n"
    "    /// <para>Структура реализует методы доступа как открытые методы, а обобщённые методы расширения вызывают их напрямую, поэтому они могут быть встроены; <see cref=\"DoublyLinkedListMethodsBase{TElement}\"/> объявляет те же методы доступа как абстрактные для динамического полиморфизма.</para>\n"
    "    /// </remarks>\n"
    + ELEMENT.format("The unsigned integer type of the element indices; zero means that there is no element.", "Беззнаковый целочисленный тип индексов элементов; ноль означает, что элемента нет."),
    f"public interface IDoublyLinkedListMethods<TElement> {CONSTRAINT}",
    members("Lists/DoublyLinkedListMethodsBase.cs"),
)
for family, english, russian, head in [
    ("Absolute", "a single list whose first element, last element and size are stored by the structure itself", "единственного списка, первый элемент, последний элемент и размер которого хранит сама структура", "the element indices and of the list size"),
    ("Relative", "many lists in one storage, each of which keeps its first element, last element and size at its head element", "множества списков в одном хранилище, каждый из которых хранит свой первый элемент, последний элемент и размер в своём головном элементе", "the element and head indices and of the list sizes"),
]:
    write(
        f"Lists/I{family}DoublyLinkedListMethods.cs", ["System.Numerics"], lists,
        "    /// <summary>\n"
        f"    /// <para>Defines the accessors of {english}, for the methods of the lists with static polymorphism.</para>\n"
        f"    /// <para>Определяет методы доступа {russian}, для методов списков со статическим полиморфизмом.</para>\n"
        "    /// </summary>\n"
        "    /// <remarks>\n"
        f"    /// <para><see cref=\"{family}DoublyLinkedListMethodsBase{{TElement}}\"/> declares the same accessors as abstract methods for dynamic polymorphism.</para>\n"
        f"    /// <para><see cref=\"{family}DoublyLinkedListMethodsBase{{TElement}}\"/> объявляет те же методы доступа как абстрактные для динамического полиморфизма.</para>\n"
        "    /// </remarks>\n"
        + ELEMENT.format(
            f"The unsigned integer type of {head}; zero means that there is no element.",
            "Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет." if family == "Absolute" else "Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.",
        ),
        f"public interface I{family}DoublyLinkedListMethods<TElement> : IDoublyLinkedListMethods<TElement> {CONSTRAINT}",
        members(f"Lists/{family}DoublyLinkedListMethodsBase.cs"),
    )
