#!/usr/bin/env python3
"""Migrate the C# trees to static and dynamic polymorphism (one-off), like lists.py for the lists."""
# For every tree family it moves the bodies of the methods of the abstract class into static generic
# methods over a structure TSelf that implements an interface with instance accessors and static
# virtual members (C# 11), so the algorithms are compiled for the structure without virtual calls
# (static polymorphism, the C# counterpart of the C++ CRTP classes). The abstract class keeps its
# API and calls the same methods through a forwarding structure, whose static members call the
# virtual methods of the class (dynamic polymorphism), so both share one implementation.
#
# Usage: python3 trees.py <repository root>
import re
import sys
from dataclasses import dataclass, field
from pathlib import Path

ROOT = Path(sys.argv[1])
TREES = ROOT / "csharp/Platform.Collections.Methods/Trees"
ELEMENT_CONSTRAINT = "where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>"
BASE_INTERFACE = "ISizedBinaryTreeMethods"
AVL_INTERFACE = "ISizedAndThreadedAVLBalancedTreeMethods"
BASE_ALGORITHMS = "SizedBinaryTreeAlgorithms"
EXTENSIONS = "SizedBinaryTreeExtensions"

BASE_ACCESSORS = ["GetLeftReference", "GetRightReference", "GetLeft", "GetRight", "GetSize", "SetLeft", "SetRight", "SetSize",
                  "FirstIsToTheLeftOfSecond", "FirstIsToTheRightOfSecond", "PrintNodeValue"]
AVL_ACCESSORS = ["GetLeftIsChild", "SetLeftIsChild", "GetRightIsChild", "SetRightIsChild", "GetBalance", "SetBalance"]
# Static virtual members of the interface; the abstract class keeps them as virtual methods.
OVERRIDABLE = ["GetLeftOrDefault", "GetRightOrDefault", "GetRightest", "GetLeftest", "GetNext", "GetPrevious", "Contains",
               "ClearNode", "ValidateTree", "PrintNode/3", "BeforeAttach", "AfterAttach", "AttachCore", "DetachCore"]
EMPTY_OVERRIDABLE = ["BeforeAttach", "AfterAttach"]
ABSTRACT_STATIC = ["AttachCore", "DetachCore"]
BASE_HELPERS = ["IncrementSize", "DecrementSize", "GetLeftSize", "GetRightSize", "GetSizeOrZero", "FixSize", "LeftRotate",
                "RightRotate", "RebuildComplete", "ValidateSizeBalance", "PrintNode/2"]
OPERATIONS = ["Attach", "Detach", "FixSizes", "ValidateSizes", "ValidateSize", "PrintNodes", "PrintNode/1"]
# Operations of the extension class that dispatch to a static virtual member, so that a structure can call them as methods.
DISPATCHING_OPERATIONS = ["Contains", "ValidateTree"]

TSELF_DOC = (
    '        /// <typeparam name="TSelf">\n'
    '        /// <para>The structure that stores the tree and implements <see cref="{interface}{{TSelf, TElement}}"/>; its accessors and static members are called directly and can be inlined.</para>\n'
    '        /// <para>Структура, которая хранит дерево и реализует <see cref="{interface}{{TSelf, TElement}}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>\n'
    "        /// </typeparam>\n"
)
TELEMENT_DOC = (
    '        /// <typeparam name="TElement">\n'
    "        /// <para>The unsigned integer type of the node indices; zero means no node.</para>\n"
    "        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>\n"
    "        /// </typeparam>\n"
)
TREE_DOC = (
    '        /// <param name="tree">\n'
    "        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>\n"
    "        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>\n"
    "        /// </param>\n"
)


@dataclass
class Member:
    docs: str
    comments: str
    attributes: list
    declaration: str
    body: list | None
    name: str = ""
    modifiers: list = field(default_factory=list)
    result: str = ""
    parameters: list = field(default_factory=list)
    expression: str | None = None

    @property
    def key(self):
        """The name, with the number of parameters for the overloads of PrintNode."""
        return f"{self.name}/{len(self.parameters)}" if self.name == "PrintNode" else self.name

    @property
    def is_method(self):
        return bool(self.name)

    def arguments(self):
        return ", ".join(" ".join(p.split()[:-2] + [p.split()[-1]]) for p in self.parameters)


DECLARATION = re.compile(
    r"^        ((?:(?:public|protected|private|internal|static|virtual|override|abstract|new) )+)((?:ref )?[\w<>\[\]?]+) (\w+)\((.*?)\)\s*(?:=> (.*);)?;?\s*$")


def parse(path):
    """Splits the class of a file into the text before its members, its members and the text after them."""
    lines = path.read_text().split("\n")
    start = next(i for i, line in enumerate(lines) if line.startswith("    public abstract class")) + 2
    end = len(lines) - 1 - lines[::-1].index("    }")
    members, docs, comments, attributes = [], [], [], []
    i = start
    while i < end:
        line = lines[i]
        if line.startswith("        ///"):
            docs.append(line)
        elif line.startswith("        //"):
            comments.append(line)
        elif line.startswith("        ["):
            attributes.append(line)
        elif line.strip():
            body = None
            if not line.rstrip().endswith(";"):
                close = lines.index("        }", i)
                body = lines[i + 1:close + 1]
                i = close
            member = Member("".join(d + "\n" for d in docs), "".join(c + "\n" for c in comments), attributes, line, body)
            match = DECLARATION.match(line)
            if match:
                member.modifiers = match.group(1).split()
                member.result = match.group(2)
                member.name = match.group(3)
                member.parameters = [p.strip() for p in match.group(4).split(",") if p.strip()]
                member.expression = match.group(5)
            members.append(member)
            docs, comments, attributes = [], [], []
        i += 1
    return lines[:start], members, lines[end:]


