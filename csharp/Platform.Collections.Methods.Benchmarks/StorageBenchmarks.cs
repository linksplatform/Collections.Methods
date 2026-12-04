using BenchmarkDotNet.Attributes;
using Platform.Collections.Methods.Tests;

namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>Creates an empty tree or list that can hold N nodes besides the zero node, so the allocated bytes are the memory it uses.</para>
    /// <para>Создаёт пустое дерево или список, вмещающие N узлов помимо нулевого, поэтому выделенные байты — это используемая им память.</para>
    /// </summary>
    [MemoryDiagnoser]
    public class StorageBenchmarks
    {
        /// <summary>
        /// <para>The number of nodes that the created storage can hold besides the zero node.</para>
        /// <para>Количество узлов, которое создаваемое хранилище может вместить помимо нулевого узла.</para>
        /// </summary>
        /// <value>
        /// <para>1000 or 100000.</para>
        /// <para>1000 или 100000.</para>
        /// </value>
        [Params(1000, 100000)]
        public int N { get; set; }

        /// <summary>
        /// <para>Creates an empty size balanced tree with room for <see cref="N"/> nodes; it is the baseline.</para>
        /// <para>Создаёт пустое дерево, сбалансированное по размеру, в котором есть место для <see cref="N"/> узлов; это базовая линия.</para>
        /// </summary>
        /// <returns>
        /// <para>The created tree, returned so that it is not optimized away.</para>
        /// <para>Созданное дерево, возвращаемое, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark(Baseline = true)]
        public object SizeBalancedTree() => new SizeBalancedTree<uint>(N + 1);

        /// <summary>
        /// <para>Creates an empty recursionless size balanced tree with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустое безрекурсивное дерево, сбалансированное по размеру, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created tree, returned so that it is not optimized away.</para>
        /// <para>Созданное дерево, возвращаемое, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object RecursionlessSizeBalancedTree() => new RecursionlessSizeBalancedTree<uint>(N + 1);

        /// <summary>
        /// <para>Creates an empty sized and threaded AVL tree with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустое прошитое АВЛ-дерево с размерами, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created tree, returned so that it is not optimized away.</para>
        /// <para>Созданное дерево, возвращаемое, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object SizedAndThreadedAVLBalancedTree() => new SizedAndThreadedAVLBalancedTree<uint>(N + 1);

        /// <summary>
        /// <para>Creates an empty absolute circular doubly linked list with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустой абсолютный кольцевой двусвязный список, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created list, returned so that it is not optimized away.</para>
        /// <para>Созданный список, возвращаемый, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object AbsoluteCircularDoublyLinkedList() => new AbsoluteCircularDoublyLinkedList(N + 1);

        /// <summary>
        /// <para>Creates an empty absolute open doubly linked list with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустой абсолютный открытый двусвязный список, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created list, returned so that it is not optimized away.</para>
        /// <para>Созданный список, возвращаемый, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object AbsoluteOpenDoublyLinkedList() => new AbsoluteOpenDoublyLinkedList(N + 1);

        /// <summary>
        /// <para>Creates an empty relative circular doubly linked list with one head with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустой относительный кольцевой двусвязный список с одной головой, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created list, returned so that it is not optimized away.</para>
        /// <para>Созданный список, возвращаемый, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object RelativeCircularDoublyLinkedList() => new RelativeCircularDoublyLinkedList(N + 1, 1);

        /// <summary>
        /// <para>Creates an empty relative open doubly linked list with one head with room for <see cref="N"/> nodes.</para>
        /// <para>Создаёт пустой относительный открытый двусвязный список с одной головой, в котором есть место для <see cref="N"/> узлов.</para>
        /// </summary>
        /// <returns>
        /// <para>The created list, returned so that it is not optimized away.</para>
        /// <para>Созданный список, возвращаемый, чтобы его создание не было удалено оптимизацией.</para>
        /// </returns>
        [Benchmark]
        public object RelativeOpenDoublyLinkedList() => new RelativeOpenDoublyLinkedList(N + 1, 1);
    }
}
