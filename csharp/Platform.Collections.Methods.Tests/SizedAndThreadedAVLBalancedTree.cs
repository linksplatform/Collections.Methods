using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Platform.Numbers;
using Platform.Collections.Methods.Trees;
using Platform.Converters;

namespace Platform.Collections.Methods.Tests
{
    public class SizedAndThreadedAVLBalancedTree<TElement> : SizedAndThreadedAVLBalancedTreeMethods<TElement>, IInspectableTree<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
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

        public TElement LeftOf(TElement node) => GetLeftOrDefault(node);

        public TElement RightOf(TElement node) => GetRightOrDefault(node);

        public TElement SizeOf(TElement node) => GetSizeOrZero(node);

        /// <summary>
        /// <para>The number of rotations made since the counter was last reset.</para>
        /// <para>Число поворотов, сделанных с момента последнего сброса счётчика.</para>
        /// </summary>
        public long Rotations { get; set; }

        /// <summary>
        /// <para>The number of node sizes read since the counter was last reset.</para>
        /// <para>Число прочитанных размеров узлов с момента последнего сброса счётчика.</para>
        /// </summary>
        public long SizeReads { get; set; }

        /// <summary>
        /// <para>When set, every rotation is recorded as "L" or "R" followed by the node that moved down.</para>
        /// <para>Если задан, каждый поворот записывается как "L" или "R" и узел, который опустился вниз.</para>
        /// </summary>
        public List<string>? RotationLog { get; set; }

        public TElement NextOf(TElement node) => GetNext(node);

        public TElement PreviousOf(TElement node) => GetPrevious(node);

        public TElement LeftestOf(TElement node) => GetLeftest(node);

        public TElement RightestOf(TElement node) => GetRightest(node);

        public void PrintNodeTo(TElement node, StringBuilder sb) => PrintNode(node, sb);

        public sbyte BalanceOf(TElement node) => GetBalance(node);

        public bool LeftIsChildOf(TElement node) => GetLeftIsChild(node);

        public bool RightIsChildOf(TElement node) => GetRightIsChild(node);

        /// <summary>
        /// <para>The left link of the node: the left child or, when there is no left child, the thread to the previous node.</para>
        /// <para>Левая ссылка узла: левый потомок или, если его нет, нить к предыдущему узлу.</para>
        /// </summary>
        public TElement LeftLinkOf(TElement node) => GetLeft(node);

        /// <summary>
        /// <para>The right link of the node: the right child or, when there is no right child, the thread to the next node.</para>
        /// <para>Правая ссылка узла: правый потомок или, если его нет, нить к следующему узлу.</para>
        /// </summary>
        public TElement RightLinkOf(TElement node) => GetRight(node);

        public TElement RotateLeftWithBalance(TElement node)
        {
            Rotations++;
            RotationLog?.Add("L" + node);
            return LeftRotateWithBalance(node);
        }

        public TElement RotateRightWithBalance(TElement node)
        {
            Rotations++;
            RotationLog?.Add("R" + node);
            return RightRotateWithBalance(node);
        }

        public SizedAndThreadedAVLBalancedTree(int capacity) => (_elements, _allocated) = (new TreeElement[capacity], TElement.One);

        public TElement Allocate()
        {
            var newNode = _allocated;
            if (IsEmpty(newNode))
            {
                _allocated = _allocated+TElement.One;
                return newNode;
            }
            else
            {
                throw new InvalidOperationException("Allocated tree element is not empty.");
            }
        }

        public void Free(TElement node)
        {
            while ((_allocated != TElement.One) && IsEmpty(node))
            {
                var lastNode = _allocated-TElement.One;
                if ((lastNode == node))
                {
                    _allocated = lastNode;
                    node = node-TElement.One;
                }
                else
                {
                    return;
                }
            }
        }

        public bool IsEmpty(TElement node) => EqualityComparer<TreeElement>.Default.Equals(GetElement(node), default);

        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second) => first < second;

        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second) => first > second;

        protected override sbyte GetBalance(TElement node) => GetElement(node).Balance;

        protected override bool GetLeftIsChild(TElement node) => GetElement(node).LeftIsChild;

        protected override ref TElement GetLeftReference(TElement node) => ref GetElement(node).Left;

        protected override TElement GetLeft(TElement node) => GetElement(node).Left;

        protected override bool GetRightIsChild(TElement node) => GetElement(node).RightIsChild;

        protected override ref TElement GetRightReference(TElement node) => ref GetElement(node).Right;

        protected override TElement GetRight(TElement node) => GetElement(node).Right;

        protected override TElement GetSize(TElement node)
        {
            SizeReads++;
            return GetElement(node).Size;
        }

        protected override void PrintNodeValue(TElement node, StringBuilder sb) => sb.Append(node);

        protected override void SetBalance(TElement node, sbyte value) => GetElement(node).Balance = value;

        protected override void SetLeft(TElement node, TElement left) => GetElement(node).Left = left;

        protected override void SetLeftIsChild(TElement node, bool value) => GetElement(node).LeftIsChild = value;

        protected override void SetRight(TElement node, TElement right) => GetElement(node).Right = right;

        protected override void SetRightIsChild(TElement node, bool value) => GetElement(node).RightIsChild = value;

        protected override void SetSize(TElement node, TElement size) => GetElement(node).Size = size;
        private ref TreeElement GetElement(TElement node) => ref _elements[UncheckedConverter<TElement, long>.Default.Convert(node)];
    }
}