def find_arity(text, open_index):
    """Counts the arguments of the call whose opening parenthesis is at open_index."""
    depth, count, empty = 0, 1, True
    for character in text[open_index:]:
        if character in "([{":
            depth += 1
        elif character in ")]}":
            depth -= 1
            if depth == 0:
                break
        elif character == "," and depth == 1:
            count += 1
        elif not character.isspace() and depth >= 1:
            empty = False
    return 0 if empty else count


@dataclass
class Context:
    """Says how a call by name is written in the generic code of one algorithms class."""

    algorithms: str
    accessors: list
    overridable: list
    helpers: dict  # key -> class
    privates: list
    stateful: list = field(default_factory=list)


def transform(text, context):
    text = re.sub(r"\n *var path = _path;", "", text)
    def replace(match):
        prefix, name = match.group(1), match.group(2)
        arity = find_arity(text, match.end() - 1)
        key = f"{name}/{arity}" if name == "PrintNode" else name
        if prefix:
            return f"{BASE_ALGORITHMS}.{name}<TSelf, TElement>(ref tree, "
        if name in context.accessors:
            return f"tree.{name}("
        if key in context.overridable:
            return f"TSelf.{name}(ref tree, "
        if name == "GetMaximumBalancedHeight":
            return f"{BASE_ALGORITHMS}.{name}("
        if key in context.helpers:
            owner = context.helpers[key]
            qualifier = "" if owner == context.algorithms else owner + "."
            return f"{qualifier}{name}<TSelf, TElement>(ref tree, "
        if key in OPERATIONS:
            return f"{EXTENSIONS}.{name}<TSelf, TElement>(ref tree, "
        if name in context.stateful:
            return f"{name}<TSelf, TElement>(ref tree, state, "
        if name in context.privates:
            return f"{name}<TSelf, TElement>(ref tree, "
        return match.group(0)

    text = re.sub(r"(?<![\w.])(base\.)?([A-Z]\w*)\(", replace, text)
    text = text.replace("(ref tree, )", "(ref tree)").replace("(ref tree, state, )", "(ref tree, state)")
    text = text.replace("new Step(", "new Step<TElement>(").replace("Step step", "Step<TElement> step")
    for old, new in [("_pathLength", "state.PathLength"), ("_path", "state.Path"), ("_maintenance", "state.Maintenance")]:
        text = re.sub(rf"(?<![\w.]){old}\b", new, text)
    return text


CREFS = {
    "AttachCore": f"{BASE_INTERFACE}{{TSelf, TElement}}.AttachCore",
    "DetachCore": f"{BASE_INTERFACE}{{TSelf, TElement}}.DetachCore",
    "BeforeAttach": f"{BASE_INTERFACE}{{TSelf, TElement}}.BeforeAttach",
    "AfterAttach": f"{BASE_INTERFACE}{{TSelf, TElement}}.AfterAttach",
    "PrintNodeValue": f"{BASE_INTERFACE}{{TSelf, TElement}}.PrintNodeValue",
    "GetLeftOrDefault": f"{BASE_INTERFACE}{{TSelf, TElement}}.GetLeftOrDefault",
    "GetRightOrDefault": f"{BASE_INTERFACE}{{TSelf, TElement}}.GetRightOrDefault",
    "ClearNode": f"{BASE_INTERFACE}{{TSelf, TElement}}.ClearNode",
    "GetSizeOrZero": f"{BASE_ALGORITHMS}.GetSizeOrZero{{TSelf, TElement}}",
    "Attach": f"{EXTENSIONS}.Attach{{TSelf, TElement}}",
}


def retarget(docs):
    return re.sub(r'cref="(\w+)"', lambda m: f'cref="{CREFS.get(m.group(1), m.group(1))}"', docs)


def insert_after_summary(docs, extra):
    marker = "        /// </summary>\n"
    index = docs.index(marker) + len(marker)
    return docs[:index] + extra + docs[index:]


def documents_parameters(member):
    return "<param " in member.docs or not member.parameters


def generic_docs(member, interface, with_tree=True):
    if not member.docs:
        return ""
    # A private method whose parameters are not documented gets no parameter documentation either, as before.
    with_tree = with_tree and documents_parameters(member)
    extra = TSELF_DOC.format(interface=interface) + TELEMENT_DOC + (TREE_DOC if with_tree else "")
    return insert_after_summary(retarget(member.docs), extra)


def constraints(interface, indent="            "):
    return f"{indent}where TSelf : struct, {interface}<TSelf, TElement>\n{indent}{ELEMENT_CONSTRAINT}\n"


def attributes(member, indent="        "):
    return "".join(indent + a.strip() + "\n" for a in member.attributes)


def body_text(member, context):
    if member.expression is not None:
        return f"            => {transform(member.expression, context)};\n"
    return "        {\n" + transform("\n".join(member.body[1:-1]), context) + "\n        }\n"


def generic_parameters(member, extra=""):
    parameters = [re.sub(r"^Step ", "Step<TElement> ", p) for p in member.parameters]
    return ", ".join(["ref TSelf tree"] + ([extra] if extra else []) + parameters)


