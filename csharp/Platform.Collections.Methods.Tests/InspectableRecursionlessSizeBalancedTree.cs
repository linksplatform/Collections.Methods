using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A recursionless size balanced tree that the tests can inspect: it counts rotations and size reads and exposes the protected helpers. Only this inheritor pays for the inspection; <see cref="RecursionlessSizeBalancedTree{TElement}"/> does not.</para>
    /// <para>Нерекурсивное дерево, сбалансированное по размеру, которое тесты могут исследовать: оно считает повороты и чтения размеров и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; <see cref="RecursionlessSizeBalancedTree{TElement}"/> не платит.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; a node is an index in the node array and is also its own key.</para>
    /// <para>Беззнаковый целочисленный тип узлов; узел — это индекс в массиве узлов, и он же служит своим ключом.</para>
    /// </typeparam>
    public class InspectableRecursionlessSizeBalancedTree<TElement> : RecursionlessSizeBalancedTree<TElement>, IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private readonly RotationDetector<TElement> _rotations = new();

        /// <summary>
        /// <para>Creates an inspectable tree that can hold the nodes 1..capacity - 1, with both counters at zero and no rotation log.</para>
        /// <para>Создаёт исследуемое дерево, которое может хранить узлы 1..capacity - 1, с обоими счётчиками, равными нулю, и без журнала поворотов.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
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
        /// <value>
        /// <para>The list that receives the rotations, or <see langword="null"/> to record nothing.</para>
        /// <para>Список, который получает повороты, или <see langword="null"/>, чтобы ничего не записывать.</para>
        /// </value>
        public List<string>? RotationLog { get; set; }

        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is returned, or zero.</para>
        /// <para>Узел, левый потомок которого возвращается, или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none or <paramref name="node"/> is zero.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если потомка нет или <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public TElement LeftOf(TElement node) => GetLeftOrDefault(node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is returned, or zero.</para>
        /// <para>Узел, правый потомок которого возвращается, или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none or <paramref name="node"/> is zero.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если потомка нет или <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public TElement RightOf(TElement node) => GetRightOrDefault(node);

        /// <summary>
        /// <para>Returns the size of the subtree that starts at the node; the read is not counted in <see cref="SizeReads"/> when the node is zero.</para>
        /// <para>Возвращает размер поддерева, которое начинается с узла; при нулевом узле чтение не учитывается в <see cref="SizeReads"/>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree, or zero when <paramref name="node"/> is zero.</para>
        /// <para>Число узлов в поддереве или ноль, если <paramref name="node"/> равен нулю.</para>
        /// </returns>
        public TElement SizeOf(TElement node) => GetSizeOrZero(node);

        /// <summary>
        /// <para>Returns the leftmost node of the right subtree of the node, which is the next node in key order when the node has a right child; the ancestors are not searched.</para>
        /// <para>Возвращает самый левый узел правого поддерева узла, который является следующим в порядке ключей узлом, если у узла есть правый потомок; предки не просматриваются.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must have a right child.</para>
        /// <para>Узел; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of <paramref name="node"/>.</para>
        /// <para>Самый левый узел правого поддерева узла <paramref name="node"/>.</para>
        /// </returns>
        public TElement NextOf(TElement node) => GetNext(node);

        /// <summary>
        /// <para>Returns the rightmost node of the left subtree of the node, which is the previous node in key order when the node has a left child; the ancestors are not searched.</para>
        /// <para>Возвращает самый правый узел левого поддерева узла, который является предыдущим в порядке ключей узлом, если у узла есть левый потомок; предки не просматриваются.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must have a left child.</para>
        /// <para>Узел; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of <paramref name="node"/>.</para>
        /// <para>Самый правый узел левого поддерева узла <paramref name="node"/>.</para>
        /// </returns>
        public TElement PreviousOf(TElement node) => GetPrevious(node);

        /// <summary>
        /// <para>Returns the leftmost node of the subtree, that is, the node with the smallest key in it.</para>
        /// <para>Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is <paramref name="node"/> itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам <paramref name="node"/>, если у него нет левого потомка.</para>
        /// </returns>
        public TElement LeftestOf(TElement node) => GetLeftest(node);

        /// <summary>
        /// <para>Returns the rightmost node of the subtree, that is, the node with the largest key in it.</para>
        /// <para>Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is <paramref name="node"/> itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам <paramref name="node"/>, если у него нет правого потомка.</para>
        /// </returns>
        public TElement RightestOf(TElement node) => GetRightest(node);

        /// <summary>
        /// <para>Appends one node without indentation: the node, its value and its size after " s", so the node 3 of size 1 is written as "33 s1".</para>
        /// <para>Добавляет один узел без отступа: узел, его значение и его размер после " s", так что узел 3 размера 1 записывается как "33 s1".</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to print; it must not be zero.</para>
        /// <para>Печатаемый узел; он не должен быть нулём.</para>
        /// </param>
        /// <param name="stringBuilder">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строки, который получает текст.</para>
        /// </param>
        public void PrintNodeTo(TElement node, StringBuilder stringBuilder) => PrintNode(node, stringBuilder);

        /// <summary>
        /// <para>Rebuilds the tree into a complete tree with the same nodes, whose last level is filled from the left; the rotations that rebuild it keep the sizes correct.</para>
        /// <para>Перестраивает дерево в полное дерево с теми же узлами, последний уровень которого заполнен слева; повороты, которые его перестраивают, сохраняют размеры верными.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree to rebuild, or zero for an empty tree.</para>
        /// <para>Корень перестраиваемого дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The root of the rebuilt tree.</para>
        /// <para>Корень перестроенного дерева.</para>
        /// </returns>
        public TElement Rebuild(TElement root) => RebuildComplete(root);

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that other code could have built.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, которые мог построить другой код.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to write.</para>
        /// <para>Записываемый узел.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, or zero for none.</para>
        /// <para>Новый левый потомок или ноль, если потомка нет.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, or zero for none.</para>
        /// <para>Новый правый потомок или ноль, если потомка нет.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size of the node; it is written as given, even if it is wrong.</para>
        /// <para>Новый размер узла; он записывается как есть, даже если он неверен.</para>
        /// </param>
        public void SetNode(TElement node, TElement left, TElement right, TElement size)
        {
            SetLeft(node, left);
            SetRight(node, right);
            SetSize(node, size);
        }

        /// <summary>
        /// <para>Reads the size stored in the node and counts the read in <see cref="SizeReads"/>.</para>
        /// <para>Читает размер, хранящийся в узле, и учитывает чтение в <see cref="SizeReads"/>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose size is read.</para>
        /// <para>Узел, размер которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>.</para>
        /// </returns>
        protected override TElement GetSize(TElement node)
        {
            SizeReads++;
            return base.GetSize(node);
        }

        /// <summary>
        /// <para>Writes the left child of the node; when this link completes a rotation, counts it in <see cref="Rotations"/> and records "L" with the node that moved down in <see cref="RotationLog"/>.</para>
        /// <para>Записывает левого потомка узла; если эта связь завершает поворот, учитывает его в <see cref="Rotations"/> и записывает в <see cref="RotationLog"/> "L" и узел, который опустился вниз.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is written.</para>
        /// <para>Узел, левый потомок которого записывается.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, or zero for none.</para>
        /// <para>Новый левый потомок или ноль, если потомка нет.</para>
        /// </param>
        protected override void SetLeft(TElement node, TElement left)
        {
            CountRotation("L", _rotations.OnLink(node, GetLeft(node), left, isRight: false));
            base.SetLeft(node, left);
        }

        /// <summary>
        /// <para>Writes the right child of the node; when this link completes a rotation, counts it in <see cref="Rotations"/> and records "R" with the node that moved down in <see cref="RotationLog"/>.</para>
        /// <para>Записывает правого потомка узла; если эта связь завершает поворот, учитывает его в <see cref="Rotations"/> и записывает в <see cref="RotationLog"/> "R" и узел, который опустился вниз.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is written.</para>
        /// <para>Узел, правый потомок которого записывается.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, or zero for none.</para>
        /// <para>Новый правый потомок или ноль, если потомка нет.</para>
        /// </param>
        protected override void SetRight(TElement node, TElement right)
        {
            CountRotation("R", _rotations.OnLink(node, GetRight(node), right, isRight: true));
            base.SetRight(node, right);
        }

        /// <summary>
        /// <para>Writes the size of the node and tells the rotation detector that the link changes before and after this write cannot form one rotation.</para>
        /// <para>Записывает размер узла и сообщает детектору поворотов, что изменения ссылок до и после этой записи не могут образовать один поворот.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose size is written.</para>
        /// <para>Узел, размер которого записывается.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of nodes in the subtree that starts at <paramref name="node"/>.</para>
        /// <para>Новое число узлов в поддереве, которое начинается с узла <paramref name="node"/>.</para>
        /// </param>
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
