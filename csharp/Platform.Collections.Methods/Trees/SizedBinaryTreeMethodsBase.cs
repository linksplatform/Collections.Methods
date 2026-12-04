//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Platform.Numbers;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the sized binary tree methods base.
    /// </para>
    /// <para></para>
    /// </summary>
    public abstract class SizedBinaryTreeMethodsBase<TElement>   where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>
        /// Gets the left reference using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The ref element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract ref TElement GetLeftReference(TElement node);

        /// <summary>
        /// <para>
        /// Gets the right reference using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The ref element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract ref TElement GetRightReference(TElement node);

        /// <summary>
        /// <para>
        /// Gets the left using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetLeft(TElement node);

        /// <summary>
        /// <para>
        /// Gets the right using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetRight(TElement node);

        /// <summary>
        /// <para>
        /// Gets the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetSize(TElement node);

        /// <summary>
        /// <para>
        /// Sets the left using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="left">
        /// <para>The left.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetLeft(TElement node, TElement left);

        /// <summary>
        /// <para>
        /// Sets the right using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="right">
        /// <para>The right.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetRight(TElement node, TElement right);

        /// <summary>
        /// <para>
        /// Sets the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="size">
        /// <para>The size.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetSize(TElement node, TElement size);

        /// <summary>
        /// <para>
        /// Determines whether this instance first is to the left of second.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="first">
        /// <para>The first.</para>
        /// <para></para>
        /// </param>
        /// <param name="second">
        /// <para>The second.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The bool</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool FirstIsToTheLeftOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Determines whether this instance first is to the right of second.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="first">
        /// <para>The first.</para>
        /// <para></para>
        /// </param>
        /// <param name="second">
        /// <para>The second.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The bool</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool FirstIsToTheRightOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Gets the left or default using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetLeftOrDefault(TElement node) => node == TElement.Zero ? TElement.Zero : GetLeft(node);

        /// <summary>
        /// <para>
        /// Gets the right or default using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetRightOrDefault(TElement node) => node == TElement.Zero ? TElement.Zero : GetRight(node);

        /// <summary>
        /// <para>
        /// Increments the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void IncrementSize(TElement node) => SetSize(node, (GetSize(node)) + TElement.One);

        /// <summary>
        /// <para>
        /// Decrements the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void DecrementSize(TElement node) => SetSize(node, (GetSize(node)) - TElement.One);

        /// <summary>
        /// <para>
        /// Gets the left size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetLeftSize(TElement node) => GetSizeOrZero(GetLeftOrDefault(node));

        /// <summary>
        /// <para>
        /// Gets the right size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetRightSize(TElement node) => GetSizeOrZero(GetRightOrDefault(node));

        /// <summary>
        /// <para>
        /// Gets the size or zero using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetSizeOrZero(TElement node) => node == TElement.Zero ? TElement.Zero : GetSize(node);

        /// <summary>
        /// <para>
        /// Fixes the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void FixSize(TElement node) => SetSize(node, ((GetLeftSize(node) + GetRightSize(node))) + TElement.One);

        /// <summary>
        /// <para>
        /// Lefts the rotate using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void LeftRotate(ref TElement root) => root = LeftRotate(root);

        /// <summary>
        /// <para>
        /// Lefts the rotate using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The right.</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement LeftRotate(TElement root)
        {
            var right = GetRight(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (right == TElement.Zero)
            {
                throw new InvalidOperationException("Right is null.");
            }
#endif
            SetRight(root, GetLeft(right));
            SetLeft(right, root);
            SetSize(right, GetSize(root));
            FixSize(root);
            return right;
        }

        /// <summary>
        /// <para>
        /// Rights the rotate using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RightRotate(ref TElement root) => root = RightRotate(root);

        /// <summary>
        /// <para>
        /// Rights the rotate using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The left.</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement RightRotate(TElement root)
        {
            var left = GetLeft(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (left == TElement.Zero)
            {
                throw new InvalidOperationException("Left is null.");
            }
#endif
            SetLeft(root, GetRight(left));
            SetRight(left, root);
            SetSize(left, GetSize(root));
            FixSize(root);
            return left;
        }

        /// <summary>
        /// <para>
        /// Gets the rightest using the specified current.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="current">
        /// <para>The current.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The current.</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetRightest(TElement current)
        {
            var currentRight = GetRight(current);
            while (currentRight != TElement.Zero)
            {
                current = currentRight;
                currentRight = GetRight(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Gets the leftest using the specified current.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="current">
        /// <para>The current.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The current.</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetLeftest(TElement current)
        {
            var currentLeft = GetLeft(current);
            while (currentLeft != TElement.Zero)
            {
                current = currentLeft;
                currentLeft = GetLeft(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Gets the next using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetNext(TElement node) => GetLeftest(GetRight(node));

        /// <summary>
        /// <para>
        /// Gets the previous using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The element</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetPrevious(TElement node) => GetRightest(GetLeft(node));

        /// <summary>
        /// <para>
        /// Determines whether this instance contains.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The bool</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public virtual bool Contains(TElement node, TElement root)
        {
            while (root != TElement.Zero)
            {
                if (FirstIsToTheLeftOfSecond(node, root)) // node.Key < root.Key
                {
                    root = GetLeft(root);
                }
                else if (FirstIsToTheRightOfSecond(node, root)) // node.Key > root.Key
                {
                    root = GetRight(root);
                }
                else // node.Key == root.Key
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// <para>
        /// Clears the node using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual void ClearNode(TElement node)
        {
            SetLeft(node, TElement.Zero);
            SetRight(node, TElement.Zero);
            SetSize(node, TElement.Zero);
        }

        /// <summary>
        /// <para>
        /// Attaches the root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Attach(ref TElement root, TElement node)
        {
            BeforeAttach();
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            ValidateSizes(root);
            Debug.WriteLine("--BeforeAttach--");
            Debug.WriteLine(PrintNodes(root));
            Debug.WriteLine("----------------");
            var sizeBefore = GetSizeOrZero(root);
#endif
            if (root == TElement.Zero)
            {
                SetSize(node, TElement.One);
                root = node;
            }
            else
            {
                AttachCore(ref root, node);
            }
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterAttach--");
            Debug.WriteLine(PrintNodes(root));
            Debug.WriteLine("----------------");
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            ValidateTree(root);
            var sizeAfter = GetSize(root);
            if (sizeBefore + TElement.One != sizeAfter)
            {
                throw new InvalidOperationException("Tree was broken after attach.");
            }
#endif
            AfterAttach();
        }

        protected virtual void BeforeAttach() 
        {
        }

        /// <summary>
        /// <para>
        /// Attaches the core using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        protected abstract void AttachCore(ref TElement root, TElement node);

        protected virtual void AfterAttach() 
        {
        }

        /// <summary>
        /// <para>
        /// Detaches the root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Detach(ref TElement root, TElement node)
        {
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            ValidateSizes(root);
            Debug.WriteLine("--BeforeDetach--");
            Debug.WriteLine(PrintNodes(root));
            Debug.WriteLine("----------------");
            // DetachCore reports a missing node (also in an empty tree) with the
            // same exception as without validation.
            var sizeBefore = GetSizeOrZero(root);
#endif
            DetachCore(ref root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterDetach--");
            Debug.WriteLine(PrintNodes(root));
            Debug.WriteLine("----------------");
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            ValidateTree(root);
            var sizeAfter = GetSizeOrZero(root);
            if (sizeBefore - TElement.One != sizeAfter)
            {
                throw new InvalidOperationException("Tree was broken after detach.");
            }
#endif
        }

        /// <summary>
        /// <para>
        /// Detaches the core using the specified root.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="root">
        /// <para>The root.</para>
        /// <para></para>
        /// </param>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        protected abstract void DetachCore(ref TElement root, TElement node);

        /// <summary>
        /// <para>
        /// Returns the largest number of levels that a size balanced tree or an AVL tree with the specified number of nodes can have.
        /// </para>
        /// <para>
        /// Возвращает наибольшее число уровней, которое может иметь дерево, сбалансированное по размеру, или АВЛ-дерево с указанным числом узлов.
        /// </para>
        /// </summary>
        /// <param name="size">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The largest height, about <c>1.44 · log2(size)</c>.</para>
        /// <para>Наибольшая высота, примерно <c>1.44 · log2(size)</c>.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The bound was proved for the AVL tree by Georgy Adelson-Velsky and Evgenii Landis, <a href="https://en.wikipedia.org/wiki/AVL_tree">"An algorithm for the organization of information"</a> (1962),
        /// and for the size balanced tree by Chen Qifeng in section 6.1 of "Size Balanced Tree" (2006).
        /// </para>
        /// <para>
        /// The sparsest tree of either kind with <c>h</c> levels has <c>m(h) = m(h - 1) + m(h - 2) + 1</c> nodes, where <c>m(0) = 0</c> and <c>m(1) = 1</c>.
        /// </para>
        /// <para>
        /// Самое разреженное дерево любого из этих видов с <c>h</c> уровнями имеет <c>m(h) = m(h - 1) + m(h - 2) + 1</c> узлов, где <c>m(0) = 0</c> и <c>m(1) = 1</c>.
        /// </para>
        /// </remarks>
        public static int GetMaximumBalancedHeight(TElement size)
        {
            var count = ulong.CreateSaturating(size);
            var height = 0;
            ulong previous = 0, current = 1;
            while (current <= count)
            {
                height++;
                if (current > ulong.MaxValue - previous - 1)
                {
                    break;
                }
                (previous, current) = (current, current + previous + 1);
            }
            return height;
        }

        /// <summary>
        /// <para>
        /// Rebuilds the subtree into a complete binary tree with rotations only (Day–Stout–Warren), in linear time and without extra memory.
        /// </para>
        /// <para>
        /// Перестраивает поддерево в полное двоичное дерево только поворотами (Дэй–Стаут–Уоррен) за линейное время и без дополнительной памяти.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree.</para>
        /// <para>Корень поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The algorithm was published by Quentin F. Stout and Bette L. Warren, <a href="https://doi.org/10.1145/6592.6599">"Tree rebalancing in optimal time and space"</a>, Communications of the ACM 29(9), 902–908 (1986),
        /// based on the work of A. Colin Day, <a href="https://doi.org/10.1093/comjnl/19.4.360">"Balancing a binary tree"</a>, The Computer Journal 19(4), 360–361 (1976).
        /// </para>
        /// <para>
        /// The last level is filled from the left, so the result is also a size balanced tree.
        /// Only for trees whose nodes keep just the left child, the right child and the size (not for threaded trees).
        /// </para>
        /// <para>
        /// Последний уровень заполняется слева, поэтому результат также является деревом, сбалансированным по размеру.
        /// Только для деревьев, узлы которых хранят лишь левого потомка, правого потомка и размер (не для прошитых деревьев).
        /// </para>
        /// </remarks>
        protected TElement RebuildComplete(TElement root)
        {
            if (root == TElement.Zero)
            {
                return root;
            }
            // Turn the tree into a vine: a path of right children in key order.
            ref TElement position = ref root;
            while (position != TElement.Zero)
            {
                if (GetLeft(position) != TElement.Zero)
                {
                    RightRotate(ref position);
                }
                else
                {
                    position = ref GetRightReference(position);
                }
            }
            // Fold the vine: first the nodes of the incomplete last level, then halve the rest until one node is left.
            var size = ulong.CreateTruncating(GetSize(root));
            var lastLevel = size + 1 - (1UL << BitOperations.Log2(size + 1));
            Fold(ref root, lastLevel);
            var vine = size - lastLevel;
            while (vine > 1)
            {
                vine /= 2;
                Fold(ref root, vine);
            }
            return root;
        }

        private void Fold(ref TElement root, ulong rotations)
        {
            ref TElement position = ref root;
            for (ulong i = 0; i < rotations; i++)
            {
                LeftRotate(ref position);
                position = ref GetRightReference(position);
            }
        }

        /// <summary>
        /// <para>
        /// Fixes the sizes using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        public void FixSizes(TElement node)
        {
            if (node == default)
            {
                return;
            }
            FixSizes(GetLeftOrDefault(node));
            FixSizes(GetRightOrDefault(node));
            FixSize(node);
        }

        /// <summary>
        /// <para>
        /// Validates the sizes using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.</para>
        /// <para></para>
        /// </exception>
        public void ValidateSizes(TElement node)
        {
            if (node == default)
            {
                return;
            }
            var size = GetSize(node);
            var leftSize = GetLeftSize(node);
            var rightSize = GetRightSize(node);
            var expectedSize = (leftSize+ rightSize)+TElement.One;
            if (size != expectedSize)
            {
                throw new InvalidOperationException($"Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.");
            }
            ValidateSizes(GetLeftOrDefault(node));
            ValidateSizes(GetRightOrDefault(node));
        }

        /// <summary>
        /// <para>
        /// Validates the size using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.</para>
        /// <para></para>
        /// </exception>
        public void ValidateSize(TElement node)
        {
            var size = GetSize(node);
            var leftSize = GetLeftSize(node);
            var rightSize = GetRightSize(node);
            var expectedSize = (leftSize + rightSize)+TElement.One;
            if (size != expectedSize)
            {
                throw new InvalidOperationException($"Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.");
            }
        }

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node and the order of the nodes.
        /// Trees with more rules (the size balanced tree, the AVL tree) also validate those rules.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла и порядок узлов.
        /// Деревья с дополнительными правилами (дерево, сбалансированное по размеру, АВЛ-дерево) проверяют и эти правила.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public virtual void ValidateTree(TElement root)
        {
            // Valid sizes also guarantee that the walk below ends: no node is reached twice.
            ValidateSizes(root);
            var previous = TElement.Zero;
            ValidateOrder(root, ref previous);
        }

        private void ValidateOrder(TElement node, ref TElement previous)
        {
            if (node == TElement.Zero)
            {
                return;
            }
            ValidateOrder(GetLeftOrDefault(node), ref previous);
            // Equal keys are allowed: a tree may keep several nodes with the same key.
            if (previous != TElement.Zero && FirstIsToTheRightOfSecond(previous, node))
            {
                throw new InvalidOperationException($"Nodes {previous} and {node} are not in order.");
            }
            previous = node;
            ValidateOrder(GetRightOrDefault(node), ref previous);
        }

        /// <summary>
        /// <para>
        /// Validates the size balanced tree properties (Chen Qifeng, "Size Balanced Tree", 2006): each subtree is at least as large as both subtrees of its sibling.
        /// </para>
        /// <para>
        /// Проверяет свойства дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006): каждое поддерево не меньше обоих поддеревьев своего соседа.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree with valid sizes.</para>
        /// <para>Корень поддерева с верными размерами.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Node {node} is not size balanced.</para>
        /// <para>Узел {node} не сбалансирован по размеру.</para>
        /// </exception>
        protected void ValidateSizeBalance(TElement node)
        {
            if (node == TElement.Zero)
            {
                return;
            }
            var left = GetLeftOrDefault(node);
            var right = GetRightOrDefault(node);
            var leftSize = GetSizeOrZero(left);
            var rightSize = GetSizeOrZero(right);
            if (leftSize < GetLargestChildSize(right) || rightSize < GetLargestChildSize(left))
            {
                throw new InvalidOperationException($"Node {node} is not size balanced.");
            }
            ValidateSizeBalance(left);
            ValidateSizeBalance(right);
        }

        private TElement GetLargestChildSize(TElement node)
        {
            if (node == TElement.Zero)
            {
                return TElement.Zero;
            }
            var leftSize = GetLeftSize(node);
            var rightSize = GetRightSize(node);
            return leftSize > rightSize ? leftSize : rightSize;
        }

        /// <summary>
        /// <para>
        /// Prints the nodes using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The string</para>
        /// <para></para>
        /// </returns>
        public string PrintNodes(TElement node)
        {
            var stringBuilder = new StringBuilder();
            PrintNodes(node, stringBuilder);
            return stringBuilder.ToString();
        }

        /// <summary>
        /// <para>
        /// Prints the nodes using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PrintNodes(TElement node, StringBuilder sb) => PrintNodes(node, sb, 0);

        /// <summary>
        /// <para>
        /// Prints the nodes using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder.</para>
        /// <para></para>
        /// </param>
        /// <param name="level">
        /// <para>The level.</para>
        /// <para></para>
        /// </param>
        public void PrintNodes(TElement node, StringBuilder sb, int level)
        {
            if (node == default)
            {
                return;
            }
            PrintNodes(GetLeftOrDefault(node), sb, level + 1);
            PrintNode(node, sb, level);
            sb.AppendLine();
            PrintNodes(GetRightOrDefault(node), sb, level + 1);
        }

        /// <summary>
        /// <para>
        /// Prints the node using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <returns>
        /// <para>The string</para>
        /// <para></para>
        /// </returns>
        public string PrintNode(TElement node)
        {
            var stringBuilder = new StringBuilder();
            PrintNode(node, stringBuilder);
            return stringBuilder.ToString();
        }

        /// <summary>
        /// <para>
        /// Prints the node using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder.</para>
        /// <para></para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void PrintNode(TElement node, StringBuilder sb) => PrintNode(node, sb, 0);

        /// <summary>
        /// <para>
        /// Prints the node using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder.</para>
        /// <para></para>
        /// </param>
        /// <param name="level">
        /// <para>The level.</para>
        /// <para></para>
        /// </param>
        protected virtual void PrintNode(TElement node, StringBuilder sb, int level)
        {
            sb.Append('\t', level);
            sb.Append(node);
            PrintNodeValue(node, sb);
            sb.Append(' ');
            sb.Append('s');
            sb.Append(GetSize(node));
        }

        /// <summary>
        /// <para>
        /// Prints the node value using the specified node.
        /// </para>
        /// <para></para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para></para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder.</para>
        /// <para></para>
        /// </param>
        protected abstract void PrintNodeValue(TElement node, StringBuilder sb);
    }
}
