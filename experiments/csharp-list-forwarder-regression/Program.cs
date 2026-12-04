using System;
using System.Diagnostics;
using System.Linq;
using Platform.Collections.Methods.Lists;
using Platform.Collections.Methods.Tests;
using Platform.Collections.Methods.Trees;

// Usage: dotnet run -c Release -- circular|open|relative-circular|relative-open|sbt|recursionless|avl|sbt-after-all|recursionless-after-all|avl-after-all|sbt-search|recursionless-search|avl-search [N] [rounds] [all|one]
// Prints the median and the minimum time of one attach-and-detach pass over N
// elements of one list or tree (the trees take the random orders of TreeBenchmarks), after a warm-up long enough for tiered compilation and
// dynamic PGO to produce the final code. Each process measures one list, as
// BenchmarkDotNet does: the two lists share a base class, so a process that ran
// both would give its call sites two receiver types and change what PGO sees.
// Before a search, all (the default) attaches the nodes to all three trees, as
// the setup of TreeSearchBenchmarks does, and one only to the searched tree.
// The after-all kinds time the attach and detach of one tree after the setup of
// all three trees, so the profile of the attach and detach code has seen all
// three classes, as in a process that uses several trees.
var kind = args.Length > 0 ? args[0] : "circular";
var n = args.Length > 1 ? int.Parse(args[1]) : 1000;
var rounds = args.Length > 2 ? int.Parse(args[2]) : 31;
var setupAll = (args.Length > 3 ? args[3] : "all") switch
{
    "all" => true,
    "one" => false,
    var setup => throw new ArgumentException($"Unknown setup {setup}."),
};
IList list = kind switch
{
    "circular" => new CircularList(n + 1),
    "open" => new OpenList(n + 1),
    "relative-circular" => new RelativeList(new RelativeCircularList(n + 1, 1)),
    "relative-open" => new RelativeList(new RelativeOpenList(n + 1, 1)),
    "sbt" => CreateTreeList(new SizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n),
    "recursionless" => CreateTreeList(new RecursionlessSizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n),
    "avl" => CreateTreeList(new SizedAndThreadedAVLBalancedTree<uint>(n + 1), tree => tree.Allocate, n),
    "sbt-after-all" => AfterAll(n, () => CreateTreeList(new SizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n)),
    "recursionless-after-all" => AfterAll(n, () => CreateTreeList(new RecursionlessSizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n)),
    "avl-after-all" => AfterAll(n, () => CreateTreeList(new SizedAndThreadedAVLBalancedTree<uint>(n + 1), tree => tree.Allocate, n)),
    "sbt-search" => CreateTreeSearches(n, setupAll, kind)[0],
    "recursionless-search" => CreateTreeSearches(n, setupAll, kind)[1],
    "avl-search" => CreateTreeSearches(n, setupAll, kind)[2],
    _ => throw new ArgumentException($"Unknown list kind {kind}."),
};
Measure(kind, list, n, rounds);
// The method table addresses of the tree classes, to name the class that a type
// guard of the DOTNET_JitDisasm listing tests.
if (Environment.GetEnvironmentVariable("PRINT_TYPE_HANDLES") == "1")
{
    foreach (var type in new[] { typeof(SizeBalancedTree<uint>), typeof(RecursionlessSizeBalancedTree<uint>), typeof(SizedAndThreadedAVLBalancedTree<uint>) })
    {
        Console.WriteLine($"0x{type.TypeHandle.Value:X} {type.Name}");
    }
}

static void Measure(string name, IList list, int n, int rounds)
{
    // A tree pass takes about a hundred times as long as a list pass.
    var passes = Math.Max(1, (list is TreeList or TreeSearch ? 20_000 : 2_000_000) / n);
    var warmup = Stopwatch.StartNew();
    while (warmup.ElapsedMilliseconds < 3000)
    {
        Pass(list, n);
    }
    var times = new double[rounds];
    for (var round = 0; round < rounds; round++)
    {
        var watch = Stopwatch.StartNew();
        for (var pass = 0; pass < passes; pass++)
        {
            Pass(list, n);
        }
        times[round] = watch.Elapsed.TotalNanoseconds / passes;
    }
    Array.Sort(times);
    Console.WriteLine($"{name,-17} N={n,-7} median {times[rounds / 2] / 1000,9:F2} us  min {times[0] / 1000,9:F2} us");
}

