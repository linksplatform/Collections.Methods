using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A size balanced tree stored by a structure that keeps the links and the sizes of the nodes in arrays and counts the attaches in its own field, so the extension methods must change it by reference; the tree tests check <see cref="SizeBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="SizeBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Дерево, сбалансированное по размеру, хранимое структурой, которая хранит ссылки и размеры узлов в массивах и считает присоединения в собственном поле, поэтому методы расширения должны изменять её по ссылке; через неё тесты деревьев проверяют <see cref="SizeBalancedTreeAlgorithms"/> — аналог <see cref="SizeBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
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

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the left link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения левой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link of the node.</para>
        /// <para>Ссылка на левую ссылку узла.</para>
        /// </returns>
        public ref uint GetLeftReference(uint node) => ref _left[node];

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the right link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения правой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link of the node.</para>
        /// <para>Ссылка на правую ссылку узла.</para>
        /// </returns>
        public ref uint GetRightReference(uint node) => ref _right[node];

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the left link of the node.</para>
        /// <para>Индекс, хранящийся в левой ссылке узла.</para>
        /// </returns>
        public uint GetLeft(uint node) => _left[node];

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the right link of the node.</para>
        /// <para>Индекс, хранящийся в правой ссылке узла.</para>
        /// </returns>
        public uint GetRight(uint node) => _right[node];

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        public uint GetSize(uint node) => _size[node];

        /// <summary>
        /// <para>
        /// Stores the value of the left link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение левой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread in threaded trees, or zero for no left child.</para>
        /// <para>Новый левый потомок, нить в прошитых деревьях или ноль, если левого потомка нет.</para>
        /// </param>
        public void SetLeft(uint node, uint left) => _left[node] = left;

        /// <summary>
        /// <para>
        /// Stores the value of the right link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение правой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread in threaded trees, or zero for no right child.</para>
        /// <para>Новый правый потомок, нить в прошитых деревьях или ноль, если правого потомка нет.</para>
        /// </param>
        public void SetRight(uint node, uint right) => _right[node] = right;

        /// <summary>
        /// <para>
        /// Stores the size of the node.
        /// </para>
        /// <para>
        /// Сохраняет размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="size">
        /// <para>The number of nodes in the subtree that starts at the node, or zero for a node that is not in a tree.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла, или ноль для узла, который не находится в дереве.</para>
        /// </param>
        public void SetSize(uint node, uint size) => _size[node] = size;

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is less than the key of the second node, so that the first node belongs to the left of the second one.
        /// </para>
        /// <para>
        /// Определяет, меньше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться слева от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes before the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт перед вторым в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is greater than the key of the second node, so that the first node belongs to the right of the second one.
        /// </para>
        /// <para>
        /// Определяет, больше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться справа от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes after the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт после второго в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;

        /// <summary>
        /// <para>
        /// Appends the value (for example, the key) of the node to the string builder; it is written right after the index of the node.
        /// </para>
        /// <para>
        /// Добавляет значение (например, ключ) узла в построитель строк; оно записывается сразу после индекса узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        public void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);

        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is returned.</para>
        /// <para>Узел, левый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint LeftOf(uint node) => StructTreeInspection.LeftOf(ref this, node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is returned.</para>
        /// <para>Узел, правый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint RightOf(uint node) => StructTreeInspection.RightOf(ref this, node);

        /// <summary>
        /// <para>Returns the size stored in the node.</para>
        /// <para>Возвращает размер, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of a subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>, or zero when <paramref name="node"/> is zero.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>, или ноль, если <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public uint SizeOf(uint node) => StructTreeInspection.SizeOf(ref this, node);
    }

    /// <summary>
    /// <para>A size balanced tree without recursion stored by a structure that keeps the links and the sizes of the nodes in arrays; the tree tests check <see cref="RecursionlessSizeBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Дерево, сбалансированное по размеру, без рекурсии, хранимое структурой, которая хранит ссылки и размеры узлов в массивах; через неё тесты деревьев проверяют <see cref="RecursionlessSizeBalancedTreeAlgorithms"/> — аналог <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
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

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the left link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения левой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link of the node.</para>
        /// <para>Ссылка на левую ссылку узла.</para>
        /// </returns>
        public ref uint GetLeftReference(uint node) => ref _left[node];

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the right link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения правой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link of the node.</para>
        /// <para>Ссылка на правую ссылку узла.</para>
        /// </returns>
        public ref uint GetRightReference(uint node) => ref _right[node];

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the left link of the node.</para>
        /// <para>Индекс, хранящийся в левой ссылке узла.</para>
        /// </returns>
        public uint GetLeft(uint node) => _left[node];

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the right link of the node.</para>
        /// <para>Индекс, хранящийся в правой ссылке узла.</para>
        /// </returns>
        public uint GetRight(uint node) => _right[node];

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        public uint GetSize(uint node) => _size[node];

        /// <summary>
        /// <para>
        /// Stores the value of the left link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение левой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread in threaded trees, or zero for no left child.</para>
        /// <para>Новый левый потомок, нить в прошитых деревьях или ноль, если левого потомка нет.</para>
        /// </param>
        public void SetLeft(uint node, uint left) => _left[node] = left;

        /// <summary>
        /// <para>
        /// Stores the value of the right link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение правой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread in threaded trees, or zero for no right child.</para>
        /// <para>Новый правый потомок, нить в прошитых деревьях или ноль, если правого потомка нет.</para>
        /// </param>
        public void SetRight(uint node, uint right) => _right[node] = right;

        /// <summary>
        /// <para>
        /// Stores the size of the node.
        /// </para>
        /// <para>
        /// Сохраняет размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="size">
        /// <para>The number of nodes in the subtree that starts at the node, or zero for a node that is not in a tree.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла, или ноль для узла, который не находится в дереве.</para>
        /// </param>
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

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is greater than the key of the second node, so that the first node belongs to the right of the second one.
        /// </para>
        /// <para>
        /// Определяет, больше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться справа от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes after the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт после второго в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;

        /// <summary>
        /// <para>
        /// Appends the value (for example, the key) of the node to the string builder; it is written right after the index of the node.
        /// </para>
        /// <para>
        /// Добавляет значение (например, ключ) узла в построитель строк; оно записывается сразу после индекса узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        public void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);

        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is returned.</para>
        /// <para>Узел, левый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint LeftOf(uint node) => StructTreeInspection.LeftOf(ref this, node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is returned.</para>
        /// <para>Узел, правый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint RightOf(uint node) => StructTreeInspection.RightOf(ref this, node);

        /// <summary>
        /// <para>Returns the size stored in the node.</para>
        /// <para>Возвращает размер, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of a subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>, or zero when <paramref name="node"/> is zero.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>, или ноль, если <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public uint SizeOf(uint node) => StructTreeInspection.SizeOf(ref this, node);
    }

    /// <summary>
    /// <para>A threaded AVL tree that keeps the sizes of its subtrees, stored by a structure that keeps the links, the sizes, the balances and the child flags of the nodes in arrays; the tree tests check <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/> through it, the static polymorphism counterpart of <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.</para>
    /// <para>Прошитое АВЛ-дерево, хранящее размеры своих поддеревьев, хранимое структурой, которая хранит ссылки, размеры, балансы и флаги потомков узлов в массивах; через неё тесты деревьев проверяют <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/> — аналог <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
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

        /// <summary>
        /// <para>
        /// Determines whether the left link of the node points to its left child rather than being a thread to the previous node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли левая ссылка узла на его левого потомка, а не является нитью к предыдущему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        public bool GetLeftIsChild(uint node) => _leftIsChild[node];

        /// <summary>
        /// <para>
        /// Stores whether the left link of the node points to its left child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли левая ссылка узла на его левого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        public void SetLeftIsChild(uint node, bool value) => _leftIsChild[node] = value;

        /// <summary>
        /// <para>
        /// Determines whether the right link of the node points to its right child rather than being a thread to the next node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли правая ссылка узла на его правого потомка, а не является нитью к следующему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        public bool GetRightIsChild(uint node) => _rightIsChild[node];

        /// <summary>
        /// <para>
        /// Stores whether the right link of the node points to its right child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли правая ссылка узла на его правого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        public void SetRightIsChild(uint node, bool value) => _rightIsChild[node] = value;

        /// <summary>
        /// <para>
        /// Returns the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Возвращает баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The balance, from -1 to 1 between operations; -2 or 2 only for a short time while the tree is rebalanced.</para>
        /// <para>Баланс, от -1 до 1 между операциями; -2 или 2 лишь ненадолго, пока дерево перебалансируется.</para>
        /// </returns>
        public sbyte GetBalance(uint node) => _balance[node];

        /// <summary>
        /// <para>
        /// Stores the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Сохраняет баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new balance of the node.</para>
        /// <para>Новый баланс узла.</para>
        /// </param>
        public void SetBalance(uint node, sbyte value) => _balance[node] = value;

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the left link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения левой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link of the node.</para>
        /// <para>Ссылка на левую ссылку узла.</para>
        /// </returns>
        public ref uint GetLeftReference(uint node) => ref _left[node];

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the right link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения правой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link of the node.</para>
        /// <para>Ссылка на правую ссылку узла.</para>
        /// </returns>
        public ref uint GetRightReference(uint node) => ref _right[node];

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the left link of the node.</para>
        /// <para>Индекс, хранящийся в левой ссылке узла.</para>
        /// </returns>
        public uint GetLeft(uint node) => _left[node];

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the right link of the node.</para>
        /// <para>Индекс, хранящийся в правой ссылке узла.</para>
        /// </returns>
        public uint GetRight(uint node) => _right[node];

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        public uint GetSize(uint node) => _size[node];

        /// <summary>
        /// <para>
        /// Stores the value of the left link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение левой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread in threaded trees, or zero for no left child.</para>
        /// <para>Новый левый потомок, нить в прошитых деревьях или ноль, если левого потомка нет.</para>
        /// </param>
        public void SetLeft(uint node, uint left) => _left[node] = left;

        /// <summary>
        /// <para>
        /// Stores the value of the right link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение правой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread in threaded trees, or zero for no right child.</para>
        /// <para>Новый правый потомок, нить в прошитых деревьях или ноль, если правого потомка нет.</para>
        /// </param>
        public void SetRight(uint node, uint right) => _right[node] = right;

        /// <summary>
        /// <para>
        /// Stores the size of the node.
        /// </para>
        /// <para>
        /// Сохраняет размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="size">
        /// <para>The number of nodes in the subtree that starts at the node, or zero for a node that is not in a tree.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла, или ноль для узла, который не находится в дереве.</para>
        /// </param>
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

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is greater than the key of the second node, so that the first node belongs to the right of the second one.
        /// </para>
        /// <para>
        /// Определяет, больше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться справа от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes after the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт после второго в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;

        /// <summary>
        /// <para>
        /// Appends the value (for example, the key) of the node to the string builder; it is written right after the index of the node.
        /// </para>
        /// <para>
        /// Добавляет значение (например, ключ) узла в построитель строк; оно записывается сразу после индекса узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        public void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);

        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is returned.</para>
        /// <para>Узел, левый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint LeftOf(uint node) => StructTreeInspection.LeftOf(ref this, node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is returned.</para>
        /// <para>Узел, правый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        public uint RightOf(uint node) => StructTreeInspection.RightOf(ref this, node);

        /// <summary>
        /// <para>Returns the size stored in the node.</para>
        /// <para>Возвращает размер, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of a subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>, or zero when <paramref name="node"/> is zero.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>, или ноль, если <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public uint SizeOf(uint node) => StructTreeInspection.SizeOf(ref this, node);
    }

    /// <summary>
    /// <para>Reads the trees stored by structures through the static members of their interfaces, the way the tree algorithms read them.</para>
    /// <para>Читает деревья, хранимые структурами, через статические члены их интерфейсов, так же как их читают алгоритмы деревьев.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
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
