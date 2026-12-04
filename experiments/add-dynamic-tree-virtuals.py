"""
Adds to the dynamic tree methods the virtual members that are virtual or abstract in C#.

Usage: python3 experiments/add-dynamic-tree-virtuals.py <header> <last declaration of the class, after which the members are added>
"""
import sys

path, closing = sys.argv[1], sys.argv[2]

def doc(summary_en, summary_ru, params=(), returns=None):
    lines = ["        /// <summary>", f"        /// <para>{summary_en}</para>", f"        /// <para>{summary_ru}</para>", "        /// </summary>"]
    for name, en, ru in params:
        lines += [f'        /// <param name="{name}">', f"        /// <para>{en}</para>", f"        /// <para>{ru}</para>", "        /// </param>"]
    if returns:
        lines += ["        /// <returns>", f"        /// <para>{returns[0]}</para>", f"        /// <para>{returns[1]}</para>", "        /// </returns>"]
    return "\n".join(lines) + "\n"

NODE = ("node", "The node.", "Узел.")
NODE_OR_ZERO = ("node", "The node, or zero for no node.", "Узел или ноль, если узла нет.")
ROOT_PTR = ("root", "The pointer to the root of the tree; it receives the new root when the root changes.", "Указатель на корень дерева; в него записывается новый корень, когда корень меняется.")
SB = ("sb", "The string that receives the text.", "Строка, которая получает текст.")
LEVEL = ("level", "The depth of the node, which is the number of tabs before it.", "Глубина узла, равная числу табуляций перед ним.")
CALLS_EN = "The base implementation calls the same method of the static methods; a derived class can override it, as in C#."
CALLS_RU = "Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#."

