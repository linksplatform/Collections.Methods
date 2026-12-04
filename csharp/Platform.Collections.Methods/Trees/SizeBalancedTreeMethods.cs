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
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizeBalancedTreeAlgorithms.ValidateTree<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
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
            var self = new Forwarder<ForwarderSites.SizeBalancedAttach>(this);
            SizeBalancedTreeAlgorithms.AttachCore<Forwarder<ForwarderSites.SizeBalancedAttach>, TElement>(ref self, ref root, node);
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
            var self = new Forwarder<ForwarderSites.SizeBalancedDetach>(this);
            SizeBalancedTreeAlgorithms.DetachCore<Forwarder<ForwarderSites.SizeBalancedDetach>, TElement>(ref self, ref root, nodeToDetach);
        }
    }
}
