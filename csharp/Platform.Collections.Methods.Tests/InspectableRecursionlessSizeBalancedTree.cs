using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A recursionless size balanced tree that the tests can inspect: it counts rotations and size reads and exposes the protected helpers. Only this inheritor pays for the inspection; <see cref="RecursionlessSizeBalancedTree{TElement}"/> does not.</para>
    /// <para>Нерекурсивное дерево, сбалансированное по размеру, которое тесты могут исследовать: оно считает повороты и чтения размеров и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; <see cref="RecursionlessSizeBalancedTree{TElement}"/> не платит.</para>
    /// </summary>
    public class InspectableRecursionlessSizeBalancedTree<TElement> : RecursionlessSizeBalancedTree<TElement>, IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private readonly RotationDetector<TElement> _rotations = new();

        public InspectableRecursionlessSizeBalancedTree(int capacity) : base(capacity) { }

        /// <summary>
        /// <para>The number of rotations made since the counter was last reset.</para>
        /// <para>Число поворотов, сделанных с момента последнего сброса счётчика.</para>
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

        public TElement Rebuild(TElement root) => RebuildComplete(root);

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that other code could have built.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, которые мог построить другой код.</para>
        /// </summary>
        public void SetNode(TElement node, TElement left, TElement right, TElement size)
        {
            SetLeft(node, left);
            SetRight(node, right);
            SetSize(node, size);
        }

        protected override TElement GetSize(TElement node)
        {
            SizeReads++;
            return base.GetSize(node);
        }

        protected override void SetLeft(TElement node, TElement left)
        {
            CountRotation("L", _rotations.OnLink(node, GetLeft(node), left, isRight: false));
            base.SetLeft(node, left);
        }

        protected override void SetRight(TElement node, TElement right)
        {
            CountRotation("R", _rotations.OnLink(node, GetRight(node), right, isRight: true));
            base.SetRight(node, right);
        }

        protected override void SetSize(TElement node, TElement size)
        {
            _rotations.OnSize();
            base.SetSize(node, size);
        }

        private void CountRotation(string direction, TElement movedDown)
        {
            if (TElement.IsZero(movedDown))
            {
                return;
            }
            Rotations++;
            RotationLog?.Add(direction + movedDown);
        }
    }
}
