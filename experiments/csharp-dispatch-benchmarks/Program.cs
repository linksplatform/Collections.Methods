// Checks that both sides of DispatchBenchmarks do the same work: for every tree the static and the dynamic
// benchmark return the same root of the full tree, every benchmark leaves its structure empty (so the second
// call returns the same root as the first one), and the list benchmarks run without exceptions.
// Usage: dotnet run -c Release --project experiments/csharp-dispatch-benchmarks
using System;
using Platform.Collections.Methods.Benchmarks;

var failures = 0;
foreach (var n in new[] { 1000, 100000 })
{
    var roots = new uint[2][];
    foreach (var dispatch in new[] { Dispatch.Static, Dispatch.Dynamic })
    {
        var benchmarks = new DispatchBenchmarks { N = n, Dispatch = dispatch };
        benchmarks.Setup();
        var results = new uint[6];
        for (var call = 0; call < 2; call++)
        {
            results[call * 3] = benchmarks.SizeBalancedTree();
            results[call * 3 + 1] = benchmarks.RecursionlessSizeBalancedTree();
            results[call * 3 + 2] = benchmarks.SizedAndThreadedAVLBalancedTree();
            benchmarks.AbsoluteCircularDoublyLinkedList();
            benchmarks.AbsoluteOpenDoublyLinkedList();
            benchmarks.RelativeCircularDoublyLinkedList();
            benchmarks.RelativeOpenDoublyLinkedList();
        }
        roots[(int)dispatch] = results;
        Console.WriteLine($"N={n} {dispatch}: roots {string.Join(", ", results)}");
        for (var tree = 0; tree < 3; tree++)
        {
            if (results[tree] != results[tree + 3] || results[tree] == 0)
            {
                Console.WriteLine($"  FAIL: tree {tree} is not empty after a call or has no root");
                failures++;
            }
        }
    }
    if (!roots[0].AsSpan().SequenceEqual(roots[1]))
    {
        Console.WriteLine($"  FAIL: N={n} static and dynamic roots differ");
        failures++;
    }
}
Console.WriteLine(failures == 0 ? "OK" : $"{failures} failures");
return failures == 0 ? 0 : 1;
