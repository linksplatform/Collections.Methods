using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Platform.Numbers;
using Platform.Collections.Methods.Trees;
using Platform.Converters;

namespace Platform.Collections.Methods.Tests
{
    public class RecursionlessSizeBalancedTree<TElement> : RecursionlessSizeBalancedTreeMethods<TElement>, IInspectableTree<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private struct TreeElement
        {
            public TElement Size;
            public TElement Left;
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

        public TElement Rebuild(TElement root) => RebuildComplete(root);

        public void SetNode(TElement node, TElement left, TElement right, TElement size)
        {
            SetLeft(node, left);
            SetRight(node, right);
            SetSize(node, size);
        }

        // The library does not pay for inspection: LeftRotate and RightRotate are not virtual, so the
        // rotations are recognized in the setters this tree implements anyway. LeftRotate(root) sets the
        // right link of root, which held its right child, and right after it makes root the left child of
        // that child; RightRotate is the mirror image. No other change of links moves a node below its
        // former child, so every rotation is counted once.
        private TElement _lastLinkParent = TElement.Zero;
        private TElement _lastLinkChild = TElement.Zero;
        private bool _lastLinkIsRight;

        private void SetLink(TElement node, TElement child, bool isRight)
        {
            ref var element = ref GetElement(node);
            if (_lastLinkParent == child && _lastLinkChild == node && _lastLinkIsRight != isRight && child != TElement.Zero)
            {
                CountRotation(isRight ? "R" : "L", child);
            }
            (_lastLinkParent, _lastLinkChild, _lastLinkIsRight) = (node, isRight ? element.Right : element.Left, isRight);
            if (isRight)
            {
                element.Right = child;
            }
            else
            {
                element.Left = child;
            }
        }

        private void CountRotation(string direction, TElement node)
        {
            Rotations++;
            RotationLog?.Add(direction + node);
        }

        public RecursionlessSizeBalancedTree(int capacity) => (_elements, _allocated) = (new TreeElement[capacity], TElement.One);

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

        protected override ref TElement GetLeftReference(TElement node) => ref GetElement(node).Left;

        protected override TElement GetLeft(TElement node) => GetElement(node).Left;

        protected override ref TElement GetRightReference(TElement node) => ref GetElement(node).Right;

        protected override TElement GetRight(TElement node) => GetElement(node).Right;

        protected override TElement GetSize(TElement node)
        {
            SizeReads++;
            return GetElement(node).Size;
        }

        protected override void PrintNodeValue(TElement node, StringBuilder sb) => sb.Append(node);

        protected override void SetLeft(TElement node, TElement left) => SetLink(node, left, isRight: false);

        protected override void SetRight(TElement node, TElement right) => SetLink(node, right, isRight: true);

        protected override void SetSize(TElement node, TElement size)
        {
            _lastLinkParent = TElement.Zero;
            GetElement(node).Size = size;
        }

        private ref TreeElement GetElement(TElement node) => ref _elements[UncheckedConverter<TElement, long>.Default.Convert(node)];
    }
}