static TreeList CreateTreeList<TTree>(TTree tree, Func<TTree, Func<uint>> allocate, int n) where TTree : SizedBinaryTreeMethodsBase<uint> => new(tree, allocate(tree), n);

static TreeSearch CreateTreeSearch<TTree>(TTree tree, Func<TTree, Func<uint>> allocate, int n) where TTree : SizedBinaryTreeMethodsBase<uint> => new(tree, allocate(tree), n);

// The three searches in the order of the setup of TreeSearchBenchmarks; with
// setupAll false only the one that is used gets nodes, so the others are null.
static TreeSearch[] CreateTreeSearches(int n, bool setupAll, string kind)
{
    return new[]
    {
        setupAll || kind == "sbt-search" ? CreateTreeSearch(new SizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n) : null,
        setupAll || kind == "recursionless-search" ? CreateTreeSearch(new RecursionlessSizeBalancedTree<uint>(n + 1), tree => tree.Allocate, n) : null,
        setupAll || kind == "avl-search" ? CreateTreeSearch(new SizedAndThreadedAVLBalancedTree<uint>(n + 1), tree => tree.Allocate, n) : null,
    };
}

static TreeList AfterAll(int n, Func<TreeList> create)
{
    GC.KeepAlive(CreateTreeSearches(n, true, ""));
    return create();
}

static void Pass(IList list, int n)
{
    for (var element = 1u; element <= n; element++)
    {
        list.AttachAsLast(element);
    }
    _ = list.Size;
    for (var element = 1u; element <= n; element++)
    {
        list.Detach(element);
    }
}

interface IList
{
    uint Size { get; }
    void AttachAsLast(uint element);
    void Detach(uint element);
}

// Adapts a relative list to IList with head 0, as ListBenchmarks does.
class RelativeList : IList
{
    private readonly IRelativeList _list;
    public RelativeList(IRelativeList list) => _list = list;
    public uint Size => _list.SizeOf(0);
    public void AttachAsLast(uint element) => _list.AttachAsLast(0, element);
    public void Detach(uint element) => _list.Detach(0, element);
}

// Adapts a tree of the library tests to IList: element i attaches the i-th node of
// one repeatable random order and detaches the i-th node of another, as the
// Random order of TreeBenchmarks does; Size returns the root after the attaches.
class TreeList : IList
{
    private readonly SizedBinaryTreeMethodsBase<uint> _tree;
    private readonly uint[] _attach;
    private readonly uint[] _detach;
    private uint _root;
    // The storages hand out the nodes 1 to n in order.
    public TreeList(SizedBinaryTreeMethodsBase<uint> tree, Func<uint> allocate, int n)
    {
        for (var i = 0; i < n; i++)
        {
            allocate();
        }
        _tree = tree;
        var nodes = Enumerable.Range(1, n).Select(node => (uint)node).ToArray();
        var random = new Random(115);
        _attach = nodes.OrderBy(_ => random.Next()).ToArray();
        _detach = nodes.OrderBy(_ => random.Next()).ToArray();
    }
    public uint Size => _root;
    public void AttachAsLast(uint element) => _tree.Attach(ref _root, _attach[element - 1]);
    public void Detach(uint element) => _tree.Detach(ref _root, _detach[element - 1]);
}

