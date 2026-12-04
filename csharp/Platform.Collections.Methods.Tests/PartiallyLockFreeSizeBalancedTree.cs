using System;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    public class PartiallyLockFreeSizeBalancedTree<TElement> : PartiallyLockFreeSizeBalancedTreeMethods<TElement> 
        where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private struct TreeElement
        {
            public TElement Size;
            public TElement Left;
            public TElement Right;
        }
        
        private readonly TreeElement[] _elements;
        private TElement _allocated;

        public TElement Root;

        public TElement Count => GetSizeOrZero(Root);

        public PartiallyLockFreeSizeBalancedTree(int capacity, int balancingThreshold = DefaultBalancingThreshold) 
            : base(balancingThreshold)
        {
            _elements = new TreeElement[capacity];
            _allocated = TElement.One;
        }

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

        protected override ref TElement GetLeftReference(TElement node) => ref _elements[int.CreateTruncating(node)].Left;
        protected override ref TElement GetRightReference(TElement node) => ref _elements[int.CreateTruncating(node)].Right;
        protected override TElement GetLeft(TElement node) => _elements[int.CreateTruncating(node)].Left;
        protected override TElement GetRight(TElement node) => _elements[int.CreateTruncating(node)].Right;
        protected override TElement GetSize(TElement node) => _elements[int.CreateTruncating(node)].Size;
        protected override void SetLeft(TElement node, TElement left) => _elements[int.CreateTruncating(node)].Left = left;
        protected override void SetRight(TElement node, TElement right) => _elements[int.CreateTruncating(node)].Right = right;
        protected override void SetSize(TElement node, TElement size) => _elements[int.CreateTruncating(node)].Size = size;

        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second) => first < second;
        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second) => first > second;

        protected override void PrintNodeValue(TElement node, StringBuilder sb) => sb.Append($":{node}");

        private bool IsEmpty(TElement node) => GetSize(node) == TElement.Zero;

        protected override ref TElement GetSizeReference(TElement node) => ref _elements[int.CreateTruncating(node)].Size;

        /// <summary>
        /// Validates binary search tree order, subtree sizes and (optionally) the size balanced tree property of the whole tree.
        /// Must be called when no other operation is in flight.
        /// </summary>
        /// <returns>The number of nodes reachable from the root.</returns>
        public int Validate(TElement root, bool requireSizeBalance)
        {
            var visited = new System.Collections.Generic.HashSet<TElement>();
            return Validate(root, default, false, default, false, requireSizeBalance, visited);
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
            if ((hasMin && !FirstIsToTheRightOfSecond(node, min)) || (hasMax && !FirstIsToTheLeftOfSecond(node, max)))
            {
                throw new InvalidOperationException($"Node {node} breaks the binary search tree order.");
            }
            var left = GetLeft(node);
            var right = GetRight(node);
            var leftCount = Validate(left, min, hasMin, node, true, requireSizeBalance, visited);
            var rightCount = Validate(right, node, true, max, hasMax, requireSizeBalance, visited);
            var count = leftCount + rightCount + 1;
            if (int.CreateTruncating(GetSize(node)) != count)
            {
                throw new InvalidOperationException($"Size of {node} is {GetSize(node)}, but {count} nodes are reachable.");
            }
            if (requireSizeBalance)
            {
                var leftSize = GetSizeOrZero(left);
                var rightSize = GetSizeOrZero(right);
                if (GetLeftSize(right) > leftSize || GetRightSize(right) > leftSize || GetLeftSize(left) > rightSize || GetRightSize(left) > rightSize)
                {
                    throw new InvalidOperationException($"Node {node} breaks the size balanced tree property.");
                }
            }
            return count;
        }

        public int GetHeight(TElement node) => node == TElement.Zero ? 0 : 1 + Math.Max(GetHeight(GetLeft(node)), GetHeight(GetRight(node)));
    }
}
