using System;
using System.Collections.Generic;
using System.Linq;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that every tree keeps a near-optimal height for workloads that used to degenerate size-balanced trees.</para>
    /// <para>Проверяет, что каждое дерево сохраняет близкую к оптимальной высоту на нагрузках, которые раньше вырождали деревья, сбалансированные по размеру.</para>
    /// </summary>
    public static class TreeBalanceTests
    {
        private const int N = 2048;

        /// <summary>
        /// <para>The names of the three tree implementations that the theories check.</para>
        /// <para>Названия трёх реализаций деревьев, которые проверяют теории.</para>
        /// </summary>
        /// <value>
        /// <para>One row with one tree name for each tree.</para>
        /// <para>По одной строке с одним названием дерева на каждое дерево.</para>
        /// </value>
        public static IEnumerable<object[]> Trees => new[] { new object[] { "SizeBalancedTree" }, new object[] { "RecursionlessSizeBalancedTree" }, new object[] { "SizedAndThreadedAVLBalancedTree" } };

        /// <summary>
        /// <para>Every tree name from <see cref="Trees"/> combined with every key order that the attach theory uses.</para>
        /// <para>Каждое название дерева из <see cref="Trees"/> в сочетании с каждым порядком ключей, который использует теория присоединения.</para>
        /// </summary>
        /// <value>
        /// <para>Rows of a tree name and a workload name.</para>
        /// <para>Строки из названия дерева и названия нагрузки.</para>
        /// </value>
        public static IEnumerable<object[]> TreesAndWorkloads =>
            from tree in Trees
            from workload in new[] { "Ascending", "Descending", "Random", "InterleavedHotAndCold", "InterleavedHotAndColdMirrored", "AlternatingEnds" }
            select new object[] { tree[0], workload };

        /// <summary>
        /// <para>After every attach of the workload the tree is not higher than <see cref="MaximumHeight(int)"/> allows, and a size balanced tree also keeps its sizes and properties.</para>
        /// <para>После каждого присоединения нагрузки дерево не выше, чем допускает <see cref="MaximumHeight(int)"/>, а дерево, сбалансированное по размеру, также сохраняет свои размеры и свойства.</para>
        /// </summary>
        /// <param name="treeName">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        /// <param name="workload">
        /// <para>The name of the key order: ascending, descending, random, keys from two ranges in turn in either direction, or keys from both ends of a range in turn.</para>
        /// <para>Название порядка ключей: возрастающий, убывающий, случайный, ключи из двух диапазонов по очереди в любом направлении или ключи с обоих концов диапазона по очереди.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(TreesAndWorkloads))]
        public static void AttachKeepsHeightNearOptimal(string treeName, string workload)
        {
            var tree = Create(treeName, (2 * N) + 2);
            foreach (var key in Keys(workload))
            {
                tree.Attach(key);
                AssertBalanced(tree, treeName);
            }
        }

        /// <summary>
        /// <para>Detaching all but 8 of the nodes from the small end, which moves all the weight to one side of the root, keeps the height within <see cref="MaximumHeight(int)"/> after every detach.</para>
        /// <para>Отсоединение всех узлов, кроме 8, начиная с меньшего конца, которое переносит весь вес на одну сторону от корня, сохраняет высоту в пределах <see cref="MaximumHeight(int)"/> после каждого отсоединения.</para>
        /// </summary>
        /// <param name="treeName">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Trees))]
        public static void DetachKeepsHeightNearOptimal(string treeName)
        {
            var tree = Create(treeName, N + 2);
            for (uint key = 1; key <= N; key++)
            {
                tree.Attach(key);
            }
            // Removing one whole side shifts all the weight to the other side of the root.
            for (uint key = 1; key <= N - 8; key++)
            {
                tree.Detach(key);
                AssertBalanced(tree, treeName);
            }
        }

        /// <summary>
        /// <para>Random attaches and detaches, mostly growing the tree in the first half and mostly shrinking it in the second half, keep the height within <see cref="MaximumHeight(int)"/> after every operation.</para>
        /// <para>Случайные присоединения и отсоединения, которые в первой половине в основном наращивают дерево, а во второй в основном уменьшают его, сохраняют высоту в пределах <see cref="MaximumHeight(int)"/> после каждой операции.</para>
        /// </summary>
        /// <param name="treeName">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Trees))]
        public static void RandomChurnKeepsHeightNearOptimal(string treeName)
        {
            var tree = Create(treeName, N + 2);
            var random = new System.Random(577);
            var present = new List<uint>();
            var absent = Enumerable.Range(1, N).Select(i => (uint)i).ToList();
            for (var step = 0; step < 8 * N; step++)
            {
                // Bias towards growth in the first half and towards shrinking in the second half.
                var grow = present.Count == 0 || (absent.Count > 0 && random.Next(4) < (step < 4 * N ? 3 : 1));
                var source = grow ? absent : present;
                var index = random.Next(source.Count);
                var key = source[index];
                source[index] = source[^1];
                source.RemoveAt(source.Count - 1);
                if (grow)
                {
                    tree.Attach(key);
                    present.Add(key);
                }
                else
                {
                    tree.Detach(key);
                    absent.Add(key);
                }
                AssertBalanced(tree, treeName);
            }
        }

        /// <summary>
        /// <para>The recursive and the recursionless size balanced trees build exactly the same links and sizes for the same random mix of attaches and detaches.</para>
        /// <para>Рекурсивное и нерекурсивное деревья, сбалансированные по размеру, строят в точности одинаковые ссылки и размеры при одном и том же случайном сочетании присоединений и отсоединений.</para>
        /// </summary>
        [Fact]
        public static void RecursiveAndRecursionlessTreesHaveTheSameShape()
        {
            var recursive = Create("SizeBalancedTree", N + 2);
            var recursionless = Create("RecursionlessSizeBalancedTree", N + 2);
            var random = new System.Random(592);
            var present = new HashSet<uint>();
            for (var step = 0; step < 8 * N; step++)
            {
                var key = (uint)random.Next(1, N + 1);
                if (present.Remove(key))
                {
                    recursive.Detach(key);
                    recursionless.Detach(key);
                }
                else
                {
                    present.Add(key);
                    recursive.Attach(key);
                    recursionless.Attach(key);
                }
                if (step % 64 == 0)
                {
                    Assert.Equal(recursive.Shape(), recursionless.Shape());
                }
            }
            Assert.Equal(recursive.Shape(), recursionless.Shape());
        }

        /// <summary>
        /// <para>Both size balanced trees combined with both operations: attach and detach.</para>
        /// <para>Оба дерева, сбалансированных по размеру, в сочетании с обеими операциями: присоединением и отсоединением.</para>
        /// </summary>
        /// <value>
        /// <para>Rows of a tree name and <see langword="true"/> for attach or <see langword="false"/> for detach.</para>
        /// <para>Строки из названия дерева и <see langword="true"/> для присоединения или <see langword="false"/> для отсоединения.</para>
        /// </value>
        public static IEnumerable<object[]> SizeBalancedTreesAndOperations =>
            from tree in new[] { "SizeBalancedTree", "RecursionlessSizeBalancedTree" }
            from attach in new[] { true, false }
            select new object[] { tree, attach };

        /// <summary>
        /// <para>A tree built by other code (here a path of right children, as older versions could build) is rebuilt by the first operation that finds a too long path.</para>
        /// <para>Дерево, построенное другим кодом (здесь путь из правых потомков, как могли строить старые версии), перестраивается первой операцией, нашедшей слишком длинный путь.</para>
        /// </summary>
        /// <param name="treeName">
        /// <para>"SizeBalancedTree" or "RecursionlessSizeBalancedTree".</para>
        /// <para>"SizeBalancedTree" или "RecursionlessSizeBalancedTree".</para>
        /// </param>
        /// <param name="attach">
        /// <para><see langword="true"/> to attach the next key to the path; <see langword="false"/> to detach its last node.</para>
        /// <para><see langword="true"/>, чтобы присоединить к пути следующий ключ; <see langword="false"/>, чтобы отсоединить его последний узел.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTreesAndOperations))]
        public static void TreesBuiltByOtherCodeAreRebuilt(string treeName, bool attach)
        {
            for (uint count = 1; count <= 200; count++)
            {
                var tree = treeName == "SizeBalancedTree"
                    ? new TestTree<ChainedSizeBalancedTree>(new ChainedSizeBalancedTree(count), t => ref t.Root)
                    : (ITestTree)new TestTree<ChainedRecursionlessSizeBalancedTree>(new ChainedRecursionlessSizeBalancedTree(count), t => ref t.Root);
                if (attach)
                {
                    tree.Attach(count + 1);
                }
                else
                {
                    tree.Detach(count);
                }
                var expected = attach ? count + 1 : count - 1;
                Assert.Equal((int)expected, tree.Count);
                AssertBalanced(tree, treeName);
                for (uint key = 1; key <= expected; key++)
                {
                    Assert.True(tree.Contains(key));
                }
            }
        }

        private sealed class ChainedSizeBalancedTree : InspectableSizeBalancedTree<uint>
        {
            public ChainedSizeBalancedTree(uint count) : base((int)count + 2) { Root = BuildChain(count, Allocate, SetLeft, SetRight, SetSize); }
        }

        private sealed class ChainedRecursionlessSizeBalancedTree : InspectableRecursionlessSizeBalancedTree<uint>
        {
            public ChainedRecursionlessSizeBalancedTree(uint count) : base((int)count + 2) { Root = BuildChain(count, Allocate, SetLeft, SetRight, SetSize); }
        }

        private static uint BuildChain(uint count, Func<uint> allocate, Action<uint, uint> setLeft, Action<uint, uint> setRight, Action<uint, uint> setSize)
        {
            for (uint node = 1; node <= count; node++)
            {
                Assert.Equal(node, allocate());
                setLeft(node, 0);
                setRight(node, node < count ? node + 1 : 0);
                setSize(node, count - node + 1);
            }
            return 1;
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
                    // The pattern of issue linksplatform/Data.Doublets#577: links that share one source
                    // ("hot" keys in one narrow range) are created alternately with unrelated links ("cold" keys).
                    for (uint i = 1; i <= N; i++)
                    {
                        yield return i;
                        yield return N + i;
                    }
                    break;
                case "InterleavedHotAndColdMirrored":
                    for (uint i = N; i >= 1; i--)
                    {
                        yield return N + i;
                        yield return i;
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

        private static void AssertBalanced(ITestTree tree, string treeName)
        {
            var count = tree.Count;
            var height = tree.Height;
            var limit = MaximumHeight(count);
            Assert.True(height <= limit, $"{treeName}: height {height} exceeds {limit} for {count} nodes.");
            // Sizes, order and, for the AVL tree, balances and threads (like g_tree_node_check of GLib).
            tree.Validate();
            if (treeName != "SizedAndThreadedAVLBalancedTree")
            {
                tree.AssertSizeBalanced();
            }
        }

        /// <summary>
        /// <para>The largest number of levels that an AVL tree or a size balanced tree with the specified number of nodes can have.</para>
        /// <para>Наибольшее число уровней, которое может иметь АВЛ-дерево или дерево, сбалансированное по размеру, с указанным числом узлов.</para>
        /// </summary>
        /// <remarks>
        /// <para>The sparsest tree of each kind with h levels has m(h) = m(h - 1) + m(h - 2) + 1 nodes, where m(1) = 1 and m(2) = 2,
        /// so both kinds are at most about 1.44 * log2(n) levels high.</para>
        /// <para>Самое разреженное дерево каждого вида с h уровнями имеет m(h) = m(h - 1) + m(h - 2) + 1 узлов, где m(1) = 1 и m(2) = 2,
        /// поэтому высота деревьев обоих видов не больше примерно 1.44 * log2(n) уровней.</para>
        /// </remarks>
        /// <param name="count">
        /// <para>The number of nodes in the tree.</para>
        /// <para>Число узлов в дереве.</para>
        /// </param>
        /// <returns>
        /// <para>The largest h for which m(h) does not exceed <paramref name="count"/>; zero for an empty tree.</para>
        /// <para>Наибольшее h, при котором m(h) не превышает <paramref name="count"/>; ноль для пустого дерева.</para>
        /// </returns>
        public static int MaximumHeight(int count)
        {
            var height = 0;
            long previous = 0, current = 1; // m(0) = 0, m(1) = 1
            while (current <= count)
            {
                height++;
                (previous, current) = (current, current + previous + 1);
            }
            return height;
        }

        private static ITestTree Create(string treeName, int capacity) => treeName switch
        {
            "SizeBalancedTree" => new TestTree<InspectableSizeBalancedTree<uint>>(new InspectableSizeBalancedTree<uint>(capacity), t => ref t.Root),
            "RecursionlessSizeBalancedTree" => new TestTree<InspectableRecursionlessSizeBalancedTree<uint>>(new InspectableRecursionlessSizeBalancedTree<uint>(capacity), t => ref t.Root),
            "SizedAndThreadedAVLBalancedTree" => new TestTree<InspectableSizedAndThreadedAVLBalancedTree<uint>>(new InspectableSizedAndThreadedAVLBalancedTree<uint>(capacity), t => ref t.Root),
            _ => throw new ArgumentOutOfRangeException(nameof(treeName)),
        };

        private interface ITestTree
        {
            int Count { get; }

            int Height { get; }

            void Attach(uint key);

            void Detach(uint key);

            void AssertSizeBalanced();

            void Validate();

            bool Contains(uint key);

            /// <summary>
            /// <para>The root followed by the left child, the right child and the size of every node.</para>
            /// <para>Корень, за которым следуют левый потомок, правый потомок и размер каждого узла.</para>
            /// </summary>
            string Shape();
        }

        private delegate ref uint RootReference<TTree>(TTree tree);

        private sealed class TestTree<TTree> : ITestTree where TTree : SizedBinaryTreeMethodsBase<uint>, IInspectableTree<uint>
        {
            private readonly TTree _tree;
            private readonly RootReference<TTree> _root;

            public TestTree(TTree tree, RootReference<TTree> root) => (_tree, _root) = (tree, root);

            public int Count => (int)_tree.SizeOf(_root(_tree));

            public int Height => HeightOf(_root(_tree));

            public void Attach(uint key) => _tree.Attach(ref _root(_tree), key);

            public void Detach(uint key) => _tree.Detach(ref _root(_tree), key);

            public void AssertSizeBalanced() => AssertSizeBalanced(_root(_tree));

            public bool Contains(uint key) => _tree.Contains(key, _root(_tree));

            public void Validate() => _tree.ValidateTree(_root(_tree));

            public string Shape()
            {
                var root = _root(_tree);
                var shape = new System.Text.StringBuilder().Append(root).Append(';');
                for (uint node = 1; node <= N; node++)
                {
                    shape.Append(_tree.LeftOf(node)).Append(',').Append(_tree.RightOf(node)).Append(',').Append(_tree.SizeOf(node)).Append(';');
                }
                return shape.ToString();
            }

            private int HeightOf(uint node)
            {
                // Iterative breadth-first walk, so that a degenerate tree cannot overflow the stack.
                var height = 0;
                var level = new List<uint>();
                if (node != 0)
                {
                    level.Add(node);
                }
                while (level.Count > 0)
                {
                    height++;
                    var next = new List<uint>();
                    foreach (var current in level)
                    {
                        var left = _tree.LeftOf(current);
                        var right = _tree.RightOf(current);
                        if (left != 0)
                        {
                            next.Add(left);
                        }
                        if (right != 0)
                        {
                            next.Add(right);
                        }
                    }
                    level = next;
                }
                return height;
            }

            private void AssertSizeBalanced(uint root)
            {
                var stack = new Stack<uint>();
                if (root != 0)
                {
                    stack.Push(root);
                }
                while (stack.Count > 0)
                {
                    var node = stack.Pop();
                    var left = _tree.LeftOf(node);
                    var right = _tree.RightOf(node);
                    Assert.Equal(_tree.SizeOf(left) + _tree.SizeOf(right) + 1, _tree.SizeOf(node));
                    // Size balanced tree properties (Chen, 2006): each subtree is at least as large as both subtrees of its sibling.
                    Assert.True(_tree.SizeOf(left) >= _tree.SizeOf(_tree.LeftOf(right)) && _tree.SizeOf(left) >= _tree.SizeOf(_tree.RightOf(right)), $"Node {node} breaks the size balanced tree property on its left side.");
                    Assert.True(_tree.SizeOf(right) >= _tree.SizeOf(_tree.LeftOf(left)) && _tree.SizeOf(right) >= _tree.SizeOf(_tree.RightOf(left)), $"Node {node} breaks the size balanced tree property on its right side.");
                    if (left != 0)
                    {
                        stack.Push(left);
                    }
                    if (right != 0)
                    {
                        stack.Push(right);
                    }
                }
            }
        }
    }
}
