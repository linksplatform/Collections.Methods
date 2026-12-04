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

        [Params(1000, 100000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _absoluteCircularList = new AbsoluteCircularDoublyLinkedList(N + 1);
            _absoluteOpenList = new AbsoluteOpenDoublyLinkedList(N + 1);
            _relativeCircularList = new RelativeCircularDoublyLinkedList(N + 1, 1);
            _relativeOpenList = new RelativeOpenDoublyLinkedList(N + 1, 1);
        }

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
