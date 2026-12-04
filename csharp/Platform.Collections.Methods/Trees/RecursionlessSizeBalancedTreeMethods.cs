using System;
using System.Numerics;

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
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// Based on: <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">Chen Qifeng, "Size Balanced Tree", Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006</a>.
    /// Remembering the side that may become too heavy refines <c>Maintain(t, flag)</c> from section 3.2 of the paper.
    /// </para>
    /// <para>
    /// Основано на: статье Чэнь Цифэна «Size Balanced Tree» (29 декабря 2006); запоминание стороны, которая может стать слишком тяжёлой, уточняет <c>Maintain(t, flag)</c> из раздела 3.2 статьи.
    /// </para>
    /// <para>
    /// The algorithm is the same as in <see cref="SizeBalancedTreeMethods{TElement}"/> and builds the same trees.
    /// The path from the root and the pending <c>Maintain</c> steps are kept in explicit stacks instead of the call stack.
    /// An attach also remembers the direction it took at every node of the path, so on the way back up it compares only the size of the grandchild that grew,
    /// until a rotation changes the children (see <c>MaintainAttachPath</c>).
    /// </para>
    /// <para>
    /// Алгоритм тот же, что и в <see cref="SizeBalancedTreeMethods{TElement}"/>, и строит те же деревья.
    /// Путь от корня и отложенные шаги <c>Maintain</c> хранятся в явных стеках вместо стека вызовов.
    /// Присоединение также запоминает направление, которое оно выбрало в каждом узле пути, поэтому на обратном пути сравнивает только размер выросшего внука,
    /// пока поворот не изменит потомков (см. <c>MaintainAttachPath</c>).
    /// </para>
    /// <para>
    /// A position in the tree is stored as its parent and the side of the parent, because a rotation replaces the node at a position but not the position itself.
    /// The root position has no parent.
    /// </para>
    /// <para>
    /// Позиция в дереве хранится как её родитель и сторона родителя, потому что поворот заменяет узел в позиции, но не саму позицию.
    /// У позиции корня нет родителя.
    /// </para>
    /// <para>
    /// A tree built by other code, for example by older versions of this class, is rebuilt once when an operation finds a path
    /// longer than <see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight"/> allows.
    /// </para>
    /// <para>
    /// Дерево, построенное другим кодом, например старыми версиями этого класса, перестраивается один раз, когда операция находит путь
    /// длиннее, чем допускает <see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight"/>.
    /// </para>
    /// <para>
    /// The stacks belong to the instance, so one instance must not be used by several threads at once.
    /// </para>
    /// <para>
    /// Стеки принадлежат экземпляру, поэтому один экземпляр нельзя использовать из нескольких потоков одновременно.
    /// </para>
    /// </remarks>
    /// <seealso cref="SizedBinaryTreeMethodsBase{TElement}"/>
    /// <seealso cref="SizeBalancedTreeMethods{TElement}"/>
    public abstract class RecursionlessSizeBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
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
        public override void ValidateTree(TElement root)
        {
            base.ValidateTree(root);
            ValidateSizeBalance(root);
        }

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
        // Usually only a few Maintain steps are pending at once (at most 11 in the tests), so this stack starts small and grows when needed.
        private Step[] _maintenance = new Step[8];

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
            MaintainAttachPath(ref root);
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
        /// Maintains the path of an attach from the deepest position up to the root, using the directions that the attach took.
        /// </para>
        /// <para>
        /// Поддерживает путь присоединения от самой глубокой позиции до корня, используя направления, по которым шло присоединение.
        /// </para>
        /// </summary>
        /// <remarks>
        /// <para>
        /// Before the attach the tree was size balanced, and the attach made only one grandchild of each position on the path larger: the one on the path.
        /// So while the child on the path has not been rotated, <c>Maintain</c> in the paper can rotate only because of that grandchild,
        /// and checking only it gives the same rotations with half of the size comparisons.
        /// After a rotation of the child its children are other nodes, so the position is checked fully.
        /// The parent of the attached node is skipped: the attached node has no children, so it cannot be too heavy there.
        /// </para>
        /// <para>
        /// До присоединения дерево было сбалансировано по размеру, а присоединение увеличило только одного внука каждой позиции пути: того, что на пути.
        /// Поэтому, пока потомок на пути не повёрнут, <c>Maintain</c> из статьи может сделать поворот только из-за этого внука,
        /// и проверка только его даёт те же повороты за половину сравнений размеров.
        /// После поворота потомка его потомками становятся другие узлы, поэтому позиция проверяется полностью.
        /// Родитель присоединённого узла пропускается: у присоединённого узла нет потомков, поэтому он не может быть там слишком тяжёлым.
        /// </para>
        /// </remarks>
        private void MaintainAttachPath(ref TElement root)
        {
            var childRotated = false;
            for (var i = _pathLength - 2; i >= 0; i--)
            {
                var step = _path[i];
                ref var position = ref Position(ref root, step.Parent, step.IsLeft);
                var rotated = childRotated ? Rotate(ref position, step.LeftMayBeHeavy) : RotateIfGrandchildIsHeavy(ref position, step.LeftMayBeHeavy, _path[i + 1].LeftMayBeHeavy);
                if (rotated)
                {
                    MaintainRotated(ref root, step);
                }
                childRotated = rotated;
            }
            _pathLength = 0;
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties at the position (<c>Maintain</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, в позиции (<c>Maintain</c> в статье).
        /// </para>
        /// </summary>
        private void Maintain(ref TElement root, Step step)
        {
            if (Rotate(ref Position(ref root, step.Parent, step.IsLeft), step.LeftMayBeHeavy))
            {
                MaintainRotated(ref root, step);
            }
        }

        /// <summary>
        /// <para>
        /// Finishes <c>Maintain</c> in the paper after the subtree at the position was rotated.
        /// The pending steps run in the same order as the recursive calls of <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// <para>
        /// Завершает <c>Maintain</c> из статьи после того, как поддерево в позиции было повёрнуто.
        /// Отложенные шаги выполняются в том же порядке, что и рекурсивные вызовы в <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// </summary>
        private void MaintainRotated(ref TElement root, Step step)
        {
            var count = 0;
            while (true)
            {
                if (count + 4 > _maintenance.Length)
                {
                    Array.Resize(ref _maintenance, _maintenance.Length * 2);
                }
                var top = Position(ref root, step.Parent, step.IsLeft);
                // Pushed in reverse order: maintain the left child, then the right child, then the position for each side.
                _maintenance[count++] = step with { LeftMayBeHeavy = true };
                _maintenance[count++] = step with { LeftMayBeHeavy = false };
                _maintenance[count++] = new Step(top, false, false);
                _maintenance[count++] = new Step(top, true, true);
                do
                {
                    if (count == 0)
                    {
                        return;
                    }
                    step = _maintenance[--count];
                }
                while (!Rotate(ref Position(ref root, step.Parent, step.IsLeft), step.LeftMayBeHeavy));
            }
        }

        /// <summary>
        /// <para>Rotates the subtree at the position if the grandchild on the side of the attach is heavier than the other child.</para>
        /// <para>Поворачивает поддерево в позиции, если внук на стороне присоединения тяжелее другого потомка.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The position, which is not empty and whose child on the specified side is not empty.</para>
        /// <para>Позиция, которая не пуста и потомок которой с указанной стороны не пуст.</para>
        /// </param>
        /// <param name="leftMayBeHeavy">
        /// <para>Whether the attach went to the left child; otherwise to the right child.</para>
        /// <para>Шло ли присоединение в левого потомка; иначе в правого.</para>
        /// </param>
        /// <param name="grandchildIsLeft">
        /// <para>Whether the attach went from the child to its left child; otherwise to its right child.</para>
        /// <para>Шло ли присоединение от потомка в его левого потомка; иначе в правого.</para>
        /// </param>
        /// <returns>
        /// <para>Whether the subtree was rotated.</para>
        /// <para>Было ли поддерево повёрнуто.</para>
        /// </returns>
        private bool RotateIfGrandchildIsHeavy(ref TElement root, bool leftMayBeHeavy, bool grandchildIsLeft)
        {
            if (leftMayBeHeavy)
            {
                var left = GetLeft(root);
                var rightSize = GetSizeOrZero(GetRight(root));
                if (grandchildIsLeft)
                {
                    if (GetSize(GetLeft(left)) > rightSize)
                    {
                        RightRotate(ref root);
                        return true;
                    }
                }
                else if (GetSize(GetRight(left)) > rightSize)
                {
                    LeftRotate(ref GetLeftReference(root));
                    RightRotate(ref root);
                    return true;
                }
                return false;
            }
            var right = GetRight(root);
            var leftSize = GetSizeOrZero(GetLeft(root));
            if (grandchildIsLeft)
            {
                if (GetSize(GetLeft(right)) > leftSize)
                {
                    RightRotate(ref GetRightReference(root));
                    LeftRotate(ref root);
                    return true;
                }
            }
            else if (GetSize(GetRight(right)) > leftSize)
            {
                LeftRotate(ref root);
                return true;
            }
            return false;
        }

        /// <summary>
        /// <para>Rotates the subtree at the position if the specified side is too heavy.</para>
        /// <para>Поворачивает поддерево в позиции, если указанная сторона слишком тяжёлая.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The position, which is not empty: positions on a path and children of a rotated node always hold nodes.</para>
        /// <para>Позиция, которая не пуста: позиции на пути и потомки повёрнутого узла всегда содержат узлы.</para>
        /// </param>
        /// <param name="leftMayBeHeavy">
        /// <para>Whether the left side may be too heavy; otherwise the right side.</para>
        /// <para>Может ли левая сторона быть слишком тяжёлой; иначе правая сторона.</para>
        /// </param>
        /// <returns>
        /// <para>Whether the subtree was rotated.</para>
        /// <para>Было ли поддерево повёрнуто.</para>
        /// </returns>
        private bool Rotate(ref TElement root, bool leftMayBeHeavy)
        {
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
