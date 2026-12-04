#!/usr/bin/env python3
"""Move the C# list algorithms into extension methods (one-off migration)."""
# Moves the bodies of the C# list methods into extension
# methods over structures (static polymorphism) and makes the abstract classes
# call them through a forwarding structure (dynamic polymorphism).
#
# Usage: python3 lists.py <repository root>
import re
import sys
from pathlib import Path

ROOT = Path(sys.argv[1])
LISTS = ROOT / "csharp/Platform.Collections.Methods/Lists"
ACCESSORS = ["GetPrevious", "GetNext", "SetPrevious", "SetNext", "GetFirst", "GetLast", "GetSize", "SetFirst", "SetLast", "SetSize"]
ATTACH = ["AttachBefore", "AttachAfter", "AttachAsFirst", "AttachAsLast", "Detach"]
CONSTRAINT = "where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>"

KINDS = {
    "AbsoluteCircular": ("absolute circular", "абсолютного кольцевого", "Absolute"),
    "AbsoluteOpen": ("absolute open", "абсолютного незамкнутого", "Absolute"),
    "RelativeCircular": ("relative circular", "относительного кольцевого", "Relative"),
    "RelativeOpen": ("relative open", "относительного незамкнутого", "Relative"),
}

METHOD = re.compile(r"((?:        ///[^\n]*\n)+)        public void (\w+)\(([^)]*)\)\n        \{\n(.*?)\n        \}\n", re.S)


def transform(body, kind):
    for name in ACCESSORS:
        body = re.sub(rf"(?<![\w.]){name}\(", f"list.{name}(", body)
    for name in ATTACH:
        body = re.sub(rf"(?<![\w.]){name}\(", f"{name}(ref list, ", body)
    relative = KINDS[kind][2] == "Relative"
    helpers = f"{KINDS[kind][2]}DoublyLinkedListExtensions"
    for name in ["IncrementSize", "DecrementSize"]:
        if relative:
            body = re.sub(rf"(?<![\w.]){name}\(", f"{helpers}.{name}<TSelf, TElement>(ref list, ", body)
        else:
            body = re.sub(rf"(?<![\w.]){name}\(\)", f"{helpers}.{name}<TSelf, TElement>(ref list)", body)
    return body.replace("(ref list, )", "(ref list)")


def extension_docs(docs, kind, interface):
    english, russian, _ = KINDS[kind]
    extra = (
        '        /// <typeparam name="TSelf">\n'
        f'        /// <para>The structure that stores the list and implements <see cref="{interface}{{TElement}}"/>; its accessors are called directly and can be inlined.</para>\n'
        f'        /// <para>Структура, которая хранит список и реализует <see cref="{interface}{{TElement}}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>\n'
        "        /// </typeparam>\n"
        '        /// <typeparam name="TElement">\n'
        "        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>\n"
        "        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>\n"
        "        /// </typeparam>\n"
        '        /// <param name="list">\n'
        f"        /// <para>The structure of the {english} doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>\n"
        f"        /// <para>Структура {russian} двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>\n"
        "        /// </param>\n"
    )
    index = docs.index("        /// </summary>\n") + len("        /// </summary>\n")
    docs = docs[:index] + extra + docs[index:]
    # The methods of the extension class take the list first.
    return re.sub(r'cref="(\w+)\(([^)]*)\)"', lambda m: f'cref="{m.group(1)}{{TSelf, TElement}}(ref TSelf, {m.group(2)})"', docs)


