// Checks the design used by Platform.Collections.Methods for static and dynamic
// polymorphism in C#:
// 1. A base interface declares instance accessors, static virtual members with
//    defaults and static abstract members (the C++ CRTP "TSelf" pattern).
// 2. A derived interface implements a static abstract member and overrides a
//    static virtual one, so a struct only writes its accessors.
// 3. A struct can still override any static virtual member itself.
// 4. The defaults live in named static functions, so an abstract class can call
//    them from its virtual methods through a private forwarder struct: the same
//    algorithm then serves both the struct (static) and the class (dynamic).
using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

[SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The experiment checks that a structure passed by reference keeps its changes.")]
public interface IBaseTree<TElement, TSelf>
    where TElement : IUnsignedNumber<TElement>
    where TSelf : struct, IBaseTree<TElement, TSelf>
{
    TElement GetRight(TElement node);
    static virtual TElement GetRightest(ref TSelf tree, TElement node) => BaseTreeDefaults.GetRightest<TElement, TSelf>(ref tree, node);
    static abstract string AttachCore(ref TSelf tree, TElement node);
}

public interface IDerivedTree<TElement, TSelf> : IBaseTree<TElement, TSelf>
    where TElement : IUnsignedNumber<TElement>
    where TSelf : struct, IDerivedTree<TElement, TSelf>
{
    // Implements a static abstract member of the base interface in a derived interface.
    static string IBaseTree<TElement, TSelf>.AttachCore(ref TSelf tree, TElement node) => DerivedTreeDefaults.AttachCore<TElement, TSelf>(ref tree, node);
}

[SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The experiment checks that a structure passed by reference keeps its changes.")]
public static class BaseTreeDefaults
{
    public static TElement GetRightest<TElement, TTree>(ref TTree tree, TElement node)
        where TElement : IUnsignedNumber<TElement>
        where TTree : struct, IBaseTree<TElement, TTree>
    {
        var right = tree.GetRight(node);
        while (right != TElement.Zero) { node = right; right = tree.GetRight(node); }
        return node;
    }
}

[SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The experiment checks that a structure passed by reference keeps its changes.")]
public static class DerivedTreeDefaults
{
    public static string AttachCore<TElement, TTree>(ref TTree tree, TElement node)
        where TElement : IUnsignedNumber<TElement>
        where TTree : struct, IDerivedTree<TElement, TTree>
        => "core sees rightest " + TTree.GetRightest(ref tree, node);
}

[SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The experiment checks that a structure passed by reference keeps its changes.")]
public static class TreeMethods
{
    public static string Attach<TElement, TTree>(ref this TTree tree, TElement node)
        where TElement : IUnsignedNumber<TElement>
        where TTree : struct, IBaseTree<TElement, TTree>
        => TTree.AttachCore(ref tree, node);
}

[SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared.")]
public struct Plain : IDerivedTree<uint, Plain>
{
    public int Calls { get; private set; }
    public uint GetRight(uint node) { Calls++; return node < 3 ? node + 1 : 0; }
}

[SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared.")]
public struct Custom : IDerivedTree<uint, Custom>
{
    public uint GetRight(uint node) => 0;
    // Implicitly implements the static virtual member, overriding the default.
    public static uint GetRightest(ref Custom tree, uint node) => 42;
}

public abstract class DynamicTree
{
    protected abstract uint GetRight(uint node);
    protected virtual uint GetRightest(uint node)
    {
        var forwarder = new Forwarder(this);
        return BaseTreeDefaults.GetRightest<uint, Forwarder>(ref forwarder, node);
    }
    public string Attach(uint node)
    {
        var forwarder = new Forwarder(this);
        return forwarder.Attach(node);
    }
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared.")]
    private struct Forwarder : IDerivedTree<uint, Forwarder>
    {
        private readonly DynamicTree _tree;
        public Forwarder(DynamicTree tree) => _tree = tree;
        public uint GetRight(uint node) => _tree.GetRight(node);
        public static uint GetRightest(ref Forwarder forwarder, uint node) => forwarder._tree.GetRightest(node);
    }
}

public sealed class DynamicPlain : DynamicTree
{
    protected override uint GetRight(uint node) => node < 3 ? node + 1 : 0;
}

public sealed class DynamicCustom : DynamicTree
{
    protected override uint GetRight(uint node) => 0;
    protected override uint GetRightest(uint node) => 42;
}

public static class Program
{
    public static int Main()
    {
        var plain = new Plain();
        var custom = new Custom();
        var results = new[]
        {
            ("static plain", plain.Attach(1u), "core sees rightest 3"),
            ("static custom", custom.Attach(1u), "core sees rightest 42"),
            ("dynamic plain", new DynamicPlain().Attach(1u), "core sees rightest 3"),
            ("dynamic custom", new DynamicCustom().Attach(1u), "core sees rightest 42"),
        };
        var failed = 0;
        foreach (var (name, actual, expected) in results)
        {
            var ok = actual == expected;
            failed += ok ? 0 : 1;
            Console.WriteLine($"{name}: {actual} ({(ok ? "ok" : "expected " + expected)})");
        }
        Console.WriteLine($"plain struct accessor calls kept in the caller's copy: {plain.Calls}");
        return failed;
    }
}
