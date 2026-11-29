using System;
using System.Numerics;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the size balanced tree methods that do not use recursion.
    /// </para>
    /// <para>
    /// Представляет методы дерева, сбалансированного по размеру, не использующие рекурсию.
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// The algorithm is the same as in <see cref="SizeBalancedTreeMethods{TElement}"/> and builds the same trees.
    /// The path from the root and the pending <c>Maintain</c> steps are kept in explicit stacks instead of the call stack.
    /// </para>
    /// <para>
    /// A position in the tree is stored as its parent and the side of the parent, because a rotation replaces the node at a position but not the position itself.
    /// The root position has no parent.
    /// </para>
    /// <para>
    /// A tree built by other code, for example by older versions of this class, is rebuilt once when an operation finds a path
    /// longer than <see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight"/> allows.
    /// </para>
    /// <para>
    /// The stacks belong to the instance, so one instance must not be used by several threads at once.
    /// </para>
    /// </remarks>
    /// <seealso cref="SizedBinaryTreeMethodsBase{TElement}"/>
    /// <seealso cref="SizeBalancedTreeMethods{TElement}"/>
    public abstract class RecursionlessSizeBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>A position in the tree and the side to check there.</para>
        /// <para>Позиция в дереве и сторона, которую нужно там проверить.</para>
        /// </summary>
        /// <param name="Parent">
        /// <para>The parent of the position, or zero for the root position.</para>
        /// <para>Родитель позиции или ноль для позиции корня.</para>
        /// </param>
        /// <param name="IsLeft">
        /// <para>Whether the position is the left child of the parent.</para>
        /// <para>Является ли позиция левым потомком родителя.</para>
        /// </param>
        /// <param name="LeftMayBeHeavy">
        /// <para>Whether the left side of the subtree at the position may have become too heavy; otherwise the right side.</para>
        /// <para>Могла ли левая сторона поддерева в этой позиции стать слишком тяжёлой; иначе правая сторона.</para>
        /// </param>
        private readonly record struct Step(TElement Parent, bool IsLeft, bool LeftMayBeHeavy);

        private Step[] _path = new Step[64];
        private int _pathLength;
        private Step[] _maintenance = new Step[64];

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        protected override void AttachCore(ref TElement root, TElement node)
        {
            var size = GetSizeOrZero(root);
            _pathLength = 0;
            var parent = TElement.Zero;
            var isLeft = false;
            ref TElement current = ref root;
            while (current != TElement.Zero)
            {
                IncrementSize(current);
                var goLeft = FirstIsToTheLeftOfSecond(node, current);
                // The subtree that grows may become too heavy.
                PushPath(new Step(parent, isLeft, goLeft));
                parent = current;
                isLeft = goLeft;
                current = ref goLeft ? ref GetLeftReference(current) : ref GetRightReference(current);
            }
            SetSize(node, TElement.One);
            current = node;
            var passed = _pathLength;
            MaintainPath(ref root, 0);
            RebuildIfDeeperThanBalanced(ref root, passed, size);
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Отсоединяет узел от поддерева с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        protected override void DetachCore(ref TElement root, TElement node)
        {
            var size = GetSizeOrZero(root);
            _pathLength = 0;
            var parent = TElement.Zero;
            var isLeft = false;
            while (true)
            {
                var current = Position(ref root, parent, isLeft);
                if (current == TElement.Zero)
                {
                    throw new InvalidOperationException($"The node {node} is not in the tree.");
                }
                bool goLeft;
                if (FirstIsToTheLeftOfSecond(node, current))
                {
                    goLeft = true;
                }
                else if (FirstIsToTheRightOfSecond(node, current))
                {
                    goLeft = false;
                }
                else if (current != node)
                {
                    throw new InvalidOperationException("Duplicate link found in the tree.");
                }
                else
                {
                    break;
                }
                // The other subtree may become too heavy when this one shrinks.
                PushPath(new Step(parent, isLeft, !goLeft));
                parent = current;
                isLeft = goLeft;
            }
            // Sizes are decremented only after the node is found, so a failed search leaves the tree intact.
            for (var i = 0; i < _pathLength; i++)
            {
                DecrementSize(Position(ref root, _path[i].Parent, _path[i].IsLeft));
            }
            var ancestors = _pathLength;
            // The node itself and, if it has two children, its replacement.
            var passed = ancestors + 1;
            var left = GetLeft(node);
            var right = GetRight(node);
            if (left != TElement.Zero && right != TElement.Zero)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                var fromLeft = GetSize(left) > GetSize(right);
                var replacementParent = node;
                var replacementIsLeft = fromLeft;
                var replacement = fromLeft ? left : right;
                while (true)
                {
                    var next = fromLeft ? GetRight(replacement) : GetLeft(replacement);
                    if (next == TElement.Zero)
                    {
                        break;
                    }
                    DecrementSize(replacement);
                    PushPath(new Step(replacementParent, replacementIsLeft, fromLeft));
                    replacementParent = replacement;
                    replacementIsLeft = !fromLeft;
                    replacement = next;
                }
                passed = _pathLength + 2;
                Position(ref root, replacementParent, replacementIsLeft) = fromLeft ? GetLeft(replacement) : GetRight(replacement);
                MaintainPath(ref root, ancestors);
                SetLeft(replacement, GetLeft(node));
                SetRight(replacement, GetRight(node));
                SetSize(replacement, GetSize(node) - TElement.One);
                Position(ref root, parent, isLeft) = replacement;
                ClearNode(node);
                Maintain(ref root, new Step(parent, isLeft, !fromLeft));
            }
            else
            {
                Position(ref root, parent, isLeft) = left != TElement.Zero ? left : right;
                ClearNode(node);
            }
            MaintainPath(ref root, 0);
            RebuildIfDeeperThanBalanced(ref root, passed, size);
        }

        /// <summary>
        /// <para>
        /// Rebuilds the tree if the path of an operation passed more nodes than any size balanced tree of the size before the operation has levels.
        /// Only trees built by other code, for example by older versions of this class, have such paths.
        /// </para>
        /// <para>
        /// Перестраивает дерево, если путь операции прошёл больше узлов, чем уровней в любом дереве, сбалансированном по размеру, с размером до операции.
        /// Такие пути есть только у деревьев, построенных другим кодом, например старыми версиями этого класса.
        /// </para>
        /// </summary>
        private void RebuildIfDeeperThanBalanced(ref TElement root, int passed, TElement size)
        {
            if (passed > GetMaximumBalancedHeight(size))
            {
                root = RebuildComplete(root);
            }
        }

        /// <summary>
        /// <para>Returns the reference to the specified position: the root reference or the child reference of the parent.</para>
        /// <para>Возвращает ссылку на указанную позицию: ссылку на корень или ссылку на потомка родителя.</para>
        /// </summary>
        private ref TElement Position(ref TElement root, TElement parent, bool isLeft)
        {
            if (parent == TElement.Zero)
            {
                return ref root;
            }
            return ref isLeft ? ref GetLeftReference(parent) : ref GetRightReference(parent);
        }

        private void PushPath(Step step)
        {
            if (_pathLength == _path.Length)
            {
                Array.Resize(ref _path, _path.Length * 2);
            }
            _path[_pathLength++] = step;
        }

        /// <summary>
        /// <para>Maintains the positions of the path from the deepest one up to (but not including) the specified path length.</para>
        /// <para>Поддерживает позиции пути, начиная с самой глубокой и до указанной длины пути (не включая её).</para>
        /// </summary>
        private void MaintainPath(ref TElement root, int length)
        {
            while (_pathLength > length)
            {
                Maintain(ref root, _path[--_pathLength]);
            }
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties at the position (<c>Maintain</c> in the paper).
        /// The pending steps run in the same order as the recursive calls of <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, в позиции (<c>Maintain</c> в статье).
        /// Отложенные шаги выполняются в том же порядке, что и рекурсивные вызовы в <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// </summary>
        private void Maintain(ref TElement root, Step step)
        {
            var count = 0;
            _maintenance[count++] = step;
            while (count > 0)
            {
                step = _maintenance[--count];
                ref var position = ref Position(ref root, step.Parent, step.IsLeft);
                if (!Rotate(ref position, step.LeftMayBeHeavy))
                {
                    continue;
                }
                if (count + 4 > _maintenance.Length)
                {
                    Array.Resize(ref _maintenance, _maintenance.Length * 2);
                }
                var top = position;
                // Pushed in reverse order: maintain the left child, then the right child, then the position for each side.
                _maintenance[count++] = step with { LeftMayBeHeavy = true };
                _maintenance[count++] = step with { LeftMayBeHeavy = false };
                _maintenance[count++] = new Step(top, false, false);
                _maintenance[count++] = new Step(top, true, true);
            }
        }

        /// <summary>
        /// <para>Rotates the subtree at the position if the specified side is too heavy.</para>
        /// <para>Поворачивает поддерево в позиции, если указанная сторона слишком тяжёлая.</para>
        /// </summary>
        /// <returns>
        /// <para>Whether the subtree was rotated.</para>
        /// <para>Было ли поддерево повёрнуто.</para>
        /// </returns>
        private bool Rotate(ref TElement root, bool leftMayBeHeavy)
        {
            if (root == TElement.Zero)
            {
                return false;
            }
            if (leftMayBeHeavy)
            {
                var left = GetLeft(root);
                if (left == TElement.Zero)
                {
                    return false;
                }
                var rightSize = GetSizeOrZero(GetRight(root));
                var leftLeft = GetLeft(left);
                if (leftLeft != TElement.Zero && GetSize(leftLeft) > rightSize)
                {
                    RightRotate(ref root);
                    return true;
                }
                var leftRight = GetRight(left);
                if (leftRight != TElement.Zero && GetSize(leftRight) > rightSize)
                {
                    LeftRotate(ref GetLeftReference(root));
                    RightRotate(ref root);
                    return true;
                }
                return false;
            }
            var right = GetRight(root);
            if (right == TElement.Zero)
            {
                return false;
            }
            var leftSize = GetSizeOrZero(GetLeft(root));
            var rightRight = GetRight(right);
            if (rightRight != TElement.Zero && GetSize(rightRight) > leftSize)
            {
                LeftRotate(ref root);
                return true;
            }
            var rightLeft = GetLeft(right);
            if (rightLeft != TElement.Zero && GetSize(rightLeft) > leftSize)
            {
                RightRotate(ref GetRightReference(root));
                LeftRotate(ref root);
                return true;
            }
            return false;
        }
    }
}
