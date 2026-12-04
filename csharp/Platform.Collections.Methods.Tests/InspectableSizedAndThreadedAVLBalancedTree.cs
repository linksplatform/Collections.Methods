using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A sized and threaded AVL tree that the tests can inspect: it counts size reads and the rotations the tests make and exposes the protected helpers. Only this inheritor pays for the inspection; <see cref="SizedAndThreadedAVLBalancedTree{TElement}"/> does not.</para>
    /// <para>АВЛ-дерево с размерами и нитями, которое тесты могут исследовать: оно считает чтения размеров и повороты, сделанные тестами, и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; <see cref="SizedAndThreadedAVLBalancedTree{TElement}"/> не платит.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; a node is an index in the node array and is also its own key.</para>
    /// <para>Беззнаковый целочисленный тип узлов; узел — это индекс в массиве узлов, и он же служит своим ключом.</para>
    /// </typeparam>
    public class InspectableSizedAndThreadedAVLBalancedTree<TElement> : SizedAndThreadedAVLBalancedTree<TElement>, IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Creates an inspectable tree that can hold the nodes 1..capacity - 1, with both counters at zero and no rotation log.</para>
        /// <para>Создаёт исследуемое дерево, которое может хранить узлы 1..capacity - 1, с обоими счётчиками, равными нулю, и без журнала поворотов.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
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
        /// <value>
        /// <para>The list that receives the rotations, or <see langword="null"/> to record nothing.</para>
        /// <para>Список, который получает повороты, или <see langword="null"/>, чтобы ничего не записывать.</para>
        /// </value>
        public List<string>? RotationLog { get; set; }

        /// <summary>
        /// <para>Returns the left child of the node; a thread to the previous node is not a child, so it gives zero.</para>
        /// <para>Возвращает левого потомка узла; нить к предыдущему узлу не является потомком, поэтому для неё возвращается ноль.</para>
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
        /// <para>Returns the right child of the node; a thread to the next node is not a child, so it gives zero.</para>
        /// <para>Возвращает правого потомка узла; нить к следующему узлу не является потомком, поэтому для неё возвращается ноль.</para>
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
        /// <para>Returns the next node in key order: the leftmost node of the right subtree, or the node the right thread leads to.</para>
        /// <para>Возвращает следующий в порядке ключей узел: самый левый узел правого поддерева или узел, к которому ведёт правая нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>A node of the tree.</para>
        /// <para>Узел дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The node that follows <paramref name="node"/> in key order, or zero when <paramref name="node"/> is the last node.</para>
        /// <para>Узел, который следует за <paramref name="node"/> в порядке ключей, или ноль, если <paramref name="node"/> — последний узел.</para>
        /// </returns>
        public TElement NextOf(TElement node) => GetNext(node);

        /// <summary>
        /// <para>Returns the previous node in key order: the rightmost node of the left subtree, or the node the left thread leads to.</para>
        /// <para>Возвращает предыдущий в порядке ключей узел: самый правый узел левого поддерева или узел, к которому ведёт левая нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>A node of the tree.</para>
        /// <para>Узел дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The node that precedes <paramref name="node"/> in key order, or zero when <paramref name="node"/> is the first node.</para>
        /// <para>Узел, который предшествует <paramref name="node"/> в порядке ключей, или ноль, если <paramref name="node"/> — первый узел.</para>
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
        /// <para>Appends one node without indentation: the node, its value, its size after " s", "l" or "L" for a left child or a left thread, "r" or "R" for a right child or a right thread, and its balance, for example "22 s3 lr 0".</para>
        /// <para>Добавляет один узел без отступа: узел, его значение, его размер после " s", "l" или "L" для левого потомка или левой нити, "r" или "R" для правого потомка или правой нити и его баланс, например "22 s3 lr 0".</para>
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
        /// <para>Returns the balance stored in the node.</para>
        /// <para>Возвращает баланс, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose balance is returned.</para>
        /// <para>Узел, баланс которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the right subtree of <paramref name="node"/> minus the height of its left subtree.</para>
        /// <para>Высота правого поддерева узла <paramref name="node"/> минус высота его левого поддерева.</para>
        /// </returns>
        public sbyte BalanceOf(TElement node) => GetBalance(node);

        /// <summary>
        /// <para>Determines whether the left link of the node is its left child rather than a thread to the previous node.</para>
        /// <para>Определяет, является ли левая связь узла его левым потомком, а не нитью к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to check.</para>
        /// <para>Проверяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if <paramref name="node"/> has a left child; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если у узла <paramref name="node"/> есть левый потомок; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool LeftIsChildOf(TElement node) => GetLeftIsChild(node);

        /// <summary>
        /// <para>Determines whether the right link of the node is its right child rather than a thread to the next node.</para>
        /// <para>Определяет, является ли правая связь узла его правым потомком, а не нитью к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to check.</para>
        /// <para>Проверяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if <paramref name="node"/> has a right child; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если у узла <paramref name="node"/> есть правый потомок; иначе <see langword="false"/>.</para>
        /// </returns>
        public bool RightIsChildOf(TElement node) => GetRightIsChild(node);

        /// <summary>
        /// <para>The left link of the node: the left child or, when there is no left child, the thread to the previous node.</para>
        /// <para>Левая ссылка узла: левый потомок или, если его нет, нить к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left link is returned.</para>
        /// <para>Узел, левая ссылка которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child, the previous node, or zero when <paramref name="node"/> is the first node and has no left child.</para>
        /// <para>Левый потомок, предыдущий узел или ноль, если <paramref name="node"/> — первый узел без левого потомка.</para>
        /// </returns>
        public TElement LeftLinkOf(TElement node) => GetLeft(node);

        /// <summary>
        /// <para>The right link of the node: the right child or, when there is no right child, the thread to the next node.</para>
        /// <para>Правая ссылка узла: правый потомок или, если его нет, нить к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right link is returned.</para>
        /// <para>Узел, правая ссылка которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child, the next node, or zero when <paramref name="node"/> is the last node and has no right child.</para>
        /// <para>Правый потомок, следующий узел или ноль, если <paramref name="node"/> — последний узел без правого потомка.</para>
        /// </returns>
        public TElement RightLinkOf(TElement node) => GetRight(node);

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that break the rules of the AVL tree.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, нарушающие правила АВЛ-дерева.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left link: the left child, or the previous node when leftIsChild is false.</para>
        /// <para>Новая левая ссылка: левый потомок или предыдущий узел, если leftIsChild равен false.</para>
        /// </param>
        /// <param name="leftIsChild">
        /// <para>Whether the left link points to a child rather than a thread.</para>
        /// <para>Указывает ли левая ссылка на потомка, а не на нить.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right link: the right child, or the next node when rightIsChild is false.</para>
        /// <para>Новая правая ссылка: правый потомок или следующий узел, если rightIsChild равен false.</para>
        /// </param>
        /// <param name="rightIsChild">
        /// <para>Whether the right link points to a child rather than a thread.</para>
        /// <para>Указывает ли правая ссылка на потомка, а не на нить.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size of the node, which is not checked.</para>
        /// <para>Новый размер узла, который не проверяется.</para>
        /// </param>
        /// <param name="balance">
        /// <para>The new balance of the node, which is not checked.</para>
        /// <para>Новый баланс узла, который не проверяется.</para>
        /// </param>
        public void SetNode(TElement node, TElement left, bool leftIsChild, TElement right, bool rightIsChild, TElement size, sbyte balance)
        {
            SetLeft(node, left);
            SetLeftIsChild(node, leftIsChild);
            SetRight(node, right);
            SetRightIsChild(node, rightIsChild);
            SetSize(node, size);
            SetBalance(node, balance);
        }

        /// <summary>
        /// <para>Writes the left link of the node directly and keeps its flag, so that tests can break a thread.</para>
        /// <para>Записывает левую ссылку узла напрямую, сохраняя её флаг, чтобы тесты могли сломать нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left link, which is not checked.</para>
        /// <para>Новая левая ссылка, которая не проверяется.</para>
        /// </param>
        public void SetLeftLinkOf(TElement node, TElement left) => SetLeft(node, left);

        /// <summary>
        /// <para>Writes the right link of the node directly and keeps its flag, so that tests can break a thread.</para>
        /// <para>Записывает правую ссылку узла напрямую, сохраняя её флаг, чтобы тесты могли сломать нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right link, which is not checked.</para>
        /// <para>Новая правая ссылка, которая не проверяется.</para>
        /// </param>
        public void SetRightLinkOf(TElement node, TElement right) => SetRight(node, right);

        /// <summary>
        /// <para>Writes the balance of the node directly, so that tests can break it.</para>
        /// <para>Записывает баланс узла напрямую, чтобы тесты могли его сломать.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="balance">
        /// <para>The new balance, which is not checked.</para>
        /// <para>Новый баланс, который не проверяется.</para>
        /// </param>
        public void SetBalanceOf(TElement node, sbyte balance) => SetBalance(node, balance);

        /// <summary>
        /// <para>Writes the size of the node directly, so that tests can break it.</para>
        /// <para>Записывает размер узла напрямую, чтобы тесты могли его сломать.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size, which is not checked.</para>
        /// <para>Новый размер, который не проверяется.</para>
        /// </param>
        public void SetSizeOf(TElement node, TElement size) => SetSize(node, size);

        /// <summary>
        /// <para>Rotates the subtree to the left with the library rotation, which updates the sizes, the balances and the threads, and counts the rotation in <see cref="Rotations"/> and <see cref="RotationLog"/> as "L" followed by <paramref name="node"/>.</para>
        /// <para>Поворачивает поддерево влево поворотом библиотеки, который обновляет размеры, балансы и нити, и учитывает поворот в <see cref="Rotations"/> и <see cref="RotationLog"/> как "L" и <paramref name="node"/>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, which moves down; its right link must point to a child.</para>
        /// <para>Корень поддерева, который опускается вниз; его правая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former right child; the caller must store it in place of <paramref name="node"/>.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок; вызывающий код должен сохранить его вместо <paramref name="node"/>.</para>
        /// </returns>
        public TElement RotateLeftWithBalance(TElement node)
        {
            CountRotation("L", node);
            return LeftRotateWithBalance(node);
        }

        /// <summary>
        /// <para>Rotates the subtree to the right with the library rotation, which updates the sizes, the balances and the threads, and counts the rotation in <see cref="Rotations"/> and <see cref="RotationLog"/> as "R" followed by <paramref name="node"/>.</para>
        /// <para>Поворачивает поддерево вправо поворотом библиотеки, который обновляет размеры, балансы и нити, и учитывает поворот в <see cref="Rotations"/> и <see cref="RotationLog"/> как "R" и <paramref name="node"/>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, which moves down; its left link must point to a child.</para>
        /// <para>Корень поддерева, который опускается вниз; его левая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former left child; the caller must store it in place of <paramref name="node"/>.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок; вызывающий код должен сохранить его вместо <paramref name="node"/>.</para>
        /// </returns>
        public TElement RotateRightWithBalance(TElement node)
        {
            CountRotation("R", node);
            return RightRotateWithBalance(node);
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

        private void CountRotation(string direction, TElement node)
        {
            Rotations++;
            RotationLog?.Add(direction + node);
        }
    }
}
