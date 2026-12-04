using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;
using Platform.Converters;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A plain sized and threaded AVL tree that stores its nodes in an array and does nothing but what the tree needs: the benchmarks measure it. <see cref="InspectableSizedAndThreadedAVLBalancedTree{TElement}"/> adds what the tests inspect.</para>
    /// <para>Простое АВЛ-дерево с размерами и нитями, которое хранит узлы в массиве и делает только то, что нужно дереву: его измеряют бенчмарки. <see cref="InspectableSizedAndThreadedAVLBalancedTree{TElement}"/> добавляет то, что проверяют тесты.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; a node is an index in the node array and is also its own key.</para>
    /// <para>Беззнаковый целочисленный тип узлов; узел — это индекс в массиве узлов, и он же служит своим ключом.</para>
    /// </typeparam>
    public class SizedAndThreadedAVLBalancedTree<TElement> : SizedAndThreadedAVLBalancedTreeMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>The stored links, size, balance and link kinds of one node.</para>
        /// <para>Хранимые связи, размер, показатель баланса и виды связей одного узла.</para>
        /// </summary>
        private struct TreeElement
        {
            /// <summary>
            /// <para>The number of nodes in the subtree of the node, including the node itself; zero for an unused node.</para>
            /// <para>Количество узлов в поддереве узла, включая сам узел; ноль для неиспользуемого узла.</para>
            /// </summary>
            public TElement Size;
            /// <summary>
            /// <para>The left child of the node, or the thread to the previous node when <see cref="LeftIsChild"/> is <see langword="false"/>.</para>
            /// <para>Левый потомок узла или нить к предыдущему узлу, если <see cref="LeftIsChild"/> равно <see langword="false"/>.</para>
            /// </summary>
            public TElement Left;
            /// <summary>
            /// <para>The right child of the node, or the thread to the next node when <see cref="RightIsChild"/> is <see langword="false"/>.</para>
            /// <para>Правый потомок узла или нить к следующему узлу, если <see cref="RightIsChild"/> равно <see langword="false"/>.</para>
            /// </summary>
            public TElement Right;
            /// <summary>
            /// <para>The height of the right subtree minus the height of the left subtree.</para>
            /// <para>Высота правого поддерева минус высота левого поддерева.</para>
            /// </summary>
            public sbyte Balance;
            /// <summary>
            /// <para>Whether <see cref="Left"/> is a child rather than a thread.</para>
            /// <para>Является ли <see cref="Left"/> потомком, а не нитью.</para>
            /// </summary>
            public bool LeftIsChild;
            /// <summary>
            /// <para>Whether <see cref="Right"/> is a child rather than a thread.</para>
            /// <para>Является ли <see cref="Right"/> потомком, а не нитью.</para>
            /// </summary>
            public bool RightIsChild;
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
        public SizedAndThreadedAVLBalancedTree(int capacity) => (_elements, _allocated) = (new TreeElement[capacity], TElement.One);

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
        /// <para><see langword="true"/> if the links, the size, the balance and both child flags of the node are all zero; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если ссылки, размер, баланс и оба признака потомков узла равны нулю; иначе <see langword="false"/>.</para>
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
        /// <para>Returns a reference to the left link field of the node, so that the tree methods can replace the link in place; the field holds the left child or, when the node has none, the thread to the previous node.</para>
        /// <para>Возвращает ссылку на поле левой связи узла, чтобы методы дерева могли заменить связь на месте; поле хранит левого потомка или, если его нет, нить к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left link field is returned.</para>
        /// <para>Узел, поле левой связи которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link field of <paramref name="node"/> in the node array.</para>
        /// <para>Ссылка на поле левой связи узла <paramref name="node"/> в массиве узлов.</para>
        /// </returns>
        protected override ref TElement GetLeftReference(TElement node) => ref GetElement(node).Left;

        /// <summary>
        /// <para>Reads the left link of the node, which is the left child or, when <see cref="GetLeftIsChild(TElement)"/> is <see langword="false"/>, the thread to the previous node.</para>
        /// <para>Читает левую связь узла: левого потомка или, если <see cref="GetLeftIsChild(TElement)"/> равно <see langword="false"/>, нить к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left link is read.</para>
        /// <para>Узел, левая связь которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, the previous node, or zero when <paramref name="node"/> is the first node and has no left child.</para>
        /// <para>Левый потомок узла <paramref name="node"/>, предыдущий узел или ноль, если <paramref name="node"/> — первый узел без левого потомка.</para>
        /// </returns>
        protected override TElement GetLeft(TElement node) => GetElement(node).Left;

        /// <summary>
        /// <para>Returns a reference to the right link field of the node, so that the tree methods can replace the link in place; the field holds the right child or, when the node has none, the thread to the next node.</para>
        /// <para>Возвращает ссылку на поле правой связи узла, чтобы методы дерева могли заменить связь на месте; поле хранит правого потомка или, если его нет, нить к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right link field is returned.</para>
        /// <para>Узел, поле правой связи которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link field of <paramref name="node"/> in the node array.</para>
        /// <para>Ссылка на поле правой связи узла <paramref name="node"/> в массиве узлов.</para>
        /// </returns>
        protected override ref TElement GetRightReference(TElement node) => ref GetElement(node).Right;

        /// <summary>
        /// <para>Reads the right link of the node, which is the right child or, when <see cref="GetRightIsChild(TElement)"/> is <see langword="false"/>, the thread to the next node.</para>
        /// <para>Читает правую связь узла: правого потомка или, если <see cref="GetRightIsChild(TElement)"/> равно <see langword="false"/>, нить к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right link is read.</para>
        /// <para>Узел, правая связь которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, the next node, or zero when <paramref name="node"/> is the last node and has no right child.</para>
        /// <para>Правый потомок узла <paramref name="node"/>, следующий узел или ноль, если <paramref name="node"/> — последний узел без правого потомка.</para>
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
        /// <para>Writes the left link of the node; <see cref="SetLeftIsChild(TElement, bool)"/> tells whether it is a child or a thread.</para>
        /// <para>Записывает левую связь узла; <see cref="SetLeftIsChild(TElement, bool)"/> указывает, потомок это или нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left link is written.</para>
        /// <para>Узел, левая связь которого записывается.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child or previous node, or zero for none.</para>
        /// <para>Новый левый потомок или предыдущий узел либо ноль, если связи нет.</para>
        /// </param>
        protected override void SetLeft(TElement node, TElement left) => GetElement(node).Left = left;

        /// <summary>
        /// <para>Writes the right link of the node; <see cref="SetRightIsChild(TElement, bool)"/> tells whether it is a child or a thread.</para>
        /// <para>Записывает правую связь узла; <see cref="SetRightIsChild(TElement, bool)"/> указывает, потомок это или нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right link is written.</para>
        /// <para>Узел, правая связь которого записывается.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child or next node, or zero for none.</para>
        /// <para>Новый правый потомок или следующий узел либо ноль, если связи нет.</para>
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

        /// <summary>
        /// <para>Reads the balance of the node.</para>
        /// <para>Читает баланс узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose balance is read.</para>
        /// <para>Узел, баланс которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the right subtree of <paramref name="node"/> minus the height of its left subtree.</para>
        /// <para>Высота правого поддерева узла <paramref name="node"/> минус высота его левого поддерева.</para>
        /// </returns>
        protected override sbyte GetBalance(TElement node) => GetElement(node).Balance;

        /// <summary>
        /// <para>Determines whether the left link of the node is its left child rather than a thread to the previous node.</para>
        /// <para>Определяет, является ли левая связь узла его левым потомком, а не нитью к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to check.</para>
        /// <para>Проверяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if <paramref name="node"/> has a left child; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если у узла <paramref name="node"/> есть левый потомок; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool GetLeftIsChild(TElement node) => GetElement(node).LeftIsChild;

        /// <summary>
        /// <para>Determines whether the right link of the node is its right child rather than a thread to the next node.</para>
        /// <para>Определяет, является ли правая связь узла его правым потомком, а не нитью к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to check.</para>
        /// <para>Проверяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if <paramref name="node"/> has a right child; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если у узла <paramref name="node"/> есть правый потомок; иначе <see langword="false"/>.</para>
        /// </returns>
        protected override bool GetRightIsChild(TElement node) => GetElement(node).RightIsChild;

        /// <summary>
        /// <para>Writes the balance of the node.</para>
        /// <para>Записывает баланс узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose balance is written.</para>
        /// <para>Узел, баланс которого записывается.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new height of the right subtree minus the height of the left subtree.</para>
        /// <para>Новая высота правого поддерева минус высота левого поддерева.</para>
        /// </param>
        protected override void SetBalance(TElement node, sbyte value) => GetElement(node).Balance = value;

        /// <summary>
        /// <para>Marks whether the left link of the node is its left child or a thread to the previous node.</para>
        /// <para>Отмечает, является ли левая связь узла его левым потомком или нитью к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose flag is written.</para>
        /// <para>Узел, признак которого записывается.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая связь — потомок; <see langword="false"/>, если это нить.</para>
        /// </param>
        protected override void SetLeftIsChild(TElement node, bool value) => GetElement(node).LeftIsChild = value;

        /// <summary>
        /// <para>Marks whether the right link of the node is its right child or a thread to the next node.</para>
        /// <para>Отмечает, является ли правая связь узла его правым потомком или нитью к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose flag is written.</para>
        /// <para>Узел, признак которого записывается.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая связь — потомок; <see langword="false"/>, если это нить.</para>
        /// </param>
        protected override void SetRightIsChild(TElement node, bool value) => GetElement(node).RightIsChild = value;

        private ref TreeElement GetElement(TElement node) => ref _elements[UncheckedConverter<TElement, long>.Default.Convert(node)];
    }
}
