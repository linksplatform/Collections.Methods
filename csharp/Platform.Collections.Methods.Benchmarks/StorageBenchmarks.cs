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
        [Params(1000, 100000)]
        public int N { get; set; }

        [Benchmark(Baseline = true)]
        public object SizeBalancedTree() => new SizeBalancedTree<uint>(N + 1);

        [Benchmark]
        public object RecursionlessSizeBalancedTree() => new RecursionlessSizeBalancedTree<uint>(N + 1);

        [Benchmark]
        public object SizedAndThreadedAVLBalancedTree() => new SizedAndThreadedAVLBalancedTree<uint>(N + 1);

        [Benchmark]
        public object AbsoluteCircularDoublyLinkedList() => new AbsoluteCircularDoublyLinkedList(N + 1);

        [Benchmark]
        public object AbsoluteOpenDoublyLinkedList() => new AbsoluteOpenDoublyLinkedList(N + 1);

        [Benchmark]
        public object RelativeCircularDoublyLinkedList() => new RelativeCircularDoublyLinkedList(N + 1, 1);

        [Benchmark]
        public object RelativeOpenDoublyLinkedList() => new RelativeOpenDoublyLinkedList(N + 1, 1);
    }
}
