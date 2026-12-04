using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Numerics;
using System.Threading;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    public static class PartiallyLockFreeSizeBalancedTreeTests
    {
        private const int _n = 500;
        private static readonly TimeSpan _stressTimeout = TimeSpan.FromMinutes(2);
        private static readonly int _threads = Math.Clamp(Environment.ProcessorCount, 4, 8);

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

        [Fact]
        public static void AttachOfAlreadyAttachedNodeDoesNotChangeTreeTest()
        {
            var tree = new PartiallyLockFreeSizeBalancedTree<uint>(100, balancingThreshold: 1000);
            for (uint node = 1; node <= 50; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            // Attach of a node that is already in the tree (in the middle of the unbalanced chain) must not clear its links or corrupt sizes.
            Assert.Throws<InvalidOperationException>(() => tree.Attach(ref tree.Root, 25u));
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: false));
            tree.Balance(ref tree.Root);
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: true));
            Assert.Throws<InvalidOperationException>(() => tree.Attach(ref tree.Root, 25u));
            Assert.Equal(50, tree.Validate(tree.Root, requireSizeBalance: true));
        }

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

        [Fact]
        public static void ConcurrentAttachStressUInt64Test() => ConcurrentAttachStress<ulong>(balancingThreshold: 64, perThread: 5000, seed: 42);

        [Fact]
        public static void ConcurrentAttachStressUInt16FallbackTest()
        {
            // 16-bit elements have no hardware compare-and-swap in .NET 8, so the global lock fallback is used.
            Assert.False(new PartiallyLockFreeSizeBalancedTree<ushort>(1).IsLockFree);
            Assert.True(new PartiallyLockFreeSizeBalancedTree<uint>(1).IsLockFree);
            Assert.True(new PartiallyLockFreeSizeBalancedTree<ulong>(1).IsLockFree);
            ConcurrentAttachStress<ushort>(balancingThreshold: 16, perThread: 1000, seed: 7);
        }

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
                    while (Volatile.Read(ref attachersLeft) > 0)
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
            var exceptions = new ConcurrentQueue<Exception>();
            using var barrier = new Barrier(threadsCount);
            var threads = Enumerable.Range(0, threadsCount).Select(index => new Thread(() =>
            {
                try
                {
                    barrier.SignalAndWait();
                    action(index);
                }
                catch (Exception exception)
                {
                    exceptions.Enqueue(exception);
                }
            }) { IsBackground = true }).ToArray();
            foreach (var thread in threads)
            {
                thread.Start();
            }
            var deadline = DateTime.UtcNow + _stressTimeout;
            foreach (var thread in threads)
            {
                var remaining = deadline - DateTime.UtcNow;
                Assert.True(thread.Join(remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero), "Stress test has timed out (possible deadlock or livelock).");
            }
            if (!exceptions.IsEmpty)
            {
                throw new AggregateException(exceptions);
            }
        }
    }
}
