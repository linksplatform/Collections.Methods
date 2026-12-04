using System;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A partially lock-free size balanced tree that stores its nodes in an array, with hooks that let the tests pause a thread inside a tree operation and check the whole tree.</para>
    /// <para>Частично неблокирующее дерево, сбалансированное по размеру, которое хранит узлы в массиве, с перехватчиками, позволяющими тестам приостановить поток внутри операции дерева и проверить всё дерево.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; a node is an index in the node array.</para>
    /// <para>Беззнаковый целочисленный тип узлов; узел — это индекс в массиве узлов.</para>
    /// </typeparam>
    public class PartiallyLockFreeSizeBalancedTree<TElement> : PartiallyLockFreeSizeBalancedTreeMethods<TElement> 
        where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>The stored links and size of one node.</para>
        /// <para>Хранимые связи и размер одного узла.</para>
        /// </summary>
        private record struct TreeElement
        {
            /// <summary>
            /// <para>The number of nodes in the subtree of the node, including the node itself; zero for an unused node.</para>
            /// <para>Количество узлов в поддереве узла, включая сам узел; ноль для неиспользуемого узла.</para>
            /// </summary>
            public TElement Size;
            /// <summary>
            /// <para>The left child of the node; zero when it has none.</para>
            /// <para>Левый потомок узла; ноль, если его нет.</para>
            /// </summary>
            public TElement Left;
            /// <summary>
            /// <para>The right child of the node; zero when it has none.</para>
            /// <para>Правый потомок узла; ноль, если его нет.</para>
            /// </summary>
            public TElement Right;
        }

        private readonly TreeElement[] _elements;
        private TElement _allocated;

        private readonly Func<TElement, TElement> _getKey;

        // A one-element array: the field stays readonly while the root it holds changes.
        private readonly TElement[] _root = { TElement.Zero };

        /// <summary>
        /// <para>The root of the tree, by reference, so the tree methods can replace it.</para>
        /// <para>Корень дерева по ссылке, чтобы методы дерева могли его заменить.</para>
        /// </summary>
        /// <value>
        /// <para>The reference to the root node; zero while the tree is empty.</para>
        /// <para>Ссылка на корневой узел; ноль, пока дерево пусто.</para>
        /// </value>
        public ref TElement Root => ref _root[0];

        /// <summary>
        /// <para>Called on each comparison of two nodes, allows tests to pause a thread inside a tree operation.</para>
        /// <para>Вызывается при каждом сравнении двух узлов и позволяет тестам приостановить поток внутри операции дерева.</para>
        /// </summary>
        /// <value>
        /// <para>The callback that receives the compared nodes, or null for none.</para>
        /// <para>Обратный вызов, который получает сравниваемые узлы, или null, если его нет.</para>
        /// </value>
        public Action<TElement, TElement>? OnCompare { get; set; }

        /// <summary>
        /// <para>When true, reading the size of the null node (0) throws, to prove that the tree never reads node 0: a storage that has no element 0 would fail there.</para>
        /// <para>Если true, чтение размера пустого узла (0) выбрасывает исключение, чтобы доказать, что дерево никогда не читает узел 0: хранилище без элемента 0 сломалось бы здесь.</para>
        /// </summary>
        /// <value>
        /// <para>True to throw on reading the size of node 0; false by default.</para>
        /// <para>True, чтобы выбрасывать исключение при чтении размера узла 0; по умолчанию false.</para>
        /// </value>
        public bool ForbidNullNodeSize { get; set; }

        /// <summary>
        /// <para>The count of attached nodes. Sizes of the ancestors of nodes waiting for balancing are not updated yet, so when there are such nodes the reachable nodes are counted. Exact only when no other operation is in flight.</para>
        /// <para>Число присоединённых узлов. Размеры предков узлов, ожидающих балансировки, ещё не обновлены, поэтому, когда такие узлы есть, подсчитываются достижимые узлы. Точно, только когда не выполняется никакая другая операция.</para>
        /// </summary>
        /// <value>
        /// <para>The number of nodes in the tree.</para>
        /// <para>Число узлов в дереве.</para>
        /// </value>
        public TElement Count => PendingBalancingCount == 0 ? GetSizeOrZero(Root) : TElement.CreateTruncating(CountNodes(Root));

        /// <summary>
        /// <para>Creates a tree with the default balancing threshold of the parameterless base constructor; the key of a node is the node itself.</para>
        /// <para>Создаёт дерево с порогом балансировки по умолчанию из конструктора базового класса без параметров; ключом узла служит сам узел.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public PartiallyLockFreeSizeBalancedTree(int capacity) => (_elements, _allocated, _getKey) = (new TreeElement[capacity], TElement.One, node => node);

        /// <summary>
        /// <para>Creates a tree with the specified balancing threshold; the key of a node is the node itself.</para>
        /// <para>Создаёт дерево с указанным порогом балансировки; ключом узла служит сам узел.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        public PartiallyLockFreeSizeBalancedTree(int capacity, int balancingThreshold) : this(capacity, balancingThreshold, node => node)
        {
        }

        /// <summary>
        /// <para>Creates a tree that orders the nodes by the keys <paramref name="getKey"/> returns, so different nodes can have equal keys.</para>
        /// <para>Создаёт дерево, которое упорядочивает узлы по ключам, возвращаемым <paramref name="getKey"/>, поэтому у разных узлов могут быть равные ключи.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        /// <param name="getKey">
        /// <para>The function that returns the key of a node.</para>
        /// <para>Функция, возвращающая ключ узла.</para>
        /// </param>
        public PartiallyLockFreeSizeBalancedTree(int capacity, int balancingThreshold, Func<TElement, TElement> getKey)
            : base(balancingThreshold)
        {
            (_elements, _allocated, _getKey) = (new TreeElement[capacity], TElement.One, getKey);
        }

        /// <summary>
        /// <para>Allocates the next unused node; nodes are allocated in increasing order starting from 1. Not thread safe.</para>
        /// <para>Выделяет следующий неиспользуемый узел; узлы выделяются по возрастанию, начиная с 1. Не потокобезопасен.</para>
        /// </summary>
        /// <returns>
        /// <para>The allocated node, which is not attached to the tree yet.</para>
        /// <para>Выделенный узел, который ещё не присоединён к дереву.</para>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <para>The next node is not empty, so it is still in use.</para>
        /// <para>Следующий узел не пуст, то есть он всё ещё используется.</para>
        /// </exception>
        public TElement Allocate()
        {
            var newNode = _allocated;
            if (IsEmpty(newNode))
            {
                _allocated = _allocated + TElement.One;
                return newNode;
            }
            else
            {
                throw new InvalidOperationException("Allocated tree element is not empty.");
            }
        }

        /// <summary>
        /// <para>Frees the node if it is empty and was allocated last, together with the empty nodes allocated right before it, so that the next allocations reuse them; any other node stays allocated.</para>
        /// <para>Освобождает узел, если он пуст и был выделен последним, вместе с пустыми узлами, выделенными непосредственно перед ним, чтобы следующие выделения использовали их повторно; любой другой узел остаётся выделенным.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to free, usually one that was just detached from the tree.</para>
        /// <para>Освобождаемый узел, обычно только что отсоединённый от дерева.</para>
        /// </param>
        public void Free(TElement node)
        {
            while ((_allocated != TElement.One) && IsEmpty(node))
            {
                var lastNode = _allocated - TElement.One;
                if ((lastNode == node))
                {
                    _allocated = lastNode;
                    node = node - TElement.One;
                }
                else
                {
                    break;
                }
            }
        }

        /// <summary>
        /// <para>Returns a reference to the field that stores the left child of the node, so that the tree methods can replace the child in place.</para>
        /// <para>Возвращает ссылку на поле, в котором хранится левый потомок узла, чтобы методы дерева могли заменить потомка на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child field is returned.</para>
        /// <para>Узел, поле левого потомка которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left child field of <paramref name="node"/> in the node array.</para>
        /// <para>Ссылка на поле левого потомка узла <paramref name="node"/> в массиве узлов.</para>
        /// </returns>
        protected override ref TElement GetLeftReference(TElement node) => ref _elements[int.CreateTruncating(node)].Left;

        /// <summary>
        /// <para>Returns a reference to the field that stores the right child of the node, so that the tree methods can replace the child in place.</para>
        /// <para>Возвращает ссылку на поле, в котором хранится правый потомок узла, чтобы методы дерева могли заменить потомка на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child field is returned.</para>
        /// <para>Узел, поле правого потомка которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right child field of <paramref name="node"/> in the node array.</para>
        /// <para>Ссылка на поле правого потомка узла <paramref name="node"/> в массиве узлов.</para>
        /// </returns>
        protected override ref TElement GetRightReference(TElement node) => ref _elements[int.CreateTruncating(node)].Right;

        /// <summary>
        /// <para>Reads the left child of the node.</para>
        /// <para>Читает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is read.</para>
        /// <para>Узел, левый потомок которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        protected override TElement GetLeft(TElement node) => _elements[int.CreateTruncating(node)].Left;

        /// <summary>
        /// <para>Reads the right child of the node.</para>
        /// <para>Читает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is read.</para>
        /// <para>Узел, правый потомок которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        protected override TElement GetRight(TElement node) => _elements[int.CreateTruncating(node)].Right;

        /// <summary>
        /// <para>Reads the size stored in the node.</para>
        /// <para>Читает размер, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose size is read.</para>
        /// <para>Узел, размер которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>.</para>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <para><see cref="ForbidNullNodeSize"/> is true and <paramref name="node"/> is zero.</para>
        /// <para><see cref="ForbidNullNodeSize"/> равно true, а <paramref name="node"/> равен нулю.</para>
        /// </exception>
        protected override TElement GetSize(TElement node)
        {
            if (ForbidNullNodeSize && node == TElement.Zero)
            {
                throw new InvalidOperationException("The size of the null node is read.");
            }
            return _elements[int.CreateTruncating(node)].Size;
        }

        /// <summary>
        /// <para>Writes the left child of the node.</para>
        /// <para>Записывает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is written.</para>
        /// <para>Узел, левый потомок которого записывается.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, or zero for none.</para>
        /// <para>Новый левый потомок или ноль, если потомка нет.</para>
        /// </param>
        protected override void SetLeft(TElement node, TElement left) => _elements[int.CreateTruncating(node)].Left = left;

        /// <summary>
        /// <para>Writes the right child of the node.</para>
        /// <para>Записывает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is written.</para>
        /// <para>Узел, правый потомок которого записывается.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, or zero for none.</para>
        /// <para>Новый правый потомок или ноль, если потомка нет.</para>
        /// </param>
        protected override void SetRight(TElement node, TElement right) => _elements[int.CreateTruncating(node)].Right = right;

        /// <summary>
        /// <para>Writes the size of the node.</para>
        /// <para>Записывает размер узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose size is written.</para>
        /// <para>Узел, размер которого записывается.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of nodes in the subtree that starts at <paramref name="node"/>.</para>
        /// <para>Новое число узлов в поддереве, которое начинается с узла <paramref name="node"/>.</para>
        /// </param>
        protected override void SetSize(TElement node, TElement size) => _elements[int.CreateTruncating(node)].Size = size;

        /// <summary>
        /// <para>Determines whether the key of the first node is less than the key of the second one, after calling <see cref="OnCompare"/>.</para>
        /// <para>Определяет, меньше ли ключ первого узла ключа второго, после вызова <see cref="OnCompare"/>.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The first node to compare.</para>
        /// <para>Первый сравниваемый узел.</para>
        /// </param>
        /// <param name="second">
        /// <para>The second node to compare.</para>
        /// <para>Второй сравниваемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the key of <paramref name="first"/> is less than the key of <paramref name="second"/>; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если ключ <paramref name="first"/> меньше ключа <paramref name="second"/>; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second)
        {
            OnCompare?.Invoke(first, second);
            return _getKey(first) < _getKey(second);
        }

        /// <summary>
        /// <para>Determines whether the key of the first node is greater than the key of the second one, after calling <see cref="OnCompare"/>.</para>
        /// <para>Определяет, больше ли ключ первого узла ключа второго, после вызова <see cref="OnCompare"/>.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The first node to compare.</para>
        /// <para>Первый сравниваемый узел.</para>
        /// </param>
        /// <param name="second">
        /// <para>The second node to compare.</para>
        /// <para>Второй сравниваемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the key of <paramref name="first"/> is greater than the key of <paramref name="second"/>; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если ключ <paramref name="first"/> больше ключа <paramref name="second"/>; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second)
        {
            OnCompare?.Invoke(first, second);
            return _getKey(first) > _getKey(second);
        }

        /// <summary>
        /// <para>Appends the value of the node to the text, prefixed with a colon.</para>
        /// <para>Добавляет значение узла к тексту с двоеточием перед ним.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose value is appended.</para>
        /// <para>Узел, значение которого добавляется.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строки, который получает текст.</para>
        /// </param>
        protected override void PrintNodeValue(TElement node, StringBuilder sb) => sb.Append($":{node}");

        private bool IsEmpty(TElement node) => GetSize(node) == TElement.Zero;

        /// <summary>
        /// <para>Validates binary search tree order and (when the tree is balanced) subtree sizes and the size balanced tree property of the whole tree. Must be called when no other operation is in flight.</para>
        /// <para>Проверяет порядок дерева двоичного поиска и (когда дерево сбалансировано) размеры поддеревьев и свойство дерева, сбалансированного по размеру, для всего дерева. Вызывается, только когда не выполняется никакая другая операция.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree to validate.</para>
        /// <para>Корень проверяемого дерева.</para>
        /// </param>
        /// <param name="requireSizeBalance">
        /// <para>True to check exact sizes and the size balanced tree property (valid after balancing), false to check only the order and that each node is reachable once (sizes of the nodes attached since the last balancing are not exact).</para>
        /// <para>True, чтобы проверить точные размеры и свойство дерева, сбалансированного по размеру (выполняется после балансировки); false, чтобы проверить только порядок и то, что каждый узел достижим один раз (размеры узлов, присоединённых с последней балансировки, неточны).</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes reachable from the root.</para>
        /// <para>Число узлов, достижимых из корня.</para>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <para>A node is reachable twice, breaks the order, has a wrong size or breaks the size balanced tree property.</para>
        /// <para>Узел достижим дважды, нарушает порядок, имеет неверный размер или нарушает свойство дерева, сбалансированного по размеру.</para>
        /// </exception>
        public int Validate(TElement root, bool requireSizeBalance)
        {
            var visited = new System.Collections.Generic.HashSet<TElement>();
            return Validate(root, TElement.Zero, false, TElement.Zero, false, requireSizeBalance, visited);
        }

        private int Validate(TElement node, TElement min, bool hasMin, TElement max, bool hasMax, bool requireSizeBalance, System.Collections.Generic.HashSet<TElement> visited)
        {
            if (node == TElement.Zero)
            {
                return 0;
            }
            if (!visited.Add(node))
            {
                throw new InvalidOperationException($"Node {node} is reachable twice.");
            }
            // Nodes with equal keys can be on both sides after rotations, so bounds are not strict.
            if ((hasMin && _getKey(node) < _getKey(min)) || (hasMax && _getKey(node) > _getKey(max)))
            {
                throw new InvalidOperationException($"Node {node} breaks the binary search tree order.");
            }
            var left = GetLeft(node);
            var right = GetRight(node);
            var leftCount = Validate(left, min, hasMin, node, true, requireSizeBalance, visited);
            var rightCount = Validate(right, node, true, max, hasMax, requireSizeBalance, visited);
            var count = leftCount + rightCount + 1;
            if (requireSizeBalance)
            {
                if (int.CreateTruncating(GetSize(node)) != count)
                {
                    throw new InvalidOperationException($"Size of {node} is {GetSize(node)}, but {count} nodes are reachable.");
                }
                var leftSize = GetSizeOrZero(left);
                var rightSize = GetSizeOrZero(right);
                if (GetLeftSize(right) > leftSize || GetRightSize(right) > leftSize || GetLeftSize(left) > rightSize || GetRightSize(left) > rightSize)
                {
                    throw new InvalidOperationException($"Node {node} breaks the size balanced tree property.");
                }
            }
            return count;
        }

        /// <summary>
        /// <para>Counts the nodes reachable from the node by following the links, without reading the sizes.</para>
        /// <para>Подсчитывает узлы, достижимые из узла по связям, не читая размеры.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree to count, or zero for an empty subtree.</para>
        /// <para>Корень подсчитываемого поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree.</para>
        /// <para>Число узлов в поддереве.</para>
        /// </returns>
        public int CountNodes(TElement node) => node == TElement.Zero ? 0 : 1 + CountNodes(GetLeft(node)) + CountNodes(GetRight(node));

        /// <summary>
        /// <para>Computes the height of the subtree: the number of nodes on its longest path from the node down to a leaf.</para>
        /// <para>Вычисляет высоту поддерева: число узлов на самом длинном пути от узла вниз до листа.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the subtree; zero for an empty subtree.</para>
        /// <para>Высота поддерева; ноль для пустого поддерева.</para>
        /// </returns>
        public int GetHeight(TElement node) => node == TElement.Zero ? 0 : 1 + Math.Max(GetHeight(GetLeft(node)), GetHeight(GetRight(node)));
    }
}
