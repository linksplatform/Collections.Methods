// Is static polymorphism worth it in C#? C# has no CRTP over classes: generic
// code over reference types is shared, so calls through a class type parameter
// stay virtual. The JIT compiles a separate copy of generic code for every
// struct type argument, so a struct that implements an interface of accessors
// is called directly and can be inlined. This compares the library's abstract
// AbsoluteCircularDoublyLinkedListMethods (dynamic) with a copy of its
// algorithm over such a struct (static), on the same arrays and workload.
// The dynamic list is called in one of three ways (the last argument):
// * sealed: through its sealed class, so the JIT may inline the library methods,
//   which are marked to inline aggressively, and devirtualize their accessor calls.
// * base (default): through the abstract base class, as code that accepts any storage.
// * polymorphic: through the base class, with a second storage type at the same
//   call sites, as when one compiled algorithm serves storages chosen at run time.
// Usage: dotnet run -c Release -- [N] [rounds] [sealed|base|polymorphic]
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Platform.Collections.Methods.Lists;

int n = args.Length > 0 ? int.Parse(args[0]) : 1000;
int rounds = args.Length > 1 ? int.Parse(args[1]) : 20000;
string mode = args.Length > 2 ? args[2] : "base";
bool polymorphic = mode == "polymorphic";

var sealedList = new DynamicList(n);
AbsoluteCircularDoublyLinkedListMethods<uint> dynamicList = sealedList;
AbsoluteCircularDoublyLinkedListMethods<uint> otherDynamicList = new OtherDynamicList(n);
var staticList = new StaticAbsoluteCircularList<ArrayListStorage> { Storage = new ArrayListStorage(n) };

void RunDynamicOn(AbsoluteCircularDoublyLinkedListMethods<uint> list)
{
    for (uint i = 1; i <= n; i++)
    {
        list.AttachAsLast(i);
    }
    for (uint i = 1; i <= n; i++)
    {
        list.Detach(i);
    }
}
void RunSealed()
{
    for (uint i = 1; i <= n; i++)
    {
        sealedList.AttachAsLast(i);
    }
    for (uint i = 1; i <= n; i++)
    {
        sealedList.Detach(i);
    }
}
void RunDynamic()
{
    if (mode == "sealed") { RunSealed(); return; }
    RunDynamicOn(dynamicList);
    if (polymorphic)
    {
        RunDynamicOn(otherDynamicList);
    }
}
void RunStaticOnce()
{
    for (uint i = 1; i <= n; i++)
    {
        staticList.AttachAsLast(i);
    }
    for (uint i = 1; i <= n; i++)
    {
        staticList.Detach(i);
    }
}
void RunStatic()
{
    RunStaticOnce();
    if (polymorphic) // the same work as the dynamic run
    {
        RunStaticOnce();
    }
}

// Both must build the same list.
for (uint i = 1; i <= n; i++) { dynamicList.AttachAsLast(i); staticList.AttachAsLast(i); }
for (uint i = 1; i <= n; i++)
{
    var list = sealedList;
    if (list.NextOf(i) != staticList.Storage.GetNext(i) || list.PreviousOf(i) != staticList.Storage.GetPrevious(i))
    {
        throw new InvalidOperationException($"The lists differ at {i}.");
    }
}
for (uint i = 1; i <= n; i++) { dynamicList.Detach(i); staticList.Detach(i); }

double Measure(Action run)
{
    for (int i = 0; i < rounds / 4; i++) // warm up: tier-1 JIT and PGO
    {
        run();
    }
    var best = double.MaxValue;
    for (int sample = 0; sample < 5; sample++)
    {
        var watch = Stopwatch.StartNew();
        for (int i = 0; i < rounds; i++)
        {
            run();
        }
        best = Math.Min(best, watch.Elapsed.TotalMilliseconds * 1000.0 / rounds);
    }
    return best;
}

var dynamicMicroseconds = Measure(RunDynamic);
var staticMicroseconds = Measure(RunStatic);
var pgo = Environment.GetEnvironmentVariable("DOTNET_TieredPGO") == "0" ? "off" : "on";
Console.WriteLine($"{Environment.Version}, dynamic PGO {pgo}, calls {mode switch { "sealed" => "through the sealed class", "polymorphic" => "through the base class with two storage types", _ => "through the base class" }}, N = {n}, best of 5 samples of {rounds} rounds (attach {n} as last, detach {n}):");
Console.WriteLine($"dynamic (abstract class, virtual accessors): {dynamicMicroseconds:F2} μs");
Console.WriteLine($"static (struct storage, direct accessors):  {staticMicroseconds:F2} μs");
Console.WriteLine($"dynamic / static: {dynamicMicroseconds / staticMicroseconds:F2}");