// Adapts the search of TreeSearchBenchmarks to IList: the tree holds the nodes 1
// to n attached in ascending order, AttachAsLast searches for a node, Detach does
// nothing and Size returns the number of nodes found.
class TreeSearch : IList
{
    private readonly SizedBinaryTreeMethodsBase<uint> _tree;
    private readonly uint _root;
    private uint _found;
    public TreeSearch(SizedBinaryTreeMethodsBase<uint> tree, Func<uint> allocate, int n)
    {
        _tree = tree;
        for (var i = 0; i < n; i++)
        {
            tree.Attach(ref _root, allocate());
        }
    }
    public uint Size => _found;
    public void AttachAsLast(uint element) => _found += _tree.Contains(element, _root) ? 1u : 0u;
    public void Detach(uint element)
    {
        // The search changes nothing, so there is nothing to undo.
    }
}

interface IRelativeList
{
    uint SizeOf(uint head);
    void AttachAsLast(uint head, uint element);
    void Detach(uint head, uint element);
}

// The same storage as the list classes and OpenList classes of the library tests.
class CircularList : AbsoluteCircularDoublyLinkedListMethods<uint>, IList
{
    private readonly uint[] _previous;
    private readonly uint[] _next;
    private uint _first;
    private uint _last;
    private uint _size;
    public CircularList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);
    public uint Size => _size;
    protected override uint GetFirst() => _first;
    protected override uint GetLast() => _last;
    protected override uint GetSize() => _size;
    protected override void SetFirst(uint element) => _first = element;
    protected override void SetLast(uint element) => _last = element;
    protected override void SetSize(uint size) => _size = size;
    protected override uint GetPrevious(uint element) => _previous[element];
    protected override uint GetNext(uint element) => _next[element];
    protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;
    protected override void SetNext(uint element, uint next) => _next[element] = next;
}

class OpenList : AbsoluteOpenDoublyLinkedListMethods<uint>, IList
{
    private readonly uint[] _previous;
    private readonly uint[] _next;
    private uint _first;
    private uint _last;
    private uint _size;
    public OpenList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);
    public uint Size => _size;
    protected override uint GetFirst() => _first;
    protected override uint GetLast() => _last;
    protected override uint GetSize() => _size;
    protected override void SetFirst(uint element) => _first = element;
    protected override void SetLast(uint element) => _last = element;
    protected override void SetSize(uint size) => _size = size;
    protected override uint GetPrevious(uint element) => _previous[element];
    protected override uint GetNext(uint element) => _next[element];
    protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;
    protected override void SetNext(uint element, uint next) => _next[element] = next;
}

class RelativeCircularList : RelativeCircularDoublyLinkedListMethods<uint>, IRelativeList
{
    private readonly uint[] _previous;
    private readonly uint[] _next;
    private readonly uint[] _first;
    private readonly uint[] _last;
    private readonly uint[] _size;
    public RelativeCircularList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);
    public uint SizeOf(uint head) => _size[head];
    protected override uint GetFirst(uint headElement) => _first[headElement];
    protected override uint GetLast(uint headElement) => _last[headElement];
    protected override uint GetSize(uint headElement) => _size[headElement];
    protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;
    protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;
    protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;
    protected override uint GetPrevious(uint element) => _previous[element];
    protected override uint GetNext(uint element) => _next[element];
    protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;
    protected override void SetNext(uint element, uint next) => _next[element] = next;
}

class RelativeOpenList : RelativeOpenDoublyLinkedListMethods<uint>, IRelativeList
{
    private readonly uint[] _previous;
    private readonly uint[] _next;
    private readonly uint[] _first;
    private readonly uint[] _last;
    private readonly uint[] _size;
    public RelativeOpenList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);
    public uint SizeOf(uint head) => _size[head];
    protected override uint GetFirst(uint headElement) => _first[headElement];
    protected override uint GetLast(uint headElement) => _last[headElement];
    protected override uint GetSize(uint headElement) => _size[headElement];
    protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;
    protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;
    protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;
    protected override uint GetPrevious(uint element) => _previous[element];
    protected override uint GetNext(uint element) => _next[element];
    protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;
    protected override void SetNext(uint element, uint next) => _next[element] = next;
}
