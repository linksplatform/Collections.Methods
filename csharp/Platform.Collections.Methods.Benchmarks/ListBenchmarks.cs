using BenchmarkDotNet.Attributes;
using Platform.Collections.Methods.Tests;

namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>Attaches N elements to a list as last ones and then detaches all of them from the first one, for each list implementation.</para>
    /// <para>Присоединяет N элементов к списку как последние, а затем отсоединяет их все начиная с первого, для каждой реализации списка.</para>
    /// </summary>
    [MemoryDiagnoser]
    public class ListBenchmarks
    {
        private const uint Head = 0;
        private AbsoluteCircularDoublyLinkedList _absoluteCircularList = null!;
        private AbsoluteOpenDoublyLinkedList _absoluteOpenList = null!;
        private RelativeCircularDoublyLinkedList _relativeCircularList = null!;
        private RelativeOpenDoublyLinkedList _relativeOpenList = null!;

        /// <summary>
        /// <para>The number of elements that each benchmark attaches and detaches.</para>
        /// <para>Количество элементов, которые присоединяет и отсоединяет каждый тест производительности.</para>
        /// </summary>
        /// <value>
        /// <para>1000 or 100000.</para>
        /// <para>1000 или 100000.</para>
        /// </value>
        [Params(1000, 100000)]
        public int N { get; set; }

        /// <summary>
        /// <para>Creates the four lists with room for <see cref="N"/> elements once before the benchmarks run; the relative lists have one head.</para>
        /// <para>Один раз перед запуском тестов производительности создаёт четыре списка, в которых есть место для <see cref="N"/> элементов; у относительных списков одна голова.</para>
        /// </summary>
        [GlobalSetup]
        public void Setup()
        {
            _absoluteCircularList = new AbsoluteCircularDoublyLinkedList(N + 1);
            _absoluteOpenList = new AbsoluteOpenDoublyLinkedList(N + 1);
            _relativeCircularList = new RelativeCircularDoublyLinkedList(N + 1, 1);
            _relativeOpenList = new RelativeOpenDoublyLinkedList(N + 1, 1);
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the absolute circular doubly linked list and detaches them again in the same order; it is the baseline.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к абсолютному кольцевому двусвязному списку и снова отсоединяет их в том же порядке; это базовая линия.</para>
        /// </summary>
        /// <returns>
        /// <para>The size of the list after all the elements are attached, which is <see cref="N"/>.</para>
        /// <para>Размер списка после присоединения всех элементов, равный <see cref="N"/>.</para>
        /// </returns>
        [Benchmark(Baseline = true)]
        public uint AbsoluteCircularDoublyLinkedList()
        {
            var list = _absoluteCircularList;
            for (var element = 1u; element <= N; element++)
            {
                list.AttachAsLast(element);
            }
            var size = list.Size;
            for (var element = 1u; element <= N; element++)
            {
                list.Detach(element);
            }
            return size;
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the absolute open doubly linked list and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к абсолютному открытому двусвязному списку и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The size of the list after all the elements are attached, which is <see cref="N"/>.</para>
        /// <para>Размер списка после присоединения всех элементов, равный <see cref="N"/>.</para>
        /// </returns>
        [Benchmark]
        public uint AbsoluteOpenDoublyLinkedList()
        {
            var list = _absoluteOpenList;
            for (var element = 1u; element <= N; element++)
            {
                list.AttachAsLast(element);
            }
            var size = list.Size;
            for (var element = 1u; element <= N; element++)
            {
                list.Detach(element);
            }
            return size;
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the relative circular doubly linked list with head 0 and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к относительному кольцевому двусвязному списку с головой 0 и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The size of the list after all the elements are attached, which is <see cref="N"/>.</para>
        /// <para>Размер списка после присоединения всех элементов, равный <see cref="N"/>.</para>
        /// </returns>
        [Benchmark]
        public uint RelativeCircularDoublyLinkedList()
        {
            var list = _relativeCircularList;
            for (var element = 1u; element <= N; element++)
            {
                list.AttachAsLast(Head, element);
            }
            var size = list.SizeOf(Head);
            for (var element = 1u; element <= N; element++)
            {
                list.Detach(Head, element);
            }
            return size;
        }

        /// <summary>
        /// <para>Attaches the elements 1 to <see cref="N"/> as last ones to the relative open doubly linked list with head 0 and detaches them again in the same order.</para>
        /// <para>Присоединяет элементы с 1 по <see cref="N"/> как последние к относительному открытому двусвязному списку с головой 0 и снова отсоединяет их в том же порядке.</para>
        /// </summary>
        /// <returns>
        /// <para>The size of the list after all the elements are attached, which is <see cref="N"/>.</para>
        /// <para>Размер списка после присоединения всех элементов, равный <see cref="N"/>.</para>
        /// </returns>
        [Benchmark]
        public uint RelativeOpenDoublyLinkedList()
        {
            var list = _relativeOpenList;
            for (var element = 1u; element <= N; element++)
            {
                list.AttachAsLast(Head, element);
            }
            var size = list.SizeOf(Head);
            for (var element = 1u; element <= N; element++)
            {
                list.Detach(Head, element);
            }
            return size;
        }
    }
}