def static_method(member, interface, context, visibility="public", name=None, extra="", docs=None):
    name = name or member.name
    return (
        (generic_docs(member, interface) if docs is None else docs)
        + member.comments
        + attributes(member)
        + f"        {visibility} static {member.result} {name}<TSelf, TElement>({generic_parameters(member, extra)})\n"
        + constraints(interface)
        + body_text(member, context)
    )


def renting_method(member, interface, cache, create, extra_name):
    """A public method that rents the buffer of the current thread and calls the overload that takes it."""
    arguments = member.arguments()
    return (
        generic_docs(member, interface)
        + f"        public static void {member.name}<TSelf, TElement>({generic_parameters(member)})\n"
        + constraints(interface)
        + "        {\n"
        + f"            var {extra_name} = {cache}<TElement>.Value ?? {create};\n"
        + "            // A nested call, for example from an accessor, gets its own buffer; after an exception the buffer is simply dropped.\n"
        + f"            {cache}<TElement>.Value = null;\n"
        + f"            {member.name}(ref tree, {extra_name}, {arguments});\n"
        + f"            {cache}<TElement>.Value = {extra_name};\n"
        + "        }\n"
    )


def delegate(member, target, extra=""):
    """Replaces the body of a method of the abstract class by a call of the generic method through the forwarder."""
    declaration = member.declaration.split(" => ")[0].rstrip()
    arguments = ", ".join(a for a in ["ref self", extra, member.arguments()] if a)
    call = f"{target}.{member.name}<Forwarder, TElement>({arguments});"
    result = "" if member.result == "void" else ("return ref " if member.result.startswith("ref ") else "return ")
    return (
        member.docs + "".join(a + "\n" for a in member.attributes) + declaration + "\n"
        "        {\n"
        "            var self = new Forwarder(this);\n"
        f"            {result}{call}\n"
        "        }\n"
    )


def keep(member):
    lines = [member.declaration] + (member.body or [])
    return member.docs + member.comments + "".join(a + "\n" for a in member.attributes) + "\n".join(lines) + "\n"


def static_signature(member, self_type):
    parameters = ", ".join([f"ref {self_type} tree"] + member.parameters)
    return f"static {member.result} {member.name}({parameters})"


def interface_member(member, implementation):
    """A static virtual member of the base interface with its default implementation."""
    docs = insert_after_summary(retarget(member.docs), TREE_DOC)
    head = attributes(member) + "        static " + ("abstract " if member.name in ABSTRACT_STATIC else "virtual ")
    head += f"{member.result} {member.name}({', '.join(['ref TSelf tree'] + member.parameters)})"
    if member.name in ABSTRACT_STATIC:
        return docs + head + ";\n"
    if member.name in EMPTY_OVERRIDABLE:
        return docs + head + "\n        {\n        }\n"
    arguments = ", ".join(a for a in ["ref tree", member.arguments()] if a)
    return docs + head + f" => {implementation}.{member.name}<TSelf, TElement>({arguments});\n"


def explicit_implementations(members, implementation, base_interface=BASE_INTERFACE):
    lines = [
        "        // Doxygen misreads the explicit implementations of the static members of the base interface,",
        f"        // so they are hidden from it; they are documented by {base_interface}{{TSelf, TElement}} and by {implementation}.",
        "        //! \\cond",
    ]
    for member in members:
        arguments = ", ".join(a for a in ["ref tree", member.arguments()] if a)
        parameters = ", ".join(["ref TSelf tree"] + [p.replace("nodeToDetach", "node") for p in member.parameters])
        arguments = arguments.replace("nodeToDetach", "node")
        lines += [
            "        /// <inheritdoc/>",
            f"        static {member.result} {base_interface}<TSelf, TElement>.{member.name}({parameters}) => {implementation}.{member.name}<TSelf, TElement>({arguments});",
            "",
        ]
    lines[-1] = "        //! \\endcond"
    return "\n".join(lines) + "\n"


def forwarder(class_name, interface, accessors, statics, hides):
    """A structure that forwards the members of the interface to the members of the abstract class."""
    lines = []
    for member in accessors:
        reference = "ref " if member.result.startswith("ref ") else ""
        arguments = member.arguments()
        lines.append(f"            /// <inheritdoc/>\n            public {member.result} {member.name}({', '.join(member.parameters)}) => {reference}_tree.{member.name}({arguments});\n")
    for member in statics:
        arguments = member.arguments().replace("nodeToDetach", "node")
        parameters = ", ".join(["ref Forwarder tree"] + [p.replace("nodeToDetach", "node") for p in member.parameters])
        lines.append(f"            /// <inheritdoc/>\n            public static {member.result} {member.name}({parameters}) => tree._tree.{member.name}({arguments});\n")
    return (
        "\n        // Doxygen attributes the members of a nested type of a generic class to the outer class,\n"
        "        // so this implementation detail is hidden from it; the C# XML documentation stays complete.\n"
        "        //! \\cond\n"
        "        /// <summary>\n"
        f"        /// <para>Forwards the members of <see cref=\"{interface}{{TSelf, TElement}}\"/> to the members of this class: the accessors to its abstract methods and the static members to its virtual methods, so that the generic algorithms serve this class too (dynamic polymorphism) and its overrides are kept.</para>\n"
        f"        /// <para>Перенаправляет члены <see cref=\"{interface}{{TSelf, TElement}}\"/> членам этого класса: методы доступа — его абстрактным методам, а статические члены — его виртуальным методам, чтобы обобщённые алгоритмы обслуживали и этот класс (динамический полиморфизм) с сохранением его переопределений.</para>\n"
        "        /// </summary>\n"
        f"        internal {'new ' if hides else ''}readonly struct Forwarder : {interface}<Forwarder, TElement>\n        {{\n"
        f"            private readonly {class_name}<TElement> _tree;\n\n"
        "            /// <summary>\n"
        "            /// <para>Creates a forwarder to the members of the tree.</para>\n"
        "            /// <para>Создаёт перенаправитель к членам дерева.</para>\n"
        "            /// </summary>\n"
        '            /// <param name="tree">\n'
        "            /// <para>The tree whose members are called.</para>\n"
        "            /// <para>Дерево, члены которого вызываются.</para>\n"
        "            /// </param>\n"
        f"            public Forwarder({class_name}<TElement> tree) => _tree = tree;\n\n"
        + "\n".join(lines)
        + "        }\n"
        "        //! \\endcond\n"
    )


