using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A sized and threaded AVL tree that the tests can inspect: it counts size reads and the rotations the tests make and exposes the protected helpers. Only this inheritor pays for the inspection; <see cref="SizedAndThreadedAVLBalancedTree{TElement}"/> does not.</para>
    /// <para>АВЛ-дерево с размерами и нитями, которое тесты могут исследовать: оно считает чтения размеров и повороты, сделанные тестами, и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; <see cref="SizedAndThreadedAVLBalancedTree{TElement}"/> не платит.</para>
    /// </summary>
    public class InspectableSizedAndThreadedAVLBalancedTree<TElement> : SizedAndThreadedAVLBalancedTree<TElement>, IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        public InspectableSizedAndThreadedAVLBalancedTree(int capacity) : base(capacity) { }

        /// <summary>
        /// <para>The number of rotations that the tests made through <see cref="RotateLeftWithBalance"/> and <see cref="RotateRightWithBalance"/>.</para>
        /// <para>Число поворотов, сделанных тестами через <see cref="RotateLeftWithBalance"/> и <see cref="RotateRightWithBalance"/>.</para>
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

        public TElement LeftOf(TElement node) => GetLeftOrDefault(node);

        public TElement RightOf(TElement node) => GetRightOrDefault(node);

        public TElement SizeOf(TElement node) => GetSizeOrZero(node);

        public TElement NextOf(TElement node) => GetNext(node);

        public TElement PreviousOf(TElement node) => GetPrevious(node);

        public TElement LeftestOf(TElement node) => GetLeftest(node);

        public TElement RightestOf(TElement node) => GetRightest(node);

        public void PrintNodeTo(TElement node, StringBuilder stringBuilder) => PrintNode(node, stringBuilder);

        public sbyte BalanceOf(TElement node) => GetBalance(node);

        public bool LeftIsChildOf(TElement node) => GetLeftIsChild(node);

        public bool RightIsChildOf(TElement node) => GetRightIsChild(node);

        /// <summary>
        /// <para>The left link of the node: the left child or, when there is no left child, the thread to the previous node.</para>
        /// <para>Левая ссылка узла: левый потомок или, если его нет, нить к предыдущему узлу.</para>
        /// </summary>
        public TElement LeftLinkOf(TElement node) => GetLeft(node);

        /// <summary>
        /// <para>The right link of the node: the right child or, when there is no right child, the thread to the next node.</para>
        /// <para>Правая ссылка узла: правый потомок или, если его нет, нить к следующему узлу.</para>
        /// </summary>
        public TElement RightLinkOf(TElement node) => GetRight(node);

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that break the rules of the AVL tree.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, нарушающие правила АВЛ-дерева.</para>
        /// </summary>
        public void SetNode(TElement node, TElement left, bool leftIsChild, TElement right, bool rightIsChild, TElement size, sbyte balance)
        {
            SetLeft(node, left);
            SetLeftIsChild(node, leftIsChild);
            SetRight(node, right);
            SetRightIsChild(node, rightIsChild);
            SetSize(node, size);
            SetBalance(node, balance);
        }

        public void SetLeftLinkOf(TElement node, TElement left) => SetLeft(node, left);

        public void SetRightLinkOf(TElement node, TElement right) => SetRight(node, right);

        public void SetBalanceOf(TElement node, sbyte balance) => SetBalance(node, balance);

        public void SetSizeOf(TElement node, TElement size) => SetSize(node, size);

        public TElement RotateLeftWithBalance(TElement node)
        {
            CountRotation("L", node);
            return LeftRotateWithBalance(node);
        }

        public TElement RotateRightWithBalance(TElement node)
        {
            CountRotation("R", node);
            return RightRotateWithBalance(node);
        }

        protected override TElement GetSize(TElement node)
        {
            SizeReads++;
            return base.GetSize(node);
        }

        private void CountRotation(string direction, TElement node)
        {
            Rotations++;
            RotationLog?.Add(direction + node);
        }
    }
}
