using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using Platform.Collections.Methods.Tests;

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
    /// <para>Attaches N nodes to a tree and then detaches all of them, for each tree implementation.</para>
    /// <para>Присоединяет N узлов к дереву, а затем отсоединяет их все, для каждой реализации дерева.</para>
    /// </summary>
    [MemoryDiagnoser]
    public class TreeBenchmarks
    {
        private SizeBalancedTree<uint> _sizeBalancedTree = null!;
        private RecursionlessSizeBalancedTree<uint> _recursionlessSizeBalancedTree = null!;
        private SizedAndThreadedAVLBalancedTree<uint> _avlTree = null!;
        private uint[] _attachOrder = Array.Empty<uint>();
        private uint[] _detachOrder = Array.Empty<uint>();

        [Params(1000, 100000)]
        public int N { get; set; }

        [Params(Order.Ascending, Order.Descending, Order.Random)]
        public Order Order { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _sizeBalancedTree = new SizeBalancedTree<uint>(N + 1);
            _recursionlessSizeBalancedTree = new RecursionlessSizeBalancedTree<uint>(N + 1);
            _avlTree = new SizedAndThreadedAVLBalancedTree<uint>(N + 1);
            for (var i = 0; i < N; i++)
            {
                _sizeBalancedTree.Allocate();
                _recursionlessSizeBalancedTree.Allocate();
                _avlTree.Allocate();
            }
            var nodes = Enumerable.Range(1, N).Select(node => (uint)node).ToArray();
            var random = new System.Random(115);
            _attachOrder = Order switch
            {
                Order.Ascending => nodes,
                Order.Descending => Enumerable.Reverse(nodes).ToArray(),
                _ => nodes.OrderBy(_ => random.Next()).ToArray(),
            };
            _detachOrder = Order == Order.Random ? nodes.OrderBy(_ => random.Next()).ToArray() : _attachOrder;
        }

        [Benchmark(Baseline = true)]
        public uint SizeBalancedTree()
        {
            var tree = _sizeBalancedTree;
            foreach (var node in _attachOrder)
            {
                tree.Attach(ref tree.Root, node);
            }
            var count = tree.Count;
            foreach (var node in _detachOrder)
            {
                tree.Detach(ref tree.Root, node);
            }
            return count;
        }

        [Benchmark]
        public uint RecursionlessSizeBalancedTree()
        {
            var tree = _recursionlessSizeBalancedTree;
            foreach (var node in _attachOrder)
            {
                tree.Attach(ref tree.Root, node);
            }
            var count = tree.Count;
            foreach (var node in _detachOrder)
            {
                tree.Detach(ref tree.Root, node);
            }
            return count;
        }

        [Benchmark]
        public uint SizedAndThreadedAVLBalancedTree()
        {
            var tree = _avlTree;
            foreach (var node in _attachOrder)
            {
                tree.Attach(ref tree.Root, node);
            }
            var count = tree.Count;
            foreach (var node in _detachOrder)
            {
                tree.Detach(ref tree.Root, node);
            }
            return count;
        }
    }
}