def write_file(name, usings, body, define=False):
    text = ("//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION\n\n" if define else "")
    text += "".join(f"using {u};\n" for u in usings) + "\nnamespace Platform.Collections.Methods.Trees\n{\n" + body + "}\n"
    (TREES / name).write_text(text)


def type_docs(english, russian, remarks=None, typeparams=("TSelf", "TElement"), interface=BASE_INTERFACE, indent="    "):
    text = f"{indent}/// <summary>\n{indent}/// <para>{english}</para>\n{indent}/// <para>{russian}</para>\n{indent}/// </summary>\n"
    for name in typeparams:
        block = TSELF_DOC.format(interface=interface) if name == "TSelf" else TELEMENT_DOC
        text += block.replace("        ///", f"{indent}///")
    if remarks:
        text += f"{indent}/// <remarks>\n" + "".join(f"{indent}/// <para>{p}</para>\n" for p in remarks) + f"{indent}/// </remarks>\n"
    return text


def join(parts):
    return "\n".join(p for p in parts if p)


def by_key(members):
    return {m.key + ("/ref" if m.name in ("LeftRotate", "RightRotate") and m.parameters[0].startswith("ref ") else ""): m
            for m in members if m.is_method}


# ---------------------------------------------------------------- the base

base_head, base_members, base_tail = parse(TREES / "SizedBinaryTreeMethodsBase.cs")
base = by_key(base_members)
helper_keys = BASE_HELPERS + ["LeftRotate/ref", "RightRotate/ref"]
base_context = Context(BASE_ALGORITHMS, BASE_ACCESSORS, OVERRIDABLE, {k.split("/ref")[0]: BASE_ALGORITHMS for k in helper_keys},
                       ["Fold", "ValidateOrder", "GetLargestChildSize"])

interface_members = [base[n] for n in BASE_ACCESSORS]
write_file(f"{BASE_INTERFACE}.cs", ["System", "System.Numerics", "System.Runtime.CompilerServices", "System.Text"],
    type_docs(
        "Marks a structure that stores a binary search tree whose nodes are identified by indices and keep the sizes of their subtrees: the structure gives access to the storage of the nodes, and the static members are the steps of the algorithms that a tree can replace.",
        "Отмечает структуру, которая хранит двоичное дерево поиска, узлы которого обозначаются индексами и хранят размеры своих поддеревьев: структура предоставляет доступ к хранилищу узлов, а статические члены — это шаги алгоритмов, которые дерево может заменить.",
        [
            f"This is static polymorphism, the counterpart of the C++ classes that take the derived class as a template parameter: the methods of <see cref=\"{BASE_ALGORITHMS}\"/> and <see cref=\"{EXTENSIONS}\"/> are compiled for the structure, so the calls of its accessors and static members are direct and can be inlined, without virtual calls. A structure overrides a static virtual member by declaring a public static method with the same signature.",
            f"Это статический полиморфизм, аналог классов C++, которые принимают производный класс как параметр шаблона: методы <see cref=\"{BASE_ALGORITHMS}\"/> и <see cref=\"{EXTENSIONS}\"/> компилируются для структуры, поэтому вызовы её методов доступа и статических членов прямые и могут быть встроены, без виртуальных вызовов. Структура переопределяет статический виртуальный член, объявляя открытый статический метод с той же сигнатурой.",
            "The abstract class <see cref=\"SizedBinaryTreeMethodsBase{TElement}\"/> is the same tree with dynamic polymorphism: it calls the same methods through a structure that forwards to its abstract and virtual members. The interfaces <see cref=\"ISizeBalancedTreeMethods{TSelf, TElement}\"/>, <see cref=\"IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}\"/> and <see cref=\"ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}\"/> choose the balancing algorithm.",
            "Абстрактный класс <see cref=\"SizedBinaryTreeMethodsBase{TElement}\"/> — то же дерево с динамическим полиморфизмом: он вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам. Интерфейсы <see cref=\"ISizeBalancedTreeMethods{TSelf, TElement}\"/>, <see cref=\"IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}\"/> и <see cref=\"ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}\"/> выбирают алгоритм балансировки.",
        ])
    + f"    public interface {BASE_INTERFACE}<TSelf, TElement>\n" + constraints(BASE_INTERFACE, "        ") + "    {\n"
    + join([retarget(m.docs) + f"        {m.result} {m.name}({', '.join(m.parameters)});\n" for m in interface_members]
           + [interface_member(base[k], BASE_ALGORITHMS) for k in OVERRIDABLE])
    + "    }\n")