sealed class DynamicList : AbsoluteCircularDoublyLinkedListMethods<uint>
{
    private readonly uint[] _previous, _next;
    private uint _first, _last, _size;
    public DynamicList(int n) { _previous = new uint[n + 1]; _next = new uint[n + 1]; }
    public uint NextOf(uint element) => GetNext(element);
    public uint PreviousOf(uint element) => GetPrevious(element);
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

// The same storage as a second type, so that the virtual call sites are polymorphic.
sealed class OtherDynamicList : AbsoluteCircularDoublyLinkedListMethods<uint>
{
    private readonly uint[] _previous, _next;
    private uint _first, _last, _size;
    public OtherDynamicList(int n) { _previous = new uint[n + 1]; _next = new uint[n + 1]; }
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

interface IAbsoluteListStorage
{
    uint GetFirst(); uint GetLast(); uint GetSize();
    void SetFirst(uint element); void SetLast(uint element); void SetSize(uint size);
    uint GetPrevious(uint element); uint GetNext(uint element);
    void SetPrevious(uint element, uint previous); void SetNext(uint element, uint next);
}

[SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithm access to a storage.")]
struct ArrayListStorage : IAbsoluteListStorage
{
    private readonly uint[] _previous, _next;
    private uint _first, _last, _size;
    public ArrayListStorage(int n) { _previous = new uint[n + 1]; _next = new uint[n + 1]; _first = _last = _size = 0; }
    public uint GetFirst() => _first;
    public uint GetLast() => _last;
    public uint GetSize() => _size;
    public void SetFirst(uint element) => _first = element;
    public void SetLast(uint element) => _last = element;
    public void SetSize(uint size) => _size = size;
    public uint GetPrevious(uint element) => _previous[element];
    public uint GetNext(uint element) => _next[element];
    public void SetPrevious(uint element, uint previous) => _previous[element] = previous;
    public void SetNext(uint element, uint next) => _next[element] = next;
}

// The algorithm of AbsoluteCircularDoublyLinkedListMethods, line for line, with
// every accessor called on the struct field.
sealed class StaticAbsoluteCircularList<TStorage> where TStorage : struct, IAbsoluteListStorage
{
    // Not readonly: the accessors mutate the struct, and a readonly field would
    // make every call work on a defensive copy and lose the first, last and size.
    public TStorage Storage;
    public void AttachBefore(uint baseElement, uint newElement)
    {
        var baseElementPrevious = Storage.GetPrevious(baseElement);
        Storage.SetPrevious(newElement, baseElementPrevious);
        Storage.SetNext(newElement, baseElement);
        if (baseElement == Storage.GetFirst())
        {
            Storage.SetFirst(newElement);
        }
        Storage.SetNext(baseElementPrevious, newElement);
        Storage.SetPrevious(baseElement, newElement);
        Storage.SetSize(Storage.GetSize() + 1);
    }
    public void AttachAfter(uint baseElement, uint newElement)
    {
        var baseElementNext = Storage.GetNext(baseElement);
        Storage.SetPrevious(newElement, baseElement);
        Storage.SetNext(newElement, baseElementNext);
        if (baseElement == Storage.GetLast())
        {
            Storage.SetLast(newElement);
        }
        Storage.SetPrevious(baseElementNext, newElement);
        Storage.SetNext(baseElement, newElement);
        Storage.SetSize(Storage.GetSize() + 1);
    }
    public void AttachAsFirst(uint element)
    {
        var first = Storage.GetFirst();
        if (first == 0)
        {
            Storage.SetFirst(element);
            Storage.SetLast(element);
            Storage.SetPrevious(element, element);
            Storage.SetNext(element, element);
            Storage.SetSize(Storage.GetSize() + 1);
        }
        else
        {
            AttachBefore(first, element);
        }
    }
    public void AttachAsLast(uint element)
    {
        var last = Storage.GetLast();
        if (last == 0)
        {
            AttachAsFirst(element);
        }
        else
        {
            AttachAfter(last, element);
        }
    }
    public void Detach(uint element)
    {
        var elementPrevious = Storage.GetPrevious(element);
        var elementNext = Storage.GetNext(element);
        if (elementNext == element)
        {
            Storage.SetFirst(0);
            Storage.SetLast(0);
        }
        else
        {
            Storage.SetNext(elementPrevious, elementNext);
            Storage.SetPrevious(elementNext, elementPrevious);
            if (element == Storage.GetFirst())
            {
                Storage.SetFirst(elementNext);
            }
            if (element == Storage.GetLast())
            {
                Storage.SetLast(elementPrevious);
            }
        }
        Storage.SetPrevious(element, 0);
        Storage.SetNext(element, 0);
        Storage.SetSize(Storage.GetSize() - 1);
    }
}
