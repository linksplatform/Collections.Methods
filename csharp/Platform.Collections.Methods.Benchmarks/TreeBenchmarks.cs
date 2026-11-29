using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using Platform.Collections.Methods.Tests;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>The order in which the nodes are attached to and detached from a tree.</para>
    /// <para>Порядок, в котором узлы присоединяются к дереву и отсоединяются от него.</para>
    /// </summary>
    public enum Order
    {
        Ascending,
        Descending,
        Random,
    }

    /// <summary>
    /// <para>The common setup of the tree benchmarks: one tree of each implementation with N allocated nodes and the orders of the nodes.</para>
    /// <para>Общая подготовка тестов производительности деревьев: по одному дереву каждой реализации с N выделенными узлами и порядки узлов.</para>
    /// </summary>
    public abstract class TreeBenchmarksBase
    {
        protected SizeBalancedTree<uint> SizeBalanced { get; private set; } = null!;
        protected RecursionlessSizeBalancedTree<uint> RecursionlessSizeBalanced { get; private set; } = null!;
        protected SizedAndThreadedAVLBalancedTree<uint> Avl { get; private set; } = null!;
        protected uint[] AttachOrder { get; private set; } = Array.Empty<uint>();
        protected uint[] DetachOrder { get; private set; } = Array.Empty<uint>();

        [Params(1000, 100000)]
        public int N { get; set; }

        [Params(Order.Ascending, Order.Descending, Order.Random)]
        public Order Order { get; set; }

        protected void CreateTrees()
        {
            SizeBalanced = new SizeBalancedTree<uint>(N + 1);
            RecursionlessSizeBalanced = new RecursionlessSizeBalancedTree<uint>(N + 1);
            Avl = new SizedAndThreadedAVLBalancedTree<uint>(N + 1);
            for (var i = 0; i < N; i++)
            {
                SizeBalanced.Allocate();
                RecursionlessSizeBalanced.Allocate();
                Avl.Allocate();
            }
            var nodes = Enumerable.Range(1, N).Select(node => (uint)node).ToArray();
            var random = new System.Random(115);
            AttachOrder = Order switch
            {
                Order.Ascending => nodes,
                Order.Descending => Enumerable.Reverse(nodes).ToArray(),
                _ => nodes.OrderBy(_ => random.Next()).ToArray(),
            };
            DetachOrder = Order == Order.Random ? nodes.OrderBy(_ => random.Next()).ToArray() : AttachOrder;
        }

        // Both return the new root, so the callers decide where the root is kept.
        protected static uint AttachAll(SizedBinaryTreeMethodsBase<uint> tree, uint root, uint[] nodes)
        {
            foreach (var node in nodes)
            {
                tree.Attach(ref root, node);
            }
            return root;
        }

        protected static uint DetachAll(SizedBinaryTreeMethodsBase<uint> tree, uint root, uint[] nodes)
        {
            foreach (var node in nodes)
            {
                tree.Detach(ref root, node);
            }
            return root;
        }
    }

    /// <summary>
    /// <para>Attaches N nodes to a tree and then detaches all of them, for each tree implementation.</para>
    /// <para>Присоединяет N узлов к дереву, а затем отсоединяет их все, для каждой реализации дерева.</para>
    /// </summary>
    [MemoryDiagnoser]
    public class TreeBenchmarks : TreeBenchmarksBase
    {
        [GlobalSetup]
        public void Setup() => CreateTrees();

        [Benchmark(Baseline = true)]
        public uint SizeBalancedTree() => AttachAndDetach(SizeBalanced);

        [Benchmark]
        public uint RecursionlessSizeBalancedTree() => AttachAndDetach(RecursionlessSizeBalanced);

        [Benchmark]
        public uint SizedAndThreadedAVLBalancedTree() => AttachAndDetach(Avl);

        // Every iteration starts and ends with an empty tree, so the root stays local.
        private uint AttachAndDetach(SizedBinaryTreeMethodsBase<uint> tree)
        {
            var fullRoot = AttachAll(tree, 0, AttachOrder);
            DetachAll(tree, fullRoot, DetachOrder);
            return fullRoot;
        }
    }

    /// <summary>
    /// <para>Looks every one of the N nodes of a tree up, for each tree implementation; the tree is built in the given order.</para>
    /// <para>Ищет каждый из N узлов дерева, для каждой реализации дерева; дерево построено в заданном порядке.</para>
    /// </summary>
    [MemoryDiagnoser]
    public class TreeSearchBenchmarks : TreeBenchmarksBase
    {
        [GlobalSetup]
        public void Setup()
        {
            CreateTrees();
            SizeBalanced.Root = AttachAll(SizeBalanced, SizeBalanced.Root, AttachOrder);
            RecursionlessSizeBalanced.Root = AttachAll(RecursionlessSizeBalanced, RecursionlessSizeBalanced.Root, AttachOrder);
            Avl.Root = AttachAll(Avl, Avl.Root, AttachOrder);
        }

        [Benchmark(Baseline = true)]
        public int SizeBalancedTree() => ContainsAll(SizeBalanced, SizeBalanced.Root);

        [Benchmark]
        public int RecursionlessSizeBalancedTree() => ContainsAll(RecursionlessSizeBalanced, RecursionlessSizeBalanced.Root);

        [Benchmark]
        public int SizedAndThreadedAVLBalancedTree() => ContainsAll(Avl, Avl.Root);

        private int ContainsAll(SizedBinaryTreeMethodsBase<uint> tree, uint root)
        {
            // Counts without LINQ, so the measured time is the search alone.
            var found = 0;
            foreach (var node in DetachOrder)
            {
                found += tree.Contains(node, root) ? 1 : 0;
            }
            return found;
        }
    }
}
