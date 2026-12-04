# Generates csharp/Platform.Collections.Methods.Tests/StructTrees.cs (kept in experiments for reuse).
import sys
from pathlib import Path

ACCESSORS = """        /// <inheritdoc/>
        public ref uint GetLeftReference(uint node) => ref _left[node];

        /// <inheritdoc/>
        public ref uint GetRightReference(uint node) => ref _right[node];

        /// <inheritdoc/>
        public uint GetLeft(uint node) => _left[node];

        /// <inheritdoc/>
        public uint GetRight(uint node) => _right[node];

        /// <inheritdoc/>
        public uint GetSize(uint node) => _size[node];

        /// <inheritdoc/>
        public void SetLeft(uint node, uint left) => _left[node] = left;

        /// <inheritdoc/>
        public void SetRight(uint node, uint right) => _right[node] = right;

        /// <inheritdoc/>
        public void SetSize(uint node, uint size) => _size[node] = size;

{compare}
        /// <inheritdoc/>
        public bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;

        /// <inheritdoc/>
        public void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);

        /// <inheritdoc/>
        public uint LeftOf(uint node) => StructTreeInspection.LeftOf(ref this, node);

        /// <inheritdoc/>
        public uint RightOf(uint node) => StructTreeInspection.RightOf(ref this, node);

        /// <inheritdoc/>
        public uint SizeOf(uint node) => StructTreeInspection.SizeOf(ref this, node);
"""

PLAIN_COMPARE = """        /// <inheritdoc/>
        public bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;
"""

HOOKED_COMPARE = """        /// <summary>
        /// <para>Calls <see cref="OnCompare"/>, if it is set, and then compares the indices of the nodes.</para>
        /// <para>Вызывает <see cref="OnCompare"/>, если он задан, а затем сравнивает индексы узлов.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The first node.</para>
        /// <para>Первый узел.</para>
        /// </param>
        /// <param name="second">
        /// <para>The second node.</para>
        /// <para>Второй узел.</para>
        /// </param>
        /// <returns>
        /// <para>Whether the index of the first node is less than the index of the second one.</para>
        /// <para>Меньше ли индекс первого узла индекса второго.</para>
        /// </returns>
        public bool FirstIsToTheLeftOfSecond(uint first, uint second)
        {
            OnCompare?.Invoke();
            return first < second;
        }
"""

ON_COMPARE = """        /// <summary>
        /// <para>Is called by every comparison of two nodes, so a test can run another tree operation in the middle of an attach or a detach.</para>
        /// <para>Вызывается при каждом сравнении двух узлов, чтобы тест мог выполнить другую операцию с деревом посреди присоединения или отсоединения.</para>
        /// </summary>
        /// <value>
        /// <para>The action to call, or <see langword="null"/>.</para>
        /// <para>Вызываемое действие или <see langword="null"/>.</para>
        /// </value>
        public Action? OnCompare { get; set; }

"""

CONSTRUCTOR = """        /// <summary>
        /// <para>Creates an empty tree.</para>
        /// <para>Создаёт пустое дерево.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays; the nodes are 1..capacity - 1 and zero means no node.</para>
        /// <para>Длина массивов узлов; узлы — это 1..capacity - 1, а ноль означает отсутствие узла.</para>
        /// </param>
"""


def struct(name, interface, summary_en, summary_ru, extra_fields="", extra_init="", extra_members="", compare=PLAIN_COMPARE, after_ctor=""):
    arrays = "_left, _right, _size" + extra_init.split("|")[0]
    news = "new uint[capacity], new uint[capacity], new uint[capacity]" + (extra_init.split("|")[1] if extra_init else "")
    return f"""    /// <summary>
    /// <para>{summary_en}</para>
    /// <para>{summary_ru}</para>
    /// </summary>
    public struct {name} : {interface}<{name}, uint>, IInspectableTree<uint>
    {{
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;
{extra_fields}
{CONSTRUCTOR}        public {name}(int capacity)
        {{
            ({arrays}) = ({news});
{after_ctor}        }}

{extra_members}{ACCESSORS.replace("{compare}", compare)}    }}
"""


