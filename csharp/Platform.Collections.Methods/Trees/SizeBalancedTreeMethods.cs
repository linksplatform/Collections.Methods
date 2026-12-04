using System;
using System.Numerics;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the size balanced tree methods (Chen Qifeng, "Size Balanced Tree", 2006).
    /// </para>
    /// <para>
    /// Представляет методы дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006).
    /// </para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// Based on: <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">Chen Qifeng, "Size Balanced Tree", Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006</a>.
    /// The size balanced tree properties, the rotations that keep the sizes, <c>Maintain</c> and its faster variant with the side that may be too heavy are from sections 1.2, 2 and 3 of the paper.
    /// The height bound is the one of the AVL tree by Georgy Adelson-Velsky and Evgenii Landis (1962), see <see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight"/>.
    /// </para>
    /// <para>
    /// Основано на: статье Чэнь Цифэна «Size Balanced Tree» (29 декабря 2006): свойства, повороты, сохраняющие размеры, <c>Maintain</c> и его быстрый вариант взяты из разделов 1.2, 2 и 3 статьи.
    /// </para>
    /// <para>
    /// Every node <c>t</c> keeps the size balanced tree properties: each child subtree of <c>t</c> is at least as large as both subtrees of its sibling,
    /// <c>size(t.left) ≥ size(t.right.left), size(t.right.right)</c> and <c>size(t.right) ≥ size(t.left.left), size(t.left.right)</c>.
    /// Such a tree with <c>n</c> nodes is at most about <c>1.44 · log2(n)</c> levels high, the same bound as an AVL tree.
    /// Only subtree sizes are used for balancing.
    /// </para>
    /// <para>
    /// Каждый узел <c>t</c> сохраняет свойства дерева, сбалансированного по размеру: каждое дочернее поддерево <c>t</c> не меньше обоих поддеревьев своего брата,
    /// <c>size(t.left) ≥ size(t.right.left), size(t.right.right)</c> и <c>size(t.right) ≥ size(t.left.left), size(t.left.right)</c>.
    /// Высота такого дерева с <c>n</c> узлами не превышает примерно <c>1.44 · log2(n)</c> уровней — та же граница, что и у АВЛ-дерева.
    /// Для балансировки используются только размеры поддеревьев.
    /// </para>
    /// <para>
    /// Every attach and every detach restores the properties with <c>Maintain</c> on each node of the changed path, from the bottom up.
    /// <c>Maintain</c> checks one side of a node with two size comparisons and rotates only when that side became too heavy.
    /// The amortized number of rotations per operation is constant.
    /// </para>
    /// <para>
    /// Каждое присоединение и каждое отсоединение восстанавливает свойства с помощью <c>Maintain</c> на каждом узле изменённого пути, снизу вверх.
    /// <c>Maintain</c> проверяет одну сторону узла двумя сравнениями размеров и выполняет поворот, только когда эта сторона стала слишком тяжёлой.
    /// Амортизированное число поворотов на операцию постоянно.
    /// </para>
    /// </remarks>
    /// <seealso cref="SizedBinaryTreeMethodsBase{TElement}"/>
    /// <seealso cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>
    public abstract class SizeBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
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
        /// <para>
        /// Counts the attaches; it is kept for derived trees that read it, and the balancing does not use it.
        /// <see cref="BeforeAttach"/> increases it and <see cref="AfterAttach"/> resets it to zero when it is greater than one,
        /// so after the attaches it is 1, 0, 1, 0 and so on.
        /// </para>
        /// <para>
        /// Считает присоединения; он сохранён для производных деревьев, которые его читают, а балансировка его не использует.
        /// <see cref="BeforeAttach"/> увеличивает его, а <see cref="AfterAttach"/> сбрасывает его в ноль, когда он больше единицы,
        /// поэтому после присоединений он равен 1, 0, 1, 0 и так далее.
        /// </para>
        /// </summary>
        protected int attachCount;

        /// <summary>
        /// <para>
        /// Increases <see cref="attachCount"/> by one at the start of every attach.
        /// </para>
        /// <para>
        /// Увеличивает <see cref="attachCount"/> на единицу в начале каждого присоединения.
        /// </para>
        /// </summary>
        protected override void BeforeAttach()
        {
            attachCount++;
        }

        /// <summary>
        /// <para>
        /// Resets <see cref="attachCount"/> to zero at the end of an attach when it is greater than one, that is, after every second attach.
        /// </para>
        /// <para>
        /// Сбрасывает <see cref="attachCount"/> в ноль в конце присоединения, когда он больше единицы, то есть после каждого второго присоединения.
        /// </para>
        /// </summary>
        protected override void AfterAttach()
        {
            if (attachCount > 1)
            {
                attachCount = 0;
            }
        }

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
            if (AttachCounting(ref root, node) > GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                root = RebuildComplete(root);
            }
        }

        /// <summary>
        /// <para>
        /// Recursively attaches the node to the subtree: increases the sizes on the path, inserts the node as a leaf
        /// and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Рекурсивно присоединяет узел к поддереву: увеличивает размеры на пути, вставляет узел как лист
        /// и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree, or to zero where the node is inserted; it changes when the root changes.</para>
        /// <para>Ссылка на корень поддерева или на ноль там, куда вставляется узел; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes of the tree that the path passed before the node was attached.</para>
        /// <para>Число узлов дерева, которые прошёл путь до присоединения узла.</para>
        /// </returns>
        private int AttachCounting(ref TElement root, TElement node)
        {
            if (root == TElement.Zero)
            {
                SetSize(node, TElement.One);
                root = node;
                return 0;
            }
            IncrementSize(root);
            int passed;
            if (FirstIsToTheLeftOfSecond(node, root))
            {
                passed = AttachCounting(ref GetLeftReference(root), node);
                LeftMaintain(ref root);
            }
            else
            {
                passed = AttachCounting(ref GetRightReference(root), node);
                RightMaintain(ref root);
            }
            return passed + 1;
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
        /// <param name="nodeToDetach">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        protected override void DetachCore(ref TElement root, TElement nodeToDetach)
        {
            var size = GetSizeOrZero(root);
            if (DetachCounting(ref root, nodeToDetach) > GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                root = RebuildComplete(root);
            }
        }

        /// <summary>
        /// <para>
        /// Recursively detaches the node from the subtree: finds it by its key, replaces it with its child or, if it has two children,
        /// with its neighbour in key order from the larger subtree, decreases the sizes on the path,
        /// restores the size balanced tree properties on the way back up and clears the node.
        /// </para>
        /// <para>
        /// Рекурсивно отсоединяет узел от поддерева: находит его по ключу, заменяет его потомком или, если у него два потомка,
        /// соседним в порядке ключей узлом из большего поддерева, уменьшает размеры на пути,
        /// восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; it changes when the root changes.</para>
        /// <para>Ссылка на корень поддерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes that the paths to the node and to its replacement passed.</para>
        /// <para>Число узлов, которые прошли пути к узлу и к его замене.</para>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        private int DetachCounting(ref TElement root, TElement node)
        {
            if (root == TElement.Zero)
            {
                throw new InvalidOperationException($"The node {node} is not in the tree.");
            }
            if (FirstIsToTheLeftOfSecond(node, root))
            {
                var passed = DetachCounting(ref GetLeftReference(root), node);
                DecrementSize(root);
                // The left subtree became smaller, so the right one may become too heavy.
                RightMaintain(ref root);
                return passed + 1;
            }
            if (FirstIsToTheRightOfSecond(node, root))
            {
                var passed = DetachCounting(ref GetRightReference(root), node);
                DecrementSize(root);
                // The right subtree became smaller, so the left one may become too heavy.
                LeftMaintain(ref root);
                return passed + 1;
            }
            if (root != node)
            {
                throw new InvalidOperationException("Duplicate link found in the tree.");
            }
            var left = GetLeft(node);
            var right = GetRight(node);
            if (left != TElement.Zero && right != TElement.Zero)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                TElement replacement;
                int passed;
                var fromLeft = GetSize(left) > GetSize(right);
                if (fromLeft)
                {
                    replacement = GetRightest(left);
                    passed = DetachCounting(ref GetLeftReference(node), replacement);
                }
                else
                {
                    replacement = GetLeftest(right);
                    passed = DetachCounting(ref GetRightReference(node), replacement);
                }
                SetLeft(replacement, GetLeft(node));
                SetRight(replacement, GetRight(node));
                SetSize(replacement, GetSize(node) - TElement.One);
                root = replacement;
                ClearNode(node);
                if (fromLeft)
                {
                    RightMaintain(ref root);
                }
                else
                {
                    LeftMaintain(ref root);
                }
                return passed + 1;
            }
            root = left != TElement.Zero ? left : right;
            ClearNode(node);
            return 1;
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties of the subtree when its left side may have become too heavy (<c>Maintain(t, false)</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, когда его левая сторона могла стать слишком тяжёлой (<c>Maintain(t, false)</c> в статье).
        /// </para>
        /// </summary>
        /// <remarks>
        /// <para>The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.</para>
        /// <para>Поддерево никогда не пусто: оно лежит на пути операции или является потомком узла, который только что поднял поворот.</para>
        /// </remarks>
        private void LeftMaintain(ref TElement root)
        {
            var rootLeftNode = GetLeft(root);
            if (rootLeftNode != TElement.Zero)
            {
                var rootRightNode = GetRight(root);
                var rootRightNodeSize = GetSizeOrZero(rootRightNode);
                var rootLeftNodeLeftNode = GetLeft(rootLeftNode);
                if (rootLeftNodeLeftNode != TElement.Zero && GetSize(rootLeftNodeLeftNode) > rootRightNodeSize)
                {
                    RightRotate(ref root);
                }
                else
                {
                    var rootLeftNodeRightNode = GetRight(rootLeftNode);
                    if (rootLeftNodeRightNode != TElement.Zero && GetSize(rootLeftNodeRightNode) > rootRightNodeSize)
                    {
                        LeftRotate(ref GetLeftReference(root));
                        RightRotate(ref root);
                    }
                    else
                    {
                        return;
                    }
                }
                LeftMaintain(ref GetLeftReference(root));
                RightMaintain(ref GetRightReference(root));
                RightMaintain(ref root);
                LeftMaintain(ref root);
            }
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties of the subtree when its right side may have become too heavy (<c>Maintain(t, true)</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, когда его правая сторона могла стать слишком тяжёлой (<c>Maintain(t, true)</c> в статье).
        /// </para>
        /// </summary>
        /// <remarks>
        /// <para>The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.</para>
        /// <para>Поддерево никогда не пусто: оно лежит на пути операции или является потомком узла, который только что поднял поворот.</para>
        /// </remarks>
        private void RightMaintain(ref TElement root)
        {
            var rootRightNode = GetRight(root);
            if (rootRightNode != TElement.Zero)
            {
                var rootLeftNode = GetLeft(root);
                var rootLeftNodeSize = GetSizeOrZero(rootLeftNode);
                var rootRightNodeRightNode = GetRight(rootRightNode);
                if (rootRightNodeRightNode != TElement.Zero && GetSize(rootRightNodeRightNode) > rootLeftNodeSize)
                {
                    LeftRotate(ref root);
                }
                else
                {
                    var rootRightNodeLeftNode = GetLeft(rootRightNode);
                    if (rootRightNodeLeftNode != TElement.Zero && GetSize(rootRightNodeLeftNode) > rootLeftNodeSize)
                    {
                        RightRotate(ref GetRightReference(root));
                        LeftRotate(ref root);
                    }
                    else
                    {
                        return;
                    }
                }
                LeftMaintain(ref GetLeftReference(root));
                RightMaintain(ref GetRightReference(root));
                RightMaintain(ref root);
                LeftMaintain(ref root);
            }
        }
    }
}
