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

        protected static void AttachAll(SizedBinaryTreeMethodsBase<uint> tree, ref uint root, uint[] nodes)
        {
            foreach (var node in nodes)
            {
                tree.Attach(ref root, node);
            }
        }

        protected static void DetachAll(SizedBinaryTreeMethodsBase<uint> tree, ref uint root, uint[] nodes)
        {
            foreach (var node in nodes)
            {
                tree.Detach(ref root, node);
            }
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
        public uint SizeBalancedTree() => AttachAndDetach(SizeBalanced, ref SizeBalanced.Root);

        [Benchmark]
        public uint RecursionlessSizeBalancedTree() => AttachAndDetach(RecursionlessSizeBalanced, ref RecursionlessSizeBalanced.Root);

        [Benchmark]
        public uint SizedAndThreadedAVLBalancedTree() => AttachAndDetach(Avl, ref Avl.Root);

        private uint AttachAndDetach(SizedBinaryTreeMethodsBase<uint> tree, ref uint root)
        {
            AttachAll(tree, ref root, AttachOrder);
            var fullRoot = root;
            DetachAll(tree, ref root, DetachOrder);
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
            AttachAll(SizeBalanced, ref SizeBalanced.Root, AttachOrder);
            AttachAll(RecursionlessSizeBalanced, ref RecursionlessSizeBalanced.Root, AttachOrder);
            AttachAll(Avl, ref Avl.Root, AttachOrder);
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
