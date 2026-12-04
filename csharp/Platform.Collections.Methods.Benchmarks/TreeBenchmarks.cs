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
        /// <summary>
        /// <para>The nodes go from the smallest key to the largest one.</para>
        /// <para>Узлы идут от наименьшего ключа к наибольшему.</para>
        /// </summary>
        Ascending,
        /// <summary>
        /// <para>The nodes go from the largest key to the smallest one.</para>
        /// <para>Узлы идут от наибольшего ключа к наименьшему.</para>
        /// </summary>
        Descending,
        /// <summary>
        /// <para>The nodes go in a repeatable random order, and the detach order differs from the attach order.</para>
        /// <para>Узлы идут в воспроизводимом случайном порядке, причём порядок отсоединения отличается от порядка присоединения.</para>
        /// </summary>
        Random,
    }

    /// <summary>
    /// <para>The common setup of the tree benchmarks: one tree of each implementation with N allocated nodes and the orders of the nodes.</para>
    /// <para>Общая подготовка тестов производительности деревьев: по одному дереву каждой реализации с N выделенными узлами и порядки узлов.</para>
    /// </summary>
    public abstract class TreeBenchmarksBase
    {
        /// <summary>
        /// <para>The size balanced tree that <see cref="CreateTrees"/> creates.</para>
        /// <para>Дерево, сбалансированное по размеру, которое создаёт <see cref="CreateTrees"/>.</para>
        /// </summary>
        /// <value>
        /// <para>The tree with <see cref="N"/> allocated nodes.</para>
        /// <para>Дерево с <see cref="N"/> выделенными узлами.</para>
        /// </value>
        protected SizeBalancedTree<uint> SizeBalanced { get; private set; } = null!;
        /// <summary>
        /// <para>The recursionless size balanced tree that <see cref="CreateTrees"/> creates.</para>
        /// <para>Безрекурсивное дерево, сбалансированное по размеру, которое создаёт <see cref="CreateTrees"/>.</para>
        /// </summary>
        /// <value>
        /// <para>The tree with <see cref="N"/> allocated nodes.</para>
        /// <para>Дерево с <see cref="N"/> выделенными узлами.</para>
        /// </value>
        protected RecursionlessSizeBalancedTree<uint> RecursionlessSizeBalanced { get; private set; } = null!;
        /// <summary>
        /// <para>The sized and threaded AVL tree that <see cref="CreateTrees"/> creates.</para>
        /// <para>Прошитое АВЛ-дерево с размерами, которое создаёт <see cref="CreateTrees"/>.</para>
        /// </summary>
        /// <value>
        /// <para>The tree with <see cref="N"/> allocated nodes.</para>
        /// <para>Дерево с <see cref="N"/> выделенными узлами.</para>
        /// </value>
        protected SizedAndThreadedAVLBalancedTree<uint> Avl { get; private set; } = null!;
        /// <summary>
        /// <para>The order in which the benchmarks attach the nodes.</para>
        /// <para>Порядок, в котором тесты производительности присоединяют узлы.</para>
        /// </summary>
        /// <value>
        /// <para>The nodes 1 to <see cref="N"/> arranged by <see cref="Order"/>.</para>
        /// <para>Узлы с 1 по <see cref="N"/>, упорядоченные согласно <see cref="Order"/>.</para>
        /// </value>
        protected uint[] AttachOrder { get; private set; } = Array.Empty<uint>();
        /// <summary>
        /// <para>The order in which the benchmarks detach or look up the nodes.</para>
        /// <para>Порядок, в котором тесты производительности отсоединяют или ищут узлы.</para>
        /// </summary>
        /// <value>
        /// <para>The same array as <see cref="AttachOrder"/> for the ascending and the descending orders, and another random order of the nodes 1 to <see cref="N"/> for <see cref="Order.Random"/>.</para>
        /// <para>Тот же массив, что и <see cref="AttachOrder"/>, для возрастающего и убывающего порядков и другой случайный порядок узлов с 1 по <see cref="N"/> для <see cref="Order.Random"/>.</para>
        /// </value>
        protected uint[] DetachOrder { get; private set; } = Array.Empty<uint>();

        /// <summary>
        /// <para>The number of nodes in each tree.</para>
        /// <para>Количество узлов в каждом дереве.</para>
        /// </summary>
        /// <value>
        /// <para>1000 or 100000.</para>
        /// <para>1000 или 100000.</para>
        /// </value>
        [Params(1000, 100000)]
        public int N { get; set; }

        /// <summary>
        /// <para>The order of the nodes.</para>
        /// <para>Порядок узлов.</para>
        /// </summary>
        /// <value>
        /// <para>Every value of <see cref="Benchmarks.Order"/>.</para>
        /// <para>Каждое значение <see cref="Benchmarks.Order"/>.</para>
        /// </value>
        [Params(Order.Ascending, Order.Descending, Order.Random)]
        public Order Order { get; set; }

        /// <summary>
        /// <para>Creates one empty tree of each implementation with room for <see cref="N"/> nodes, allocates the nodes 1 to <see cref="N"/> in each of them and fills <see cref="AttachOrder"/> and <see cref="DetachOrder"/> according to <see cref="Order"/>; the random orders start from seed 115.</para>
        /// <para>Создаёт по одному пустому дереву каждой реализации, в котором есть место для <see cref="N"/> узлов, выделяет в каждом из них узлы с 1 по <see cref="N"/> и заполняет <see cref="AttachOrder"/> и <see cref="DetachOrder"/> согласно <see cref="Order"/>; случайные порядки начинаются с начального значения 115.</para>
        /// </summary>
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
            (AttachOrder, DetachOrder) = CreateOrders(N, Order);
        }

        /// <summary>
        /// <para>Arranges the nodes 1 to <paramref name="n"/> in the given order for attaching and for detaching; the random orders start from seed 115, so every benchmark that uses them gets the same orders.</para>
        /// <para>Упорядочивает узлы с 1 по <paramref name="n"/> в заданном порядке для присоединения и для отсоединения; случайные порядки начинаются с начального значения 115, поэтому каждый тест производительности, который их использует, получает одни и те же порядки.</para>
        /// </summary>
        /// <param name="n">
        /// <para>The number of nodes.</para>
        /// <para>Количество узлов.</para>
        /// </param>
        /// <param name="order">
        /// <para>The order of the nodes.</para>
        /// <para>Порядок узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The attach order and the detach order; they are the same array for the ascending and the descending orders.</para>
        /// <para>Порядок присоединения и порядок отсоединения; для возрастающего и убывающего порядков это один и тот же массив.</para>
        /// </returns>
        internal static (uint[] Attach, uint[] Detach) CreateOrders(int n, Order order)
        {
            var nodes = Enumerable.Range(1, n).Select(node => (uint)node).ToArray();
            var random = new System.Random(115);
            var attach = order switch
            {
                Order.Ascending => nodes,
                Order.Descending => Enumerable.Reverse(nodes).ToArray(),
                _ => nodes.OrderBy(_ => random.Next()).ToArray(),
            };
            return (attach, order == Order.Random ? nodes.OrderBy(_ => random.Next()).ToArray() : attach);
        }

        // Both return the new root, so the callers decide where the root is kept.
        /// <summary>
        /// <para>Attaches the nodes to the tree in the given order.</para>
        /// <para>Присоединяет узлы к дереву в заданном порядке.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The methods of the tree.</para>
        /// <para>Методы дерева.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree before the attaches; 0 for an empty tree.</para>
        /// <para>Корень дерева до присоединений; 0 для пустого дерева.</para>
        /// </param>
        /// <param name="nodes">
        /// <para>The nodes to attach, none of which is in the tree yet.</para>
        /// <para>Присоединяемые узлы, ни одного из которых ещё нет в дереве.</para>
        /// </param>
        /// <returns>
        /// <para>The root of the tree after the attaches.</para>
        /// <para>Корень дерева после присоединений.</para>
        /// </returns>
        protected static uint AttachAll(SizedBinaryTreeMethodsBase<uint> tree, uint root, uint[] nodes)
        {
            foreach (var node in nodes)
            {
                tree.Attach(ref root, node);
            }
            return root;
        }

        /// <summary>
        /// <para>Detaches the nodes from the tree in the given order.</para>
        /// <para>Отсоединяет узлы от дерева в заданном порядке.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The methods of the tree.</para>
        /// <para>Методы дерева.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree before the detaches.</para>
        /// <para>Корень дерева до отсоединений.</para>
        /// </param>
        /// <param name="nodes">
        /// <para>The nodes to detach, all of which are in the tree.</para>
        /// <para>Отсоединяемые узлы, все из которых есть в дереве.</para>
        /// </param>
        /// <returns>
        /// <para>The root of the tree after the detaches; 0 when every node was detached.</para>
        /// <para>Корень дерева после отсоединений; 0, если были отсоединены все узлы.</para>
        /// </returns>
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
        /// <summary>
        /// <para>Creates the empty trees and the node orders once before the benchmarks run.</para>
        /// <para>Один раз перед запуском тестов производительности создаёт пустые деревья и порядки узлов.</para>
        /// </summary>
        [GlobalSetup]
        public void Setup() => CreateTrees();

        /// <summary>
        /// <para>Attaches all the nodes to the size balanced tree in <see cref="TreeBenchmarksBase.AttachOrder"/> and detaches them in <see cref="TreeBenchmarksBase.DetachOrder"/>; it is the baseline.</para>
        /// <para>Присоединяет все узлы к дереву, сбалансированному по размеру, в порядке <see cref="TreeBenchmarksBase.AttachOrder"/> и отсоединяет их в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>; это базовая линия.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, returned so that the work is not optimized away.</para>
        /// <para>Корень заполненного дерева, возвращаемый, чтобы работа не была удалена оптимизацией.</para>
        /// </returns>
        [Benchmark(Baseline = true)]
        public uint SizeBalancedTree() => AttachAndDetach(SizeBalanced);

        /// <summary>
        /// <para>Attaches all the nodes to the recursionless size balanced tree in <see cref="TreeBenchmarksBase.AttachOrder"/> and detaches them in <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// <para>Присоединяет все узлы к безрекурсивному дереву, сбалансированному по размеру, в порядке <see cref="TreeBenchmarksBase.AttachOrder"/> и отсоединяет их в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, returned so that the work is not optimized away.</para>
        /// <para>Корень заполненного дерева, возвращаемый, чтобы работа не была удалена оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public uint RecursionlessSizeBalancedTree() => AttachAndDetach(RecursionlessSizeBalanced);

        /// <summary>
        /// <para>Attaches all the nodes to the sized and threaded AVL tree in <see cref="TreeBenchmarksBase.AttachOrder"/> and detaches them in <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// <para>Присоединяет все узлы к прошитому АВЛ-дереву с размерами в порядке <see cref="TreeBenchmarksBase.AttachOrder"/> и отсоединяет их в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, returned so that the work is not optimized away.</para>
        /// <para>Корень заполненного дерева, возвращаемый, чтобы работа не была удалена оптимизацией.</para>
        /// </returns>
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
        /// <summary>
        /// <para>Creates the trees and attaches all the nodes to each of them in <see cref="TreeBenchmarksBase.AttachOrder"/> once before the benchmarks run.</para>
        /// <para>Один раз перед запуском тестов производительности создаёт деревья и присоединяет к каждому из них все узлы в порядке <see cref="TreeBenchmarksBase.AttachOrder"/>.</para>
        /// </summary>
        [GlobalSetup]
        public void Setup()
        {
            CreateTrees();
            SizeBalanced.Root = AttachAll(SizeBalanced, SizeBalanced.Root, AttachOrder);
            RecursionlessSizeBalanced.Root = AttachAll(RecursionlessSizeBalanced, RecursionlessSizeBalanced.Root, AttachOrder);
            Avl.Root = AttachAll(Avl, Avl.Root, AttachOrder);
        }

        /// <summary>
        /// <para>Looks every node up in the size balanced tree in <see cref="TreeBenchmarksBase.DetachOrder"/>; it is the baseline.</para>
        /// <para>Ищет каждый узел в дереве, сбалансированном по размеру, в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>; это базовая линия.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of nodes found, which is <see cref="TreeBenchmarksBase.N"/>.</para>
        /// <para>Количество найденных узлов, равное <see cref="TreeBenchmarksBase.N"/>.</para>
        /// </returns>
        [Benchmark(Baseline = true)]
        public int SizeBalancedTree() => ContainsAll(SizeBalanced, SizeBalanced.Root);

        /// <summary>
        /// <para>Looks every node up in the recursionless size balanced tree in <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// <para>Ищет каждый узел в безрекурсивном дереве, сбалансированном по размеру, в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of nodes found, which is <see cref="TreeBenchmarksBase.N"/>.</para>
        /// <para>Количество найденных узлов, равное <see cref="TreeBenchmarksBase.N"/>.</para>
        /// </returns>
        [Benchmark]
        public int RecursionlessSizeBalancedTree() => ContainsAll(RecursionlessSizeBalanced, RecursionlessSizeBalanced.Root);

        /// <summary>
        /// <para>Looks every node up in the sized and threaded AVL tree in <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// <para>Ищет каждый узел в прошитом АВЛ-дереве с размерами в порядке <see cref="TreeBenchmarksBase.DetachOrder"/>.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of nodes found, which is <see cref="TreeBenchmarksBase.N"/>.</para>
        /// <para>Количество найденных узлов, равное <see cref="TreeBenchmarksBase.N"/>.</para>
        /// </returns>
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
