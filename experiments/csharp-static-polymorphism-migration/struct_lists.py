"""Generate the struct test lists of the C# tests from the class test lists."""
# Every class list of DoublyLinkedLists.cs becomes a struct that implements the
# interface of its kind, so the same theories check the static (struct) and the
# dynamic (class) polymorphism of the list algorithms.
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2] / "csharp" / "Platform.Collections.Methods.Tests"
source = (ROOT / "DoublyLinkedLists.cs").read_text()
BLOCK = re.compile(r"(    /// <summary>\n(?:    ///[^\n]*\n)+)    public class (\w+) : (\w+)<uint>(, IInspectableList)?\n    \{\n(.*?)\n    \}\n", re.S)
SUMMARY = {
    "AbsoluteCircular": ("A single circular doubly linked list stored by a structure", "Один кольцевой двусвязный список, хранимый структурой"),
    "AbsoluteOpen": ("A single open doubly linked list stored by a structure", "Один незамкнутый двусвязный список, хранимый структурой"),
    "RelativeCircular": ("Several circular lists stored by a structure", "Несколько кольцевых списков, хранимых структурой"),
    "RelativeOpen": ("Several open lists stored by a structure", "Несколько незамкнутых списков, хранимых структурой"),
}
ATTACH = [
    ("AttachBefore", "uint baseElement, uint newElement", "baseElement, newElement"),
    ("AttachAfter", "uint baseElement, uint newElement", "baseElement, newElement"),
    ("AttachAsFirst", "uint element", "element"),
    ("AttachAsLast", "uint element", "element"),
    ("Detach", "uint element", "element"),
]
out = []
for doc, name, base, inspectable, body in BLOCK.findall(source):
    kind = name.removesuffix("DoublyLinkedList")
    struct = f"Struct{name}"
    en, ru = SUMMARY[kind]
    if kind.startswith("Absolute"):
        en += " that keeps the links in two arrays and the first element, the last element and the size in its own fields, so the extension methods must change it by reference"
        ru += ", которая хранит ссылки в двух массивах, а первый элемент, последний элемент и размер — в собственных полях, поэтому методы расширения должны изменять её по ссылке"
    else:
        en += " that keeps the links, the first and last elements and the sizes in arrays; each list is identified by its head element"
        ru += ", которая хранит ссылки, первые и последние элементы и размеры в массивах; каждый список определяется своим головным элементом"
    en += f"; the list tests check <see cref=\"{kind}DoublyLinkedListExtensions\"/> through it, the static polymorphism counterpart of <see cref=\"{name}\"/>."
    ru += f"; через неё тесты списков проверяют <see cref=\"{kind}DoublyLinkedListExtensions\"/> — аналог <see cref=\"{name}\"/> со статическим полиморфизмом."
    body = body.replace("protected override ", "public ")
    body = body.replace(f"public {name}(", f"public {struct}(")
    body = body.replace(f"private readonly {name} _list;", f"private {struct} _list;")
    body = body.replace(f"public View({name} list", f"public View({struct} list")
    if inspectable:
        explicit = "\n".join(
            f"\n        /// <inheritdoc/>\n        void IInspectableList.{method}({params}) => this.{method}({args});"
            for method, params, args in ATTACH)
        # Doxygen reads an explicit interface implementation as a member without a return type
        # and warns about it even when it is documented, so these lines are hidden from it.
        body += ("\n\n        // Doxygen misreads explicit interface implementations, so they are hidden from it;"
                 "\n        // the members are documented by IInspectableList.\n        //! \\cond"
                 + explicit + "\n        //! \\endcond")
    out.append(f"""    /// <summary>
    /// <para>{en}</para>
    /// <para>{ru}</para>
    /// </summary>
    public struct {struct} : I{base}<uint>{inspectable}
    {{
{body}
    }}
""")
(ROOT / "StructDoublyLinkedLists.cs").write_text(
    "using Platform.Collections.Methods.Lists;\n\nnamespace Platform.Collections.Methods.Tests\n{\n" + "\n".join(out) + "}\n")
print(len(out), "structs")
