// Stress experiment for the first PartiallyLockFreeSizeBalancedTreeMethods attempt (commit bb183b7).
// Several threads attach distinct nodes concurrently, then the tree is validated.
using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Platform.Collections.Methods.Trees;

class Tree : PartiallyLockFreeSizeBalancedTreeMethods<uint>
{
    public record struct E { public uint Size, Left, Right; }
    public readonly E[] Elements;
    public uint Root;
    public Tree(int capacity, int threshold) : base(threshold) => Elements = new E[capacity];
    protected override ref uint GetLeftReference(uint node) => ref Elements[node].Left;
    protected override ref uint GetRightReference(uint node) => ref Elements[node].Right;
    protected override uint GetLeft(uint node) => Elements[node].Left;
    protected override uint GetRight(uint node) => Elements[node].Right;
    protected override uint GetSize(uint node) => Elements[node].Size;
    protected override void SetLeft(uint node, uint left) => Elements[node].Left = left;
    protected override void SetRight(uint node, uint right) => Elements[node].Right = right;
    protected override void SetSize(uint node, uint size) => Elements[node].Size = size;
    protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first < second;
    protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first > second;
    protected override void PrintNodeValue(uint node, StringBuilder sb) => sb.Append(node);
    protected override void PerformDelayedBalancing()
    {
        if (Root != 0)
        {
            ApplyDelayedBalancing(ref Root);
        }
    }
    public int CountReachable(uint node, int depth = 0)
    {
        if (node == 0)
        {
            return 0;
        }
        if (depth > Elements.Length)
        {
            throw new InvalidOperationException("Cycle detected");
        }
        return 1 + CountReachable(Elements[node].Left, depth + 1) + CountReachable(Elements[node].Right, depth + 1);
    }
}

static class Program
{
    static int Main(string[] args)
    {
        int threads = args.Length > 0 ? int.Parse(args[0]) : 6;
        int perThread = args.Length > 1 ? int.Parse(args[1]) : 5000;
        int rounds = args.Length > 2 ? int.Parse(args[2]) : 10;
        int failures = 0;
        for (int round = 0; round < rounds; round++)
        {
            int n = threads * perThread;
            var tree = new Tree(n + 1, 10);
            var keys = Enumerable.Range(1, n).Select(i => (uint)i).OrderBy(_ => Random.Shared.Next()).ToArray();
            string error = null;
            try
            {
                Parallel.For(0, threads, new ParallelOptions { MaxDegreeOfParallelism = threads }, t =>
                {
                    for (int i = t * perThread; i < (t + 1) * perThread; i++)
                    {
                        tree.Attach(ref tree.Root, keys[i]);
                    }
                });
                var reachable = tree.CountReachable(tree.Root);
                var rootSize = tree.Root == 0 ? 0 : tree.Elements[tree.Root].Size;
                if (reachable != n || rootSize != n)
                {
                    error = $"expected {n} nodes, reachable {reachable}, root size {rootSize}";
                }
                else
                {
                    tree.ValidateSizes(tree.Root);
                }
            }
            // A broken tree shows up as a failed attach (inside AggregateException), a failed validation or a link out of range.
            catch (Exception ex) when (ex is AggregateException or InvalidOperationException or IndexOutOfRangeException)
            {
                error = ex.GetType().Name + ": " + ex.Message.Split('\n')[0];
            }
            if (error != null)
            {
                failures++;
                Console.WriteLine($"round {round}: BROKEN - {error}");
            }
            else
            {
                Console.WriteLine($"round {round}: ok");
            }
        }
        Console.WriteLine($"{failures}/{rounds} rounds produced a broken tree");
        return failures == 0 ? 0 : 1;
    }
}
