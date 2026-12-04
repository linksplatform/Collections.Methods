//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the partially lock-free size balanced tree methods with delayed (relaxed) balancing.
    /// </para>
    /// <para>
    /// The tree is locked only for balancing. Every <see cref="BalancingThreshold"/> attaches are performed
    /// without any locking or balancing: concurrent <see cref="Attach"/> calls link new nodes into the tree
    /// using only atomic compare-and-swap on empty child slots and atomic increments of subtree sizes,
    /// so attaching threads never block each other. Nodes attached since the last balancing are remembered,
    /// and when their number reaches the threshold one of the attaching threads takes the exclusive (balancing)
    /// lock and restores the size balanced tree property only along the paths of these nodes.
    /// </para>
    /// <para>
    /// Concurrency guarantees:
    /// <list type="bullet">
    /// <item><description><see cref="Attach"/> may be called concurrently with other <see cref="Attach"/> and <see cref="Contains(TElement, TElement)"/> calls; such calls do not wait for each other (they wait only for a running balancing/detach).</description></item>
    /// <item><description><see cref="Contains(TElement, TElement)"/> may be called concurrently with <see cref="Attach"/> calls and with other readers.</description></item>
    /// <item><description><see cref="Detach"/> and <see cref="Balance"/> take the exclusive lock: they wait until in-flight attaches and reads finish, and block new ones while running.</description></item>
    /// <item><description>Subtree sizes are always exact when no attach is in flight. While attaches are in flight a size may already include nodes that are being linked.</description></item>
    /// <item><description>After <see cref="Balance"/> (or after any <see cref="Detach"/>) the whole tree satisfies the size balanced tree property.</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// One instance must be used with a single tree root, because nodes waiting for balancing are tracked per instance.
    /// Lock-free behaviour requires 32-bit or 64-bit <typeparamref name="TElement"/> (see <see cref="IsLockFree"/>).
    /// </para>
    /// </summary>
    /// <seealso cref="SizedBinaryTreeMethodsBase{TElement}"/>
    public abstract class PartiallyLockFreeSizeBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement>
        where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>The default number of attaches performed without balancing.</para>
        /// <para></para>
        /// </summary>
        public const int DefaultBalancingThreshold = 64;

        private const int ExclusiveFlag = 1 << 30;

        /// <summary>
        /// <para>
        /// <see cref="ExclusiveFlag"/> is set while balancing or detaching is requested or running,
        /// the rest of the bits store the number of threads that are inside shared (attach or read) operations.
        /// </para>
        /// <para></para>
        /// </summary>
        private int _state;
        private readonly object _exclusiveLock = new();
        private readonly TElement[] _pendingNodes;
        private readonly PendingNodesComparer _pendingNodesComparer;
        private readonly int _balancingThreshold;
        private int _pendingNodesCount;
        private volatile bool _pendingNodesOverflow;

        /// <summary>
        /// <para>
        /// Initializes a new instance of the <see cref="PartiallyLockFreeSizeBalancedTreeMethods{TElement}"/> class.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para></para>
        /// </param>
        protected PartiallyLockFreeSizeBalancedTreeMethods(int balancingThreshold = DefaultBalancingThreshold)
        {
            if (balancingThreshold < 1 || balancingThreshold > (1 << 24))
            {
                throw new ArgumentOutOfRangeException(nameof(balancingThreshold), balancingThreshold, "Balancing threshold should be in [1, 16777216] range.");
            }
            _balancingThreshold = balancingThreshold;
            _pendingNodes = new TElement[balancingThreshold * 2 + 64];
            _pendingNodesComparer = new PendingNodesComparer(this);
        }

        /// <summary>
        /// <para>Gets the number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para></para>
        /// </summary>
        public int BalancingThreshold => _balancingThreshold;

        /// <summary>
        /// <para>Gets the number of attached nodes that are waiting for balancing.</para>
        /// <para></para>
        /// </summary>
        public int PendingBalancingCount => Volatile.Read(ref _pendingNodesCount);

        /// <summary>
        /// <para>Gets a value indicating whether attaches do not take any locks for the <typeparamref name="TElement"/> type (true for 32-bit and 64-bit elements).</para>
        /// <para></para>
        /// </summary>
        public bool IsLockFree => AtomicElement<TElement>.IsLockFree;

        /// <summary>
        /// <para>
        /// Gets the reference to the size of the specified node. It is used for atomic size increments during lock-free attaches.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The reference to the size of the node.</para>
        /// <para></para>
        /// </returns>
        protected abstract ref TElement GetSizeReference(TElement node);

        /// <summary>
        /// <para>
        /// Attaches the node to the tree without locking or balancing.
        /// Triggers balancing when the number of nodes waiting for balancing reaches <see cref="BalancingThreshold"/>.
        /// Safe to call concurrently with other <see cref="Attach"/> and <see cref="Contains(TElement, TElement)"/> calls.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para></para>
        /// </param>
        public override void Attach(ref TElement root, TElement node)
        {
            bool balancingRequired;
            EnterShared(isAttach: true);
            try
            {
                AttachCore(ref root, node);
                balancingRequired = RegisterPendingNode(node);
            }
            finally
            {
                ExitShared();
            }
            if (balancingRequired)
            {
                Balance(ref root);
            }
        }

        /// <summary>
        /// <para>
        /// Links the node into the tree as a new leaf without balancing.
        /// Only atomic operations are used: subtree sizes are incremented atomically on the way down,
        /// and the node is published with a compare-and-swap on an empty child slot.
        /// Must be called only while no rotations can happen (inside the shared mode).
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para></para>
        /// </param>
        protected override void AttachCore(ref TElement root, TElement node)
        {
            ref var slot = ref root;
            while (true)
            {
                var current = AtomicElement<TElement>.Read(ref slot);
                if (current == TElement.Zero)
                {
                    // The node is not published yet, so its fields are written only here: an already attached node
                    // (that is found on the way down) is never modified.
                    SetLeft(node, TElement.Zero);
                    SetRight(node, TElement.Zero);
                    SetSize(node, TElement.One);
                    // The compare-and-swap is a full fence, so the node fields written above are visible to everyone who sees the node.
                    if (AtomicElement<TElement>.CompareExchange(ref slot, node, TElement.Zero) == TElement.Zero)
                    {
                        return;
                    }
                    // Another thread has linked its node into this slot: continue the descent from that node.
                    continue;
                }
                if (current == node)
                {
                    RevertSizeIncrements(root, node);
                    throw new InvalidOperationException($"Node {node} is already attached to the tree.");
                }
                // While in the shared mode links only change from zero to a node, so once we descend into
                // a subtree, the node will certainly be linked somewhere inside of it.
                AtomicElement<TElement>.Increment(ref GetSizeReference(current));
                if (FirstIsToTheLeftOfSecond(node, current))
                {
                    slot = ref GetLeftReference(current);
                }
                else
                {
                    slot = ref GetRightReference(current);
                }
            }
        }

        /// <summary>
        /// <para>
        /// Decrements the sizes of the ancestors of the already attached node, that were incremented by a failed attach.
        /// The path from the root to the node is stable, because in the shared mode links only change from zero to a node.
        /// </para>
        /// <para></para>
        /// </summary>
        private void RevertSizeIncrements(TElement root, TElement node)
        {
            var current = AtomicElement<TElement>.Read(ref root);
            while (current != node)
            {
                AtomicElement<TElement>.Decrement(ref GetSizeReference(current));
                current = FirstIsToTheLeftOfSecond(node, current)
                    ? AtomicElement<TElement>.Read(ref GetLeftReference(current))
                    : AtomicElement<TElement>.Read(ref GetRightReference(current));
            }
        }

        /// <summary>
        /// <para>
        /// Balances the tree: restores the size balanced tree property along the paths of all nodes attached since the last balancing.
        /// Takes the exclusive lock.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para></para>
        /// </param>
        public void Balance(ref TElement root)
        {
            EnterExclusive();
            try
            {
                BalanceCore(ref root);
            }
            finally
            {
                ExitExclusive();
            }
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the tree and keeps the tree size balanced. Takes the exclusive lock.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para></para>
        /// </param>
        public override void Detach(ref TElement root, TElement node)
        {
            EnterExclusive();
            try
            {
                BalanceCore(ref root);
                DetachCore(ref root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
                ValidateSizes(root);
#endif
            }
            finally
            {
                ExitExclusive();
            }
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree and restores the size balanced tree property on the way back up.
        /// Must be called only inside the exclusive mode on a balanced tree.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para></para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not found or a duplicate is found in the tree.</para>
        /// <para></para>
        /// </exception>
        protected override void DetachCore(ref TElement root, TElement node)
        {
            var current = root;
            if (current == TElement.Zero)
            {
                throw new InvalidOperationException($"Node {node} is not found in the tree.");
            }
            if (current == node)
            {
                var left = GetLeft(node);
                var right = GetRight(node);
                if (left == TElement.Zero)
                {
                    root = right;
                }
                else if (right == TElement.Zero)
                {
                    root = left;
                }
                else
                {
                    var replacement = DetachLeftest(ref GetRightReference(node));
                    SetLeft(replacement, left);
                    SetRight(replacement, GetRight(node));
                    FixSize(replacement);
                    root = replacement;
                    Maintain(ref root);
                }
                ClearNode(node);
                return;
            }
            if (FirstIsToTheLeftOfSecond(node, current))
            {
                DetachCore(ref GetLeftReference(current), node);
            }
            else if (FirstIsToTheRightOfSecond(node, current))
            {
                DetachCore(ref GetRightReference(current), node);
            }
            else
            {
                throw new InvalidOperationException("Duplicate link found in the tree.");
            }
            DecrementSize(current);
            Maintain(ref root);
        }

        /// <summary>
        /// <para>
        /// Checks whether the tree contains a node with the same key as the specified node.
        /// Safe to call concurrently with <see cref="Attach"/> calls.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="root">
        /// <para>The current root of the tree. To read the root safely while the tree is balanced by other threads use <see cref="Contains(TElement, ref TElement)"/>.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The bool.</para>
        /// <para></para>
        /// </returns>
        public override bool Contains(TElement node, TElement root)
        {
            EnterShared(isAttach: false);
            try
            {
                return ContainsCore(node, root);
            }
            finally
            {
                ExitShared();
            }
        }

        /// <summary>
        /// <para>
        /// Checks whether the tree contains a node with the same key as the specified node.
        /// The root is read after other operations are excluded, so the method is safe to call concurrently with any other operation.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The bool.</para>
        /// <para></para>
        /// </returns>
        public bool Contains(TElement node, ref TElement root)
        {
            EnterShared(isAttach: false);
            try
            {
                return ContainsCore(node, AtomicElement<TElement>.Read(ref root));
            }
            finally
            {
                ExitShared();
            }
        }

        private bool ContainsCore(TElement node, TElement current)
        {
            while (current != TElement.Zero)
            {
                if (FirstIsToTheLeftOfSecond(node, current))
                {
                    current = AtomicElement<TElement>.Read(ref GetLeftReference(current));
                }
                else if (FirstIsToTheRightOfSecond(node, current))
                {
                    current = AtomicElement<TElement>.Read(ref GetRightReference(current));
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private bool RegisterPendingNode(TElement node)
        {
            var index = Interlocked.Increment(ref _pendingNodesCount) - 1;
            if (index < _pendingNodes.Length)
            {
                _pendingNodes[index] = node;
            }
            else
            {
                // The node will be found by the full tree rebalancing.
                _pendingNodesOverflow = true;
            }
            // Exactly one thread per balancing epoch observes this index, it is responsible for the balancing.
            return index == _balancingThreshold - 1;
        }

        private void BalanceCore(ref TElement root)
        {
            var count = _pendingNodesCount;
            if (count == 0 && !_pendingNodesOverflow)
            {
                return;
            }
            if (_pendingNodesOverflow || count > _pendingNodes.Length)
            {
                MaintainAll(ref root);
                count = _pendingNodes.Length;
            }
            else
            {
                Array.Sort(_pendingNodes, 0, count, _pendingNodesComparer);
                MaintainPaths(ref root, 0, count);
            }
            Array.Clear(_pendingNodes, 0, count);
            _pendingNodesOverflow = false;
            Volatile.Write(ref _pendingNodesCount, 0);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            ValidateSizes(root);
#endif
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree property in post-order on every node that is an ancestor of
        /// (or is) one of the pending nodes in the [start, end) range of the sorted pending nodes array.
        /// All other subtrees were not changed since the last balancing, so they are already balanced.
        /// </para>
        /// <para></para>
        /// </summary>
        private void MaintainPaths(ref TElement root, int start, int end)
        {
            var node = root;
            if (node == TElement.Zero || start >= end)
            {
                return;
            }
            var split = start;
            var high = end;
            while (split < high)
            {
                var middle = (split + high) >> 1;
                if (FirstIsToTheLeftOfSecond(_pendingNodes[middle], node))
                {
                    split = middle + 1;
                }
                else
                {
                    high = middle;
                }
            }
            var rightStart = split < end && _pendingNodes[split] == node ? split + 1 : split;
            MaintainPaths(ref GetLeftReference(node), start, split);
            MaintainPaths(ref GetRightReference(node), rightStart, end);
            Maintain(ref root);
        }

        private void MaintainAll(ref TElement root)
        {
            var node = root;
            if (node == TElement.Zero)
            {
                return;
            }
            MaintainAll(ref GetLeftReference(node));
            MaintainAll(ref GetRightReference(node));
            Maintain(ref root);
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree property at the root of the subtree, given that both of its child subtrees already satisfy it.
        /// Unlike the classic maintain operation (that assumes a single attach since the last maintain), it handles imbalance of any degree.
        /// Each rotation strictly decreases the sum of depths of all nodes, so the loop always terminates.
        /// </para>
        /// <para></para>
        /// </summary>
        private void Maintain(ref TElement root)
        {
            while (true)
            {
                var node = root;
                var left = GetLeft(node);
                var right = GetRight(node);
                var leftSize = GetSizeOrZero(left);
                var rightSize = GetSizeOrZero(right);
                if (left != TElement.Zero)
                {
                    if (GetSizeOrZero(GetLeft(left)) > rightSize)
                    {
                        RightRotate(ref root);
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                    if (GetSizeOrZero(GetRight(left)) > rightSize)
                    {
                        LeftRotate(ref GetLeftReference(node));
                        RightRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                }
                if (right != TElement.Zero)
                {
                    if (GetSizeOrZero(GetRight(right)) > leftSize)
                    {
                        LeftRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        continue;
                    }
                    if (GetSizeOrZero(GetLeft(right)) > leftSize)
                    {
                        RightRotate(ref GetRightReference(node));
                        LeftRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                }
                return;
            }
        }

        /// <summary>
        /// <para>Detaches the leftmost node of the non-empty subtree, keeping the rest of the subtree size balanced.</para>
        /// <para></para>
        /// </summary>
        /// <returns>
        /// <para>The detached leftmost node (its links and size are not cleared).</para>
        /// <para></para>
        /// </returns>
        private TElement DetachLeftest(ref TElement root)
        {
            var current = root;
            var left = GetLeft(current);
            if (left == TElement.Zero)
            {
                root = GetRight(current);
                return current;
            }
            var leftest = DetachLeftest(ref GetLeftReference(current));
            DecrementSize(current);
            Maintain(ref root);
            return leftest;
        }

        private void EnterShared(bool isAttach)
        {
            var spinner = new SpinWait();
            while (true)
            {
                // Back-pressure: do not let attaches run too far ahead of the balancing.
                if (!isAttach || Volatile.Read(ref _pendingNodesCount) < _pendingNodes.Length)
                {
                    var state = Interlocked.Increment(ref _state);
                    if ((state & ExclusiveFlag) == 0)
                    {
                        return;
                    }
                    Interlocked.Decrement(ref _state);
                }
                spinner.SpinOnce();
            }
        }

        private void ExitShared() => Interlocked.Decrement(ref _state);

        private void EnterExclusive()
        {
            Monitor.Enter(_exclusiveLock);
            Interlocked.Or(ref _state, ExclusiveFlag);
            var spinner = new SpinWait();
            while ((Volatile.Read(ref _state) & ~ExclusiveFlag) != 0)
            {
                spinner.SpinOnce();
            }
        }

        private void ExitExclusive()
        {
            Interlocked.And(ref _state, ~ExclusiveFlag);
            Monitor.Exit(_exclusiveLock);
        }

        private sealed class PendingNodesComparer : IComparer<TElement>
        {
            private readonly PartiallyLockFreeSizeBalancedTreeMethods<TElement> _tree;

            public PendingNodesComparer(PartiallyLockFreeSizeBalancedTreeMethods<TElement> tree) => _tree = tree;

            public int Compare(TElement? x, TElement? y)
            {
                if (_tree.FirstIsToTheLeftOfSecond(x!, y!))
                {
                    return -1;
                }
                return _tree.FirstIsToTheRightOfSecond(x!, y!) ? 1 : 0;
            }
        }
    }
}