algorithm_keys = [k for k in OVERRIDABLE if k not in EMPTY_OVERRIDABLE + ABSTRACT_STATIC] + helper_keys
algorithms = []
for key in algorithm_keys:
    member = base[key]
    algorithms.append(static_method(member, BASE_INTERFACE, base_context))
maximum = base["GetMaximumBalancedHeight"]
algorithms.append(
    insert_after_summary(maximum.docs, TELEMENT_DOC)
    + f"        public static int GetMaximumBalancedHeight<TElement>(TElement size)\n            {ELEMENT_CONSTRAINT}\n"
    + body_text(maximum, base_context))
for name in base_context.privates:
    algorithms.append(static_method(base[name], BASE_INTERFACE, base_context, "private"))
write_file(f"{BASE_ALGORITHMS}.cs", ["System", "System.Numerics", "System.Runtime.CompilerServices", "System.Text"],
    type_docs(
        f"Provides the algorithms of the binary search trees whose nodes keep the sizes of their subtrees for a structure that implements <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>: the default implementations of its static virtual members and the steps that balancing algorithms share, such as the rotations.",
        f"Предоставляет алгоритмы двоичных деревьев поиска, узлы которых хранят размеры своих поддеревьев, для структуры, реализующей <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>: реализации её статических виртуальных членов по умолчанию и шаги, общие для алгоритмов балансировки, например повороты.",
        [
            "The methods are not extension methods, so that an override of a static virtual member cannot be bypassed by accident: an algorithm calls a step through <c>TSelf</c>, and only the default implementation is here.",
            "Методы не являются методами расширения, чтобы переопределение статического виртуального члена нельзя было случайно обойти: алгоритм вызывает шаг через <c>TSelf</c>, а здесь находится только реализация по умолчанию.",
        ], typeparams=())
    + f"    public static class {BASE_ALGORITHMS}\n    {{\n" + join(algorithms) + "    }\n", define=True)

extensions = []
for key in OPERATIONS + ["PrintNodes/2", "PrintNodes/3"]:
    pass
operation_members = [m for m in base_members if m.is_method and m.key in OPERATIONS]
extensions_context = Context(EXTENSIONS, base_context.accessors, base_context.overridable, base_context.helpers, [])
for member in operation_members:
    docs = generic_docs(member, BASE_INTERFACE)
    extensions.append(
        docs + attributes(member)
        + f"        public static {member.result} {member.name}<TSelf, TElement>(ref this TSelf tree{''.join(', ' + p for p in member.parameters)})\n"
        + constraints(BASE_INTERFACE) + body_text(member, extensions_context))
for name in DISPATCHING_OPERATIONS:
    member = base[name]
    arguments = member.arguments()
    extensions.append(
        generic_docs(member, BASE_INTERFACE) + attributes(member)
        + f"        public static {member.result} {name}<TSelf, TElement>(ref this TSelf tree, {', '.join(member.parameters)})\n"
        + constraints(BASE_INTERFACE) + f"            => TSelf.{name}(ref tree, {arguments});\n")
write_file(f"{EXTENSIONS}.cs", ["System", "System.Diagnostics", "System.Numerics", "System.Runtime.CompilerServices", "System.Text"],
    type_docs(
        f"Provides the operations of a binary search tree stored by a structure that implements <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>: attach, detach, validation and printing. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors and static members are direct and can be inlined, without virtual calls.",
        f"Предоставляет операции двоичного дерева поиска, которое хранит структура, реализующая <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>: присоединение, отсоединение, проверку и печать. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа и статических членов прямые и могут быть встроены, без виртуальных вызовов.",
        [
            "The abstract class <see cref=\"SizedBinaryTreeMethodsBase{TElement}\"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.",
            "Абстрактный класс <see cref=\"SizedBinaryTreeMethodsBase{TElement}\"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.",
        ], typeparams=())
    + f"    public static class {EXTENSIONS}\n    {{\n" + join(extensions) + "    }\n", define=True)

# The abstract base class delegates to the generic methods.
parts = []
for member in base_members:
    key = member.key
    if member.name in BASE_ACCESSORS or member.name in ABSTRACT_STATIC or member.name in EMPTY_OVERRIDABLE:
        parts.append(keep(member))
    elif member.name == "GetMaximumBalancedHeight":
        parts.append(member.docs + member.declaration.rstrip() + f" => {BASE_ALGORITHMS}.GetMaximumBalancedHeight(size);\n")
    elif key in OVERRIDABLE or member.name in ("LeftRotate", "RightRotate") or key in BASE_HELPERS:
        parts.append(delegate(member, BASE_ALGORITHMS))
    elif key in OPERATIONS:
        parts.append(delegate(member, EXTENSIONS))
    elif member.name in base_context.privates:
        continue
    else:
        raise SystemExit(f"Unknown member {member.declaration}")
base_statics = [base[k] for k in OVERRIDABLE]
text = "\n".join(base_head) + "\n" + "\n".join(parts) + forwarder(
    "SizedBinaryTreeMethodsBase", BASE_INTERFACE, [base[n] for n in BASE_ACCESSORS], base_statics, False) + "\n".join(base_tail)
(TREES / "SizedBinaryTreeMethodsBase.cs").write_text(text)


# ---------------------------------------------------------------- the derived trees

