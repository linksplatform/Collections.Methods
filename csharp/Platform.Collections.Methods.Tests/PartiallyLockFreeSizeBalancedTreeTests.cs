using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks the partially lock-free size balanced tree: its delayed balancing, its exclusive detach, its argument checks and attaches, detaches and searches that run on several threads at once.</para>
    /// <para>Проверяет частично неблокирующее дерево, сбалансированное по размеру: его отложенную балансировку, исключительное отсоединение, проверки аргументов, а также присоединения, отсоединения и поиск, выполняемые сразу в нескольких потоках.</para>
    /// </summary>
    public static class PartiallyLockFreeSizeBalancedTreeTests
    {
        private const int _n = 500;
        private static readonly TimeSpan _stressTimeout = TimeSpan.FromMinutes(2);
        private static readonly int _threads = Math.Clamp(Environment.ProcessorCount, 4, 8);

        /// <summary>
        /// <para>The tree keeps the right count while it attaches newly allocated nodes and detaches them in key order, in cycles of up to 499 nodes, and ends empty and balanced.</para>
        /// <para>Дерево сохраняет правильное количество, пока присоединяет вновь выделенные узлы и отсоединяет их в порядке ключей, циклами до 499 узлов, и в конце пусто и сбалансировано.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(64)]
        public static void MultipleAttachAndDetachTest(int balancingThreshold)
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(10000, balancingThreshold);
            tree.TestMultipleCreationsAndDeletions(tree.Allocate, tree.Free, ref tree.Root, () => tree.Count, _n);
            Assert.Equal(0, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>The tree keeps the right count while it attaches and detaches random nodes in cycles of up to 499 nodes, and is size balanced after an explicit balancing.</para>
        /// <para>Дерево сохраняет правильное количество, пока присоединяет и отсоединяет случайные узлы циклами до 499 узлов, и сбалансировано по размеру после явной балансировки.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(10)]
        [InlineData(64)]
        public static void MultipleRandomAttachAndDetachTest(int balancingThreshold)
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(10000, balancingThreshold);
            tree.TestMultipleRandomCreationsAndDeletions(ref tree.Root, () => tree.Count, _n);
            tree.Balance(ref tree.Root);
            Assert.Equal((int)tree.Count, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>Sorted attaches below the balancing threshold form an unbalanced chain, and the attach that reaches the threshold balances the tree.</para>
        /// <para>Отсортированные присоединения ниже порога балансировки образуют несбалансированную цепочку, а присоединение, достигающее порога, балансирует дерево.</para>
        /// </summary>
        [Fact]
        public static void AttachesAreNotBalancedUntilThresholdIsReachedTest()
        {
            const int threshold = 16;
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, threshold);
            for (uint node = 1; node < threshold; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            // Sorted attaches without balancing produce a degenerate tree (a chain).
            Assert.Equal(threshold - 1, tree.PendingBalancingCount);
            Assert.Equal(threshold - 1, tree.GetHeight(tree.Root));
            Assert.Equal(threshold - 1, tree.Validate(tree.Root, requireSizeBalance: false));
            Assert.Throws<InvalidOperationException>(() => tree.Validate(tree.Root, requireSizeBalance: true));

            tree.Attach(ref tree.Root, threshold);

            Assert.Equal(0, tree.PendingBalancingCount);
            Assert.Equal(threshold, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.True(tree.GetHeight(tree.Root) <= 5);
        }

        /// <summary>
        /// <para>An explicit balancing turns a chain of 999 attached nodes into a size balanced tree of logarithmic height in which every node is found.</para>
        /// <para>Явная балансировка превращает цепочку из 999 присоединённых узлов в дерево, сбалансированное по размеру, логарифмической высоты, в котором находится каждый узел.</para>
        /// </summary>
        [Fact]
        public static void ManualBalanceTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(1000, balancingThreshold: 1000);
            for (uint node = 999; node >= 1; node--)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Equal(999, tree.PendingBalancingCount);
            Assert.Equal(999, tree.GetHeight(tree.Root));
            tree.Balance(ref tree.Root);
            Assert.Equal(0, tree.PendingBalancingCount);
            Assert.Equal(999, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.True(tree.GetHeight(tree.Root) <= 14);
            for (uint node = 1; node <= 999; node++)
            {
                Assert.True(tree.Contains(node, ref tree.Root));
            }
            Assert.False(tree.Contains(1000u, ref tree.Root));
        }

        /// <summary>
        /// <para>Balancing and detaching never read the size of the null node 0, which a storage without element 0 could not provide.</para>
        /// <para>Балансировка и отсоединение никогда не читают размер пустого узла 0, который хранилище без элемента 0 не смогло бы предоставить.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(37)]
        [InlineData(4096)]
        public static void BalancingNeverReadsSizeOfNullNodeTest(int balancingThreshold)
        {
            const int n = 3000;
            var random = new System.Random(2);
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(n + 1, balancingThreshold) { ForbidNullNodeSize = true };
            var nodes = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => random.Next()).ToArray();
            foreach (var node in nodes)
            {
                tree.Attach(ref tree.Root, node);
            }
            tree.Balance(ref tree.Root);
            Assert.Equal(n, tree.Validate(tree.Root, requireSizeBalance: true));
            foreach (var node in nodes.Take(n / 2))
            {
                tree.Detach(ref tree.Root, node);
            }
            Assert.Equal(n - n / 2, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>After each detach of a random node the node is not found and the whole tree is size balanced with exact sizes.</para>
        /// <para>После каждого отсоединения случайного узла узел не находится, а всё дерево сбалансировано по размеру и имеет точные размеры.</para>
        /// </summary>
        [Fact]
        public static void DetachKeepsTreeSizeBalancedTest()
        {
            const int n = 2000;
            var random = new System.Random(1);
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(n + 1, balancingThreshold: 37);
            var nodes = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => random.Next()).ToArray();
            foreach (var node in nodes)
            {
                tree.Attach(ref tree.Root, node);
            }
            var expectedCount = n;
            foreach (var node in nodes.OrderBy(_ => random.Next()).Take(n / 2))
            {
                tree.Detach(ref tree.Root, node);
                expectedCount--;
                Assert.False(tree.Contains(node, ref tree.Root));
                Assert.Equal(expectedCount, tree.Validate(tree.Root, requireSizeBalance: true));
            }
        }

        /// <summary>
        /// <para>The validation rejects a tree whose nodes wait for balancing, and accepts the tree when it is empty, after balancing and after each detach.</para>
        /// <para>Проверка отклоняет дерево, узлы которого ожидают балансировки, и принимает дерево, когда оно пусто, после балансировки и после каждого отсоединения.</para>
        /// </summary>
        [Fact]
        public static void ValidateTreeRequiresBalancedTreeTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold: 64);
            tree.ValidateTree(tree.Root);
            for (uint node = 1; node <= 50; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            var exception = Assert.Throws<InvalidOperationException>(() => tree.ValidateTree(tree.Root));
            Assert.StartsWith("50 attached nodes are waiting for balancing", exception.Message);
            tree.Balance(ref tree.Root);
            tree.ValidateTree(tree.Root);
            for (uint node = 1; node <= 50; node += 3)
            {
                tree.Detach(ref tree.Root, node);
                tree.ValidateTree(tree.Root);
            }
        }

        /// <summary>
        /// <para>A detach of a node that is not in the tree throws and leaves the tree unchanged.</para>
        /// <para>Отсоединение узла, которого нет в дереве, выбрасывает исключение и оставляет дерево без изменений.</para>
        /// </summary>
        [Fact]
        public static void DetachOfMissingNodeDoesNotChangeTreeTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold: 4);
            for (uint node = 1; node <= 50; node += 2)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Throws<InvalidOperationException>(() => tree.Detach(ref tree.Root, 10u));
            Assert.Equal(25, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>An attach of a node that is already in the tree throws and changes neither its links nor the sizes, before and after balancing.</para>
        /// <para>Присоединение узла, который уже есть в дереве, выбрасывает исключение и не меняет ни его связи, ни размеры, до и после балансировки.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(51)]
        [InlineData(1000)]
        public static void AttachOfAlreadyAttachedNodeDoesNotChangeTreeTest(int balancingThreshold)
        {
            // With the threshold of 51 the failed attach is the one that should trigger the balancing.
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold);
            for (uint node = 1; node <= 50; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            // Attach of a node that is already in the tree (in the middle of the unbalanced chain) must not clear its links or corrupt sizes.
            Assert.Throws<InvalidOperationException>(() => tree.Attach(ref tree.Root, 25u));
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: false));
            tree.Balance(ref tree.Root);
            Assert.Equal(0, tree.PendingBalancingCount);
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.Throws<InvalidOperationException>(() => tree.Attach(ref tree.Root, 25u));
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>The balancing thresholds outside the allowed range from 1 to the maximum.</para>
        /// <para>Пороги балансировки вне допустимого диапазона от 1 до максимума.</para>
        /// </summary>
        /// <value>
        /// <para>Zero, a negative threshold and the maximum threshold plus one.</para>
        /// <para>Ноль, отрицательный порог и наибольший порог плюс один.</para>
        /// </value>
        public static TheoryData<int> InvalidBalancingThresholds => new() { 0, -1, PartiallyLockFreeSizeBalancedTreeMethods<uint>.MaximumBalancingThreshold + 1 };

        /// <summary>
        /// <para>A balancing threshold outside the allowed range is rejected by the constructor.</para>
        /// <para>Порог балансировки вне допустимого диапазона отклоняется конструктором.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(InvalidBalancingThresholds))]
        public static void InvalidBalancingThresholdTest(int balancingThreshold)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PartiallyLockFreeSizeBalancedTree<uint>(10, balancingThreshold));
        }

        /// <summary>
        /// <para>The tree reports the balancing threshold it was created with, a pending capacity of twice the threshold, and the default threshold when none is given.</para>
        /// <para>Дерево сообщает порог балансировки, с которым оно создано, ёмкость ожидающих узлов, равную удвоенному порогу, и порог по умолчанию, когда он не задан.</para>
        /// </summary>
        [Fact]
        public static void BalancingThresholdAndCapacityTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(10, balancingThreshold: 3);
            Assert.Equal(3, tree.BalancingThreshold);
            Assert.Equal(6, tree.PendingBalancingCapacity);
            Assert.Equal(PartiallyLockFreeSizeBalancedTreeMethods<uint>.DefaultBalancingThreshold, new PartiallyLockFreeSizeBalancedTree<uint>(10).BalancingThreshold);
        }

        /// <summary>
        /// <para>The recursive balancing method is compiled optimized right away, so its first run does not overflow a small stack with large unoptimized frames.</para>
        /// <para>Рекурсивный метод балансировки сразу компилируется с оптимизацией, поэтому его первый запуск не переполняет маленький стек большими неоптимизированными кадрами.</para>
        /// </summary>
        [Fact]
        public static void BalancingRecursionIsCompiledOptimizedTest()
        {
            // MaximumThresholdSortedAttachesFitIntoSmallStackTest overflows the stack in unoptimized tier 0 code, but only when
            // it runs before other tests have made the JIT optimize the balancing, so the flag that prevents this is checked directly.
            var maintainPaths = typeof(PartiallyLockFreeSizeBalancedTreeMethods<uint>).GetMethod("MaintainPaths", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(maintainPaths);
            Assert.True(maintainPaths.MethodImplementationFlags.HasFlag(MethodImplAttributes.AggressiveOptimization));
        }

        /// <summary>
        /// <para>Balancing the longest possible chain of pending nodes, formed by sorted attaches with the maximum threshold, fits into a thread stack of 1 MB.</para>
        /// <para>Балансировка самой длинной возможной цепочки ожидающих узлов, образованной отсортированными присоединениями с наибольшим порогом, помещается в стек потока размером 1 МБ.</para>
        /// </summary>
        [Fact]
        public static void MaximumThresholdSortedAttachesFitIntoSmallStackTest()
        {
            // Sorted attaches without balancing form a chain as long as the pending capacity, and the balancing recursion follows this chain.
            const int stackSize = 1024 * 1024;
            var threshold = PartiallyLockFreeSizeBalancedTreeMethods<uint>.MaximumBalancingThreshold;
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(threshold * 2 + 1, threshold);
            var n = tree.PendingBalancingCapacity;
            for (uint node = 1; node < threshold; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            using var paused = new ManualResetEventSlim();
            using var resume = new ManualResetEventSlim();
            tree.OnCompare = (first, _) =>
            {
                if (first == (uint)threshold && !resume.IsSet)
                {
                    paused.Set();
                    resume.Wait();
                }
            };
            // The attach that reaches the threshold (and so balances) is paused on a thread with a small stack.
            Exception? exception = null;
            var trigger = new Thread(() =>
            {
                try
                {
                    tree.Attach(ref tree.Root, (uint)threshold);
                }
                catch (InvalidOperationException e)
                {
                    // The tree reports broken invariants with this exception; any other one fails the test run.
                    exception = e;
                }
            }, stackSize) { IsBackground = true };
            trigger.Start();
            Assert.True(paused.Wait(_stressTimeout));
            // Meanwhile the rest of the pending capacity is attached, extending the chain.
            for (var node = (uint)threshold + 1; node <= n; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Equal(n, tree.PendingBalancingCount);
            Assert.Equal(n - 1, tree.GetHeight(tree.Root));
            resume.Set();
            Assert.True(trigger.Join(_stressTimeout));
            Assert.Null(exception);
            Assert.Equal(0, tree.PendingBalancingCount);
            Assert.Equal(n, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.True(tree.GetHeight(tree.Root) <= 20);
        }

        /// <summary>
        /// <para>Nodes that share keys are attached concurrently and found, and the tree stays size balanced while they are detached.</para>
        /// <para>Узлы с общими ключами присоединяются одновременно и находятся, а дерево остаётся сбалансированным по размеру, пока они отсоединяются.</para>
        /// </summary>
        [Fact]
        public static void DuplicateKeysTest()
        {
            const int n = 3000;
            // Four nodes share each key.
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(n + 1, balancingThreshold: 50, getKey: node => node / 4);
            var random = new System.Random(3);
            var nodes = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => random.Next()).ToArray();
            RunConcurrently(4, thread =>
            {
                for (var i = thread; i < n; i += 4)
                {
                    tree.Attach(ref tree.Root, nodes[i]);
                }
            });
            tree.Balance(ref tree.Root);
            Assert.Equal(n, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.All(nodes, node => Assert.True(tree.Contains(node, ref tree.Root)));
            // As in other trees of the library, a node can be detached only when no other node has the same key on its path.
            var detached = 0;
            foreach (var node in nodes)
            {
                try
                {
                    tree.Detach(ref tree.Root, node);
                    detached++;
                }
                catch (InvalidOperationException exception)
                {
                    Assert.Equal("Duplicate link found in the tree.", exception.Message);
                }
                Assert.Equal(n - detached, tree.Validate(tree.Root, requireSizeBalance: true));
            }
            Assert.True(detached > 0);
        }

        /// <summary>
        /// <para>A balancing waits for an attach that is in progress, and a search that starts meanwhile waits for the balancing.</para>
        /// <para>Балансировка ждёт выполняющегося присоединения, а поиск, начатый в это время, ждёт балансировки.</para>
        /// </summary>
        [Fact]
        public static void BalancingWaitsForAttachesAndBlocksNewOperationsTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold: 64);
            tree.Attach(ref tree.Root, 10u);
            using var paused = new ManualResetEventSlim();
            using var resume = new ManualResetEventSlim();
            tree.OnCompare = (first, _) =>
            {
                if (first == 20u)
                {
                    paused.Set();
                    resume.Wait();
                }
            };
            // The attach is paused inside the shared mode (while it searches for the place of the node).
            var attach = StartThread(() => tree.Attach(ref tree.Root, 20u));
            Assert.True(paused.Wait(_stressTimeout));
            // The balancing waits until the attach leaves the shared mode.
            var balance = StartThread(() => tree.Balance(ref tree.Root));
            Assert.False(balance.Join(200));
            // While the balancing is requested, new readers wait for it.
            var contains = false;
            var reader = StartThread(() => contains = tree.Contains(20u, ref tree.Root));
            Assert.False(reader.Join(200));
            resume.Set();
            Assert.True(attach.Join(_stressTimeout));
            Assert.True(balance.Join(_stressTimeout));
            Assert.True(reader.Join(_stressTimeout));
            // The reader has entered after the attach has finished.
            Assert.True(contains);
            Assert.Equal(0, tree.PendingBalancingCount);
            Assert.Equal(2, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        /// <summary>
        /// <para>When all pending slots are reserved by attaches in progress, the next attach waits until they finish and the tree is balanced.</para>
        /// <para>Когда все ячейки ожидающих узлов зарезервированы выполняющимися присоединениями, следующее присоединение ждёт, пока они завершатся и дерево будет сбалансировано.</para>
        /// </summary>
        [Fact]
        public static void AttachesWaitWhenPendingCapacityIsFullTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold: 1);
            tree.Attach(ref tree.Root, 10u);
            Assert.Equal(2, tree.PendingBalancingCapacity);
            using var paused = new CountdownEvent(2);
            using var resume = new ManualResetEventSlim();
            tree.OnCompare = (first, _) =>
            {
                if ((first == 20u || first == 30u) && !resume.IsSet)
                {
                    paused.Signal();
                    resume.Wait();
                }
            };
            // Both pending slots are reserved by the paused attaches.
            var first = StartThread(() => tree.Attach(ref tree.Root, 20u));
            var second = StartThread(() => tree.Attach(ref tree.Root, 30u));
            Assert.True(paused.Wait(_stressTimeout));
            Assert.Equal(2, tree.PendingBalancingCount);
            // So the next attach waits for the balancing.
            var third = StartThread(() => tree.Attach(ref tree.Root, 40u));
            Assert.False(third.Join(200));
            resume.Set();
            Assert.True(first.Join(_stressTimeout));
            Assert.True(second.Join(_stressTimeout));
            Assert.True(third.Join(_stressTimeout));
            tree.Balance(ref tree.Root);
            Assert.Equal(4, tree.Validate(tree.Root, requireSizeBalance: true));
        }

        private static Thread StartThread(Action action)
        {
            var thread = new Thread(() => action()) { IsBackground = true };
            thread.Start();
            return thread;
        }

        /// <summary>
        /// <para>Several threads attach 32-bit nodes in random order at once, in five rounds, and the resulting tree is valid and contains every node.</para>
        /// <para>Несколько потоков одновременно присоединяют 32-битные узлы в случайном порядке, в пять раундов, и полученное дерево корректно и содержит каждый узел.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(64)]
        [InlineData(4096)]
        public static void ConcurrentAttachStressTest(int balancingThreshold)
        {
            for (var round = 0; round < 5; round++)
            {
                ConcurrentAttachStress<uint>(balancingThreshold, perThread: 5000, seed: round);
            }
        }

        /// <summary>
        /// <para>Several threads attach 64-bit nodes in random order at once, and the resulting tree is valid and contains every node.</para>
        /// <para>Несколько потоков одновременно присоединяют 64-битные узлы в случайном порядке, и полученное дерево корректно и содержит каждый узел.</para>
        /// </summary>
        [Fact]
        public static void ConcurrentAttachStressUInt64Test() => ConcurrentAttachStress<ulong>(balancingThreshold: 64, perThread: 5000, seed: 42);

        /// <summary>
        /// <para>16-bit nodes are not lock-free and use the lock fallback, and several threads attach them at once correctly.</para>
        /// <para>16-битные узлы не являются неблокирующими и используют резервную блокировку, и несколько потоков одновременно присоединяют их правильно.</para>
        /// </summary>
        [Fact]
        public static void ConcurrentAttachStressUInt16FallbackTest()
        {
            // 16-bit elements have no hardware compare-and-swap in .NET 8, so the global lock fallback is used.
            Assert.False(new PartiallyLockFreeSizeBalancedTree<ushort>(1).IsLockFree);
            Assert.True(new PartiallyLockFreeSizeBalancedTree<uint>(1).IsLockFree);
            Assert.True(new PartiallyLockFreeSizeBalancedTree<ulong>(1).IsLockFree);
            ConcurrentAttachStress<ushort>(balancingThreshold: 16, perThread: 1000, seed: 7);
        }

        /// <summary>
        /// <para>Threads attach nodes while another thread detaches half of them and another searches for random nodes, in three rounds; every attached node that is never detached is found, and the tree stays valid.</para>
        /// <para>Потоки присоединяют узлы, пока другой поток отсоединяет половину из них, а ещё один ищет случайные узлы, в три раунда; каждый присоединённый узел, который никогда не отсоединяется, находится, и дерево остаётся корректным.</para>
        /// </summary>
        /// <param name="balancingThreshold">
        /// <para>The number of attaches that are performed without balancing before balancing is triggered.</para>
        /// <para>Число присоединений, которые выполняются без балансировки до её запуска.</para>
        /// </param>
        [Theory]
        [InlineData(1)]
        [InlineData(16)]
        [InlineData(256)]
        public static void ConcurrentAttachDetachAndContainsStressTest(int balancingThreshold)
        {
            for (var round = 0; round < 3; round++)
            {
                ConcurrentAttachDetachAndContainsStress(balancingThreshold, perThread: 4000, seed: round);
            }
        }

        private static void ConcurrentAttachStress<TElement>(int balancingThreshold, int perThread, int seed)
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var threads = _threads;
            var n = threads * perThread;
            var tree = new PartiallyLockFreeSizeBalancedTree<TElement>(n + 1, balancingThreshold);
            var random = new System.Random(seed);
            var nodes = Enumerable.Range(1, n).Select(i => TElement.CreateTruncating(i)).OrderBy(_ => random.Next()).ToArray();
            RunConcurrently(threads, thread =>
            {
                for (var i = thread * perThread; i < (thread + 1) * perThread; i++)
                {
                    tree.Attach(ref tree.Root, nodes[i]);
                }
            });
            Assert.Equal(n, tree.Validate(tree.Root, requireSizeBalance: false));
            tree.Balance(ref tree.Root);
            Assert.Equal(n, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.All(nodes, node => Assert.True(tree.Contains(node, ref tree.Root)));
        }

        private static void ConcurrentAttachDetachAndContainsStress(int balancingThreshold, int perThread, int seed)
        {
            var attachers = Math.Max(2, _threads - 2);
            var n = attachers * perThread;
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(n + 1, balancingThreshold);
            var random = new System.Random(seed);
            var nodes = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => random.Next()).ToArray();
            var attached = new int[n + 1];
            var detachQueue = new ConcurrentQueue<uint>();
            var attachersLeft = attachers;
            var detachedCount = 0;
            var checkedCount = 0;
            var readerStarted = 0;
            RunConcurrently(attachers + 2, thread =>
            {
                if (thread < attachers)
                {
                    for (var i = thread * perThread; i < (thread + 1) * perThread; i++)
                    {
                        var node = nodes[i];
                        tree.Attach(ref tree.Root, node);
                        Volatile.Write(ref attached[node], 1);
                        // Odd nodes are detached later by the detaching thread, even nodes stay in the tree forever.
                        if (node % 2 == 1)
                        {
                            detachQueue.Enqueue(node);
                        }
                    }
                    // On a machine with fewer cores than threads the attachers could finish before the reader is scheduled.
                    SpinWait.SpinUntil(() => Volatile.Read(ref readerStarted) == 1);
                    Interlocked.Decrement(ref attachersLeft);
                }
                else if (thread == attachers)
                {
                    while (Volatile.Read(ref attachersLeft) > 0 || !detachQueue.IsEmpty)
                    {
                        if (detachQueue.TryDequeue(out var node))
                        {
                            tree.Detach(ref tree.Root, node);
                            Volatile.Write(ref attached[node], 2);
                            detachedCount++;
                        }
                        else
                        {
                            Thread.Yield();
                        }
                    }
                }
                else
                {
                    var readerRandom = new System.Random(seed + 1000);
                    // No attacher finishes before this, so the first check starts while attaches can still be in flight.
                    Volatile.Write(ref readerStarted, 1);
                    do
                    {
                        var node = (uint)readerRandom.Next(1, n + 1);
                        var state = Volatile.Read(ref attached[node]);
                        var contains = tree.Contains(node, ref tree.Root);
                        // A node that finished attaching and is never detached must always be found.
                        if (state == 1 && node % 2 == 0 && !contains)
                        {
                            throw new InvalidOperationException($"Attached node {node} was not found by a concurrent reader.");
                        }
                        checkedCount++;
                    }
                    while (Volatile.Read(ref attachersLeft) > 0);
                }
            });
            var expectedCount = n - detachedCount;
            Assert.Equal(expectedCount, tree.Validate(tree.Root, requireSizeBalance: false));
            tree.Balance(ref tree.Root);
            Assert.Equal(expectedCount, tree.Validate(tree.Root, requireSizeBalance: true));
            for (uint node = 1; node <= n; node++)
            {
                Assert.Equal(Volatile.Read(ref attached[node]) == 1, tree.Contains(node, ref tree.Root));
            }
            Assert.True(detachedCount > 0);
            Assert.True(checkedCount > 0);
        }

        private static void RunConcurrently(int threadsCount, Action<int> action)
        {
            using var barrier = new Barrier(threadsCount);
            // Long running tasks get dedicated threads, so all of them can meet at the barrier. Task.WaitAll rethrows
            // the exceptions of the threads (in an AggregateException) once all of them have finished.
            var tasks = Enumerable.Range(0, threadsCount).Select(index => Task.Factory.StartNew(() =>
            {
                barrier.SignalAndWait();
                action(index);
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
            Assert.True(Task.WaitAll(tasks, _stressTimeout), "Stress test has timed out (possible deadlock or livelock).");
        }
    }
}
