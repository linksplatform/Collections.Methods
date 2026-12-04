//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the partially lock-free size balanced tree methods with delayed (relaxed) balancing.
    /// </para>
    /// <para>
    /// The tree is locked only for balancing. Every <see cref="BalancingThreshold"/> attaches are performed
    /// without any locking or balancing: concurrent <see cref="Attach"/> calls link new nodes into the tree
    /// as leaves with a single compare-and-swap on an empty child slot, so attaching threads never block each other.
    /// Nodes attached since the last balancing are remembered, and when their number reaches the threshold
    /// one of the attaching threads takes the exclusive (balancing) lock, recomputes the subtree sizes and restores
    /// the size balanced tree property only along the paths from the root to these nodes.
    /// </para>
    /// <para>
    /// Concurrency guarantees:
    /// <list type="bullet">
    /// <item><description><see cref="Attach"/> may be called concurrently with other <see cref="Attach"/> and <see cref="Contains(TElement, ref TElement)"/> calls; such calls do not wait for each other (they wait only for a running balancing or detach, and when <see cref="PendingBalancingCapacity"/> attaches are already waiting for balancing).</description></item>
    /// <item><description><see cref="Contains(TElement, ref TElement)"/> may be called concurrently with any other operation; it never observes a partially rotated tree.</description></item>
    /// <item><description><see cref="Detach"/> and <see cref="Balance"/> take the exclusive lock: they wait until in-flight attaches and reads finish, and block new ones while running.</description></item>
    /// <item><description>Subtree sizes (and so the size of the root, that is the count of nodes) are updated by the balancing: they do not include the <see cref="PendingBalancingCount"/> nodes attached since the last balancing. Call <see cref="Balance"/> to get exact sizes.</description></item>
    /// <item><description>After <see cref="Balance"/> (or after any <see cref="Detach"/>) the whole tree satisfies the size balanced tree property.</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// One instance must be used with a single tree root, because nodes waiting for balancing are tracked per instance.
    /// Other members of <see cref="SizedBinaryTreeMethodsBase{TElement}"/> (like <see cref="SizedBinaryTreeMethodsBase{TElement}.FixSizes(TElement)"/>) are not synchronized.
    /// Lock-free behaviour requires 32-bit or 64-bit <typeparamref name="TElement"/> (see <see cref="IsLockFree"/>).
    /// </para>
    /// <para>
    /// Представляет методы частично неблокирующего (lock-free) дерева, сбалансированного по размеру, с отложенной (ослабленной) балансировкой.
    /// </para>
    /// <para>
    /// Дерево блокируется только для балансировки. Каждые <see cref="BalancingThreshold"/> присоединений выполняются
    /// без блокировок и балансировки: одновременные вызовы <see cref="Attach"/> связывают новые узлы с деревом
    /// как листья одним сравнением с обменом (compare-and-swap) пустой ячейки потомка, поэтому присоединяющие потоки никогда не блокируют друг друга.
    /// Узлы, присоединённые с последней балансировки, запоминаются, и когда их число достигает порога,
    /// один из присоединяющих потоков берёт исключительную блокировку (балансировки), пересчитывает размеры поддеревьев и восстанавливает
    /// свойство дерева, сбалансированного по размеру, только вдоль путей от корня к этим узлам.
    /// </para>
    /// <para>
    /// Гарантии при одновременном доступе:
    /// <list type="bullet">
    /// <item><description><see cref="Attach"/> можно вызывать одновременно с другими вызовами <see cref="Attach"/> и <see cref="Contains(TElement, ref TElement)"/>; такие вызовы не ждут друг друга (они ждут только выполняющуюся балансировку или отсоединение, а также случая, когда балансировки уже ожидают <see cref="PendingBalancingCapacity"/> присоединений).</description></item>
    /// <item><description><see cref="Contains(TElement, ref TElement)"/> можно вызывать одновременно с любой другой операцией; он никогда не видит частично повёрнутое дерево.</description></item>
    /// <item><description><see cref="Detach"/> и <see cref="Balance"/> берут исключительную блокировку: они ждут завершения выполняющихся присоединений и чтений и блокируют новые на время своей работы.</description></item>
    /// <item><description>Размеры поддеревьев (а значит, и размер корня, то есть число узлов) обновляет балансировка: они не включают <see cref="PendingBalancingCount"/> узлов, присоединённых с последней балансировки. Вызовите <see cref="Balance"/>, чтобы получить точные размеры.</description></item>
    /// <item><description>После <see cref="Balance"/> (или после любого <see cref="Detach"/>) всё дерево удовлетворяет свойству дерева, сбалансированного по размеру.</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Один экземпляр должен использоваться с одним корнем дерева, потому что узлы, ожидающие балансировки, учитываются в экземпляре.
    /// Другие члены <see cref="SizedBinaryTreeMethodsBase{TElement}"/> (например, <see cref="SizedBinaryTreeMethodsBase{TElement}.FixSizes(TElement)"/>) не синхронизированы.
    /// Неблокирующая работа требует 32- или 64-битного <typeparamref name="TElement"/> (см. <see cref="IsLockFree"/>).
    /// </para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// Based on: <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">Chen Qifeng, "Size Balanced Tree", Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006</a>
    /// (the size balanced tree property, rotations and <c>Maintain</c>), and on the relaxed balancing that separates updates from rebalancing:
    /// <a href="https://doi.org/10.1145/320613.320619">H. T. Kung and Philip L. Lehman, "Concurrent manipulation of binary search trees", ACM Transactions on Database Systems 5(3), 354–382 (1980)</a>
    /// and <a href="https://doi.org/10.1007/BF03036462">Otto Nurmi and Eljas Soisalon-Soininen, "Chromatic binary search trees: a structure for concurrent rebalancing", Acta Informatica 33(6), 547–557 (1996)</a>.
    /// </para>
    /// <para>
    /// The surveyed alternatives, the failed attempts and the benchmarks are described in
    /// <a href="https://github.com/linksplatform/Collections.Methods/blob/main/docs/concurrent-trees.md">docs/concurrent-trees.md</a>.
    /// </para>
    /// <para>
    /// Основано на: статье Чэнь Цифэна «Size Balanced Tree» (29 декабря 2006) и на ослабленной балансировке, которая отделяет изменения от балансировки
    /// (Кунг и Леман, 1980; Нурми и Сойсалон-Сойнинен, 1996).
    /// </para>
    /// <para>
    /// Рассмотренные альтернативы, неудачные попытки и замеры производительности описаны в
    /// <a href="https://github.com/linksplatform/Collections.Methods/blob/main/docs/concurrent-trees.md">docs/concurrent-trees.md</a>.
    /// </para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes; 32- and 64-bit types make attaches and reads lock-free.</para>
    /// <para>Беззнаковый целочисленный тип узлов; 32- и 64-битные типы делают присоединения и чтения неблокирующими.</para>
    /// </typeparam>
    /// <seealso cref="SizedBinaryTreeMethodsBase{TElement}"/>
    public abstract class PartiallyLockFreeSizeBalancedTreeMethods<TElement> : SizedBinaryTreeMethodsBase<TElement>
        where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>The default number of attaches performed without balancing.</para>
        /// <para>Число присоединений по умолчанию, которые выполняются без балансировки.</para>
        /// </summary>
        public static int DefaultBalancingThreshold => 64;

        /// <summary>
        /// <para>
        /// The maximum number of attaches performed without balancing.
        /// Unbalanced attaches can form a chain of this length and the balancing is recursive, so the limit keeps the stack depth bounded.
        /// </para>
        /// <para>Наибольшее число присоединений, которые выполняются без балансировки. Несбалансированные присоединения могут образовать цепочку такой длины, а балансировка рекурсивна, поэтому ограничение удерживает глубину стека в пределах.</para>
        /// </summary>
        public static int MaximumBalancingThreshold => 4096;

        private const int MaximumReaderCountersCount = 64;

        /// <summary>
        /// <para>
        /// The numbers of threads inside shared (attach or read) operations, striped over separate cache lines
        /// to avoid contention on a single counter. A thread uses the counter selected by its managed thread id.
        /// </para>
        /// <para>Число потоков внутри разделяемых операций (присоединения или чтения), распределённое по отдельным кэш-линиям, чтобы потоки не конкурировали за один счётчик. Поток использует счётчик, выбранный по его управляемому идентификатору потока.</para>
        /// </summary>
        private readonly PaddedCounter[] _readers;
        private readonly int _readersMask;

        /// <summary>
        /// <para>Set to 1 while balancing or detaching is requested or running.</para>
        /// <para>Равно 1, пока балансировка или отсоединение запрошены или выполняются.</para>
        /// </summary>
        private int _exclusive;
        private readonly object _exclusiveLock = new();
        private readonly TElement[] _pendingNodes;
        private readonly PendingNodesComparer _pendingNodesComparer;
        private readonly int _balancingThreshold;

        /// <summary>
        /// <para>The number of reserved slots in <see cref="_pendingNodes"/>.</para>
        /// <para>Число зарезервированных ячеек в <see cref="_pendingNodes"/>.</para>
        /// </summary>
        private int _pendingNodesCount;

        /// <summary>
        /// <para>
        /// Initializes a new instance of the <see cref="PartiallyLockFreeSizeBalancedTreeMethods{TElement}"/> class
        /// with the <see cref="DefaultBalancingThreshold"/>.
        /// </para>
        /// <para>Инициализирует новый экземпляр класса <see cref="PartiallyLockFreeSizeBalancedTreeMethods{TElement}"/> с порогом <see cref="DefaultBalancingThreshold"/>.</para>
        /// </summary>
        protected PartiallyLockFreeSizeBalancedTreeMethods() : this(DefaultBalancingThreshold)
        {
        }

        /// <summary>
        /// <para>
        /// Initializes a new instance of the <see cref="PartiallyLockFreeSizeBalancedTreeMethods{TElement}"/> class.
        /// </para>
        /// <para>Инициализирует новый экземпляр класса <see cref="PartiallyLockFreeSizeBalancedTreeMethods{TElement}"/>.</para>
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <para>The <paramref name="balancingThreshold"/> is less than 1 or greater than <see cref="MaximumBalancingThreshold"/>.</para>
        /// <para><paramref name="balancingThreshold"/> меньше 1 или больше <see cref="MaximumBalancingThreshold"/>.</para>
        /// </exception>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered, from 1 to <see cref="MaximumBalancingThreshold"/>.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска, от 1 до <see cref="MaximumBalancingThreshold"/>.</para>
        /// </param>
        protected PartiallyLockFreeSizeBalancedTreeMethods(int balancingThreshold)
        {
            if (balancingThreshold < 1 || balancingThreshold > MaximumBalancingThreshold)
            {
                throw new ArgumentOutOfRangeException(nameof(balancingThreshold), balancingThreshold, $"Balancing threshold should be in [1, {MaximumBalancingThreshold}] range.");
            }
            _balancingThreshold = balancingThreshold;
            // The slack lets other threads keep attaching while the thread that reached the threshold is balancing.
            _pendingNodes = new TElement[balancingThreshold * 2];
            _pendingNodesComparer = new PendingNodesComparer(this);
            var readersCount = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Clamp(Environment.ProcessorCount, 1, MaximumReaderCountersCount));
            _readers = new PaddedCounter[readersCount];
            _readersMask = readersCount - 1;
        }

        /// <summary>
        /// <para>Gets the number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Возвращает число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </summary>
        public int BalancingThreshold => _balancingThreshold;

        /// <summary>
        /// <para>Gets the maximum number of attached nodes that can wait for balancing, further attaches wait for the balancing.</para>
        /// <para>Возвращает наибольшее число присоединённых узлов, которые могут ожидать балансировки; следующие присоединения ждут балансировку.</para>
        /// </summary>
        public int PendingBalancingCapacity => _pendingNodes.Length;

        /// <summary>
        /// <para>Gets the number of attaches since the last balancing (including the ones that are in progress).</para>
        /// <para>Возвращает число присоединений с последней балансировки (включая выполняющиеся).</para>
        /// </summary>
        public int PendingBalancingCount => Volatile.Read(ref _pendingNodesCount);

        /// <summary>
        /// <para>Gets a value indicating whether attaches and reads do not take any locks for the <typeparamref name="TElement"/> type (true for 32-bit and 64-bit elements).</para>
        /// <para>Возвращает значение, указывающее, что присоединения и чтения не берут блокировок для типа <typeparamref name="TElement"/> (true для 32- и 64-битных элементов).</para>
        /// </summary>
        public bool IsLockFree => AtomicElement<TElement>.IsLockFree;

        /// <summary>
        /// <para>
        /// Attaches the node to the tree without locking or balancing.
        /// Triggers balancing when the number of nodes waiting for balancing reaches <see cref="BalancingThreshold"/>.
        /// Safe to call concurrently with other <see cref="Attach"/> and <see cref="Contains(TElement, ref TElement)"/> calls.
        /// </para>
        /// <para>Присоединяет узел к дереву без блокировок и балансировки. Запускает балансировку, когда число узлов, ожидающих балансировки, достигает <see cref="BalancingThreshold"/>. Можно вызывать одновременно с другими вызовами <see cref="Attach"/> и <see cref="Contains(TElement, ref TElement)"/>.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para>Ссылка на корень дерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is already attached to the tree.</para>
        /// <para>Узел уже присоединён к дереву.</para>
        /// </exception>
        public override void Attach(ref TElement root, TElement node)
        {
            var readers = EnterShared(reservePendingSlot: true, out var pendingSlot);
            try
            {
                AttachCore(ref root, node);
                // A slot that is left empty (because of an exception) is skipped by the balancing.
                _pendingNodes[pendingSlot] = node;
            }
            finally
            {
                ExitShared(readers);
                // Exactly one thread per balancing epoch reserves this slot, so it is responsible for the balancing.
                if (pendingSlot == _balancingThreshold - 1)
                {
                    Balance(ref root);
                }
            }
        }

        /// <summary>
        /// <para>
        /// Links the node into the tree as a new leaf without balancing and without updating the sizes of its ancestors.
        /// The node is published with a compare-and-swap on an empty child slot.
        /// Must be called only while no rotations can happen (inside the shared mode).
        /// </para>
        /// <para>Связывает узел с деревом как новый лист без балансировки и без обновления размеров его предков. Узел публикуется сравнением с обменом (compare-and-swap) пустой ячейки потомка. Вызывается только тогда, когда повороты невозможны (в разделяемом режиме).</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para>Ссылка на корень дерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        protected override void AttachCore(ref TElement root, TElement node)
        {
            ref TElement slot = ref root;
            while (true)
            {
                var current = AtomicElement<TElement>.Read(ref slot);
                if (current == TElement.Zero)
                {
                    // The node is not published yet, so its fields are written only here: an already attached node
                    // (that is found on the way down) is never modified.
                    SetLeft(node, TElement.Zero);
                    SetRight(node, TElement.Zero);
                    SetSize(node, TElement.One);
                    // The compare-and-swap is a full fence, so the node fields written above are visible to everyone who sees the node.
                    if (AtomicElement<TElement>.CompareExchange(ref slot, node, TElement.Zero) == TElement.Zero)
                    {
                        return;
                    }
                    // Another thread has linked its node into this slot: continue the descent from that node.
                    continue;
                }
                if (current == node)
                {
                    throw new InvalidOperationException($"Node {node} is already attached to the tree.");
                }
                // In the shared mode links only change from zero to a node, so the descent never misses a subtree.
                slot = ref FirstIsToTheLeftOfSecond(node, current) ? ref GetLeftReference(current) : ref GetRightReference(current);
            }
        }

        /// <summary>
        /// <para>
        /// Balances the tree: recomputes the subtree sizes and restores the size balanced tree property
        /// along the paths of all nodes attached since the last balancing. Takes the exclusive lock.
        /// </para>
        /// <para>Балансирует дерево: пересчитывает размеры поддеревьев и восстанавливает свойство дерева, сбалансированного по размеру, вдоль путей всех узлов, присоединённых с последней балансировки. Берёт исключительную блокировку.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para>Ссылка на корень дерева.</para>
        /// </param>
        [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The root is stored by the inheritor and the balancing replaces it in place, while no other operation can read it.")]
        public void Balance(ref TElement root)
        {
            EnterExclusive();
            try
            {
                BalanceCore(ref root);
            }
            finally
            {
                ExitExclusive();
            }
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the tree and keeps the tree size balanced. Takes the exclusive lock.
        /// </para>
        /// <para>Отсоединяет узел от дерева и сохраняет дерево сбалансированным по размеру. Берёт исключительную блокировку.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para>Ссылка на корень дерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        public override void Detach(ref TElement root, TElement node)
        {
            EnterExclusive();
            try
            {
                BalanceCore(ref root);
                DetachCore(ref root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
                ValidateTree(root);
#endif
            }
            finally
            {
                ExitExclusive();
            }
        }

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// The sizes are exact only after balancing, so the tree must have no nodes waiting for balancing
        /// (call <see cref="Balance"/> first), and no other operation may run during the validation.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
        /// Размеры точны только после балансировки, поэтому в дереве не должно быть узлов, ожидающих балансировки
        /// (сначала вызовите <see cref="Balance"/>), и во время проверки не должна выполняться никакая другая операция.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Attached nodes are waiting for balancing, or the tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Присоединённые узлы ожидают балансировки, или дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public override void ValidateTree(TElement root)
        {
            var pendingBalancingCount = PendingBalancingCount;
            if (pendingBalancingCount > 0)
            {
                throw new InvalidOperationException($"{pendingBalancingCount} attached nodes are waiting for balancing, so the sizes are not exact yet: call Balance first.");
            }
            base.ValidateTree(root);
            ValidateSizeBalance(root);
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree and restores the size balanced tree property on the way back up.
        /// Must be called only inside the exclusive mode on a balanced tree.
        /// </para>
        /// <para>Отсоединяет узел от поддерева и восстанавливает свойство дерева, сбалансированного по размеру, на обратном пути вверх. Вызывается только в исключительном режиме на сбалансированном дереве.</para>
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
        /// <para>The node is not found or a duplicate is found in the tree.</para>
        /// <para>Узел не найден, или в дереве найден дубликат.</para>
        /// </exception>
        protected override void DetachCore(ref TElement root, TElement node)
        {
            var current = root;
            if (current == TElement.Zero)
            {
                throw new InvalidOperationException($"Node {node} is not found in the tree.");
            }
            if (current == node)
            {
                var left = GetLeft(node);
                var right = GetRight(node);
                if (left == TElement.Zero)
                {
                    root = right;
                }
                else if (right == TElement.Zero)
                {
                    root = left;
                }
                else
                {
                    var replacement = DetachLeftest(ref GetRightReference(node));
                    SetLeft(replacement, left);
                    SetRight(replacement, GetRight(node));
                    FixSize(replacement);
                    root = replacement;
                    Maintain(ref root);
                }
                ClearNode(node);
                return;
            }
            if (FirstIsToTheLeftOfSecond(node, current))
            {
                DetachCore(ref GetLeftReference(current), node);
            }
            else if (FirstIsToTheRightOfSecond(node, current))
            {
                DetachCore(ref GetRightReference(current), node);
            }
            else
            {
                throw new InvalidOperationException("Duplicate link found in the tree.");
            }
            DecrementSize(current);
            Maintain(ref root);
        }

        /// <summary>
        /// <para>
        /// Checks whether the tree contains a node with the same key as the specified node.
        /// Safe to call concurrently with <see cref="Attach"/> calls.
        /// </para>
        /// <para>Проверяет, содержит ли дерево узел с тем же ключом, что и указанный узел. Можно вызывать одновременно с вызовами <see cref="Attach"/>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose key is searched for.</para>
        /// <para>Узел, ключ которого ищется.</para>
        /// </param>
        /// <param name="root">
        /// <para>The current root of the tree. To read the root safely while the tree is balanced by other threads use <see cref="Contains(TElement, ref TElement)"/>.</para>
        /// <para>Текущий корень дерева. Чтобы безопасно читать корень, пока дерево балансируют другие потоки, используйте <see cref="Contains(TElement, ref TElement)"/>.</para>
        /// </param>
        /// <returns>
        /// <para>True if the tree has a node with the same key; otherwise false.</para>
        /// <para>True, если в дереве есть узел с тем же ключом; иначе false.</para>
        /// </returns>
        public override bool Contains(TElement node, TElement root)
        {
            var readers = EnterShared(reservePendingSlot: false, out _);
            try
            {
                return ContainsCore(node, root);
            }
            finally
            {
                ExitShared(readers);
            }
        }

        /// <summary>
        /// <para>
        /// Checks whether the tree contains a node with the same key as the specified node.
        /// The root is read after other operations are excluded, so the method is safe to call concurrently with any other operation.
        /// </para>
        /// <para>Проверяет, содержит ли дерево узел с тем же ключом, что и указанный узел. Корень читается после исключения других операций, поэтому метод можно вызывать одновременно с любой другой операцией.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose key is searched for.</para>
        /// <para>Узел, ключ которого ищется.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree.</para>
        /// <para>Ссылка на корень дерева.</para>
        /// </param>
        /// <returns>
        /// <para>True if the tree has a node with the same key; otherwise false.</para>
        /// <para>True, если в дереве есть узел с тем же ключом; иначе false.</para>
        /// </returns>
        [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The root is read only after other operations are excluded, so a root replaced by a concurrent balancing is never used.")]
        public bool Contains(TElement node, ref TElement root)
        {
            var readers = EnterShared(reservePendingSlot: false, out _);
            try
            {
                return ContainsCore(node, AtomicElement<TElement>.Read(ref root));
            }
            finally
            {
                ExitShared(readers);
            }
        }

        private bool ContainsCore(TElement node, TElement current)
        {
            while (current != TElement.Zero)
            {
                if (FirstIsToTheLeftOfSecond(node, current))
                {
                    current = AtomicElement<TElement>.Read(ref GetLeftReference(current));
                }
                else if (FirstIsToTheRightOfSecond(node, current))
                {
                    current = AtomicElement<TElement>.Read(ref GetRightReference(current));
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private void BalanceCore(ref TElement root)
        {
            var reserved = _pendingNodesCount;
            if (reserved == 0)
            {
                return;
            }
            // Skip the slots of the attaches that have failed.
            var count = 0;
            for (var i = 0; i < reserved; i++)
            {
                var node = _pendingNodes[i];
                if (node != TElement.Zero)
                {
                    _pendingNodes[count++] = node;
                }
            }
            Array.Sort(_pendingNodes, 0, count, _pendingNodesComparer);
            MaintainPaths(ref root, 0, count, exact: true);
            Array.Clear(_pendingNodes, 0, reserved);
            Volatile.Write(ref _pendingNodesCount, 0);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            ValidateTree(root);
#endif
        }

        /// <summary>
        /// <para>
        /// Recomputes the size and restores the size balanced tree property in post-order on every node that is an ancestor of
        /// (or is) one of the pending nodes in the [start, end) range of the sorted pending nodes array.
        /// All other subtrees were not changed since the last balancing, so their sizes are exact and they are already balanced.
        /// <paramref name="exact"/> tells whether the range contains exactly the pending nodes of the subtree
        /// (it is false below a node with a duplicate key, where sizes are recomputed from the children).
        /// </para>
        /// <para>
        /// The recursion is as deep as the longest pending path, up to <see cref="PendingBalancingCapacity"/> nodes after sorted attaches.
        /// The method is compiled optimized right away: the first balancing would otherwise run this whole recursion in
        /// unoptimized tier 0 code, whose frames are several times larger, and overflow the 1.5 MB stack of a secondary thread.
        /// </para>
        /// <para>
        /// Пересчитывает размер и восстанавливает свойство дерева, сбалансированного по размеру, в обратном порядке обхода на каждом узле,
        /// который является предком одного из ожидающих узлов (или им самим) из диапазона [start, end) отсортированного массива ожидающих узлов.
        /// Все остальные поддеревья не менялись с последней балансировки, поэтому их размеры точны и они уже сбалансированы.
        /// <paramref name="exact"/> указывает, содержит ли диапазон ровно ожидающие узлы поддерева
        /// (он равен false ниже узла с повторяющимся ключом, где размеры пересчитываются по потомкам).
        /// </para>
        /// <para>
        /// Глубина рекурсии равна длине самого длинного ожидающего пути, до <see cref="PendingBalancingCapacity"/> узлов после присоединений по порядку.
        /// Метод сразу компилируется с оптимизацией: иначе первая балансировка выполнила бы всю рекурсию в неоптимизированном
        /// коде уровня 0, кадры которого в несколько раз больше, и переполнила бы стек вторичного потока размером 1,5 МБ.
        /// </para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private void MaintainPaths(ref TElement root, int start, int end, bool exact)
        {
            var node = root;
            if (start >= end || node == TElement.Zero)
            {
                return;
            }
            // Pending nodes in [start, lower) are to the left of the node, in [upper, end) are to the right of it.
            var lower = start;
            var upper = end;
            while (lower < upper)
            {
                var middle = (lower + upper) >> 1;
                if (FirstIsToTheLeftOfSecond(_pendingNodes[middle], node))
                {
                    lower = middle + 1;
                }
                else
                {
                    upper = middle;
                }
            }
            upper = lower;
            while (upper < end && !FirstIsToTheRightOfSecond(_pendingNodes[upper], node))
            {
                upper++;
            }
            var duplicates = upper - lower > 1 || (upper > lower && _pendingNodes[lower] != node);
            if (duplicates || !exact)
            {
                if (duplicates)
                {
                    // Nodes with keys equal to the key of the node can be in any of its subtrees (rotations move them),
                    // so they are searched for in both subtrees (the search stops at empty subtrees). The ranges of
                    // the subtrees may then contain nodes that are not in them, so their sizes are recomputed from children.
                    MaintainPaths(ref GetLeftReference(node), start, upper, exact: false);
                    MaintainPaths(ref GetRightReference(node), lower, end, exact: false);
                }
                else
                {
                    MaintainPaths(ref GetLeftReference(node), start, lower, exact: false);
                    MaintainPaths(ref GetRightReference(node), upper, end, exact: false);
                }
                FixSize(node);
                Maintain(ref root);
                return;
            }
            var leftAttaches = lower - start;
            var rightAttaches = end - upper;
            if (leftAttaches > 0)
            {
                MaintainPaths(ref GetLeftReference(node), start, lower, exact: true);
            }
            if (rightAttaches > 0)
            {
                MaintainPaths(ref GetRightReference(node), upper, end, exact: true);
            }
            // The size of the node was exact before these attaches (or was set to 1 when the node itself was attached),
            // and its subtree has got exactly the pending nodes of its range. Unlike FixSize, this does not read the child
            // that is not on any of the pending paths (most likely a cache miss).
            if (leftAttaches == 0 && rightAttaches == 0)
            {
                // The node is a pending leaf: its size is already 1 and it has no children to balance
                // (any node attached below it would be pending too).
                return;
            }
            var size = GetSize(node) + TElement.CreateTruncating(leftAttaches + rightAttaches);
            SetSize(node, size);
            MaintainAfterAttaches(ref root, size, leftAttaches > 0, rightAttaches > 0);
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree property at the root of the subtree after attaches to the subtrees marked as grown.
        /// The node satisfied the property before these attaches, and a subtree that has not grown cannot become too large,
        /// so only the grandchildren on the grown sides are checked (like the flag of the classic maintain operation).
        /// The size of a child that has not grown is computed from the size of the node instead of being read.
        /// </para>
        /// <para>Восстанавливает свойство дерева, сбалансированного по размеру, в корне поддерева после присоединений к поддеревьям, отмеченным как выросшие. Узел удовлетворял свойству до этих присоединений, а поддерево, которое не выросло, не может стать слишком большим, поэтому проверяются только внуки на выросших сторонах (как флаг классической операции Maintain). Размер невыросшего потомка вычисляется из размера узла, а не читается.</para>
        /// </summary>
        private void MaintainAfterAttaches(ref TElement root, TElement size, bool leftGrown, bool rightGrown)
        {
            var node = root;
            TElement leftSize;
            TElement rightSize;
            if (leftGrown)
            {
                leftSize = GetSize(GetLeft(node));
                rightSize = rightGrown ? GetSize(GetRight(node)) : size - TElement.One - leftSize;
            }
            else
            {
                rightSize = GetSize(GetRight(node));
                leftSize = size - TElement.One - rightSize;
            }
            // A grandchild is smaller than its parent, so a grown side can break the property only if it is
            // larger than the other side by more than one node.
            if ((leftGrown && leftSize > rightSize + TElement.One && GrandchildIsLargerThan(GetLeft(node), rightSize))
                || (rightGrown && rightSize > leftSize + TElement.One && GrandchildIsLargerThan(GetRight(node), leftSize)))
            {
                Maintain(ref root);
            }
        }

        private bool GrandchildIsLargerThan(TElement child, TElement size) => GetSizeOrZero(GetLeft(child)) > size || GetSizeOrZero(GetRight(child)) > size;

        /// <summary>
        /// <para>
        /// Restores the size balanced tree property at the root of the subtree, given that both of its child subtrees already satisfy it.
        /// Unlike the classic maintain operation (that assumes a single attach since the last maintain), it handles imbalance of any degree.
        /// Each rotation strictly decreases the sum of depths of all nodes, so the loop always terminates.
        /// </para>
        /// <para>Восстанавливает свойство дерева, сбалансированного по размеру, в корне поддерева, если оба его дочерних поддерева уже ему удовлетворяют. В отличие от классической операции Maintain (которая предполагает одно присоединение после прошлого Maintain), она исправляет дисбаланс любой степени. Каждый поворот строго уменьшает сумму глубин всех узлов, поэтому цикл всегда завершается.</para>
        /// </summary>
        private void Maintain(ref TElement root)
        {
            while (true)
            {
                var node = root;
                var left = GetLeft(node);
                var right = GetRight(node);
                var leftSize = GetSizeOrZero(left);
                var rightSize = GetSizeOrZero(right);
                if (left != TElement.Zero)
                {
                    if (GetSizeOrZero(GetLeft(left)) > rightSize)
                    {
                        RightRotate(ref root);
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                    if (GetSizeOrZero(GetRight(left)) > rightSize)
                    {
                        LeftRotate(ref GetLeftReference(node));
                        RightRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                }
                if (right != TElement.Zero)
                {
                    if (GetSizeOrZero(GetRight(right)) > leftSize)
                    {
                        LeftRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        continue;
                    }
                    if (GetSizeOrZero(GetLeft(right)) > leftSize)
                    {
                        RightRotate(ref GetRightReference(node));
                        LeftRotate(ref root);
                        Maintain(ref GetLeftReference(root));
                        Maintain(ref GetRightReference(root));
                        continue;
                    }
                }
                return;
            }
        }

        /// <summary>
        /// <para>Detaches the leftmost node of the non-empty subtree, keeping the rest of the subtree size balanced.</para>
        /// <para>Отсоединяет самый левый узел непустого поддерева, сохраняя остальную часть поддерева сбалансированной по размеру.</para>
        /// </summary>
        /// <returns>
        /// <para>The detached leftmost node (its links and size are not cleared).</para>
        /// <para>Отсоединённый самый левый узел (его связи и размер не очищаются).</para>
        /// </returns>
        private TElement DetachLeftest(ref TElement root)
        {
            var current = root;
            var left = GetLeft(current);
            if (left == TElement.Zero)
            {
                root = GetRight(current);
                return current;
            }
            var leftest = DetachLeftest(ref GetLeftReference(current));
            DecrementSize(current);
            Maintain(ref root);
            return leftest;
        }

        /// <summary>
        /// <para>
        /// Enters the shared mode, in which links can only change from zero to a node (no rotations).
        /// Spins while the exclusive mode is requested or running, or while all the pending slots are reserved.
        /// </para>
        /// <para>Входит в разделяемый режим, в котором связи могут меняться только с нуля на узел (без поворотов). Ожидает в цикле, пока исключительный режим запрошен или выполняется, или пока все ячейки ожидающих узлов зарезервированы.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the readers counter to pass to <see cref="ExitShared"/>.</para>
        /// <para>Индекс счётчика читателей, который нужно передать в <see cref="ExitShared"/>.</para>
        /// </returns>
        private int EnterShared(bool reservePendingSlot, out int pendingSlot)
        {
            var readers = Environment.CurrentManagedThreadId & _readersMask;
            ref var counter = ref _readers[readers].Value;
            var spinner = new SpinWait();
            pendingSlot = -1;
            while (true)
            {
                // Increment is a full fence, as is the exchange in EnterExclusive: either this thread sees
                // the exclusive flag, or the exclusive thread sees this thread in the readers counter.
                Interlocked.Increment(ref counter);
                if (Volatile.Read(ref _exclusive) == 0 && (!reservePendingSlot || TryReservePendingSlot(out pendingSlot)))
                {
                    return readers;
                }
                // Leave the shared mode while waiting, so the balancing can run, and wait without writing to the
                // counter (that would delay the balancing thread that waits for the counters to become zero).
                Interlocked.Decrement(ref counter);
                do
                {
                    // Balancing usually takes less than the 1 ms of Thread.Sleep(1), so only yield the processor.
                    spinner.SpinOnce(sleep1Threshold: -1);
                }
                while (Volatile.Read(ref _exclusive) != 0 || (reservePendingSlot && Volatile.Read(ref _pendingNodesCount) >= _pendingNodes.Length));
            }
        }

        private bool TryReservePendingSlot(out int pendingSlot)
        {
            var count = Volatile.Read(ref _pendingNodesCount);
            while (count < _pendingNodes.Length)
            {
                var original = Interlocked.CompareExchange(ref _pendingNodesCount, count + 1, count);
                if (original == count)
                {
                    pendingSlot = count;
                    return true;
                }
                count = original;
            }
            pendingSlot = -1;
            return false;
        }

        private void ExitShared(int readers) => Interlocked.Decrement(ref _readers[readers].Value);

        private void EnterExclusive()
        {
            Monitor.Enter(_exclusiveLock);
            Interlocked.Exchange(ref _exclusive, 1);
            var spinner = new SpinWait();
            for (var i = 0; i < _readers.Length; i++)
            {
                while (Volatile.Read(ref _readers[i].Value) != 0)
                {
                    spinner.SpinOnce(sleep1Threshold: -1);
                }
            }
        }

        private void ExitExclusive()
        {
            Volatile.Write(ref _exclusive, 0);
            Monitor.Exit(_exclusiveLock);
        }

        /// <summary>
        /// <para>Orders the pending nodes by the keys of the tree, so the balancing can find the pending nodes of each subtree as a range.</para>
        /// <para>Упорядочивает ожидающие узлы по ключам дерева, чтобы балансировка могла найти ожидающие узлы каждого поддерева как диапазон.</para>
        /// </summary>
        private sealed class PendingNodesComparer : IComparer<TElement>
        {
            private readonly PartiallyLockFreeSizeBalancedTreeMethods<TElement> _tree;

            /// <summary>
            /// <para>Initializes a new instance of the <see cref="PendingNodesComparer"/> class.</para>
            /// <para>Инициализирует новый экземпляр класса <see cref="PendingNodesComparer"/>.</para>
            /// </summary>
            /// <param name="tree">
            /// <para>The tree whose node comparison is used.</para>
            /// <para>Дерево, сравнение узлов которого используется.</para>
            /// </param>
            public PendingNodesComparer(PartiallyLockFreeSizeBalancedTreeMethods<TElement> tree) => _tree = tree;

            /// <summary>
            /// <para>Compares two nodes by their keys.</para>
            /// <para>Сравнивает два узла по их ключам.</para>
            /// </summary>
            /// <param name="x">
            /// <para>The first node to compare.</para>
            /// <para>Первый сравниваемый узел.</para>
            /// </param>
            /// <param name="y">
            /// <para>The second node to compare.</para>
            /// <para>Второй сравниваемый узел.</para>
            /// </param>
            /// <returns>
            /// <para>A negative number if <paramref name="x"/> belongs to the left of <paramref name="y"/>, a positive number if it belongs to the right, and zero if their keys are equal.</para>
            /// <para>Отрицательное число, если <paramref name="x"/> должен находиться левее <paramref name="y"/>, положительное число, если правее, и ноль, если их ключи равны.</para>
            /// </returns>
            public int Compare(TElement? x, TElement? y)
            {
                if (_tree.FirstIsToTheLeftOfSecond(x!, y!))
                {
                    return -1;
                }
                return _tree.FirstIsToTheRightOfSecond(x!, y!) ? 1 : 0;
            }
        }
    }
}
