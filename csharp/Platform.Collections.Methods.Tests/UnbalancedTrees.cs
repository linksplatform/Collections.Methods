using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A sized binary search tree without balancing that derives directly from <see cref="SizedBinaryTreeMethodsBase{TElement}"/>: it shows that a new tree can be written on the base class alone and lets the tests reach its protected helpers and the default <see cref="SizedBinaryTreeMethodsBase{TElement}.ValidateTree(TElement)"/>. Detach rotates the node down to a leaf, so both forms of both rotations are used.</para>
    /// <para>Двоичное дерево поиска с размерами без балансировки, наследуемое прямо от <see cref="SizedBinaryTreeMethodsBase{TElement}"/>: оно показывает, что новое дерево можно написать на одном базовом классе, и даёт тестам доступ к его защищённым вспомогательным методам и к <see cref="SizedBinaryTreeMethodsBase{TElement}.ValidateTree(TElement)"/> по умолчанию. Отсоединение поворотами опускает узел до листа, поэтому используются обе формы обоих поворотов.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public class UnbalancedTree : SizedBinaryTreeMethodsBase<uint>
    {
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1; the node 0 means no node.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1; узел 0 означает отсутствие узла.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays, including the unused node 0.</para>
        /// <para>Длина массивов узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public UnbalancedTree(int capacity) => (_left, _right, _size) = (new uint[capacity], new uint[capacity], new uint[capacity]);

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
        protected override ref uint GetLeftReference(uint node) => ref _left[node];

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
        protected override ref uint GetRightReference(uint node) => ref _right[node];

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="SizedBinaryTreeMethodsBase{TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="SizedBinaryTreeMethodsBase{TElement}.GetLeftOrDefault"/>).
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
        protected override uint GetLeft(uint node) => _left[node];

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="SizedBinaryTreeMethodsBase{TElement}.GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="SizedBinaryTreeMethodsBase{TElement}.GetRightOrDefault"/>).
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
        protected override uint GetRight(uint node) => _right[node];

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="SizedBinaryTreeMethodsBase{TElement}.GetSizeOrZero"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="SizedBinaryTreeMethodsBase{TElement}.GetSizeOrZero"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        protected override uint GetSize(uint node) => _size[node];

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
        protected override void SetLeft(uint node, uint left) => _left[node] = left;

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
        protected override void SetRight(uint node, uint right) => _right[node] = right;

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
        protected override void SetSize(uint node, uint size) => _size[node] = size;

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
        protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;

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
        protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;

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
        protected override void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(':').Append(node);

        /// <summary>
        /// <para>
        /// Inserts the node into a non-empty tree, updates the sizes on the path and rebalances the tree.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево, обновляет размеры на пути и перебалансирует дерево.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        protected override void AttachCore(ref uint root, uint node)
        {
            ref var link = ref root;
            while (link != 0)
            {
                IncrementSize(link);
                link = ref FirstIsToTheLeftOfSecond(node, link) ? ref GetLeftReference(link) : ref GetRightReference(link);
            }
            link = node;
            SetSize(node, 1);
        }

        /// <summary>
        /// <para>
        /// Removes the node from the tree, updates the sizes on the path, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева, обновляет размеры на пути, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        protected override void DetachCore(ref uint root, uint node)
        {
            if (!Contains(node, root))
            {
                throw new InvalidOperationException("Cannot detach a node that is not attached.");
            }
            ref var link = ref root;
            while (link != node)
            {
                DecrementSize(link);
                link = ref FirstIsToTheLeftOfSecond(node, link) ? ref GetLeftReference(link) : ref GetRightReference(link);
            }
            // Each rotation lifts the child of the larger subtree above the node; that child loses the node.
            while (GetLeft(node) != 0 && GetRight(node) != 0)
            {
                if (GetLeftSize(node) > GetRightSize(node))
                {
                    RightRotate(ref link);
                    DecrementSize(link);
                    link = ref GetRightReference(link);
                }
                else
                {
                    link = LeftRotate(link);
                    DecrementSize(link);
                    link = ref GetLeftReference(link);
                }
            }
            link = GetLeft(node) != 0 ? GetLeft(node) : GetRight(node);
            ClearNode(node);
        }

        /// <summary>
        /// <para>Returns the size of the left subtree of the node.</para>
        /// <para>Возвращает размер левого поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the left child, or zero.</para>
        /// <para>Размер левого потомка или ноль.</para>
        /// </returns>
        public uint LeftSizeOf(uint node) => GetLeftSize(node);

        /// <summary>
        /// <para>Returns the size of the right subtree of the node.</para>
        /// <para>Возвращает размер правого поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the right child, or zero.</para>
        /// <para>Размер правого потомка или ноль.</para>
        /// </returns>
        public uint RightSizeOf(uint node) => GetRightSize(node);

        /// <summary>
        /// <para>Returns the stored size of the node.</para>
        /// <para>Возвращает хранимый размер узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The stored size.</para>
        /// <para>Хранимый размер.</para>
        /// </returns>
        public uint SizeOf(uint node) => GetSize(node);

        /// <summary>
        /// <para>Overwrites the stored size of the node, so the tests can corrupt it.</para>
        /// <para>Перезаписывает хранимый размер узла, чтобы тесты могли его испортить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new stored size.</para>
        /// <para>Новый хранимый размер.</para>
        /// </param>
        public void SetSizeOf(uint node, uint size) => SetSize(node, size);

        /// <summary>
        /// <para>Calls the protected <c>FixSize</c>, which sets the size of the node from the sizes of its children.</para>
        /// <para>Вызывает защищённый метод <c>FixSize</c>, который задаёт размер узла по размерам его потомков.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        public void FixSizeOf(uint node) => FixSize(node);

        /// <summary>
        /// <para>Calls the protected <c>LeftRotate</c> that returns the new root of the subtree.</para>
        /// <para>Вызывает защищённый метод <c>LeftRotate</c>, возвращающий новый корень поддерева.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a right child.</para>
        /// <para>Корень поддерева; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The former right child, now the root of the subtree.</para>
        /// <para>Бывший правый потомок, теперь корень поддерева.</para>
        /// </returns>
        public uint RotateLeft(uint root) => LeftRotate(root);

        /// <summary>
        /// <para>Calls the protected <c>RightRotate</c> that returns the new root of the subtree.</para>
        /// <para>Вызывает защищённый метод <c>RightRotate</c>, возвращающий новый корень поддерева.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a left child.</para>
        /// <para>Корень поддерева; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The former left child, now the root of the subtree.</para>
        /// <para>Бывший левый потомок, теперь корень поддерева.</para>
        /// </returns>
        public uint RotateRight(uint root) => RightRotate(root);

        /// <summary>
        /// <para>Calls the protected <c>LeftRotate</c> that replaces the root of the subtree by reference.</para>
        /// <para>Вызывает защищённый метод <c>LeftRotate</c>, заменяющий корень поддерева по ссылке.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; it must have a right child, which becomes the root.</para>
        /// <para>Ссылка на корень поддерева; у него должен быть правый потомок, который становится корнем.</para>
        /// </param>
        public void RotateLeft(ref uint root) => LeftRotate(ref root);

        /// <summary>
        /// <para>Calls the protected <c>RightRotate</c> that replaces the root of the subtree by reference.</para>
        /// <para>Вызывает защищённый метод <c>RightRotate</c>, заменяющий корень поддерева по ссылке.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; it must have a left child, which becomes the root.</para>
        /// <para>Ссылка на корень поддерева; у него должен быть левый потомок, который становится корнем.</para>
        /// </param>
        public void RotateRight(ref uint root) => RightRotate(ref root);

        /// <summary>
        /// <para>Calls the protected <c>ValidateSizeBalance</c>.</para>
        /// <para>Вызывает защищённый метод <c>ValidateSizeBalance</c>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree with valid sizes.</para>
        /// <para>Корень поддерева с верными размерами.</para>
        /// </param>
        public void ValidateSizeBalanceOf(uint node) => ValidateSizeBalance(node);
    }

    /// <summary>
    /// <para>The same tree as <see cref="UnbalancedTree"/>, stored by a structure that implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/> directly with the helpers of <see cref="SizedBinaryTreeAlgorithms"/>: a new tree with static polymorphism needs only its accessors, <c>AttachCore</c> and <c>DetachCore</c>, and gets the default <c>ValidateTree</c> of the interface.</para>
    /// <para>То же дерево, что и <see cref="UnbalancedTree"/>, хранимое структурой, которая прямо реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/> вспомогательными методами <see cref="SizedBinaryTreeAlgorithms"/>: новому дереву со статическим полиморфизмом нужны только методы доступа, <c>AttachCore</c> и <c>DetachCore</c>, а <c>ValidateTree</c> по умолчанию оно получает от интерфейса.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
    public readonly struct StructUnbalancedTree : ISizedBinaryTreeMethods<StructUnbalancedTree, uint>
    {
        private readonly uint[] _left;
        private readonly uint[] _right;
        private readonly uint[] _size;

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1; the node 0 means no node.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1; узел 0 означает отсутствие узла.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node arrays, including the unused node 0.</para>
        /// <para>Длина массивов узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public StructUnbalancedTree(int capacity) => (_left, _right, _size) = (new uint[capacity], new uint[capacity], new uint[capacity]);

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
        public void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(':').Append(node);

        /// <summary>
        /// <para>
        /// Inserts the node into a non-empty tree, updates the sizes on the path and rebalances the tree.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево, обновляет размеры на пути и перебалансирует дерево.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        public static void AttachCore(ref StructUnbalancedTree tree, ref uint root, uint node)
        {
            ref var link = ref root;
            while (link != 0)
            {
                SizedBinaryTreeAlgorithms.IncrementSize(ref tree, link);
                link = ref tree.FirstIsToTheLeftOfSecond(node, link) ? ref tree.GetLeftReference(link) : ref tree.GetRightReference(link);
            }
            link = node;
            tree.SetSize(node, 1);
        }

        /// <summary>
        /// <para>
        /// Removes the node from the tree, updates the sizes on the path, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева, обновляет размеры на пути, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        public static void DetachCore(ref StructUnbalancedTree tree, ref uint root, uint node)
        {
            if (!SizedBinaryTreeAlgorithms.Contains(ref tree, node, root))
            {
                throw new InvalidOperationException("Cannot detach a node that is not attached.");
            }
            ref var link = ref root;
            while (link != node)
            {
                SizedBinaryTreeAlgorithms.DecrementSize(ref tree, link);
                link = ref tree.FirstIsToTheLeftOfSecond(node, link) ? ref tree.GetLeftReference(link) : ref tree.GetRightReference(link);
            }
            // Each rotation lifts the child of the larger subtree above the node; that child loses the node.
            while (tree.GetLeft(node) != 0 && tree.GetRight(node) != 0)
            {
                if (SizedBinaryTreeAlgorithms.GetLeftSize(ref tree, node) > SizedBinaryTreeAlgorithms.GetRightSize(ref tree, node))
                {
                    SizedBinaryTreeAlgorithms.RightRotate(ref tree, ref link);
                    SizedBinaryTreeAlgorithms.DecrementSize(ref tree, link);
                    link = ref tree.GetRightReference(link);
                }
                else
                {
                    link = SizedBinaryTreeAlgorithms.LeftRotate(ref tree, link);
                    SizedBinaryTreeAlgorithms.DecrementSize(ref tree, link);
                    link = ref tree.GetLeftReference(link);
                }
            }
            link = tree.GetLeft(node) != 0 ? tree.GetLeft(node) : tree.GetRight(node);
            SizedBinaryTreeAlgorithms.ClearNode(ref tree, node);
        }
    }
}