def migrate(kind):
    interface = f"I{kind}DoublyLinkedListMethods"
    source_path = LISTS / f"{kind}DoublyLinkedListMethods.cs"
    source = source_path.read_text()
    english, russian, family = KINDS[kind]
    article = "an" if english[0] in "aeiou" else "a"
    methods = []
    for match in METHOD.finditer(source):
        docs, name, parameters, body = match.groups()
        arguments = ", ".join(p.split()[-1] for p in parameters.split(", "))
        methods.append(
            extension_docs(docs, kind, interface)
            + f"        public static void {name}<TSelf, TElement>(ref this TSelf list, {parameters})\n"
            + f"            where TSelf : struct, {interface}<TElement>\n"
            + f"            {CONSTRAINT}\n"
            + "        {\n" + transform(body, kind) + "\n        }\n"
        )
        source = source.replace(
            match.group(0),
            docs + f"        public void {name}({parameters})\n        {{\n"
            f"            var list = new Forwarder(this);\n"
            f"            {kind}DoublyLinkedListExtensions.{name}(ref list, {arguments});\n        }}\n",
        )
    extensions = (
        "using System.Numerics;\n\nnamespace Platform.Collections.Methods.Lists\n{\n"
        "    /// <summary>\n"
        f"    /// <para>Provides the methods that attach and detach elements of {article} {english} doubly linked list stored by a structure that implements <see cref=\"{interface}{{TElement}}\"/>. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors are direct and can be inlined, without virtual calls.</para>\n"
        f"    /// <para>Предоставляет методы присоединения и отсоединения элементов {russian} двусвязного списка, который хранит структура, реализующая <see cref=\"{interface}{{TElement}}\"/>. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа прямые и могут быть встроены, без виртуальных вызовов.</para>\n"
        "    /// </summary>\n"
        "    /// <remarks>\n"
        f"    /// <para>The abstract class <see cref=\"{kind}DoublyLinkedListMethods{{TElement}}\"/> calls the same methods through a structure that forwards to its abstract members, so both kinds of polymorphism share one implementation.</para>\n"
        f"    /// <para>Абстрактный класс <see cref=\"{kind}DoublyLinkedListMethods{{TElement}}\"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>\n"
        "    /// </remarks>\n"
        f"    public static class {kind}DoublyLinkedListExtensions\n    {{\n"
        + "\n".join(methods)
        + "    }\n}\n"
    )
    (LISTS / f"{kind}DoublyLinkedListExtensions.cs").write_text(extensions)
    forwarder_members = [
        ("TElement", "GetPrevious", "TElement element"), ("TElement", "GetNext", "TElement element"),
        ("void", "SetPrevious", "TElement element, TElement previous"), ("void", "SetNext", "TElement element, TElement next"),
    ]
    head = "TElement headElement" if family == "Relative" else ""
    with_head = lambda rest: ", ".join(p for p in [head, rest] if p)
    forwarder_members += [
        ("TElement", "GetFirst", head), ("TElement", "GetLast", head), ("TElement", "GetSize", head),
        ("void", "SetFirst", with_head("TElement element")), ("void", "SetLast", with_head("TElement element")), ("void", "SetSize", with_head("TElement size")),
    ]
    lines = []
    for result, name, parameters in forwarder_members:
        arguments = ", ".join(p.split()[-1] for p in parameters.split(", ") if p)
        lines.append(
            "            /// <inheritdoc/>\n"
            f"            public {result} {name}({parameters}) => _list.{name}({arguments});\n"
        )
    forwarder = (
        "\n        /// <summary>\n"
        f"        /// <para>Forwards the accessors of <see cref=\"{interface}{{TElement}}\"/> to the abstract members of this class, so that <see cref=\"{kind}DoublyLinkedListExtensions\"/> serves this class too (dynamic polymorphism).</para>\n"
        f"        /// <para>Перенаправляет методы доступа <see cref=\"{interface}{{TElement}}\"/> абстрактным членам этого класса, чтобы <see cref=\"{kind}DoublyLinkedListExtensions\"/> обслуживал и этот класс (динамический полиморфизм).</para>\n"
        "        /// </summary>\n"
        f"        private readonly struct Forwarder : {interface}<TElement>\n        {{\n"
        f"            private readonly {kind}DoublyLinkedListMethods<TElement> _list;\n\n"
        "            /// <summary>\n"
        "            /// <para>Creates a forwarder to the methods of the list.</para>\n"
        "            /// <para>Создаёт перенаправитель к методам списка.</para>\n"
        "            /// </summary>\n"
        '            /// <param name="list">\n'
        "            /// <para>The list whose abstract members are called.</para>\n"
        "            /// <para>Список, абстрактные члены которого вызываются.</para>\n"
        "            /// </param>\n"
        f"            public Forwarder({kind}DoublyLinkedListMethods<TElement> list) => _list = list;\n\n"
        + "\n".join(lines)
        + "        }\n"
    )
    index = source.rindex("    }\n}")
    source = source[:index] + forwarder + source[index:]
    source_path.write_text(source)


for kind in KINDS:
    migrate(kind)
