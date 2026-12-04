using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UncheckedComparison;

internal static class Program
{
    private const int Nodes = 1024;
    private const int Repetitions = 64;
    private const int Samples = 12;

    private static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length == 2 && args[0] == "--worker")
        {
            var assembly = Compilation.Load(File.ReadAllBytes(args[1]), "variant");
            var measurements = new[] { "Ascending", "Descending", "Random" }
                .ToDictionary(order => order, order => Measure(assembly, order));
            Console.WriteLine(JsonSerializer.Serialize(measurements));
            return;
        }
        Compilation.Require(args.Length == 0 || args.SequenceEqual(new[] { "--verify-only" }),
            "Usage: dotnet run --project experiments/UncheckedPerformanceComparison.csproj -c Release -- [--verify-only]");
        Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}; {RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine($"Compiler: Roslyn {typeof(CSharpCompilation).Assembly.GetName().Version}; Release; CheckForOverflowUnderflow=false");
        Console.WriteLine("Tiered compilation: disabled by runtime configuration");
        var root = FindRoot();
        var sources = Compilation.ReadSources(root);
        var blocks = sources.SelectMany(source => source.GetRoot().DescendantNodes()
            .OfType<CheckedStatementSyntax>().Where(node => node.IsKind(SyntaxKind.UncheckedStatement))
            .Select(node => $"{Path.GetRelativePath(root, source.FilePath)}:{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}"))
            .ToArray();
        Console.WriteLine($"Current sources: {sources.Length}; unchecked blocks: {blocks.Length}");
        foreach (var block in blocks)
        {
            Console.WriteLine($"  {block}");
        }
        Compilation.Require(blocks.Length > 0, "The baseline has no unchecked blocks to compare.");
        var baseline = Compilation.Emit(sources);
        var candidate = Compilation.Emit(Compilation.RemoveUnchecked(sources));
        var methodCount = Compilation.AssertEquivalent(baseline, candidate);
        Console.WriteLine($"PASS: {methodCount} method bodies and all metadata except the module GUID are identical.");
        VerifyOverflowAndBounds();
        var withUnchecked = Compilation.Load(baseline, "with-unchecked");
        var withoutUnchecked = Compilation.Load(candidate, "without-unchecked");
        foreach (var order in new[] { "Ascending", "Descending", "Random" })
        {
            var (attach, detach) = Orders(64, order);
            var first = Create(withUnchecked, attach, detach);
            var second = Create(withoutUnchecked, attach, detach);
            Validate(first);
            Validate(second);
            Compilation.Require(Runner(first)(1) == Runner(second)(1), "Variant checksums differ.");
            Console.WriteLine($"PASS: {order} tree invariants after every attach/detach; matching checksums.");
        }
        if (args.Length == 0)
        {
            CompareInSeparateProcesses(baseline, candidate);
        }
        Console.WriteLine("No performance improvement can be attributed to removing unchecked under the current overflow setting: compiled code is identical.");
    }

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "csharp", "Platform.Collections.Methods.sln")))
            {
                return directory.FullName;
            }
        }
        throw new DirectoryNotFoundException("Run the experiment from a build inside the repository.");
    }

    private static void VerifyOverflowAndBounds()
    {
        const string probe = """
            public static class Probe
            {
                public static int Add(int value) { unchecked { return value + 1; } }
                public static int Expression(int value) => unchecked(value + 1);
                public static int Read(int[] values, int index) { unchecked { return values[index]; } }
            }
            """;
        var sources = new[] { CSharpSyntaxTree.ParseText(probe) };
        var stripped = Compilation.RemoveUnchecked(sources);
        var baseline = Compilation.Emit(sources);
        var candidate = Compilation.Emit(stripped);
        Compilation.AssertEquivalent(baseline, candidate);
        foreach (var bytes in new[] { baseline, candidate, Compilation.Emit(sources, checkOverflow: true) })
        {
            var type = Compilation.Load(bytes, Guid.NewGuid().ToString()).GetType("Probe", throwOnError: true)!;
            var add = type.GetMethod("Add")!.CreateDelegate<Func<int, int>>();
            var expression = type.GetMethod("Expression")!.CreateDelegate<Func<int, int>>();
            var read = type.GetMethod("Read")!.CreateDelegate<Func<int[], int, int>>();
            Compilation.Require(add(int.MaxValue) == int.MinValue, "Unchecked addition must wrap.");
            Compilation.Require(expression(int.MaxValue) == int.MinValue, "Unchecked expressions must wrap.");
            Expect<IndexOutOfRangeException>(() => read(new[] { 1 }, 1));
        }
        var checkedBytes = Compilation.Emit(stripped, checkOverflow: true);
        Expect<InvalidOperationException>(() => Compilation.AssertEquivalent(baseline, checkedBytes));
        var checkedType = Compilation.Load(checkedBytes, "checked-control").GetType("Probe", throwOnError: true)!;
        var checkedAdd = checkedType.GetMethod("Add")!.CreateDelegate<Func<int, int>>();
        var checkedExpression = checkedType.GetMethod("Expression")!.CreateDelegate<Func<int, int>>();
        Expect<OverflowException>(() => checkedAdd(int.MaxValue));
        Expect<OverflowException>(() => checkedExpression(int.MaxValue));
        Console.WriteLine("PASS: default arithmetic wraps in both variants; array bounds still throw; /checked+ without unchecked changes IL and throws on overflow.");
    }

    private static void Expect<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }

    private static (uint[] Attach, uint[] Detach) Orders(int count, string order)
    {
        var attach = Enumerable.Range(1, count).Select(value => (uint)value).ToArray();
        if (order == "Descending")
        {
            Array.Reverse(attach);
        }
        var detach = (uint[])attach.Clone();
        if (order == "Random")
        {
            var random = new Random(10);
            random.Shuffle(attach);
            random.Shuffle(detach);
        }
        return (attach, detach);
    }

    private static object Create(Assembly assembly, uint[] attach, uint[] detach) =>
        Activator.CreateInstance(assembly.GetType("UncheckedComparison.TreeWorkload", throwOnError: true)!, attach, detach)!;

    private static Func<int, ulong> Runner(object workload) =>
        workload.GetType().GetMethod("Run")!.CreateDelegate<Func<int, ulong>>(workload);

    private static void Validate(object workload) => workload.GetType().GetMethod("Validate")!.Invoke(workload, null);

    private static double[] Measure(Assembly assembly, string order)
    {
        var (attach, detach) = Orders(Nodes, order);
        var run = Runner(Create(assembly, attach, detach));
        run(16);
        var times = new double[Samples];
        var expected = run(1) * Repetitions;
        for (var sample = 0; sample < Samples; sample++)
        {
            times[sample] = Time(run, expected);
        }
        return times;
    }

    private static void CompareInSeparateProcesses(byte[] baseline, byte[] candidate)
    {
        // Loading both variants into one process can systematically favor one
        // generic instantiation/code layout, even with identical IL. Give each
        // variant a fresh process and reverse process order in the second round.
        var directory = Directory.CreateTempSubdirectory("unchecked-comparison-").FullName;
        var results = new Dictionary<string, List<Dictionary<string, double[]>>>
        {
            ["with"] = new(), ["without"] = new(),
        };
        try
        {
            File.WriteAllBytes(Path.Combine(directory, "with.dll"), baseline);
            File.WriteAllBytes(Path.Combine(directory, "without.dll"), candidate);
            foreach (var variant in new[] { "with", "without", "without", "with" })
            {
                var start = new ProcessStartInfo(Environment.ProcessPath!)
                {
                    RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
                };
                if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet")
                {
                    start.ArgumentList.Add(typeof(Program).Assembly.Location);
                }
                start.ArgumentList.Add("--worker");
                start.ArgumentList.Add(Path.Combine(directory, $"{variant}.dll"));
                using var process = Process.Start(start)!;
                var output = process.StandardOutput.ReadToEnd();
                var error = process.StandardError.ReadToEnd();
                process.WaitForExit();
                Compilation.Require(process.ExitCode == 0, $"Benchmark worker failed: {error}");
                results[variant].Add(JsonSerializer.Deserialize<Dictionary<string, double[]>>(output)!);
                Console.WriteLine($"Worker {variant}: {output.Trim()}");
            }
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
        foreach (var order in new[] { "Ascending", "Descending", "Random" })
        {
            var withTimes = results["with"].SelectMany(result => result[order]).ToArray();
            var withoutTimes = results["without"].SelectMany(result => result[order]).ToArray();
            Console.WriteLine($"{order}: {Nodes} nodes, {Repetitions} repetitions/sample, {withTimes.Length} samples/variant in two fresh processes each");
            Console.WriteLine($"  with unchecked:    {withTimes.Average():F3} +/- {StandardDeviation(withTimes):F3} ms (mean +/- sample SD)");
            Console.WriteLine($"  without unchecked: {withoutTimes.Average():F3} +/- {StandardDeviation(withoutTimes):F3} ms (mean +/- sample SD)");
            Console.WriteLine($"  observed mean change: {(withoutTimes.Average() / withTimes.Average() - 1) * 100:F2}% (timing variation; identical IL)");
        }
    }

    private static double Time(Func<int, ulong> run, ulong expected)
    {
        var start = Stopwatch.GetTimestamp();
        var checksum = run(Repetitions);
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        Compilation.Require(checksum == expected, "Timed workload checksum differs.");
        return elapsed;
    }

    private static double StandardDeviation(double[] values)
    {
        var mean = values.Average();
        return Math.Sqrt(values.Sum(value => (value - mean) * (value - mean)) / (values.Length - 1));
    }
}
