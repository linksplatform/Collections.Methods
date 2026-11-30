using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that size balanced trees rotate only when the size balanced tree properties require it and that both implementations make the same rotations.</para>
    /// <para>Проверяет, что деревья, сбалансированные по размеру, делают повороты только тогда, когда этого требуют свойства дерева, и что обе реализации делают одинаковые повороты.</para>
    /// </summary>
    public class SizeBalancedTreeRotationTests
    {
        private const int N = 2048;
        private readonly ITestOutputHelper _output;

        public SizeBalancedTreeRotationTests(ITestOutputHelper output) => _output = output;

        public static IEnumerable<object[]> Workloads => new[] { "Ascending", "Descending", "Random", "InterleavedHotAndCold", "AlternatingEnds" }.Select(w => new object[] { w });

        [Fact]
        public void AttachCounterRemainsAvailableToDerivedTrees()
        {
            var tree = new TreeWithAttachCounter();
            Assert.Equal(0, tree.AttachCount);

            tree.Attach(ref tree.Root, 1);
            Assert.Equal(1, tree.AttachCount);

            tree.Attach(ref tree.Root, 2);
            Assert.Equal(0, tree.AttachCount);

            tree.Attach(ref tree.Root, 3);
            Assert.Equal(1, tree.AttachCount);
        }

        private sealed class TreeWithAttachCounter : SizeBalancedTree<uint>
        {
            public TreeWithAttachCounter() : base(4) { }

            public int AttachCount => attachCount;
        }

        /// <summary>
        /// <para>An attach rotates if and only if the plain binary search tree insertion would break a size balanced tree property.</para>
        /// <para>Присоединение делает поворот тогда и только тогда, когда простая вставка в двоичное дерево поиска нарушила бы свойство дерева, сбалансированного по размеру.</para>
        /// </summary>
        [Theory]
        [MemberData(nameof(Workloads))]
        public void AttachRotatesOnlyWhenThePropertiesRequireIt(string workload)
        {
            var recursive = new InspectableSizeBalancedTree<uint>(2 * N + 2) { RotationLog = new List<string>() };
            var recursionless = new InspectableRecursionlessSizeBalancedTree<uint>(2 * N + 2) { RotationLog = new List<string>() };
            var attachesWithRotations = 0;
            var keys = Keys(workload).ToList();
            foreach (var key in keys)
            {
                var needsRotations = InsertionBreaksSizeBalance(recursive, recursive.Root, key);
                recursive.RotationLog.Clear();
                recursionless.RotationLog.Clear();
                recursive.Attach(ref recursive.Root, key);
                recursionless.Attach(ref recursionless.Root, key);
                Assert.Equal(needsRotations, recursive.RotationLog.Count > 0);
                Assert.Equal(recursive.RotationLog, recursionless.RotationLog);
                attachesWithRotations += needsRotations ? 1 : 0;
            }
            Assert.Equal(Shape(recursive, recursive.Root, keys.Count), Shape(recursionless, recursionless.Root, keys.Count));
            _output.WriteLine($"{workload}: {attachesWithRotations} of {keys.Count} attaches rotated, {recursive.Rotations} rotations in total.");
        }

        /// <summary>
        /// <para>Inserting the keys of a complete tree level by level never breaks the properties, so no rotations happen and the tree stays complete.</para>
        /// <para>Вставка ключей полного дерева по уровням никогда не нарушает свойств, поэтому поворотов нет и дерево остаётся полным.</para>
        /// </summary>
        [Fact]
        public void LevelOrderAttachOfACompleteTreeMakesNoRotations()
        {
            const uint count = 1023;
            var recursive = new InspectableSizeBalancedTree<uint>((int)count + 2);
            var recursionless = new InspectableRecursionlessSizeBalancedTree<uint>((int)count + 2);
            var level = new List<(uint Low, uint High)> { (1, count) };
            while (level.Count > 0)
            {
                var next = new List<(uint Low, uint High)>();
                foreach (var (low, high) in level)
                {
                    var middle = (low + high) / 2;
                    recursive.Attach(ref recursive.Root, middle);
                    recursionless.Attach(ref recursionless.Root, middle);
                    if (low < middle)
                    {
                        next.Add((low, middle - 1));
                    }
                    if (middle < high)
                    {
                        next.Add((middle + 1, high));
                    }
                }
                level = next;
            }
            Assert.Equal(0, recursive.Rotations);
            Assert.Equal(0, recursionless.Rotations);
            Assert.Equal(10, Height(recursive, recursive.Root));
            Assert.Equal(Shape(recursive, recursive.Root, (int)count), Shape(recursionless, recursionless.Root, (int)count));
        }

        /// <summary>
        /// <para>Both implementations make exactly the same rotations in any mix of attaches and detaches.</para>
        /// <para>Обе реализации делают в точности одинаковые повороты при любом сочетании присоединений и отсоединений.</para>
        /// </summary>
        [Fact]
        public void RecursiveAndRecursionlessTreesMakeTheSameRotations()
        {
            var recursive = new InspectableSizeBalancedTree<uint>(N + 2) { RotationLog = new List<string>() };
            var recursionless = new InspectableRecursionlessSizeBalancedTree<uint>(N + 2) { RotationLog = new List<string>() };
            var random = new System.Random(116);
            var present = new HashSet<uint>();
            for (var step = 0; step < 16 * N; step++)
            {
                var key = (uint)random.Next(1, N + 1);
                if (present.Remove(key))
                {
                    recursive.Detach(ref recursive.Root, key);
                    recursionless.Detach(ref recursionless.Root, key);
                }
                else
                {
                    present.Add(key);
                    recursive.Attach(ref recursive.Root, key);
                    recursionless.Attach(ref recursionless.Root, key);
                }
                Assert.Equal(recursive.RotationLog.Count, recursionless.RotationLog.Count);
            }
            Assert.Equal(recursive.RotationLog, recursionless.RotationLog);
            Assert.True(recursive.Rotations > 0);
        }

        /// <summary>
        /// <para>Size balanced trees make O(1) rotations per attach on average (Chen, 2007), so the total stays linear even for sorted input.</para>
        /// <para>Деревья, сбалансированные по размеру, делают в среднем O(1) поворотов на присоединение (Чэнь, 2007), поэтому общее число остаётся линейным даже для упорядоченного ввода.</para>
        /// </summary>
        [Theory]
        [MemberData(nameof(Workloads))]
        public void RotationsPerAttachAreConstantOnAverage(string workload)
        {
            var tree = new InspectableRecursionlessSizeBalancedTree<uint>(2 * N + 2);
            var count = 0;
            foreach (var key in Keys(workload))
            {
                tree.Attach(ref tree.Root, key);
                count++;
            }
            _output.WriteLine($"{workload}: {tree.Rotations} rotations for {count} attaches.");
            Assert.True(tree.Rotations <= 2 * count, $"{tree.Rotations} rotations for {count} attaches.");
        }

        /// <summary>
        /// <para>The recursionless attach uses the direction of the attach to skip the checks that cannot fail, so it reads fewer sizes than Chen's Maintain.</para>
        /// <para>Нерекурсивное присоединение использует направление присоединения, чтобы пропускать проверки, которые не могут не пройти, поэтому читает меньше размеров, чем Maintain Чэня.</para>
        /// </summary>
        [Theory]
        [MemberData(nameof(Workloads))]
        public void RecursionlessAttachReadsFewerSizes(string workload)
        {
            var recursive = new InspectableSizeBalancedTree<uint>(2 * N + 2);
            var recursionless = new InspectableRecursionlessSizeBalancedTree<uint>(2 * N + 2);
            foreach (var key in Keys(workload))
            {
                recursive.Attach(ref recursive.Root, key);
                recursionless.Attach(ref recursionless.Root, key);
            }
            _output.WriteLine($"{workload}: recursive {recursive.SizeReads}, recursionless {recursionless.SizeReads} size reads.");
            Assert.True(recursionless.SizeReads < recursive.SizeReads, $"recursive {recursive.SizeReads}, recursionless {recursionless.SizeReads}");
        }

        /// <summary>
        /// <para>Every order of attaches and detaches of up to 8 nodes keeps the properties and gives the same tree in both implementations.</para>
        /// <para>Любой порядок присоединений и отсоединений до 8 узлов сохраняет свойства и даёт одинаковое дерево в обеих реализациях.</para>
        /// </summary>
        /// <summary>
        /// <para>The trees do not pay for being inspected: rotations are direct calls, and the test trees count them in the node accessors instead.</para>
        /// <para>Деревья не платят за возможность их проверки: повороты вызываются напрямую, а тестовые деревья считают их в методах доступа к узлам.</para>
        /// </summary>
        [Fact]
        public void RotationsAreNotVirtual()
        {
            foreach (var name in new[] { "LeftRotate", "RightRotate" })
            {
                var rotation = typeof(Platform.Collections.Methods.Trees.SizedBinaryTreeMethodsBase<uint>).GetMethod(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, new[] { typeof(uint) });
                Assert.NotNull(rotation);
                Assert.False(rotation!.IsVirtual, name);
            }
        }

        [Fact]
        public void EveryOrderOfUpToEightNodesKeepsTheProperties()
        {
            for (var count = 1; count <= 8; count++)
            {
                foreach (var order in Permutations(count))
                {
                    var recursive = new InspectableSizeBalancedTree<uint>(count + 2) { RotationLog = new List<string>() };
                    var recursionless = new InspectableRecursionlessSizeBalancedTree<uint>(count + 2) { RotationLog = new List<string>() };
                    var avl = new InspectableSizedAndThreadedAVLBalancedTree<uint>(count + 2);
                    for (var i = 0; i < count; i++)
                    {
                        var needsRotations = InsertionBreaksSizeBalance(recursive, recursive.Root, order[i]);
                        var rotations = recursive.Rotations;
                        recursive.Attach(ref recursive.Root, order[i]);
                        recursionless.Attach(ref recursionless.Root, order[i]);
                        avl.Attach(ref avl.Root, order[i]);
                        Assert.Equal(needsRotations, recursive.Rotations > rotations);
                        AssertValid(recursive, recursive.Root, i + 1);
                        AssertValid(avl, avl.Root, i + 1, sizeBalanced: false);
                        Assert.Equal(Shape(recursive, recursive.Root, count), Shape(recursionless, recursionless.Root, count));
                    }
                    // Detach in the same order, so that every order of detaches is also checked.
                    for (var i = 0; i < count; i++)
                    {
                        recursive.Detach(ref recursive.Root, order[i]);
                        recursionless.Detach(ref recursionless.Root, order[i]);
                        avl.Detach(ref avl.Root, order[i]);
                        AssertValid(recursive, recursive.Root, count - i - 1);
                        AssertValid(avl, avl.Root, count - i - 1, sizeBalanced: false);
                        Assert.Equal(Shape(recursive, recursive.Root, count), Shape(recursionless, recursionless.Root, count));
                    }
                    Assert.Equal(recursive.RotationLog, recursionless.RotationLog);
                }
            }
        }

        /// <summary>
        /// <para>Whether inserting the key with a plain binary search tree insertion would break a size balanced tree property.</para>
        /// <para>Нарушила бы вставка ключа простой вставкой в двоичное дерево поиска свойство дерева, сбалансированного по размеру.</para>
        /// </summary>
        /// <remarks>
        /// Only the sizes of the nodes on the path grow, so only the checks of a grandparent g against its child p on the path
        /// and the sibling of p can fail: the sibling must stay at least as large as the grown child c of p.
        /// </remarks>
        private static bool InsertionBreaksSizeBalance<TTree>(TTree tree, uint root, uint key) where TTree : IInspectableTree<uint>
        {
            var path = new List<uint>();
            for (var node = root; node != 0; node = key < node ? tree.LeftOf(node) : tree.RightOf(node))
            {
                path.Add(node);
            }
            path.Add(0); // The new node.
            for (var i = 2; i < path.Count; i++)
            {
                var grandparent = path[i - 2];
                var parent = path[i - 1];
                var sibling = tree.LeftOf(grandparent) == parent ? tree.RightOf(grandparent) : tree.LeftOf(grandparent);
                var grownChildSize = tree.SizeOf(path[i]) + 1;
                if (tree.SizeOf(sibling) < grownChildSize)
                {
                    return true;
                }
            }
            return false;
        }

        internal static void AssertValid<TTree>(TTree tree, uint root, int count, bool sizeBalanced = true) where TTree : IInspectableTree<uint>
        {
            Assert.Equal((uint)count, tree.SizeOf(root));
            Assert.True(Height(tree, root) <= TreeBalanceTests.MaximumHeight(count));
            var keys = new List<uint>();
            Walk(root);
            Assert.Equal(keys.OrderBy(k => k), keys);
            void Walk(uint node)
            {
                if (node == 0)
                {
                    return;
                }
                var left = tree.LeftOf(node);
                var right = tree.RightOf(node);
                Assert.Equal(tree.SizeOf(left) + tree.SizeOf(right) + 1, tree.SizeOf(node));
                if (sizeBalanced)
                {
                    Assert.True(tree.SizeOf(left) >= Math.Max(tree.SizeOf(tree.LeftOf(right)), tree.SizeOf(tree.RightOf(right))));
                    Assert.True(tree.SizeOf(right) >= Math.Max(tree.SizeOf(tree.LeftOf(left)), tree.SizeOf(tree.RightOf(left))));
                }
                Walk(left);
                keys.Add(node);
                Walk(right);
            }
        }

        internal static int Height<TTree>(TTree tree, uint node) where TTree : IInspectableTree<uint> => node == 0 ? 0 : 1 + Math.Max(Height(tree, tree.LeftOf(node)), Height(tree, tree.RightOf(node)));

        internal static string Shape<TTree>(TTree tree, uint root, int count) where TTree : IInspectableTree<uint>
        {
            var shape = new System.Text.StringBuilder().Append(root).Append(';');
            for (uint node = 1; node <= count; node++)
            {
                shape.Append(tree.LeftOf(node)).Append(',').Append(tree.RightOf(node)).Append(',').Append(tree.SizeOf(node)).Append(';');
            }
            return shape.ToString();
        }

        internal static IEnumerable<uint[]> Permutations(int count)
        {
            var order = Enumerable.Range(1, count).Select(i => (uint)i).ToArray();
            while (true)
            {
                yield return (uint[])order.Clone();
                // Next permutation in lexicographic order.
                var i = count - 2;
                while (i >= 0 && order[i] > order[i + 1])
                {
                    i--;
                }
                if (i < 0)
                {
                    yield break;
                }
                var j = count - 1;
                while (order[j] < order[i])
                {
                    j--;
                }
                (order[i], order[j]) = (order[j], order[i]);
                Array.Reverse(order, i + 1, count - i - 1);
            }
        }

        private static IEnumerable<uint> Keys(string workload)
        {
            switch (workload)
            {
                case "Ascending":
                    for (uint i = 1; i <= N; i++)
                    {
                        yield return i;
                    }
                    break;
                case "Descending":
                    for (uint i = N; i >= 1; i--)
                    {
                        yield return i;
                    }
                    break;
                case "Random":
                    var random = new System.Random(577);
                    foreach (var key in Enumerable.Range(1, N).OrderBy(_ => random.Next()))
                    {
                        yield return (uint)key;
                    }
                    break;
                case "InterleavedHotAndCold":
                    for (uint i = 1; i <= N; i++)
                    {
                        yield return i;
                        yield return N + i;
                    }
                    break;
                case "AlternatingEnds":
                    for (uint i = 1; i <= N; i++)
                    {
                        yield return i;
                        yield return (2 * N) + 1 - i;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(workload));
            }
        }
    }
}
