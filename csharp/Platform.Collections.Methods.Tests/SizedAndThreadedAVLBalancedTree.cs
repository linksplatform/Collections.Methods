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
    public class SizedAndThreadedAVLBalancedTree<TElement> : SizedAndThreadedAVLBalancedTreeMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private struct TreeElement
        {
            public TElement Size;
            public TElement Left;
            public TElement Right;
            public sbyte Balance;
            public bool LeftIsChild;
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
        public ref TElement Root => ref _root[0];

        public TElement Count => GetSizeOrZero(Root);

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1; the node 0 means no node.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1; узел 0 означает отсутствие узла.</para>
        /// </summary>
        public SizedAndThreadedAVLBalancedTree(int capacity) => (_elements, _allocated) = (new TreeElement[capacity], TElement.One);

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

        public void Free(TElement node)
        {
            while (_allocated != TElement.One && IsEmpty(node) && _allocated - TElement.One == node)
            {
                _allocated = node;
                node -= TElement.One;
            }
        }

        public bool IsEmpty(TElement node) => EqualityComparer<TreeElement>.Default.Equals(GetElement(node), default);

        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second) => first < second;

        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second) => first > second;

        protected override ref TElement GetLeftReference(TElement node) => ref GetElement(node).Left;

        protected override TElement GetLeft(TElement node) => GetElement(node).Left;

        protected override ref TElement GetRightReference(TElement node) => ref GetElement(node).Right;

        protected override TElement GetRight(TElement node) => GetElement(node).Right;

        protected override TElement GetSize(TElement node) => GetElement(node).Size;

        protected override void PrintNodeValue(TElement node, StringBuilder stringBuilder) => stringBuilder.Append(node);

        protected override void SetLeft(TElement node, TElement left) => GetElement(node).Left = left;

        protected override void SetRight(TElement node, TElement right) => GetElement(node).Right = right;

        protected override void SetSize(TElement node, TElement size) => GetElement(node).Size = size;

        protected override sbyte GetBalance(TElement node) => GetElement(node).Balance;

        protected override bool GetLeftIsChild(TElement node) => GetElement(node).LeftIsChild;

        protected override bool GetRightIsChild(TElement node) => GetElement(node).RightIsChild;

        protected override void SetBalance(TElement node, sbyte value) => GetElement(node).Balance = value;

        protected override void SetLeftIsChild(TElement node, bool value) => GetElement(node).LeftIsChild = value;

        protected override void SetRightIsChild(TElement node, bool value) => GetElement(node).RightIsChild = value;

        private ref TreeElement GetElement(TElement node) => ref _elements[UncheckedConverter<TElement, long>.Default.Convert(node)];
    }
}
