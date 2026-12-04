using System;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A size balanced tree stored by a structure that keeps the links and the sizes of the nodes in arrays and counts the attaches in its own field, so the extension methods must change it by reference; the tree tests check <see cref="SizeBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="SizeBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Дерево, сбалансированное по размеру, хранимое структурой, которая хранит ссылки и размеры узлов в массивах и считает присоединения в собственном поле, поэтому методы расширения должны изменять её по ссылке; через неё тесты деревьев проверяют <see cref="SizeBalancedTreeAlgorithms"/> — аналог <see cref="SizeBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    public struct StructSizeBalancedTree : ISizeBalancedTreeMethods<StructSizeBalancedTree, uint>, IInspectableTree<uint>
    {
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;

        /// <summary>
        /// <para>Creates an empty tree.</para>
        /// <para>Создаёт пустое дерево.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays; the nodes are 1..capacity - 1 and zero means no node.</para>
        /// <para>Длина массивов узлов; узлы — это 1..capacity - 1, а ноль означает отсутствие узла.</para>
        /// </param>
        public StructSizeBalancedTree(int capacity)
        {
            (_left, _right, _size) = (new uint[capacity], new uint[capacity], new uint[capacity]);
        }

        /// <summary>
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

        /// <inheritdoc/>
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

        /// <inheritdoc/>
        public bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;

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
    }

    /// <summary>
    /// <para>A size balanced tree without recursion stored by a structure that keeps the links and the sizes of the nodes in arrays; the tree tests check <see cref="RecursionlessSizeBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Дерево, сбалансированное по размеру, без рекурсии, хранимое структурой, которая хранит ссылки и размеры узлов в массивах; через неё тесты деревьев проверяют <see cref="RecursionlessSizeBalancedTreeAlgorithms"/> — аналог <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    public struct StructRecursionlessSizeBalancedTree : IRecursionlessSizeBalancedTreeMethods<StructRecursionlessSizeBalancedTree, uint>, IInspectableTree<uint>
    {
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;

        /// <summary>
        /// <para>Creates an empty tree.</para>
        /// <para>Создаёт пустое дерево.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays; the nodes are 1..capacity - 1 and zero means no node.</para>
        /// <para>Длина массивов узлов; узлы — это 1..capacity - 1, а ноль означает отсутствие узла.</para>
        /// </param>
        public StructRecursionlessSizeBalancedTree(int capacity)
        {
            (_left, _right, _size) = (new uint[capacity], new uint[capacity], new uint[capacity]);
        }

        /// <summary>
        /// <para>Is called by every comparison of two nodes, so a test can run another tree operation in the middle of an attach or a detach.</para>
        /// <para>Вызывается при каждом сравнении двух узлов, чтобы тест мог выполнить другую операцию с деревом посреди присоединения или отсоединения.</para>
        /// </summary>
        /// <value>
        /// <para>The action to call, or <see langword="null"/>.</para>
        /// <para>Вызываемое действие или <see langword="null"/>.</para>
        /// </value>
        public Action? OnCompare { get; set; }

        /// <inheritdoc/>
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

        /// <summary>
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
    }

    /// <summary>
    /// <para>A threaded AVL tree that keeps the sizes of its subtrees, stored by a structure that keeps the links, the sizes, the balances and the child flags of the nodes in arrays; the tree tests check <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Прошитое АВЛ-дерево, хранящее размеры своих поддеревьев, хранимое структурой, которая хранит ссылки, размеры, балансы и флаги потомков узлов в массивах; через неё тесты деревьев проверяют <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/> — аналог <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    public struct StructSizedAndThreadedAVLBalancedTree : ISizedAndThreadedAVLBalancedTreeMethods<StructSizedAndThreadedAVLBalancedTree, uint>, IInspectableTree<uint>
    {
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;
        private readonly bool[] _leftIsChild;
        private readonly bool[] _rightIsChild;
        private readonly sbyte[] _balance;

        /// <summary>
        /// <para>Creates an empty tree.</para>
        /// <para>Создаёт пустое дерево.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays; the nodes are 1..capacity - 1 and zero means no node.</para>
        /// <para>Длина массивов узлов; узлы — это 1..capacity - 1, а ноль означает отсутствие узла.</para>
        /// </param>
        public StructSizedAndThreadedAVLBalancedTree(int capacity)
        {
            (_left, _right, _size) = (new uint[capacity], new uint[capacity], new uint[capacity]);
            (_leftIsChild, _rightIsChild, _balance) = (new bool[capacity], new bool[capacity], new sbyte[capacity]);
        }

        /// <summary>
        /// <para>Is called by every comparison of two nodes, so a test can run another tree operation in the middle of an attach or a detach.</para>
        /// <para>Вызывается при каждом сравнении двух узлов, чтобы тест мог выполнить другую операцию с деревом посреди присоединения или отсоединения.</para>
        /// </summary>
        /// <value>
        /// <para>The action to call, or <see langword="null"/>.</para>
        /// <para>Вызываемое действие или <see langword="null"/>.</para>
        /// </value>
        public Action? OnCompare { get; set; }

        /// <inheritdoc/>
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

        /// <inheritdoc/>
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

        /// <summary>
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
    }

    /// <summary>
    /// <para>Reads the trees stored by structures through the static members of their interfaces, the way the tree algorithms read them.</para>
    /// <para>Читает деревья, хранимые структурами, через статические члены их интерфейсов, так же как их читают алгоритмы деревьев.</para>
    /// </summary>
    public static class StructTreeInspection
    {
        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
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
        /// <para>The left child, or zero.</para>
        /// <para>Левый потомок или ноль.</para>
        /// </returns>
        public static uint LeftOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetLeftOrDefault(ref tree, node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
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
        /// <para>The right child, or zero.</para>
        /// <para>Правый потомок или ноль.</para>
        /// </returns>
        public static uint RightOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetRightOrDefault(ref tree, node);

        /// <summary>
        /// <para>Returns the size of the subtree of the node.</para>
        /// <para>Возвращает размер поддерева узла.</para>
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
        /// <para>The size, or zero for zero.</para>
        /// <para>Размер или ноль для нуля.</para>
        /// </returns>
        public static uint SizeOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => SizedBinaryTreeAlgorithms.GetSizeOrZero(ref tree, node);

        /// <summary>
        /// <para>Returns the node that follows the node in the order of the tree.</para>
        /// <para>Возвращает узел, следующий за узлом в порядке дерева.</para>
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
        /// <para>The next node, or zero.</para>
        /// <para>Следующий узел или ноль.</para>
        /// </returns>
        public static uint NextOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetNext(ref tree, node);

        /// <summary>
        /// <para>Returns the node that precedes the node in the order of the tree.</para>
        /// <para>Возвращает узел, предшествующий узлу в порядке дерева.</para>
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
        /// <para>The previous node, or zero.</para>
        /// <para>Предыдущий узел или ноль.</para>
        /// </returns>
        public static uint PreviousOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetPrevious(ref tree, node);

        /// <summary>
        /// <para>Returns the leftmost node of the subtree of the node.</para>
        /// <para>Возвращает самый левый узел поддерева узла.</para>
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
        /// <para>The leftmost node.</para>
        /// <para>Самый левый узел.</para>
        /// </returns>
        public static uint LeftestOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetLeftest(ref tree, node);

        /// <summary>
        /// <para>Returns the rightmost node of the subtree of the node.</para>
        /// <para>Возвращает самый правый узел поддерева узла.</para>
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
        /// <para>The rightmost node.</para>
        /// <para>Самый правый узел.</para>
        /// </returns>
        public static uint RightestOf<TTree>(ref TTree tree, uint node) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint> => TTree.GetRightest(ref tree, node);
    }
}
