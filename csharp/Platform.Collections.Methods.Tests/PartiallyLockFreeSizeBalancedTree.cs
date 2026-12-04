using System;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    public class PartiallyLockFreeSizeBalancedTree<TElement> : PartiallyLockFreeSizeBalancedTreeMethods<TElement> 
        where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private record struct TreeElement
        {
            public TElement Size;
            public TElement Left;
            public TElement Right;
        }

        private readonly TreeElement[] _elements;
        private TElement _allocated;

        private readonly Func<TElement, TElement> _getKey;

        // A one-element array: the field stays readonly while the root it holds changes.
        private readonly TElement[] _root = { TElement.Zero };

        /// <summary>
        /// The root of the tree, by reference, so the tree methods can replace it.
        /// </summary>
        public ref TElement Root => ref _root[0];

        /// <summary>
        /// Called on each comparison of two nodes, allows tests to pause a thread inside a tree operation.
        /// </summary>
        public Action<TElement, TElement>? OnCompare { get; set; }

        /// <summary>
        /// When true, reading the size of the null node (0) throws, to prove that the tree never reads node 0:
        /// a storage that has no element 0 would fail there.
        /// </summary>
        public bool ForbidNullNodeSize { get; set; }

        /// <summary>
        /// The count of attached nodes. Sizes of the ancestors of nodes waiting for balancing are not updated yet,
        /// so when there are such nodes the reachable nodes are counted. Exact only when no other operation is in flight.
        /// </summary>
        public TElement Count => PendingBalancingCount == 0 ? GetSizeOrZero(Root) : TElement.CreateTruncating(CountNodes(Root));

        /// <summary>
        /// Creates a tree with the default balancing threshold of the parameterless base constructor.
        /// </summary>
        public PartiallyLockFreeSizeBalancedTree(int capacity) => (_elements, _allocated, _getKey) = (new TreeElement[capacity], TElement.One, node => node);

        public PartiallyLockFreeSizeBalancedTree(int capacity, int balancingThreshold) : this(capacity, balancingThreshold, node => node)
        {
        }

        /// <summary>
        /// Creates a tree that orders the nodes by the keys <paramref name="getKey"/> returns, so different nodes can have equal keys.
        /// </summary>
        public PartiallyLockFreeSizeBalancedTree(int capacity, int balancingThreshold, Func<TElement, TElement> getKey)
            : base(balancingThreshold)
            => (_elements, _allocated, _getKey) = (new TreeElement[capacity], TElement.One, getKey);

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
        protected override TElement GetSize(TElement node)
        {
            if (ForbidNullNodeSize && node == TElement.Zero)
            {
                throw new InvalidOperationException("The size of the null node is read.");
            }
            return _elements[int.CreateTruncating(node)].Size;
        }
        protected override void SetLeft(TElement node, TElement left) => _elements[int.CreateTruncating(node)].Left = left;
        protected override void SetRight(TElement node, TElement right) => _elements[int.CreateTruncating(node)].Right = right;
        protected override void SetSize(TElement node, TElement size) => _elements[int.CreateTruncating(node)].Size = size;

        protected override bool FirstIsToTheLeftOfSecond(TElement first, TElement second)
        {
            OnCompare?.Invoke(first, second);
            return _getKey(first) < _getKey(second);
        }

        protected override bool FirstIsToTheRightOfSecond(TElement first, TElement second)
        {
            OnCompare?.Invoke(first, second);
            return _getKey(first) > _getKey(second);
        }

        protected override void PrintNodeValue(TElement node, StringBuilder sb) => sb.Append($":{node}");

        private bool IsEmpty(TElement node) => GetSize(node) == TElement.Zero;

        /// <summary>
        /// Validates binary search tree order and (when the tree is balanced) subtree sizes and the size balanced tree property of the whole tree.
        /// Must be called when no other operation is in flight.
        /// </summary>
        /// <param name="requireSizeBalance">
        /// True to check exact sizes and the size balanced tree property (valid after balancing),
        /// false to check only the order and that each node is reachable once (sizes of the nodes attached since the last balancing are not exact).
        /// </param>
        /// <returns>The number of nodes reachable from the root.</returns>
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

        public int CountNodes(TElement node) => node == TElement.Zero ? 0 : 1 + CountNodes(GetLeft(node)) + CountNodes(GetRight(node));

        public int GetHeight(TElement node) => node == TElement.Zero ? 0 : 1 + Math.Max(GetHeight(GetLeft(node)), GetHeight(GetRight(node)));
    }
}
