using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Platform.Reflection;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the methods of a threaded binary search tree that is balanced by the heights of its subtrees (AVL) and keeps the sizes of its subtrees.
    /// </para>
    /// <para>
    /// Представляет методы прошитого двоичного дерева поиска, которое сбалансировано по высотам своих поддеревьев (АВЛ) и хранит размеры своих поддеревьев.
    /// </para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// Based on: <a href="https://github.com/programmatom/TreeLib/blob/master/TreeLib/TreeLib/Generated/AVLTreeList.cs">TreeLib.AVLTreeList</a> by Thomas R. Lawrence (2016), which itself is based on: <a href="https://github.com/GNOME/glib/blob/master/glib/gtree.c">GNOME/glib/gtree</a> by Peter Mattis, Spencer Kimball, Josh MacDonald and the GLib Team; TreeLib attributes its threaded AVL tree to Maurizio Monge.
    /// </para>
    /// <para>
    /// Основано на: <a href="https://github.com/programmatom/TreeLib/blob/master/TreeLib/TreeLib/Generated/AVLTreeList.cs">TreeLib.AVLTreeList</a> Томаса Р. Лоуренса (2016), который, в свою очередь, основан на: <a href="https://github.com/GNOME/glib/blob/master/glib/gtree.c">GNOME/glib/gtree</a> Питера Маттиса, Спенсера Кимбалла, Джоша Макдональда и команды GLib; TreeLib называет автором своего прошитого АВЛ-дерева Маурицио Монге.
    /// </para>
    /// <para>
    /// The AVL tree was invented by Georgy Adelson-Velsky and Evgenii Landis: <a href="https://en.wikipedia.org/wiki/AVL_tree">"An algorithm for the organization of information"</a>, Doklady Akademii Nauk SSSR 146, 263–266 (1962). Threads in place of empty child links were introduced by Alan J. Perlis and Charles Thornton: <a href="https://doi.org/10.1145/367177.367202">"Symbol manipulation by threaded lists"</a>, Communications of the ACM 3(4), 195–204 (1960).
    /// </para>
    /// <para>
    /// АВЛ-дерево придумали Георгий Адельсон-Вельский и Евгений Ландис: <a href="https://en.wikipedia.org/wiki/AVL_tree">«Один алгоритм организации информации»</a>, Доклады Академии наук СССР 146, 263–266 (1962). Прошивку вместо пустых ссылок на потомков предложили Алан Перлис и Чарльз Торнтон: <a href="https://doi.org/10.1145/367177.367202">«Symbol manipulation by threaded lists»</a>, Communications of the ACM 3(4), 195–204 (1960).
    /// </para>
    /// <para>
    /// Besides the left link, the right link and the size, every node keeps its balance (the height of its right subtree minus the height of its left subtree,
    /// from -1 to 1 between operations) and two flags that tell whether its links point to children.
    /// A link that does not point to a child is a thread: the left one points to the previous node in key order and the right one to the next node,
    /// or the link is zero at the ends of the tree. So the next and the previous nodes are found without parent links, and attach and detach need no recursion.
    /// </para>
    /// <para>
    /// Кроме левой ссылки, правой ссылки и размера, каждый узел хранит свой баланс (высоту своего правого поддерева минус высоту своего левого поддерева,
    /// от -1 до 1 между операциями) и два флага, которые показывают, указывают ли его ссылки на потомков.
    /// Ссылка, которая не указывает на потомка, является нитью: левая указывает на предыдущий в порядке ключей узел, а правая — на следующий,
    /// либо ссылка равна нулю на концах дерева. Поэтому следующий и предыдущий узлы находятся без ссылок на родителей, а присоединению и отсоединению не нужна рекурсия.
    /// </para>
    /// <para>
    /// The path buffer belongs to the instance, so one instance must not be used by several threads at once.
    /// </para>
    /// <para>
    /// Буфер пути принадлежит экземпляру, поэтому один экземпляр нельзя использовать из нескольких потоков одновременно.
    /// </para>
    /// </remarks>
    public abstract class SizedAndThreadedAVLBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        private static readonly int _maxPath = 11 * NumericType<TElement>.BytesSize + 4;

        /// <summary>
        /// <para>The path from the root that an attach or a detach walks; it is reused, so the operations allocate nothing. Its first element always stays zero.</para>
        /// <para>Путь от корня, который проходит присоединение или отсоединение; он используется повторно, поэтому операции ничего не выделяют. Его первый элемент всегда остаётся нулём.</para>
        /// </summary>
        private readonly TElement[] _path = new TElement[_maxPath];

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetRightest(TElement current)
        {
            var currentRight = GetRightOrDefault(current);
            while (currentRight != TElement.Zero)
            {
                current = currentRight;
                currentRight = GetRightOrDefault(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetLeftest(TElement current)
        {
            var currentLeft = GetLeftOrDefault(current);
            while (currentLeft != TElement.Zero)
            {
                current = currentLeft;
                currentLeft = GetLeftOrDefault(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root that follows only the links to children.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня, который переходит только по ссылкам на потомков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node whose key is searched for; the node itself does not have to be in the tree.</para>
        /// <para>Индекс узла, ключ которого ищется; сам узел не обязан находиться в дереве.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if a node with an equal key is in the tree; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если в дереве есть узел с равным ключом; иначе <see langword="false"/>.</para>
        /// </returns>
        public override bool Contains(TElement node, TElement root)
        {
            while (root != TElement.Zero)
            {
                if (FirstIsToTheLeftOfSecond(node, root)) // node.Key < root.Key
                {
                    root = GetLeftOrDefault(root);
                }
                else if (FirstIsToTheRightOfSecond(node, root)) // node.Key > root.Key
                {
                    root = GetRightOrDefault(root);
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
        /// Appends one node to the string builder as the base method does, and then a space, <c>l</c> if the left link is a child or <c>L</c> if it is a thread,
        /// <c>r</c> or <c>R</c> for the right link in the same way, another space and the balance of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк так же, как базовый метод, а затем пробел, <c>l</c>, если левая ссылка — потомок, или <c>L</c>, если она — нить,
        /// <c>r</c> или <c>R</c> для правой ссылки таким же образом, ещё один пробел и баланс узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The number of tabs to write before the node.</para>
        /// <para>Число табуляций, записываемых перед узлом.</para>
        /// </param>
        protected override void PrintNode(TElement node, StringBuilder sb, int level)
        {
            base.PrintNode(node, sb, level);
            sb.Append(' ');
            sb.Append(GetLeftIsChild(node) ? 'l' : 'L');
            sb.Append(GetRightIsChild(node) ? 'r' : 'R');
            sb.Append(' ');
            sb.Append(GetBalance(node));
            // Like g_tree_node_dump of GLib: a thread is printed as "<" or ">" followed by the node it points to.
            if (!GetLeftIsChild(node) && GetLeft(node) != TElement.Zero)
            {
                sb.Append(" <");
                sb.Append(GetLeft(node));
            }
            if (!GetRightIsChild(node) && GetRight(node) != TElement.Zero)
            {
                sb.Append(" >");
                sb.Append(GetRight(node));
            }
        }

        /// <summary>
        /// <para>
        /// Validates the whole tree like g_tree_node_check of GLib: the size and the balance of every node, the AVL property, the threads and the strict order of the nodes.
        /// </para>
        /// <para>
        /// Проверяет всё дерево подобно g_tree_node_check из GLib: размер и баланс каждого узла, свойство АВЛ-дерева, нити и строгий порядок узлов.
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
        /// <remarks>
        /// <para>
        /// Based on <a href="https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388">g_tree_node_check</a> of GLib.
        /// A node without a left child keeps its previous node in the left link, and a node without a right child keeps its next node in the right link (zero at both ends).
        /// </para>
        /// <para>
        /// Основано на <a href="https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388">g_tree_node_check</a> из GLib.
        /// Узел без левого потомка хранит в левой ссылке предыдущий узел, а узел без правого потомка хранит в правой ссылке следующий узел (ноль на обоих концах).
        /// </para>
        /// </remarks>
        public override void ValidateTree(TElement root)
        {
            // Valid sizes also guarantee that the walk below ends: no node is reached twice.
            ValidateSizes(root);
            if (root == TElement.Zero)
            {
                return;
            }
            var previous = TElement.Zero;
            ValidateNodes(root, ref previous, out _);
            ValidateRightThread(previous, TElement.Zero);
        }

        /// <summary>
        /// <para>Validates the subtree in key order and gives its height. The previous node is the last node visited before.</para>
        /// <para>Проверяет поддерево в порядке ключей и выдаёт его высоту. Предыдущий узел — последний посещённый перед ним узел.</para>
        /// </summary>
        private void ValidateNodes(TElement node, ref TElement previous, out int height)
        {
            var leftHeight = 0;
            if (GetLeftIsChild(node))
            {
                ValidateNodes(GetLeft(node), ref previous, out leftHeight);
            }
            else if (GetLeft(node) != previous)
            {
                throw new InvalidOperationException($"Left thread of {node} is not valid. Expected node: {previous}, actual node: {GetLeft(node)}.");
            }
            if (previous != TElement.Zero)
            {
                if (!FirstIsToTheLeftOfSecond(previous, node))
                {
                    throw new InvalidOperationException($"Nodes {previous} and {node} are not in order.");
                }
                ValidateRightThread(previous, node);
            }
            previous = node;
            var rightHeight = 0;
            if (GetRightIsChild(node))
            {
                ValidateNodes(GetRight(node), ref previous, out rightHeight);
            }
            var expectedBalance = rightHeight - leftHeight;
            var balance = GetBalance(node);
            if (balance != expectedBalance)
            {
                throw new InvalidOperationException($"Balance of {node} is not valid. Expected balance: {expectedBalance}, actual balance: {balance}.");
            }
            if (balance < -1 || balance > 1)
            {
                throw new InvalidOperationException($"Node {node} is not AVL balanced. Balance: {balance}.");
            }
            height = Math.Max(leftHeight, rightHeight) + 1;
        }

        private void ValidateRightThread(TElement node, TElement next)
        {
            if (!GetRightIsChild(node) && GetRight(node) != next)
            {
                throw new InvalidOperationException($"Right thread of {node} is not valid. Expected node: {next}, actual node: {GetRight(node)}.");
            }
        }

        /// <summary>
        /// <para>
        /// Increases the balance of the node by one, because its right subtree became higher or its left subtree became lower.
        /// </para>
        /// <para>
        /// Увеличивает баланс узла на единицу, потому что его правое поддерево стало выше или его левое поддерево стало ниже.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void IncrementBalance(TElement node) => SetBalance(node, (sbyte)(GetBalance(node) + 1));

        /// <summary>
        /// <para>
        /// Decreases the balance of the node by one, because its left subtree became higher or its right subtree became lower.
        /// </para>
        /// <para>
        /// Уменьшает баланс узла на единицу, потому что его левое поддерево стало выше или его правое поддерево стало ниже.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void DecrementBalance(TElement node) => SetBalance(node, (sbyte)(GetBalance(node) - 1));

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the left link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если левая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetLeftOrDefault(TElement node) => GetLeftIsChild(node) ? GetLeft(node) : TElement.Zero;

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the right link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если правая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetRightOrDefault(TElement node) => GetRightIsChild(node) ? GetRight(node) : TElement.Zero;

        /// <summary>
        /// <para>
        /// Determines whether the left link of the node points to its left child rather than being a thread to the previous node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли левая ссылка узла на его левого потомка, а не является нитью к предыдущему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool GetLeftIsChild(TElement node);

        /// <summary>
        /// <para>
        /// Stores whether the left link of the node points to its left child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли левая ссылка узла на его левого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetLeftIsChild(TElement node, bool value);

        /// <summary>
        /// <para>
        /// Determines whether the right link of the node points to its right child rather than being a thread to the next node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли правая ссылка узла на его правого потомка, а не является нитью к следующему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool GetRightIsChild(TElement node);

        /// <summary>
        /// <para>
        /// Stores whether the right link of the node points to its right child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли правая ссылка узла на его правого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetRightIsChild(TElement node, bool value);

        /// <summary>
        /// <para>
        /// Returns the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Возвращает баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The balance, from -1 to 1 between operations; -2 or 2 only for a short time while the tree is rebalanced.</para>
        /// <para>Баланс, от -1 до 1 между операциями; -2 или 2 лишь ненадолго, пока дерево перебалансируется.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract sbyte GetBalance(TElement node);

        /// <summary>
        /// <para>
        /// Stores the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Сохраняет баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new balance of the node.</para>
        /// <para>Новый баланс узла.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetBalance(TElement node, sbyte value);

        /// <summary>
        /// <para>
        /// Inserts the node into the non-empty tree as a leaf: walks down from the root by the keys, increases the sizes on the path,
        /// puts the node in place of the thread where it belongs and gives it threads to its previous and next nodes.
        /// Then updates the balances back up the path until a subtree keeps its height, rotating the subtree that became unbalanced.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево как лист: спускается от корня по ключам, увеличивает размеры на пути,
        /// ставит узел на место нити, где он должен находиться, и даёт ему нити к предыдущему и следующему узлам.
        /// Затем обновляет балансы обратно вверх по пути, пока поддерево не сохранит свою высоту, поворачивая поддерево, которое стало несбалансированным.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; its links, size, flags and balance must be zero, as <see cref="ClearNode"/> leaves them.</para>
        /// <para>Присоединяемый узел; его ссылки, размер, флаги и баланс должны быть нулевыми, как их оставляет <see cref="ClearNode"/>.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>A node with the same key is already in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>Узел с таким же ключом уже находится в дереве; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        protected override void AttachCore(ref TElement root, TElement node)
        {
            unchecked
            {
                var path = _path;
                var pathPosition = 1;
                var currentNode = root;
                while (true)
                {
                    if (FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (GetLeftIsChild(currentNode))
                        {
                            IncrementSize(currentNode);
                            path[pathPosition++] = currentNode;
                            currentNode = GetLeft(currentNode);
                        }
                        else
                        {
                            // Threads
                            SetLeft(node, GetLeft(currentNode));
                            SetRight(node, currentNode);
                            SetLeft(currentNode, node);
                            SetLeftIsChild(currentNode, true);
                            DecrementBalance(currentNode);
                            SetSize(node, TElement.One);
                            FixSize(currentNode); // Should be incremented already
                            break;
                        }
                    }
                    else if (FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (GetRightIsChild(currentNode))
                        {
                            IncrementSize(currentNode);
                            path[pathPosition++] = currentNode;
                            currentNode = GetRight(currentNode);
                        }
                        else
                        {
                            // Threads
                            SetRight(node, GetRight(currentNode));
                            SetLeft(node, currentNode);
                            SetRight(currentNode, node);
                            SetRightIsChild(currentNode, true);
                            IncrementBalance(currentNode);
                            SetSize(node, TElement.One);
                            FixSize(currentNode); // Should be incremented already
                            break;
                        }
                    }
                    else
                    {
                        UndoSizeChanges(path, pathPosition, true);
                        throw new InvalidOperationException("Node with the same key already attached to a tree.");
                    }
                }
                // Restore balance. This is the goodness of a non-recursive
                // implementation, when we are done with balancing we 'break'
                // the loop and we are done.
                while (true)
                {
                    var parent = path[--pathPosition];
                    var isLeftNode = parent != default && (currentNode == GetLeft(parent));
                    var currentNodeBalance = GetBalance(currentNode);
                    if (currentNodeBalance < -1 || currentNodeBalance > 1)
                    {
                        currentNode = Balance(currentNode);
                        if (parent == default)
                        {
                            root = currentNode;
                        }
                        else if (isLeftNode)
                        {
                            SetLeft(parent, currentNode);
                            FixSize(parent);
                        }
                        else
                        {
                            SetRight(parent, currentNode);
                            FixSize(parent);
                        }
                    }
                    currentNodeBalance = GetBalance(currentNode);
                    if (currentNodeBalance == 0 || parent == default)
                    {
                        break;
                    }
                    if (isLeftNode)
                    {
                        DecrementBalance(parent);
                    }
                    else
                    {
                        IncrementBalance(parent);
                    }
                    currentNode = parent;
                }
            }
        }
        private TElement Balance(TElement node)
        {
            unchecked
            {
                var rootBalance = GetBalance(node);
                if (rootBalance < -1)
                {
                    var left = GetLeft(node);
                    if (GetBalance(left) > 0)
                    {
                        SetLeft(node, LeftRotateWithBalance(left));
                        FixSize(node);
                    }
                    node = RightRotateWithBalance(node);
                }
                else if (rootBalance > 1)
                {
                    var right = GetRight(node);
                    if (GetBalance(right) < 0)
                    {
                        SetRight(node, RightRotateWithBalance(right));
                        FixSize(node);
                    }
                    node = LeftRotateWithBalance(node);
                }
                return node;
            }
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left and updates the sizes, the balances and the child flags: the right child becomes the root of the subtree.
        /// If the right child had no left child, the right link of the old root becomes a thread to the new root.
        /// The caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево и обновляет размеры, балансы и флаги потомков: правый потомок становится корнем поддерева.
        /// Если у правого потомка не было левого потомка, правая ссылка старого корня становится нитью к новому корню.
        /// Вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; its right link must point to a child.</para>
        /// <para>Корень поддерева; его правая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former right child.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок.</para>
        /// </returns>
        protected TElement LeftRotateWithBalance(TElement node)
        {
            unchecked
            {
                var right = GetRight(node);
                if (GetLeftIsChild(right))
                {
                    SetRight(node, GetLeft(right));
                }
                else
                {
                    SetRightIsChild(node, false);
                    SetLeftIsChild(right, true);
                }
                SetLeft(right, node);
                // Fix size
                SetSize(right, GetSize(node));
                FixSize(node);
                // Fix balance
                var rootBalance = GetBalance(node);
                var rightBalance = GetBalance(right);
                if (rightBalance <= 0)
                {
                    if (rootBalance >= 1)
                    {
                        SetBalance(right, (sbyte)(rightBalance - 1));
                    }
                    else
                    {
                        SetBalance(right, (sbyte)(rootBalance + rightBalance - 2));
                    }
                    SetBalance(node, (sbyte)(rootBalance - 1));
                }
                else
                {
                    if (rootBalance <= rightBalance)
                    {
                        SetBalance(right, (sbyte)(rootBalance - 2));
                    }
                    else
                    {
                        SetBalance(right, (sbyte)(rightBalance - 1));
                    }
                    SetBalance(node, (sbyte)(rootBalance - rightBalance - 1));
                }
                return right;
            }
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right and updates the sizes, the balances and the child flags: the left child becomes the root of the subtree.
        /// If the left child had no right child, the left link of the old root becomes a thread to the new root.
        /// The caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо и обновляет размеры, балансы и флаги потомков: левый потомок становится корнем поддерева.
        /// Если у левого потомка не было правого потомка, левая ссылка старого корня становится нитью к новому корню.
        /// Вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; its left link must point to a child.</para>
        /// <para>Корень поддерева; его левая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former left child.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок.</para>
        /// </returns>
        protected TElement RightRotateWithBalance(TElement node)
        {
            unchecked
            {
                var left = GetLeft(node);
                if (GetRightIsChild(left))
                {
                    SetLeft(node, GetRight(left));
                }
                else
                {
                    SetLeftIsChild(node, false);
                    SetRightIsChild(left, true);
                }
                SetRight(left, node);
                // Fix size
                SetSize(left, GetSize(node));
                FixSize(node);
                // Fix balance
                var rootBalance = GetBalance(node);
                var leftBalance = GetBalance(left);
                if (leftBalance <= 0)
                {
                    if (leftBalance > rootBalance)
                    {
                        SetBalance(left, (sbyte)(leftBalance + 1));
                    }
                    else
                    {
                        SetBalance(left, (sbyte)(rootBalance + 2));
                    }
                    SetBalance(node, (sbyte)(rootBalance - leftBalance + 1));
                }
                else
                {
                    if (rootBalance <= -1)
                    {
                        SetBalance(left, (sbyte)(leftBalance + 1));
                    }
                    else
                    {
                        SetBalance(left, (sbyte)(rootBalance + leftBalance + 2));
                    }
                    SetBalance(node, (sbyte)(rootBalance + 1));
                }
                return left;
            }
        }

        /// <summary>
        /// <para>
        /// Returns the next node in key order: the leftmost node of the right subtree if the node has a right child, otherwise the node that its right thread points to.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел: самый левый узел правого поддерева, если у узла есть правый потомок, иначе узел, на который указывает его правая нить.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The next node, or zero if the node is the last one in the tree.</para>
        /// <para>Следующий узел или ноль, если узел — последний в дереве.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetNext(TElement node)
        {
            var current = GetRight(node);
            if (GetRightIsChild(node))
            {
                return GetLeftest(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order: the rightmost node of the left subtree if the node has a left child, otherwise the node that its left thread points to.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел: самый правый узел левого поддерева, если у узла есть левый потомок, иначе узел, на который указывает его левая нить.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The previous node, or zero if the node is the first one in the tree.</para>
        /// <para>Предыдущий узел или ноль, если узел — первый в дереве.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override TElement GetPrevious(TElement node)
        {
            var current = GetLeft(node);
            if (GetLeftIsChild(node))
            {
                return GetRightest(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Undoes the size changes that the search made on the path, so that a failed attach or detach leaves the tree intact.
        /// </para>
        /// <para>
        /// Отменяет изменения размеров, сделанные поиском на пути, чтобы неудачное присоединение или отсоединение оставляло дерево нетронутым.
        /// </para>
        /// </summary>
        private void UndoSizeChanges(TElement[] path, int pathPosition, bool sizesWereIncremented)
        {
            while (--pathPosition > 0)
            {
                if (sizesWereIncremented)
                {
                    DecrementSize(path[pathPosition]);
                }
                else
                {
                    IncrementSize(path[pathPosition]);
                }
            }
        }

        /// <summary>
        /// <para>
        /// Removes the node from the tree: walks down from the root by the keys, decreases the sizes on the path, unlinks the node and fixes the threads of its neighbours;
        /// a node with two children is replaced with the next node in key order.
        /// Then updates the balances back up the path until a subtree keeps its height, rotating the subtrees that became unbalanced, and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева: спускается от корня по ключам, уменьшает размеры на пути, отцепляет узел и исправляет нити его соседей;
        /// узел с двумя потомками заменяется следующим в порядке ключей узлом.
        /// Затем обновляет балансы обратно вверх по пути, пока поддерево не сохранит свою высоту, поворачивая поддеревья, которые стали несбалансированными, и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>No node with the key of the node is in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>В дереве нет узла с ключом этого узла; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        protected override void DetachCore(ref TElement root, TElement node)
        {
            unchecked
            {
                var path = _path;
                var pathPosition = 1;
                var currentNode = root;
                while (true)
                {
                    if (FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (!GetLeftIsChild(currentNode))
                        {
                            UndoSizeChanges(path, pathPosition, false);
                            throw new InvalidOperationException("Cannot find a node.");
                        }
                        DecrementSize(currentNode);
                        path[pathPosition++] = currentNode;
                        currentNode = GetLeft(currentNode);
                    }
                    else if (FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (!GetRightIsChild(currentNode))
                        {
                            UndoSizeChanges(path, pathPosition, false);
                            throw new InvalidOperationException("Cannot find a node.");
                        }
                        DecrementSize(currentNode);
                        path[pathPosition++] = currentNode;
                        currentNode = GetRight(currentNode);
                    }
                    else
                    {
                        break;
                    }
                }
                var parent = path[--pathPosition];
                var balanceNode = parent;
                var isLeftNode = parent != default && (currentNode == GetLeft(parent));
                if (!GetLeftIsChild(currentNode))
                {
                    if (!GetRightIsChild(currentNode)) // node has no children
                    {
                        if (parent == default)
                        {
                            root = TElement.Zero;
                        }
                        else if (isLeftNode)
                        {
                            SetLeftIsChild(parent, false);
                            SetLeft(parent, GetLeft(currentNode));
                            IncrementBalance(parent);
                        }
                        else
                        {
                            SetRightIsChild(parent, false);
                            SetRight(parent, GetRight(currentNode));
                            DecrementBalance(parent);
                        }
                    }
                    else // node has a right child
                    {
                        var successor = GetNext(currentNode);
                        SetLeft(successor, GetLeft(currentNode));
                        var right = GetRight(currentNode);
                        if (parent == default)
                        {
                            root = right;
                        }
                        else if (isLeftNode)
                        {
                            SetLeft(parent, right);
                            IncrementBalance(parent);
                        }
                        else
                        {
                            SetRight(parent, right);
                            DecrementBalance(parent);
                        }
                    }
                }
                else // node has a left child
                {
                    if (!GetRightIsChild(currentNode))
                    {
                        var predecessor = GetPrevious(currentNode);
                        SetRight(predecessor, GetRight(currentNode));
                        var leftValue = GetLeft(currentNode);
                        if (parent == default)
                        {
                            root = leftValue;
                        }
                        else if (isLeftNode)
                        {
                            SetLeft(parent, leftValue);
                            IncrementBalance(parent);
                        }
                        else
                        {
                            SetRight(parent, leftValue);
                            DecrementBalance(parent);
                        }
                    }
                    else // node has a both children (left and right)
                    {
                        var predecessor = GetLeft(currentNode);
                        var successor = GetRight(currentNode);
                        var successorParent = currentNode;
                        int previousPathPosition = ++pathPosition;
                        // find the immediately next node (and its parent)
                        while (GetLeftIsChild(successor))
                        {
                            path[++pathPosition] = successorParent = successor;
                            successor = GetLeft(successor);
                            if (successorParent != currentNode)
                            {
                                DecrementSize(successorParent);
                            }
                        }
                        path[previousPathPosition] = successor;
                        balanceNode = path[pathPosition];
                        // remove 'successor' from the tree
                        if (successorParent != currentNode)
                        {
                            if (!GetRightIsChild(successor))
                            {
                                SetLeftIsChild(successorParent, false);
                            }
                            else
                            {
                                SetLeft(successorParent, GetRight(successor));
                            }
                            IncrementBalance(successorParent);
                            SetRightIsChild(successor, true);
                            SetRight(successor, GetRight(currentNode));
                        }
                        else
                        {
                            DecrementBalance(currentNode);
                        }
                        // set the predecessor's successor link to point to the right place
                        while (GetRightIsChild(predecessor))
                        {
                            predecessor = GetRight(predecessor);
                        }
                        SetRight(predecessor, successor);
                        // prepare 'successor' to replace 'node'
                        var left = GetLeft(currentNode);
                        SetLeftIsChild(successor, true);
                        SetLeft(successor, left);
                        SetBalance(successor, GetBalance(currentNode));
                        FixSize(successor);
                        if (parent == default)
                        {
                            root = successor;
                        }
                        else if (isLeftNode)
                        {
                            SetLeft(parent, successor);
                        }
                        else
                        {
                            SetRight(parent, successor);
                        }
                    }
                }
                // restore balance
                if (balanceNode != default)
                {
                    while (true)
                    {
                        var balanceParent = path[--pathPosition];
                        isLeftNode = balanceParent != default && (balanceNode == GetLeft(balanceParent));
                        var currentNodeBalance = GetBalance(balanceNode);
                        if (currentNodeBalance < -1 || currentNodeBalance > 1)
                        {
                            balanceNode = Balance(balanceNode);
                            if (balanceParent == default)
                            {
                                root = balanceNode;
                            }
                            else if (isLeftNode)
                            {
                                SetLeft(balanceParent, balanceNode);
                            }
                            else
                            {
                                SetRight(balanceParent, balanceNode);
                            }
                        }
                        currentNodeBalance = GetBalance(balanceNode);
                        if (currentNodeBalance != 0 || balanceParent == default)
                        {
                            break;
                        }
                        if (isLeftNode)
                        {
                            IncrementBalance(balanceParent);
                        }
                        else
                        {
                            DecrementBalance(balanceParent);
                        }
                        balanceNode = balanceParent;
                    }
                }
                ClearNode(node);
            }
        }

        /// <summary>
        /// <para>
        /// Resets the links, the size, the child flags and the balance of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки, размер, флаги потомков и баланс узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override void ClearNode(TElement node)
        {
            SetLeft(node, TElement.Zero);
            SetRight(node, TElement.Zero);
            SetSize(node, TElement.Zero);
            SetLeftIsChild(node, false);
            SetRightIsChild(node, false);
            SetBalance(node, 0);
        }
    }
}