SBT_MEMBERS = """        /// <summary>
        /// <para>Counts the attaches like the protected <c>attachCount</c> field of <see cref="SizeBalancedTreeMethods{TElement}"/>: <see cref="BeforeAttach"/> increases it and <see cref="AfterAttach"/> resets it to zero when it is greater than one.</para>
        /// <para>Считает присоединения, как защищённое поле <c>attachCount</c> класса <see cref="SizeBalancedTreeMethods{TElement}"/>: <see cref="BeforeAttach"/> увеличивает его, а <see cref="AfterAttach"/> сбрасывает его в ноль, когда он больше единицы.</para>
        /// </summary>
        /// <value>
        /// <para>1, 0, 1, 0 and so on after the attaches.</para>
        /// <para>1, 0, 1, 0 и так далее после присоединений.</para>
        /// </value>
        public int AttachCount { get; private set; }

        /// <summary>
        /// <para>Increases <see cref="AttachCount"/> at the start of every attach; this static method overrides the static virtual member of the interface.</para>
        /// <para>Увеличивает <see cref="AttachCount"/> в начале каждого присоединения; этот статический метод переопределяет статический виртуальный член интерфейса.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The tree that is attached to.</para>
        /// <para>Дерево, к которому выполняется присоединение.</para>
        /// </param>
        public static void BeforeAttach(ref StructSizeBalancedTree tree) => tree.AttachCount++;

        /// <summary>
        /// <para>Resets <see cref="AttachCount"/> to zero at the end of an attach when it is greater than one; this static method overrides the static virtual member of the interface.</para>
        /// <para>Сбрасывает <see cref="AttachCount"/> в ноль в конце присоединения, когда он больше единицы; этот статический метод переопределяет статический виртуальный член интерфейса.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The tree that was attached to.</para>
        /// <para>Дерево, к которому выполнялось присоединение.</para>
        /// </param>
        public static void AfterAttach(ref StructSizeBalancedTree tree)
        {
            if (tree.AttachCount > 1)
            {
                tree.AttachCount = 0;
            }
        }

"""

AVL_FIELDS = """        private readonly bool[] _leftIsChild;
        private readonly bool[] _rightIsChild;
        private readonly sbyte[] _balance;
"""

AVL_ACCESSORS = """        /// <inheritdoc/>
        public bool GetLeftIsChild(uint node) => _leftIsChild[node];

        /// <inheritdoc/>
        public void SetLeftIsChild(uint node, bool value) => _leftIsChild[node] = value;

        /// <inheritdoc/>
        public bool GetRightIsChild(uint node) => _rightIsChild[node];

        /// <inheritdoc/>
        public void SetRightIsChild(uint node, bool value) => _rightIsChild[node] = value;

        /// <inheritdoc/>
        public sbyte GetBalance(uint node) => _balance[node];

        /// <inheritdoc/>
        public void SetBalance(uint node, sbyte value) => _balance[node] = value;

"""

INSPECTION = """    /// <summary>
    /// <para>Reads the trees stored by structures through the static members of their interfaces, the way the tree algorithms read them.</para>
    /// <para>Читает деревья, хранимые структурами, через статические члены их интерфейсов, так же как их читают алгоритмы деревьев.</para>
    /// </summary>
    public static class StructTreeInspection
    {
{methods}    }
"""

METHOD = """        /// <summary>
        /// <para>{en}</para>
        /// <para>{ru}</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The structure that stores the tree.</para>
        /// <para>Структура, которая хранит дерево.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="node">
        /// <para>A node of the tree, or zero.</para>
        /// <para>Узел дерева или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>{ren}</para>
        /// <para>{rru}</para>
        /// </returns>
        public static uint {name}<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => {body};
"""

methods = [
    ("LeftOf", "Returns the left child of the node.", "Возвращает левого потомка узла.", "The left child, or zero.", "Левый потомок или ноль.", "TTree.GetLeftOrDefault(ref tree, node)"),
    ("RightOf", "Returns the right child of the node.", "Возвращает правого потомка узла.", "The right child, or zero.", "Правый потомок или ноль.", "TTree.GetRightOrDefault(ref tree, node)"),
    ("SizeOf", "Returns the size of the subtree of the node.", "Возвращает размер поддерева узла.", "The size, or zero for zero.", "Размер или ноль для нуля.", "SizedBinaryTreeAlgorithms.GetSizeOrZero(ref tree, node)"),
    ("NextOf", "Returns the node that follows the node in the order of the tree.", "Возвращает узел, следующий за узлом в порядке дерева.", "The next node, or zero.", "Следующий узел или ноль.", "TTree.GetNext(ref tree, node)"),
    ("PreviousOf", "Returns the node that precedes the node in the order of the tree.", "Возвращает узел, предшествующий узлу в порядке дерева.", "The previous node, or zero.", "Предыдущий узел или ноль.", "TTree.GetPrevious(ref tree, node)"),
    ("LeftestOf", "Returns the leftmost node of the subtree of the node.", "Возвращает самый левый узел поддерева узла.", "The leftmost node.", "Самый левый узел.", "TTree.GetLeftest(ref tree, node)"),
    ("RightestOf", "Returns the rightmost node of the subtree of the node.", "Возвращает самый правый узел поддерева узла.", "The rightmost node.", "Самый правый узел.", "TTree.GetRightest(ref tree, node)"),
]

