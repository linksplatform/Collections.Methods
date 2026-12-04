using Platform.Diagnostics;

namespace Platform.Collections.Methods.Tests.Console
{
    /// <summary>
    /// <para>A console application that measures how long the trees take to attach and detach nodes in order and at random.</para>
    /// <para>Консольное приложение, которое измеряет, сколько времени деревьям требуется на присоединение и отсоединение узлов по порядку и случайно.</para>
    /// </summary>
    class Program
    {
        /// <summary>
        /// <para>Warms up the recursionless size balanced tree, the size balanced tree and the sized and threaded AVL tree with the stress tests of <see cref="TestExtensions"/>, creates them anew and prints the time in milliseconds that each of them takes for the ordered and for the random stress test with cycles of up to 1999 nodes.</para>
        /// <para>Прогревает безрекурсивное дерево, сбалансированное по размеру, дерево, сбалансированное по размеру, и прошитое АВЛ-дерево с размерами нагрузочными тестами из <see cref="TestExtensions"/>, создаёт их заново и выводит время в миллисекундах, которое каждое из них тратит на упорядоченный и на случайный нагрузочный тест с циклами до 1999 узлов.</para>
        /// </summary>
        /// <param name="args">
        /// <para>The command line arguments; they are not used.</para>
        /// <para>Аргументы командной строки; они не используются.</para>
        /// </param>
        static void Main(string[] args)
        {
            const int _n = 2000;
            var recursionlessSizeBalancedTree = new RecursionlessSizeBalancedTree<uint>(10000);
            var sizeBalancedTree = new SizeBalancedTree<uint>(10000);
            var avlTree = new SizedAndThreadedAVLBalancedTree<uint>(10000);

            System.Console.WriteLine("Warm up started.");

            // WarmUp (ensure all source code is precompiled)
            recursionlessSizeBalancedTree.TestMultipleCreationsAndDeletions(recursionlessSizeBalancedTree.Allocate, recursionlessSizeBalancedTree.Free, ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
            sizeBalancedTree.TestMultipleCreationsAndDeletions(sizeBalancedTree.Allocate, sizeBalancedTree.Free, ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
            avlTree.TestMultipleCreationsAndDeletions(avlTree.Allocate, avlTree.Free, ref avlTree.Root, () => avlTree.Count, _n);
            recursionlessSizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
            sizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
            avlTree.TestMultipleRandomCreationsAndDeletions(ref avlTree.Root, () => avlTree.Count, _n);

            System.Console.WriteLine("Warm up finished.");

            // Reset data to avoid the bug (attempt to fix it later)
            recursionlessSizeBalancedTree = new RecursionlessSizeBalancedTree<uint>(10000);
            sizeBalancedTree = new SizeBalancedTree<uint>(10000);
            avlTree = new SizedAndThreadedAVLBalancedTree<uint>(10000);

            var ts1 = Performance.Measure(() =>
            {
                recursionlessSizeBalancedTree.TestMultipleCreationsAndDeletions(recursionlessSizeBalancedTree.Allocate, recursionlessSizeBalancedTree.Free, ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts1.TotalMilliseconds}ms (in order) for RecursionlessSizeBalancedTreeMethods");

            var ts2 = Performance.Measure(() =>
            {
                sizeBalancedTree.TestMultipleCreationsAndDeletions(sizeBalancedTree.Allocate, sizeBalancedTree.Free, ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts2.TotalMilliseconds}ms (in order) for SizeBalancedTreeMethods");

            var ts3 = Performance.Measure(() =>
            {
                avlTree.TestMultipleCreationsAndDeletions(avlTree.Allocate, avlTree.Free, ref avlTree.Root, () => avlTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts3.TotalMilliseconds}ms (in order) for SizedAndThreadedAVLBalancedTreeMethods");

            var ts4 = Performance.Measure(() =>
            {
                recursionlessSizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts4.TotalMilliseconds}ms (random) for RecursionlessSizeBalancedTreeMethods");

            var ts5 = Performance.Measure(() =>
            {
                sizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts5.TotalMilliseconds}ms (random) for SizeBalancedTreeMethods");

            var ts6 = Performance.Measure(() =>
            {
                avlTree.TestMultipleRandomCreationsAndDeletions(ref avlTree.Root, () => avlTree.Count, _n);
            });
            System.Console.WriteLine($"{(int)ts6.TotalMilliseconds}ms (random) for SizedAndThreadedAVLBalancedTreeMethods");
        }
    }
}
