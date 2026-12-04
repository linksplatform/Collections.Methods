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
        /// <para>The explicit stacks of an attach or a detach; they belong to the instance and are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.</para>
        /// <para>Явные стеки присоединения или отсоединения; они принадлежат экземпляру и используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева.</para>
        /// </summary>
        private readonly RecursionlessSizeBalancedTreeAlgorithms.State<TElement> _state = new();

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
            RecursionlessSizeBalancedTreeAlgorithms.ValidateTree<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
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
            var self = new Forwarder<ForwarderSites.RecursionlessAttach>(this);
            RecursionlessSizeBalancedTreeAlgorithms.AttachCore<Forwarder<ForwarderSites.RecursionlessAttach>, TElement>(ref self, _state, ref root, node);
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
            var self = new Forwarder<ForwarderSites.RecursionlessDetach>(this);
            RecursionlessSizeBalancedTreeAlgorithms.DetachCore<Forwarder<ForwarderSites.RecursionlessDetach>, TElement>(ref self, _state, ref root, node);
        }
    }
}