def derived(class_name, interface, algorithms_name, interface_docs, algorithms_docs, overrides, helpers, state=None):
    head, members, tail = parse(TREES / f"{class_name}.cs")
    by_name = by_key(members)
    privates = [m.name for m in members if m.is_method and "private" in m.modifiers]
    helper_map = {k: BASE_ALGORITHMS for k in BASE_HELPERS + ["LeftRotate", "RightRotate"]}
    helper_map.update({h: algorithms_name for h in helpers})
    accessors = BASE_ACCESSORS + (AVL_ACCESSORS if interface == AVL_INTERFACE else [])
    stateful = state["stateful"] if state else []
    context = Context(algorithms_name, accessors, OVERRIDABLE, helper_map, privates, stateful)
    constraint_interface = AVL_INTERFACE if interface == AVL_INTERFACE else BASE_INTERFACE

    # The interface.
    own_accessors = [by_name[n] for n in AVL_ACCESSORS] if interface == AVL_INTERFACE else []
    interface_text = (
        interface_docs + f"    public interface {interface}<TSelf, TElement> : {BASE_INTERFACE}<TSelf, TElement>\n"
        + constraints(interface, "        ") + "    {\n"
        + join([retarget(m.docs) + f"        {m.result} {m.name}({', '.join(m.parameters)});\n" for m in own_accessors]
               + [explicit_implementations([by_name[k] for k in overrides], algorithms_name)])
        + "    }\n")
    usings = ["System.Numerics", "System.Runtime.CompilerServices"] + (["System.Text"] if interface == AVL_INTERFACE else [])
    write_file(f"{interface}.cs", usings, interface_text)

    # The algorithms.
    methods = []
    for member in members:
        if not member.is_method or member.name in accessors:
            continue
        if member.key in overrides or member.name in helpers:
            if state and member.name in state["renting"]:
                methods.append(renting_method(member, constraint_interface, state["cache"], state["create"], state["argument"]))
                docs = member.docs and generic_docs(member, constraint_interface)
                docs = insert_after_summary(docs, state["doc"])
                methods.append(static_method(member, constraint_interface, context, "internal", extra=state["parameter"], docs=docs))
            else:
                methods.append(static_method(member, constraint_interface, context))
        elif member.name in privates:
            extra = state["parameter"] if state and member.name in stateful else ""
            docs = member.docs and generic_docs(member, constraint_interface)
            if extra and docs and documents_parameters(member):
                docs = insert_after_summary(docs, state["doc"])
            methods.append(static_method(member, constraint_interface, context, "private", extra=extra, docs=docs))
    if state:
        methods.append(state["types"])
    usings = ["System", "System.Numerics", "System.Runtime.CompilerServices", "System.Text"] + (["Platform.Reflection"] if interface == AVL_INTERFACE else [])
    write_file(f"{algorithms_name}.cs", usings,
               algorithms_docs + f"    public static class {algorithms_name}\n    {{\n" + join(methods) + "    }\n")

    # The abstract class delegates to the algorithms.
    parts = []
    for member in members:
        if state and not member.is_method and member.declaration.strip().startswith(state["fields"]):
            continue
        if not member.is_method or member.name in accessors or member.name in ("BeforeAttach", "AfterAttach"):
            parts.append(keep(member))
        elif member.key in overrides or member.name in helpers:
            extra = state["field"] if state and member.name in state["renting"] else ""
            parts.append(delegate(member, algorithms_name, extra))
        elif member.name in privates:
            continue
        else:
            raise SystemExit(f"Unknown member {member.declaration}")
    if state:
        parts.insert(0, state["declaration"])
    text = "\n".join(head) + "\n" + "\n".join(parts)
    if interface == AVL_INTERFACE:
        text += forwarder(class_name, interface, [base[n] for n in BASE_ACCESSORS] + own_accessors, base_statics, True)
    (TREES / f"{class_name}.cs").write_text(text + "\n".join(tail))


SBT_OVERRIDES = ["ValidateTree", "AttachCore", "DetachCore"]


def sbt_interface_docs(english, russian, class_name, algorithms_name, extra_remarks=()):
    return type_docs(
        f"Marks a structure that stores a {english} and gives access to the storage of its nodes; the methods of <see cref=\"{EXTENSIONS}\"/> attach and detach the nodes with <see cref=\"{algorithms_name}\"/>.",
        f"Отмечает структуру, которая хранит {russian} и предоставляет доступ к хранилищу его узлов; методы <see cref=\"{EXTENSIONS}\"/> присоединяют и отсоединяют узлы с помощью <see cref=\"{algorithms_name}\"/>.",
        [
            f"Like the choice of a base class in C++, the interface chooses the algorithm: it implements the static members <c>AttachCore</c>, <c>DetachCore</c> and <c>ValidateTree</c> of <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>. The abstract class <see cref=\"{class_name}{{TElement}}\"/> is the same tree with dynamic polymorphism.",
            f"Как выбор базового класса в C++, интерфейс выбирает алгоритм: он реализует статические члены <c>AttachCore</c>, <c>DetachCore</c> и <c>ValidateTree</c> интерфейса <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>. Абстрактный класс <see cref=\"{class_name}{{TElement}}\"/> — то же дерево с динамическим полиморфизмом.",
            *extra_remarks,
        ], interface=f"I{class_name}")


def algorithms_docs(english, russian, class_name, interface, extra_remarks=()):
    return type_docs(
        f"Provides the {english} for a structure that implements <see cref=\"{interface}{{TSelf, TElement}}\"/>; the structure gets them through the static members that <see cref=\"I{class_name}{{TSelf, TElement}}\"/> implements.",
        f"Предоставляет {russian} для структуры, реализующей <see cref=\"{interface}{{TSelf, TElement}}\"/>; структура получает их через статические члены, которые реализует <see cref=\"I{class_name}{{TSelf, TElement}}\"/>.",
        [
            f"The abstract class <see cref=\"{class_name}{{TElement}}\"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.",
            f"Абстрактный класс <see cref=\"{class_name}{{TElement}}\"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.",
            *extra_remarks,
        ], typeparams=())


