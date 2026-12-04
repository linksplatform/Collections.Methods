using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UncheckedComparison;

// Reuse current sources, including the plain array-backed benchmark tree.
// Only the overflow context changes between the two variants.
internal static class Compilation
{
    private static readonly MetadataReference[] References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
        .Select(path => MetadataReference.CreateFromFile(path)).ToArray();

    internal static SyntaxTree[] ReadSources(string root)
    {
        var library = Path.Join(root, "csharp", "Platform.Collections.Methods");
        var files = Directory.EnumerateFiles(library, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(library, path).Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj"))
            .Append(Path.Join(root, "csharp", "Platform.Collections.Methods.Tests",
                "SizedAndThreadedAVLBalancedTree.cs"))
            .Append(Path.Join(root, "experiments", "unchecked", "TreeWorkload.cs"))
            .OrderBy(path => path, StringComparer.Ordinal);
        return files.Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path)).ToArray();
    }

    internal static SyntaxTree[] RemoveUnchecked(SyntaxTree[] sources)
    {
        var rewriter = new RemoveUncheckedRewriter();
        return sources.Select(source => source.WithRootAndOptions(
            rewriter.Visit(source.GetRoot())!, source.Options)).ToArray();
    }

    internal static byte[] Emit(SyntaxTree[] sources, bool checkOverflow = false)
    {
        var compilation = CSharpCompilation.Create("UncheckedVariant", sources, References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                optimizationLevel: OptimizationLevel.Release, checkOverflow: checkOverflow,
                nullableContextOptions: NullableContextOptions.Enable, deterministic: true));
        using var stream = new MemoryStream();
        var result = compilation.Emit(stream);
        if (!result.Success)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine,
                result.Diagnostics.Where(item => item.Severity == DiagnosticSeverity.Error)));
        }
        return stream.ToArray();
    }

    // Compare every body, its header, locals and exception regions, and the
    // metadata that gives IL tokens their meaning. Only the module GUID differs.
    internal static int AssertEquivalent(byte[] baseline, byte[] candidate)
    {
        using var first = new PEReader(new MemoryStream(baseline));
        using var second = new PEReader(new MemoryStream(candidate));
        var metadata = first.GetMetadataReader();
        var other = second.GetMetadataReader();
        var firstMetadata = first.GetMetadata().GetContent();
        var secondMetadata = second.GetMetadata().GetContent();
        var guidOffset = metadata.GetHeapMetadataOffset(HeapIndex.Guid);
        var guidSize = metadata.GetHeapSize(HeapIndex.Guid);
        Require(guidSize == 16 && guidOffset == other.GetHeapMetadataOffset(HeapIndex.Guid) &&
            guidSize == other.GetHeapSize(HeapIndex.Guid) &&
            firstMetadata.AsSpan(0, guidOffset).SequenceEqual(secondMetadata.AsSpan(0, guidOffset)) &&
            firstMetadata.AsSpan()[(guidOffset + guidSize)..]
                .SequenceEqual(secondMetadata.AsSpan()[(guidOffset + guidSize)..]),
            "Compiled metadata differs beyond the module GUID.");
        var count = 0;
        foreach (var handle in metadata.MethodDefinitions)
        {
            var method = metadata.GetMethodDefinition(handle);
            if (method.RelativeVirtualAddress == 0)
            {
                continue;
            }
            var otherMethod = other.GetMethodDefinition(handle);
            var body = first.GetMethodBody(method.RelativeVirtualAddress);
            var otherBody = second.GetMethodBody(otherMethod.RelativeVirtualAddress);
            Require(body.Size == otherBody.Size &&
                first.GetSectionData(method.RelativeVirtualAddress).GetContent(0, body.Size).AsSpan()
                    .SequenceEqual(second.GetSectionData(otherMethod.RelativeVirtualAddress)
                        .GetContent(0, otherBody.Size).AsSpan()),
                $"Method body differs: {metadata.GetString(method.Name)}.");
            count++;
        }
        Require(count > 0, "No method bodies were compared.");
        return count;
    }

    internal static Assembly Load(byte[] bytes, string name)
    {
        var context = new AssemblyLoadContext(name, isCollectible: true);
        context.Resolving += (_, assemblyName) => AssemblyLoadContext.Default.LoadFromAssemblyName(assemblyName);
        using var stream = new MemoryStream(bytes);
        return context.LoadFromStream(stream);
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private sealed class RemoveUncheckedRewriter : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitCheckedStatement(CheckedStatementSyntax node) =>
            node.IsKind(SyntaxKind.UncheckedStatement) ? Visit(node.Block) : base.VisitCheckedStatement(node);

        public override SyntaxNode? VisitCheckedExpression(CheckedExpressionSyntax node) =>
            node.IsKind(SyntaxKind.UncheckedExpression)
                ? SyntaxFactory.ParenthesizedExpression((ExpressionSyntax)Visit(node.Expression)!)
                : base.VisitCheckedExpression(node);
    }
}