members = [
    (doc(f"Returns the left child of the node, or zero if the node is zero or has no left child. {CALLS_EN}", f"Возвращает левого потомка узла или ноль, если узел равен нулю или не имеет левого потомка. {CALLS_RU}", [NODE_OR_ZERO], ("The left child of the node, or zero.", "Левый потомок узла или ноль.")),
     "protected: virtual TElement GetLeftOrDefault(TElement node) { return base::GetLeftOrDefault(node); }"),
    (doc(f"Returns the right child of the node, or zero if the node is zero or has no right child. {CALLS_EN}", f"Возвращает правого потомка узла или ноль, если узел равен нулю или не имеет правого потомка. {CALLS_RU}", [NODE_OR_ZERO], ("The right child of the node, or zero.", "Правый потомок узла или ноль.")),
     "protected: virtual TElement GetRightOrDefault(TElement node) { return base::GetRightOrDefault(node); }"),
    (doc(f"Returns the rightmost node of the subtree. {CALLS_EN}", f"Возвращает самый правый узел поддерева. {CALLS_RU}", [("current", "The root of the subtree; it must not be zero.", "Корень поддерева; он не должен быть равен нулю.")], ("The node with the largest key in the subtree.", "Узел с наибольшим ключом в поддереве.")),
     "protected: virtual TElement GetRightest(TElement current) { return base::GetRightest(current); }"),
    (doc(f"Returns the leftmost node of the subtree. {CALLS_EN}", f"Возвращает самый левый узел поддерева. {CALLS_RU}", [("current", "The root of the subtree; it must not be zero.", "Корень поддерева; он не должен быть равен нулю.")], ("The node with the smallest key in the subtree.", "Узел с наименьшим ключом в поддереве.")),
     "protected: virtual TElement GetLeftest(TElement current) { return base::GetLeftest(current); }"),
    (doc(f"Returns the node that follows the node in the key order within its subtree. {CALLS_EN}", f"Возвращает узел, следующий за узлом в порядке ключей в пределах его поддерева. {CALLS_RU}", [NODE], ("The next node.", "Следующий узел.")),
     "protected: virtual TElement GetNext(TElement node) { return base::GetNext(node); }"),
    (doc(f"Returns the node that precedes the node in the key order within its subtree. {CALLS_EN}", f"Возвращает узел, предшествующий узлу в порядке ключей в пределах его поддерева. {CALLS_RU}", [NODE], ("The previous node.", "Предыдущий узел.")),
     "protected: virtual TElement GetPrevious(TElement node) { return base::GetPrevious(node); }"),
    (doc(f"Checks whether the tree contains a node with the key of the node. {CALLS_EN}", f"Проверяет, содержит ли дерево узел с ключом узла. {CALLS_RU}", [("node", "The node whose key is searched for.", "Узел, ключ которого ищется."), ("root", "The root of the tree, or zero for an empty tree.", "Корень дерева или ноль для пустого дерева.")], ("True if the tree contains a node with the same key; otherwise, false.", "True, если дерево содержит узел с тем же ключом; иначе false.")),
     "public: virtual bool Contains(TElement node, TElement root) { return base::Contains(node, root); }"),
    (doc(f"Clears the links and the size of the node. {CALLS_EN}", f"Обнуляет ссылки и размер узла. {CALLS_RU}", [NODE]),
     "protected: virtual void ClearNode(TElement node) { base::ClearNode(node); }"),
    (doc(f"Is called at the start of every Attach, before the tree changes. {CALLS_EN}", f"Вызывается в начале каждого Attach, до изменения дерева. {CALLS_RU}"),
     "protected: virtual void BeforeAttach() { base::BeforeAttach(); }"),
    (doc(f"Inserts the node into a non-empty tree and rebalances the tree. {CALLS_EN}", f"Вставляет узел в непустое дерево и перебалансирует дерево. {CALLS_RU}", [ROOT_PTR, ("node", "The node to attach.", "Присоединяемый узел.")]),
     "protected: virtual void AttachCore(TElement* root, TElement node) { base::AttachCore(root, node); }"),
    (doc(f"Is called at the end of every Attach that succeeds. {CALLS_EN}", f"Вызывается в конце каждого успешного Attach. {CALLS_RU}"),
     "protected: virtual void AfterAttach() { base::AfterAttach(); }"),
    (doc(f"Removes the node from the tree and rebalances the tree. {CALLS_EN}", f"Удаляет узел из дерева и перебалансирует дерево. {CALLS_RU}", [ROOT_PTR, ("node", "The node to detach.", "Отсоединяемый узел.")]),
     "protected: virtual void DetachCore(TElement* root, TElement node) { base::DetachCore(root, node); }"),
    (doc(f"Throws an exception if the tree breaks one of its rules. {CALLS_EN}", f"Выбрасывает исключение, если дерево нарушает одно из своих правил. {CALLS_RU}", [("root", "The root of the tree, or zero for an empty tree.", "Корень дерева или ноль для пустого дерева.")]).replace("        /// </param>\n", "        /// </param>\n        /// <exception cref=\"std::runtime_error\">\n        /// <para>When the tree breaks one of its rules.</para>\n        /// <para>Если дерево нарушает одно из своих правил.</para>\n        /// </exception>\n"),
     "public: virtual void ValidateTree(TElement root) { base::ValidateTree(root); }"),
    (doc("Returns the text of one node without indentation, as PrintNode(node, sb, level) prints it.", "Возвращает текст одного узла без отступа, как его печатает PrintNode(node, sb, level).", [("node", "The node to print; it must not be zero.", "Печатаемый узел; он не должен быть равен нулю.")], ("The text of the node.", "Текст узла.")),
     "public: std::string PrintNode(TElement node) { return base::PrintNode(node); }"),
    (doc("Appends the text of one node to the string without indentation.", "Добавляет текст одного узла к строке без отступа.", [("node", "The node to print; it must not be zero.", "Печатаемый узел; он не должен быть равен нулю."), SB]),
     "protected: void PrintNode(TElement node, std::string& sb) { base::PrintNode(node, sb); }"),
    (doc(f"Appends the text of one node to the string. {CALLS_EN}", f"Добавляет текст одного узла к строке. {CALLS_RU}", [("node", "The node to print; it must not be zero.", "Печатаемый узел; он не должен быть равен нулю."), SB, LEVEL]),
     "protected: virtual void PrintNode(TElement node, std::string& sb, int level) { base::PrintNode(node, sb, level); }"),
    (doc("Appends the value of the node to its text in PrintNodes and PrintNode.", "Добавляет значение узла к его тексту в PrintNodes и PrintNode.", [("node", "The node.", "Узел."), SB]),
     "protected: virtual void PrintNodeValue(TElement node, std::string& sb) = 0;"),
]

raw = open(path, "rb").read()
bom = raw.startswith(b"\xef\xbb\xbf")
source = raw.decode("utf-8-sig")
assert source.count(closing) == 1, closing
block = "".join(f"\n{comment}        {declaration}\n" for comment, declaration in members)
source = source.replace(closing, closing + block, 1)
open(path, "wb").write((b"\xef\xbb\xbf" if bom else b"") + source.encode())