derived("SizeBalancedTreeMethods", "ISizeBalancedTreeMethods", "SizeBalancedTreeAlgorithms",
        sbt_interface_docs("size balanced tree (Chen Qifeng, \"Size Balanced Tree\", 2006)", "дерево, сбалансированное по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006),",
                           "SizeBalancedTreeMethods", "SizeBalancedTreeAlgorithms"),
        algorithms_docs("attach, detach and validation of the size balanced tree (Chen Qifeng, \"Size Balanced Tree\", 2006)",
                        "присоединение, отсоединение и проверку дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006),",
                        "SizeBalancedTreeMethods", BASE_INTERFACE),
        SBT_OVERRIDES, [])

STEP_DOCS = """        /// <summary>
        /// <para>A position in the tree and the side to check there.</para>
        /// <para>Позиция в дереве и сторона, которую нужно там проверить.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="Parent">
        /// <para>The parent of the position, or zero for the root position.</para>
        /// <para>Родитель позиции или ноль для позиции корня.</para>
        /// </param>
        /// <param name="IsLeft">
        /// <para>Whether the position is the left child of the parent.</para>
        /// <para>Является ли позиция левым потомком родителя.</para>
        /// </param>
        /// <param name="LeftMayBeHeavy">
        /// <para>Whether the left side of the subtree at the position may have become too heavy; otherwise the right side.</para>
        /// <para>Могла ли левая сторона поддерева в этой позиции стать слишком тяжёлой; иначе правая сторона.</para>
        /// </param>
        internal readonly record struct Step<TElement>(TElement Parent, bool IsLeft, bool LeftMayBeHeavy);

        /// <summary>
        /// <para>The explicit stacks of an attach or a detach; they are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.</para>
        /// <para>Явные стеки присоединения или отсоединения; они используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        internal sealed class State<TElement>
        {
            /// <summary>
            /// <para>The path from the root: the positions that the operation passed and the sides to check there.</para>
            /// <para>Путь от корня: позиции, которые прошла операция, и стороны, которые там нужно проверить.</para>
            /// </summary>
            public Step<TElement>[] Path = new Step<TElement>[64];

            /// <summary>
            /// <para>The number of the steps in <see cref="Path"/>.</para>
            /// <para>Число шагов в <see cref="Path"/>.</para>
            /// </summary>
            public int PathLength;

            /// <summary>
            /// <para>The pending <c>Maintain</c> steps. Usually only a few are pending at once (at most 11 in the tests), so this stack starts small and grows when needed.</para>
            /// <para>Ожидающие шаги <c>Maintain</c>. Обычно одновременно ожидают лишь несколько шагов (не более 11 в тестах), поэтому этот стек начинается маленьким и растёт при необходимости.</para>
            /// </summary>
            public Step<TElement>[] Maintenance = new Step<TElement>[8];
        }

        /// <summary>
        /// <para>Keeps the stacks of the current thread between the operations of the structures.</para>
        /// <para>Хранит стеки текущего потока между операциями структур.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static class StateCache<TElement>
        {
            /// <summary>
            /// <para>The stacks that no operation of the current thread uses now, or <see langword="null"/>.</para>
            /// <para>Стеки, которые сейчас не использует ни одна операция текущего потока, или <see langword="null"/>.</para>
            /// </summary>
            [ThreadStatic]
            internal static State<TElement>? Value;
        }
"""

STATE_DOC = """        /// <param name="state">
        /// <para>The stacks of the operation.</para>
        /// <para>Стеки операции.</para>
        /// </param>
"""

derived("RecursionlessSizeBalancedTreeMethods", "IRecursionlessSizeBalancedTreeMethods", "RecursionlessSizeBalancedTreeAlgorithms",
        sbt_interface_docs("size balanced tree whose operations do not use recursion", "дерево, сбалансированное по размеру, операции которого не используют рекурсию,",
                           "RecursionlessSizeBalancedTreeMethods", "RecursionlessSizeBalancedTreeAlgorithms"),
        algorithms_docs("attach, detach and validation of the size balanced tree without recursion",
                        "присоединение, отсоединение и проверку дерева, сбалансированного по размеру, без рекурсии",
                        "RecursionlessSizeBalancedTreeMethods", BASE_INTERFACE,
                        ["The explicit stacks of the operations of the structures belong to the current thread and are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.",
                         "Явные стеки операций структур принадлежат текущему потоку и используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева."]),
        SBT_OVERRIDES, [],
        {
            "stateful": ["PushPath", "MaintainPath", "MaintainAttachPath", "Maintain", "MaintainRotated"],
            "renting": ["AttachCore", "DetachCore"],
            "cache": "StateCache", "create": "new State<TElement>()", "argument": "state",
            "parameter": "State<TElement> state", "doc": STATE_DOC, "types": STEP_DOCS,
            "field": "_state",
            "fields": ("private readonly record struct Step", "private Step[] _path", "private int _pathLength", "private Step[] _maintenance"),
            "declaration": """        /// <summary>
        /// <para>The explicit stacks of an attach or a detach; they belong to the instance and are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.</para>
        /// <para>Явные стеки присоединения или отсоединения; они принадлежат экземпляру и используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева.</para>
        /// </summary>
        private readonly RecursionlessSizeBalancedTreeAlgorithms.State<TElement> _state = new();
""",
        })