text = "using System;\nusing System.Text;\nusing Platform.Collections.Methods.Trees;\n\nnamespace Platform.Collections.Methods.Tests\n{\n"
text += struct("StructSizeBalancedTree", "ISizeBalancedTreeMethods",
    "A size balanced tree stored by a structure that keeps the links and the sizes of the nodes in arrays and counts the attaches in its own field, so the extension methods must change it by reference; the tree tests check <see cref=\"SizeBalancedTreeAlgorithms\"/> through it, the static polymorphism counterpart of <see cref=\"SizeBalancedTreeMethods{TElement}\"/>.",
    "Дерево, сбалансированное по размеру, хранимое структурой, которая хранит ссылки и размеры узлов в массивах и считает присоединения в собственном поле, поэтому методы расширения должны изменять её по ссылке; через неё тесты деревьев проверяют <see cref=\"SizeBalancedTreeAlgorithms\"/> — аналог <see cref=\"SizeBalancedTreeMethods{TElement}\"/> со статическим полиморфизмом.",
    extra_members=SBT_MEMBERS)
text += "\n" + struct("StructRecursionlessSizeBalancedTree", "IRecursionlessSizeBalancedTreeMethods",
    "A size balanced tree without recursion stored by a structure that keeps the links and the sizes of the nodes in arrays; the tree tests check <see cref=\"RecursionlessSizeBalancedTreeAlgorithms\"/> through it, the static polymorphism counterpart of <see cref=\"RecursionlessSizeBalancedTreeMethods{TElement}\"/>.",
    "Дерево, сбалансированное по размеру, без рекурсии, хранимое структурой, которая хранит ссылки и размеры узлов в массивах; через неё тесты деревьев проверяют <see cref=\"RecursionlessSizeBalancedTreeAlgorithms\"/> — аналог <see cref=\"RecursionlessSizeBalancedTreeMethods{TElement}\"/> со статическим полиморфизмом.",
    extra_members=ON_COMPARE, compare=HOOKED_COMPARE)
text += "\n" + struct("StructSizedAndThreadedAVLBalancedTree", "ISizedAndThreadedAVLBalancedTreeMethods",
    "A threaded AVL tree that keeps the sizes of its subtrees, stored by a structure that keeps the links, the sizes, the balances and the child flags of the nodes in arrays; the tree tests check <see cref=\"SizedAndThreadedAVLBalancedTreeAlgorithms\"/> through it, the static polymorphism counterpart of <see cref=\"SizedAndThreadedAVLBalancedTreeMethods{TElement}\"/>.",
    "Прошитое АВЛ-дерево, хранящее размеры своих поддеревьев, хранимое структурой, которая хранит ссылки, размеры, балансы и флаги потомков узлов в массивах; через неё тесты деревьев проверяют <see cref=\"SizedAndThreadedAVLBalancedTreeAlgorithms\"/> — аналог <see cref=\"SizedAndThreadedAVLBalancedTreeMethods{TElement}\"/> со статическим полиморфизмом.",
    extra_fields=AVL_FIELDS, after_ctor="            (_leftIsChild, _rightIsChild, _balance) = (new bool[capacity], new bool[capacity], new sbyte[capacity]);\n",
    extra_members=ON_COMPARE + AVL_ACCESSORS, compare=HOOKED_COMPARE)
text += "\n" + INSPECTION.replace("{methods}", "\n".join(METHOD.format(name=n, en=a, ru=b, ren=c, rru=d, body=e) for n, a, b, c, d, e in methods))
text += "}\n"
Path(sys.argv[1]).write_text(text)

# Doxygen does not follow <inheritdoc/> to the interfaces, so the members get their full documentation.
sys.path.insert(0, str(Path(__file__).parent))
import expand_inheritdoc  # noqa: E402
sys.exit(expand_inheritdoc.main([sys.argv[1]]))
