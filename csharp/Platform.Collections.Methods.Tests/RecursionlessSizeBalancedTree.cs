using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;
using Platform.Converters;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A plain recursionless size balanced tree that stores its nodes in an array and does nothing but what the tree needs: the benchmarks measure it. <see cref="InspectableRecursionlessSizeBalancedTree{TElement}"/> adds what the tests inspect.</para>
    /// <para>Простое нерекурсивное дерево, сбалансированное по размеру, которое хранит узлы в массиве и делает только то, что нужно дереву: его измеряют бенчмарки. <see cref="InspectableRecursionlessSizeBalancedTree{TElement}"/> добавляет то, что проверяют тесты.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; a node is an index in the node array and is also its own key.</para>
    /// <para>Беззнаковый целочисленный тип узлов; узел — это индекс в массиве узлов, и он же служит своим ключом.</para>
    /// </typeparam>
    public class RecursionlessSizeBalancedTree<TElement> : RecursionlessSizeBalancedTreeMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>The stored links and size of one node.</para>
        /// <para>Хранимые связи и размер одного узла.</para>
        /// </summary>
        private struct TreeElement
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

        // A one-element array: the field stays readonly while the root it holds changes.
        private readonly TElement[] _root = { TElement.Zero };

        /// <summary>
        /// <para>The root of the tree, by reference, so attach and detach can replace it.</para>
        /// <para>Корень дерева по ссылке, чтобы присоединение и отсоединение могли его заменить.</para>
        /// </summary>
        /// <value>
        /// <para>The reference to the root node; zero while the tree is empty.</para>
        /// <para>Ссылка на корневой узел; ноль, пока дерево пусто.</para>
        /// </value>
        public ref TElement Root => ref _root[0];

        /// <summary>
        /// <para>The number of nodes in the tree.</para>
        /// <para>Число узлов в дереве.</para>
        /// </summary>
        /// <value>
        /// <para>The size of the root, or zero when the tree is empty.</para>
        /// <para>Размер корня или ноль, если дерево пусто.</para>
        /// </value>
        public TElement Count => GetSizeOrZero(Root);

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1; the node 0 means no node.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1; узел 0 означает отсутствие узла.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public RecursionlessSizeBalancedTree(int capacity) => (_elements, _allocated) = (new TreeElement[capacity], TElement.One);

        /// <summary>
        /// <para>Allocates the next unused node; nodes are allocated in increasing order starting from 1.</para>
        /// <para>Выделяет следующий неиспользуемый узел; узлы выделяются по возрастанию, начиная с 1.</para>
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
            if (!IsEmpty(newNode))
            {
                throw new InvalidOperationException("Allocated tree element is not empty.");
            }
            _allocated += TElement.One;
            return newNode;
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
            while (_allocated != TElement.One && IsEmpty(node) && _allocated - TElement.One == node)
            {
                _allocated = node;
                node -= TElement.One;
            }
        }

        /// <summary>
        /// <para>Determines whether every field of the node is zero, which is the state of a node that is not in a tree.</para>
        /// <para>Определяет, равны ли нулю все поля узла, что является состоянием узла, не находящегося в дереве.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to check.</para>
        /// <para>Проверяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the left link, the right link and the size of the node are all zero; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если левая ссылка, правая ссылка и размер узла равны нулю; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool IsEmpty(TElement node) => EqualityComparer<TreeElement>.Default.Equals(GetElement(node), default);

        /// <summary>
        /// <para>Determines whether the first node belongs to the left of the second one; the key of a node is the node itself.</para>
        /// <para>Определяет, должен ли первый узел находиться левее второго; ключом узла служит сам узел.</para>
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
        /// <para><see langword="true"/> if <paramref name="first"/> is less than <paramref name="second"/>; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если <paramref name="first"/> меньше <paramref name="second"/>; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second) => first < second;

        /// <summary>
        /// <para>Determines whether the first node belongs to the right of the second one; the key of a node is the node itself.</para>
        /// <para>Определяет, должен ли первый узел находиться правее второго; ключом узла служит сам узел.</para>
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
        /// <para><see langword="true"/> if <paramref name="first"/> is greater than <paramref name="second"/>; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если <paramref name="first"/> больше <paramref name="second"/>; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second) => first > second;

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
        protected override ref TElement GetLeftReference(TElement node) => ref GetElement(node).Left;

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
        protected override TElement GetLeft(TElement node) => GetElement(node).Left;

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
        protected override ref TElement GetRightReference(TElement node) => ref GetElement(node).Right;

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
        protected override TElement GetRight(TElement node) => GetElement(node).Right;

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
        protected override TElement GetSize(TElement node) => GetElement(node).Size;

        /// <summary>
        /// <para>Appends the value of the node to the text; the value of a node of this tree is the node itself.</para>
        /// <para>Добавляет значение узла к тексту; значением узла этого дерева служит сам узел.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose value is appended.</para>
        /// <para>Узел, значение которого добавляется.</para>
        /// </param>
        /// <param name="stringBuilder">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строки, который получает текст.</para>
        /// </param>
        protected override void PrintNodeValue(TElement node, StringBuilder stringBuilder) => stringBuilder.Append(node);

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
        protected override void SetLeft(TElement node, TElement left) => GetElement(node).Left = left;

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
        protected override void SetRight(TElement node, TElement right) => GetElement(node).Right = right;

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
        protected override void SetSize(TElement node, TElement size) => GetElement(node).Size = size;

        private ref TreeElement GetElement(TElement node) => ref _elements[UncheckedConverter<TElement, long>.Default.Convert(node)];
    }
}
