// Throughput benchmark: size balanced tree under a global lock / reader-writer lock
// versus PartiallyLockFreeSizeBalancedTreeMethods (lock-free attaches with delayed balancing).
// Usage: DOTNET_ROLL_FORWARD=Major dotnet run -c Release [nodesCount] [maxThreads]
//        DOTNET_ROLL_FORWARD=Major dotnet run -c Release split [nodesCount]
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using Platform.Collections.Methods.Trees;

record struct Element { public uint Size, Left, Right; }

sealed class Sbt : SizeBalancedTreeMethods<uint>
{
    public readonly Element[] E; public uint Root;
    public Sbt(int capacity) => E = new Element[capacity];
    protected override ref uint GetLeftReference(uint node) => ref E[node].Left;
    protected override ref uint GetRightReference(uint node) => ref E[node].Right;
    protected override uint GetLeft(uint node) => E[node].Left;
    protected override uint GetRight(uint node) => E[node].Right;
    protected override uint GetSize(uint node) => E[node].Size;
    protected override void SetLeft(uint node, uint left) => E[node].Left = left;
    protected override void SetRight(uint node, uint right) => E[node].Right = right;
    protected override void SetSize(uint node, uint size) => E[node].Size = size;
    protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;
    protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;
    protected override void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);
}

sealed class Plf : PartiallyLockFreeSizeBalancedTreeMethods<uint>
{
    public readonly Element[] E; public uint Root;
    public Plf(int capacity, int threshold) : base(threshold) => E = new Element[capacity];
    protected override ref uint GetLeftReference(uint node) => ref E[node].Left;
    protected override ref uint GetRightReference(uint node) => ref E[node].Right;
    protected override uint GetLeft(uint node) => E[node].Left;
    protected override uint GetRight(uint node) => E[node].Right;
    protected override uint GetSize(uint node) => E[node].Size;
    protected override void SetLeft(uint node, uint left) => E[node].Left = left;
    protected override void SetRight(uint node, uint right) => E[node].Right = right;
    protected override void SetSize(uint node, uint size) => E[node].Size = size;
    protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;
    protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;
    protected override void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);
}

interface ITarget { void Attach(uint node); bool Contains(uint node); void Finish(); uint Count { get; } }

sealed class SbtNoLock : ITarget
{
    readonly Sbt _t;
    public SbtNoLock(int n) => _t = new Sbt(n + 1);
    public void Attach(uint node) => _t.Attach(ref _t.Root, node);
    public bool Contains(uint node) => _t.Contains(node, _t.Root);
    public void Finish() { }
    public uint Count => _t.Root == 0 ? 0 : _t.E[_t.Root].Size;
}

sealed class SbtLock : ITarget
{
    readonly Sbt _t; readonly object _lock = new();
    public SbtLock(int n) => _t = new Sbt(n + 1);
    public void Attach(uint node) { lock (_lock) { _t.Attach(ref _t.Root, node); } }
    public bool Contains(uint node) { lock (_lock) { return _t.Contains(node, _t.Root); } }
    public void Finish() { }
    public uint Count => _t.Root == 0 ? 0 : _t.E[_t.Root].Size;
}

sealed class SbtRwLock : ITarget
{
    readonly Sbt _t; readonly ReaderWriterLockSlim _lock = new();
    public SbtRwLock(int n) => _t = new Sbt(n + 1);
    public void Attach(uint node) { _lock.EnterWriteLock(); try { _t.Attach(ref _t.Root, node); } finally { _lock.ExitWriteLock(); } }
    public bool Contains(uint node) { _lock.EnterReadLock(); try { return _t.Contains(node, _t.Root); } finally { _lock.ExitReadLock(); } }
    public void Finish() { }
    public uint Count => _t.Root == 0 ? 0 : _t.E[_t.Root].Size;
}

sealed class PlfTarget : ITarget
{
    readonly Plf _t;
    public PlfTarget(int n, int threshold) => _t = new Plf(n + 1, threshold);
    public void Attach(uint node) => _t.Attach(ref _t.Root, node);
    public bool Contains(uint node) => _t.Contains(node, ref _t.Root);
    public void Finish() => _t.Balance(ref _t.Root);
    public uint Count => _t.Root == 0 ? 0 : _t.E[_t.Root].Size;
}

static class Program
{
    static void Run(int threads, Action<int> body)
    {
        using var barrier = new Barrier(threads);
        var ts = Enumerable.Range(0, threads).Select(i => new Thread(() => { barrier.SignalAndWait(); body(i); })).ToArray();
        foreach (var t in ts)
        {
            t.Start();
        }
        foreach (var t in ts)
        {
            t.Join();
        }
    }

    // All nodes are attached by `threads` threads, each attaches its own slice of a random permutation.
    static double InsertOnly(Func<ITarget> create, uint[] keys, int threads)
    {
        var target = create();
        var perThread = keys.Length / threads;
        var sw = Stopwatch.StartNew();
        Run(threads, t =>
        {
            var end = t == threads - 1 ? keys.Length : (t + 1) * perThread;
            for (var i = t * perThread; i < end; i++)
            {
                target.Attach(keys[i]);
            }
        });
        target.Finish();
        sw.Stop();
        if (target.Count != keys.Length)
        {
            throw new InvalidOperationException($"Lost nodes: {target.Count} != {keys.Length}");
        }
        return keys.Length / sw.Elapsed.TotalSeconds;
    }

