using BenchmarkDotNet.Attributes;
using Platform.Collections.Methods.Lists;
using Platform.Collections.Methods.Tests;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>How the generic algorithms reach the storage of a tree or a list.</para>
    /// <para>Как обобщённые алгоритмы обращаются к хранилищу дерева или списка.</para>
    /// </summary>
    public enum Dispatch
    {
        /// <summary>
        /// <para>Static polymorphism: the storage is a structure that implements the static abstract members of its interface, so the JIT compiles the algorithms for that structure and can inline every accessor.</para>
        /// <para>Статический полиморфизм: хранилище — это структура, которая реализует статические абстрактные члены своего интерфейса, поэтому JIT компилирует алгоритмы для этой структуры и может встроить каждый метод доступа.</para>
        /// </summary>
        Static,
        /// <summary>
        /// <para>Dynamic polymorphism: the storage is a class that overrides the virtual methods of its base class, so every accessor is a virtual call.</para>
        /// <para>Динамический полиморфизм: хранилище — это класс, который переопределяет виртуальные методы своего базового класса, поэтому каждый метод доступа вызывается виртуально.</para>
        /// </summary>
        Dynamic,
    }

    /// <summary>
    /// <para>Measures the same algorithms over the same storage with static and with dynamic polymorphism, for every tree and every list; it is the C# counterpart of the dispatch benchmarks of the C++ version.</para>
    /// <para>Измеряет одни и те же алгоритмы над одним и тем же хранилищем со статическим и с динамическим полиморфизмом, для каждого дерева и каждого списка; это аналог тестов производительности диспетчеризации версии на C++.</para>
    /// </summary>
    /// <remarks>
    /// <para>The classes with dynamic polymorphism keep the structure of the static side in a field and forward every accessor to it, so the arrays, the comparisons and the work of the algorithms are the same and only the calls differ. A tree attaches its N nodes in a random order and detaches them in another random order, as <see cref="TreeBenchmarks"/> with <see cref="Order.Random"/> does; a list attaches N elements as last ones and detaches them, as <see cref="ListBenchmarks"/> does.</para>
    /// <para>Классы с динамическим полиморфизмом хранят структуру статической стороны в поле и перенаправляют ей каждый метод доступа, поэтому массивы, сравнения и работа алгоритмов одинаковы, а различаются только вызовы. Дерево присоединяет свои N узлов в случайном порядке и отсоединяет их в другом случайном порядке, как <see cref="TreeBenchmarks"/> с <see cref="Order.Random"/>; список присоединяет N элементов как последние и отсоединяет их, как <see cref="ListBenchmarks"/>.</para>
    /// </remarks>
    [MemoryDiagnoser]
    public class DispatchBenchmarks
    {
        private const uint Head = 0;
        private StructSizeBalancedTree _staticSizeBalanced;
        private StructRecursionlessSizeBalancedTree _staticRecursionlessSizeBalanced;
        private StructSizedAndThreadedAVLBalancedTree _staticAvl;
        private StructAbsoluteCircularDoublyLinkedList _staticAbsoluteCircularList;
        private StructAbsoluteOpenDoublyLinkedList _staticAbsoluteOpenList;
        private StructRelativeCircularDoublyLinkedList _staticRelativeCircularList;
        private StructRelativeOpenDoublyLinkedList _staticRelativeOpenList;
        private DynamicSizeBalancedTree _dynamicSizeBalanced = null!;
        private DynamicRecursionlessSizeBalancedTree _dynamicRecursionlessSizeBalanced = null!;
        private DynamicSizedAndThreadedAVLBalancedTree _dynamicAvl = null!;
        private DynamicAbsoluteCircularDoublyLinkedList _dynamicAbsoluteCircularList = null!;
        private DynamicAbsoluteOpenDoublyLinkedList _dynamicAbsoluteOpenList = null!;
        private DynamicRelativeCircularDoublyLinkedList _dynamicRelativeCircularList = null!;
        private DynamicRelativeOpenDoublyLinkedList _dynamicRelativeOpenList = null!;
        private uint[] _attachOrder = System.Array.Empty<uint>();
        private uint[] _detachOrder = System.Array.Empty<uint>();

        /// <summary>
        /// <para>The number of nodes or elements that each benchmark attaches and detaches.</para>
        /// <para>Количество узлов или элементов, которые присоединяет и отсоединяет каждый тест производительности.</para>
        /// </summary>
        /// <value>
        /// <para>1000 or 100000.</para>
        /// <para>1000 или 100000.</para>
        /// </value>
        [Params(1000, 100000)]
        public int N { get; set; }

        /// <summary>
        /// <para>How the algorithms reach the storage.</para>
        /// <para>Как алгоритмы обращаются к хранилищу.</para>
        /// </summary>
        /// <value>
        /// <para>Every value of <see cref="Benchmarks.Dispatch"/>.</para>
        /// <para>Каждое значение <see cref="Benchmarks.Dispatch"/>.</para>
        /// </value>
        [Params(Dispatch.Static, Dispatch.Dynamic)]
        public Dispatch Dispatch { get; set; }

        /// <summary>
        /// <para>Creates every structure and class with room for <see cref="N"/> nodes or elements and the random orders of the tree nodes once before the benchmarks run; the relative lists have one head.</para>
        /// <para>Один раз перед запуском тестов производительности создаёт каждую структуру и каждый класс, в которых есть место для <see cref="N"/> узлов или элементов, и случайные порядки узлов деревьев; у относительных списков одна голова.</para>
        /// </summary>
        [GlobalSetup]
        public void Setup()
        {
            var capacity = N + 1;
            _staticSizeBalanced = new StructSizeBalancedTree(capacity);
            _staticRecursionlessSizeBalanced = new StructRecursionlessSizeBalancedTree(capacity);
            _staticAvl = new StructSizedAndThreadedAVLBalancedTree(capacity);
            _staticAbsoluteCircularList = new StructAbsoluteCircularDoublyLinkedList(capacity);
            _staticAbsoluteOpenList = new StructAbsoluteOpenDoublyLinkedList(capacity);
            _staticRelativeCircularList = new StructRelativeCircularDoublyLinkedList(capacity, 1);
            _staticRelativeOpenList = new StructRelativeOpenDoublyLinkedList(capacity, 1);
            _dynamicSizeBalanced = new DynamicSizeBalancedTree(capacity);
            _dynamicRecursionlessSizeBalanced = new DynamicRecursionlessSizeBalancedTree(capacity);
            _dynamicAvl = new DynamicSizedAndThreadedAVLBalancedTree(capacity);
            _dynamicAbsoluteCircularList = new DynamicAbsoluteCircularDoublyLinkedList(capacity);
            _dynamicAbsoluteOpenList = new DynamicAbsoluteOpenDoublyLinkedList(capacity);
            _dynamicRelativeCircularList = new DynamicRelativeCircularDoublyLinkedList(capacity);
            _dynamicRelativeOpenList = new DynamicRelativeOpenDoublyLinkedList(capacity);
            (_attachOrder, _detachOrder) = TreeBenchmarksBase.CreateOrders(N, Order.Random);
        }

        /// <summary>
        /// <para>Attaches the nodes to the size balanced tree in a random order and detaches them in another random order.</para>
        /// <para>Присоединяет узлы к дереву, сбалансированному по размеру, в случайном порядке и отсоединяет их в другом случайном порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, which is the same for both dispatches.</para>
        /// <para>Корень полного дерева, одинаковый для обеих диспетчеризаций.</para>
        /// </returns>
        [Benchmark]
        public uint SizeBalancedTree() => Dispatch == Dispatch.Static ? AttachAndDetach(ref _staticSizeBalanced) : AttachAndDetach(_dynamicSizeBalanced);

        /// <summary>
        /// <para>Attaches the nodes to the recursionless size balanced tree in a random order and detaches them in another random order.</para>
        /// <para>Присоединяет узлы к безрекурсивному дереву, сбалансированному по размеру, в случайном порядке и отсоединяет их в другом случайном порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, which is the same for both dispatches.</para>
        /// <para>Корень полного дерева, одинаковый для обеих диспетчеризаций.</para>
        /// </returns>
        [Benchmark]
        public uint RecursionlessSizeBalancedTree() => Dispatch == Dispatch.Static ? AttachAndDetach(ref _staticRecursionlessSizeBalanced) : AttachAndDetach(_dynamicRecursionlessSizeBalanced);

        /// <summary>
        /// <para>Attaches the nodes to the sized and threaded AVL tree in a random order and detaches them in another random order.</para>
        /// <para>Присоединяет узлы к прошитому АВЛ-дереву с размерами в случайном порядке и отсоединяет их в другом случайном порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The root of the full tree, which is the same for both dispatches.</para>
        /// <para>Корень полного дерева, одинаковый для обеих диспетчеризаций.</para>
        /// </returns>
        [Benchmark]
        public uint SizedAndThreadedAVLBalancedTree() => Dispatch == Dispatch.Static ? AttachAndDetach(ref _staticAvl) : AttachAndDetach(_dynamicAvl);

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the absolute circular doubly linked list and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к абсолютному кольцевому двусвязному списку и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        [Benchmark]
        public void AbsoluteCircularDoublyLinkedList()
        {
            if (Dispatch == Dispatch.Static)
            {
                for (var element = 1u; element <= N; element++)
                {
                    _staticAbsoluteCircularList.AttachAsLast(element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    _staticAbsoluteCircularList.Detach(element);
                }
            }
            else
            {
                var list = _dynamicAbsoluteCircularList;
                for (var element = 1u; element <= N; element++)
                {
                    list.AttachAsLast(element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    list.Detach(element);
                }
            }
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the absolute open doubly linked list and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к абсолютному открытому двусвязному списку и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        [Benchmark]
        public void AbsoluteOpenDoublyLinkedList()
        {
            if (Dispatch == Dispatch.Static)
            {
                for (var element = 1u; element <= N; element++)
                {
                    _staticAbsoluteOpenList.AttachAsLast(element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    _staticAbsoluteOpenList.Detach(element);
                }
            }
            else
            {
                var list = _dynamicAbsoluteOpenList;
                for (var element = 1u; element <= N; element++)
                {
                    list.AttachAsLast(element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    list.Detach(element);
                }
            }
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the relative circular doubly linked list with head 0 and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к относительному кольцевому двусвязному списку с головой 0 и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        [Benchmark]
        public void RelativeCircularDoublyLinkedList()
        {
            if (Dispatch == Dispatch.Static)
            {
                for (var element = 1u; element <= N; element++)
                {
                    _staticRelativeCircularList.AttachAsLast(Head, element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    _staticRelativeCircularList.Detach(Head, element);
                }
            }
            else
            {
                var list = _dynamicRelativeCircularList;
                for (var element = 1u; element <= N; element++)
                {
                    list.AttachAsLast(Head, element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    list.Detach(Head, element);
                }
            }
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the relative open doubly linked list with head 0 and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к относительному открытому двусвязному списку с головой 0 и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        [Benchmark]
        public void RelativeOpenDoublyLinkedList()
        {
            if (Dispatch == Dispatch.Static)
            {
                for (var element = 1u; element <= N; element++)
                {
                    _staticRelativeOpenList.AttachAsLast(Head, element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    _staticRelativeOpenList.Detach(Head, element);
                }
            }
            else
            {
                var list = _dynamicRelativeOpenList;
                for (var element = 1u; element <= N; element++)
                {
                    list.AttachAsLast(Head, element);
                }
                for (var element = 1u; element <= N; element++)
                {
                    list.Detach(Head, element);
                }
            }
        }

        // The structure is passed by reference, so the algorithms change the benchmark field, and the JIT compiles this method for each structure.
        private uint AttachAndDetach<TTree>(ref TTree tree) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            uint root = 0;
            foreach (var node in _attachOrder)
            {
                tree.Attach(ref root, node);
            }
            var fullRoot = root;
            foreach (var node in _detachOrder)
            {
                tree.Detach(ref root, node);
            }
            return fullRoot;
        }

        // Every call of the algorithms reaches the storage through the virtual methods of the class.
        private uint AttachAndDetach(SizedBinaryTreeMethodsBase<uint> tree)
        {
            uint root = 0;
            foreach (var node in _attachOrder)
            {
                tree.Attach(ref root, node);
            }
            var fullRoot = root;
            foreach (var node in _detachOrder)
            {
                tree.Detach(ref root, node);
            }
            return fullRoot;
        }
    }
}