PATH_TYPES = """        /// <summary>
        /// <para>Creates the buffer of the path from the root that an attach or a detach walks; it is long enough for the highest AVL tree with as many nodes as <typeparamref name="TElement"/> can count. Its first element always stays zero.</para>
        /// <para>Создаёт буфер пути от корня, который проходит присоединение или отсоединение; он достаточно длинный для самого высокого АВЛ-дерева с таким числом узлов, которое может сосчитать <typeparamref name="TElement"/>. Его первый элемент всегда остаётся нулём.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <returns>
        /// <para>The new buffer of the path.</para>
        /// <para>Новый буфер пути.</para>
        /// </returns>
        internal static TElement[] CreatePath<TElement>() => new TElement[11 * NumericType<TElement>.BytesSize + 4];

        /// <summary>
        /// <para>Keeps the path buffer of the current thread between the operations of the structures.</para>
        /// <para>Хранит буфер пути текущего потока между операциями структур.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static class PathCache<TElement>
        {
            /// <summary>
            /// <para>The path buffer that no operation of the current thread uses now, or <see langword="null"/>.</para>
            /// <para>Буфер пути, который сейчас не использует ни одна операция текущего потока, или <see langword="null"/>.</para>
            /// </summary>
            [ThreadStatic]
            internal static TElement[]? Value;
        }
"""

PATH_DOC = """        /// <param name="path">
        /// <para>The buffer of the path from the root, created by <see cref="CreatePath{TElement}"/>; its first element is zero.</para>
        /// <para>Буфер пути от корня, созданный <see cref="CreatePath{TElement}"/>; его первый элемент равен нулю.</para>
        /// </param>
"""

AVL_OVERRIDES = ["GetRightest", "GetLeftest", "Contains", "PrintNode/3", "ValidateTree", "GetLeftOrDefault", "GetRightOrDefault",
                 "AttachCore", "DetachCore", "GetNext", "GetPrevious", "ClearNode"]
derived("SizedAndThreadedAVLBalancedTreeMethods", AVL_INTERFACE, "SizedAndThreadedAVLBalancedTreeAlgorithms",
        type_docs(
            f"Marks a structure that stores a threaded AVL tree that keeps the sizes of its subtrees, and gives access to the storage of its nodes, including the balances and the flags that tell children from threads; the methods of <see cref=\"{EXTENSIONS}\"/> attach and detach the nodes with <see cref=\"SizedAndThreadedAVLBalancedTreeAlgorithms\"/>.",
            f"Отмечает структуру, которая хранит прошитое АВЛ-дерево, хранящее размеры своих поддеревьев, и предоставляет доступ к хранилищу его узлов, включая балансы и флаги, отличающие потомков от нитей; методы <see cref=\"{EXTENSIONS}\"/> присоединяют и отсоединяют узлы с помощью <see cref=\"SizedAndThreadedAVLBalancedTreeAlgorithms\"/>.",
            [
                f"Like the choice of a base class in C++, the interface chooses the algorithm: it implements the static members of <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/> that follow the threads. The abstract class <see cref=\"SizedAndThreadedAVLBalancedTreeMethods{{TElement}}\"/> is the same tree with dynamic polymorphism.",
                f"Как выбор базового класса в C++, интерфейс выбирает алгоритм: он реализует статические члены интерфейса <see cref=\"{BASE_INTERFACE}{{TSelf, TElement}}\"/>, которые следуют по нитям. Абстрактный класс <see cref=\"SizedAndThreadedAVLBalancedTreeMethods{{TElement}}\"/> — то же дерево с динамическим полиморфизмом.",
            ], interface=AVL_INTERFACE),
        algorithms_docs("algorithms of the threaded AVL tree that keeps the sizes of its subtrees",
                        "алгоритмы прошитого АВЛ-дерева, хранящего размеры своих поддеревьев,",
                        "SizedAndThreadedAVLBalancedTreeMethods", AVL_INTERFACE,
                        ["The path buffer of the operations of the structures belongs to the current thread and is reused, so the operations allocate nothing.",
                         "Буфер пути операций структур принадлежит текущему потоку и используется повторно, поэтому операции ничего не выделяют."]),
        AVL_OVERRIDES, ["IncrementBalance", "DecrementBalance", "LeftRotateWithBalance", "RightRotateWithBalance"],
        {
            "stateful": [],
            "renting": ["AttachCore", "DetachCore"],
            "cache": "PathCache", "create": "CreatePath<TElement>()", "argument": "path",
            "parameter": "TElement[] path", "doc": PATH_DOC, "types": PATH_TYPES,
            "field": "_path",
            "fields": ("private static readonly int _maxPath", "private readonly TElement[] _path"),
            "declaration": """        /// <summary>
        /// <para>The path from the root that an attach or a detach walks; it belongs to the instance and is reused, so the operations allocate nothing. Its first element always stays zero.</para>
        /// <para>Путь от корня, который проходит присоединение или отсоединение; он принадлежит экземпляру и используется повторно, поэтому операции ничего не выделяют. Его первый элемент всегда остаётся нулём.</para>
        /// </summary>
        private readonly TElement[] _path = SizedAndThreadedAVLBalancedTreeAlgorithms.CreatePath<TElement>();
""",
        })