    // The first half of the nodes is preattached, then every thread performs operations:
    // 90% Contains of a random node, 10% Attach of the next not yet attached node.
    static double ReadMostly(Func<ITarget> create, uint[] keys, int threads, int operations)
    {
        var target = create();
        var half = keys.Length / 2;
        for (var i = 0; i < half; i++)
        {
            target.Attach(keys[i]);
        }
        target.Finish();
        var next = half - 1;
        var perThread = operations / threads;
        var sw = Stopwatch.StartNew();
        Run(threads, t =>
        {
            var random = new Random(t);
            for (var i = 0; i < perThread; i++)
            {
                if (random.Next(10) == 0)
                {
                    var index = Interlocked.Increment(ref next);
                    if (index < keys.Length)
                    {
                        target.Attach(keys[index]);
                    }
                }
                else
                {
                    target.Contains((uint)random.Next(1, keys.Length + 1));
                }
            }
        });
        target.Finish();
        sw.Stop();
        return (double)perThread * threads / sw.Elapsed.TotalSeconds;
    }

    static double Best(Func<double> measure, int repeats = 3) => Enumerable.Range(0, repeats).Max(_ => measure());

    // Splits the single-threaded cost of the partially lock-free tree between the lock-free descents and the balancing:
    // batches of threshold - 1 attaches (they do not trigger balancing) are followed by an explicit Balance.
    static void Split(int n, int threshold, uint[] keys)
    {
        var tree = new Plf(n + 1, threshold);
        var attach = new Stopwatch();
        var balance = new Stopwatch();
        for (var start = 0; start < keys.Length; start += threshold - 1)
        {
            var end = Math.Min(keys.Length, start + threshold - 1);
            attach.Start();
            for (var i = start; i < end; i++)
            {
                tree.Attach(ref tree.Root, keys[i]);
            }
            attach.Stop();
            balance.Start();
            tree.Balance(ref tree.Root);
            balance.Stop();
        }
        if (tree.E[tree.Root].Size != keys.Length)
        {
            throw new InvalidOperationException("Lost nodes");
        }
        Console.WriteLine($"| {threshold} | {attach.Elapsed.TotalMilliseconds * 1000 / n:0.00} | {balance.Elapsed.TotalMilliseconds * 1000 / n:0.00} |");
    }

    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "split")
        {
            var count = args.Length > 1 ? int.Parse(args[1]) : 1_000_000;
            var shuffle = new Random(42);
            var nodes = Enumerable.Range(1, count).Select(i => (uint)i).OrderBy(_ => shuffle.Next()).ToArray();
            Console.WriteLine($"{count} nodes, one thread, microseconds per node");
            Console.WriteLine();
            Console.WriteLine("| Threshold | Lock-free attaches | Balancing |");
            Console.WriteLine("| ---: | ---: | ---: |");
            foreach (var threshold in new[] { 64, 1024, 4096 })
            {
                Split(count, threshold, nodes);
            }
            return;
        }
        var n = args.Length > 0 ? int.Parse(args[0]) : 1_000_000;
        var maxThreads = args.Length > 1 ? int.Parse(args[1]) : Environment.ProcessorCount;
        var random = new Random(42);
        var keys = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => random.Next()).ToArray();
        var threadCounts = new[] { 1, 2, 4, maxThreads }.Where(t => t <= maxThreads).Distinct().ToArray();
        var targets = new (string Name, Func<ITarget> Create, bool SingleThreadOnly)[]
        {
            ("SBT, no synchronization", () => new SbtNoLock(n), true),
            ("SBT + lock", () => new SbtLock(n), false),
            ("SBT + ReaderWriterLockSlim", () => new SbtRwLock(n), false),
            ("Partially lock-free SBT, threshold 64", () => new PlfTarget(n, 64), false),
            ("Partially lock-free SBT, threshold 1024", () => new PlfTarget(n, 1024), false),
            ("Partially lock-free SBT, threshold 4096", () => new PlfTarget(n, 4096), false),
        };
        // Two lines, so the recorded Markdown results stay within 80 columns.
        Console.WriteLine($"{n} nodes, {Environment.ProcessorCount} logical processors, .NET {Environment.Version},");
        Console.WriteLine("best of 3 runs, million operations per second");
        foreach (var (workload, measure) in new (string, Func<Func<ITarget>, int, double>)[]
        {
            ("Insert only", (create, threads) => InsertOnly(create, keys, threads)),
            ("Read mostly (90% Contains, 10% Attach)", (create, threads) => ReadMostly(create, keys, threads, 2 * n)),
        })
        {
            Console.WriteLine();
            Console.WriteLine($"## {workload}");
            Console.WriteLine();
            Console.WriteLine("| Tree | " + string.Join(" | ", threadCounts.Select(t => $"{t} thread{(t > 1 ? "s" : "")}")) + " |");
            Console.WriteLine("| --- |" + string.Concat(threadCounts.Select(_ => " ---: |")));
            foreach (var (name, create, singleThreadOnly) in targets)
            {
                var cells = threadCounts.Select(t => singleThreadOnly && t > 1 ? "-" : (Best(() => measure(create, t)) / 1e6).ToString("0.00"));
                Console.WriteLine($"| {name} | " + string.Join(" | ", cells) + " |");
            }
        }
    }
}
