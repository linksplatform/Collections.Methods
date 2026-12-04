[![Codacy Badge](https://api.codacy.com/project/badge/Grade/93884a3e5b184aafbf9e900369766972)](https://app.codacy.com/gh/linksplatform/Collections.Methods?utm_source=github.com&utm_medium=referral&utm_content=linksplatform/Collections.Methods&utm_campaign=Badge_Grade_Settings)
[![CodeFactor](https://www.codefactor.io/repository/github/linksplatform/collections.methods/badge)](https://www.codefactor.io/repository/github/linksplatform/collections.methods)
[![CodeQL](https://github.com/linksplatform/Collections.Methods/actions/workflows/codeql.yml/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions/workflows/codeql.yml)
[![XML documentation](https://github.com/linksplatform/Collections.Methods/actions/workflows/xml-docs.yml/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions/workflows/xml-docs.yml)

| [![Actions Status](https://github.com/linksplatform/Collections.Methods/workflows/csharp/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions?workflow=csharp) | [![NuGet Version and Downloads count](https://img.shields.io/nuget/v/Platform.Collections.Methods?label=nuget&style=flat)](https://www.nuget.org/packages/Platform.Collections.Methods) | C# |
| --- | --- | --- |
| [![Actions Status](https://github.com/linksplatform/Collections.Methods/workflows/Test%20cpp/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions?workflow=Test%20cpp) | [![NuGet Version and Downloads count](https://img.shields.io/nuget/v/Platform.Collections.Methods.TemplateLibrary?label=nuget&style=flat)](https://www.nuget.org/packages/Platform.Collections.Methods.TemplateLibrary) | __C++__ |

# [Collections.Methods](https://github.com/linksplatform/Collections.Methods)

LinksPlatform's Platform.Collections.Methods Class Library.

Namespaces:
[Platform.Collections.Methods.Lists](https://linksplatform.github.io/Collections.Methods/csharp/api/Platform.Collections.Methods.Lists.html),
[Platform.Collections.Methods.Trees](https://linksplatform.github.io/Collections.Methods/csharp/api/Platform.Collections.Methods.Trees.html)

Forked from: [Konard/LinksPlatform/Platform/Platform.Data.Core/Collections](https://github.com/Konard/LinksPlatform/tree/b6866f278712c317b4c895e27e49f2d0b3fe561f/Platform/Platform.Data.Core/Collections)

NuGet package: [Platform.Collections.Methods](https://www.nuget.org/packages/Platform.Collections.Methods)

Use version `2.0.0` or later on .NET 10 LTS and .NET 11. It supports the
`Platform.Collections.Methods.Trees` and `Platform.Collections.Methods.Lists`
namespaces used in `0.7.3`. The old `1.0.0` package is unlisted. Exact version
references can still restore it, so update those references explicitly. Pin
`0.7.3` while waiting for `2.0.0` to appear on NuGet or if you target .NET 7.

Version `1.1.0` adds the C# struct interfaces for static polymorphism while
keeping the abstract class API. The C++ package version `0.5.0` adds the
dynamic counterparts of all CRTP tree and list methods.

## [Documentation](https://linksplatform.github.io/Collections.Methods)

[PDF file](https://linksplatform.github.io/Collections.Methods/csharp/Platform.Collections.Methods.pdf)
with code for e-readers.

The
[C# workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/csharp.yml)
builds the DocFX site on every pull request and publishes it from `main`,
including the
[API documentation PDF](https://linksplatform.github.io/Collections.Methods/csharp/Platform.Collections.Methods.Documentation.pdf).

The
[C++ API documentation](https://linksplatform.github.io/Collections.Methods/cpp/)
is generated from the same comments by Doxygen. The
[XML documentation workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/xml-docs.yml)
builds and validates it on every pull request and publishes it from `main`.

Every public and protected C# and C++ type and member, in the libraries, tests,
benchmarks and examples, has XML documentation comments with an English and a
Russian `<para>`. The
[XML documentation workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/xml-docs.yml)
keeps it so:

* `node .github/scripts/check-xml-docs.mjs` checks that every `///` comment is
  well-formed XML with a `<summary>`, that every `<summary>`, `<param>`,
  `<typeparam>`, `<returns>` and `<remarks>` has an English and then a Russian
  paragraph, and that every generic type parameter has a `<typeparam>`;
* `.github/scripts/check-doxygen-coverage.sh` runs the pinned Doxygen release
  with the repository
  [`Doxyfile`](https://github.com/linksplatform/Collections.Methods/blob/main/Doxyfile)
  and fails on any undocumented element, parameter or return value;
* `.github/scripts/build-cpp-docs.sh` builds the C++ API documentation, failing
  on any Doxygen warning, with `.github/scripts/doxygen-para-filter.mjs` keeping
  the English and the Russian descriptions of parameters and return values on
  separate lines, and `.github/scripts/validate-cpp-docs.sh` checks its pages,
  including those descriptions, before they are uploaded and again before they
  are published.

Every C# project also sets `GenerateDocumentationFile`, so
`dotnet build -warnaserror` fails on a missing comment (CS1591).

## Depend on

* [Platform.Numbers](https://github.com/linksplatform/Numbers)

## Dependent libraries

* [Platform.Data.Doublets](https://github.com/linksplatform/Data.Doublets)

## Trees

* `SizeBalancedTreeMethods` runs Chen's recursive *Maintain* on the way back
  from every attach and detach. Its height is at most the AVL bound
  1.44 log₂(n + 2).
* `RecursionlessSizeBalancedTreeMethods` makes the same rotations as the
  recursive tree, without recursion: the attach path is remembered while
  descending and only its nodes are maintained. It builds identical trees to
  `SizeBalancedTreeMethods`.
* `SizedAndThreadedAVLBalancedTreeMethods` keeps AVL balance factors and
  threaded leaves. Its height is at most the AVL bound.

Every node `t` of a size balanced tree satisfies Chen's property:
`size(t.left) >= size(t.right.left), size(t.right.right)` and
`size(t.right) >= size(t.left.left), size(t.left.right)`. Trees that an older
version left unbalanced are rebuilt once, in linear time, when an attach or
detach passes more levels than any size balanced tree of their size has.

## Lists

The four doubly linked lists keep `previous` and `next` links in every
element:

* `Absolute*` lists keep one list: its first and last element and its size
  are stored once, for example in fields.
* `Relative*` lists keep a list per head element, so one storage can hold many
  lists, for example the lists of all links that share a source.
* `*Circular*` lists link the last element back to the first one; `*Open*`
  lists end with 0 on both sides.

Attach and detach are O(1) for all of them.

## Choosing a structure

The [benchmarks](https://github.com/linksplatform/Collections.Methods#benchmarks)
below measure these trade-offs:

* Use `SizedAndThreadedAVLBalancedTreeMethods` when nodes are attached and
  detached more often than searched: it attaches and detaches in 0.43–0.77 of
  the time of the size balanced tree. Its threads also give the inheritor the
  next and previous node (`GetNext`, `GetPrevious`) without a stack. The price
  is 16 instead of 12 bytes per `uint` node (a balance factor and two thread
  flags) and searches that take 1.11–1.73 times as long, because every step checks
  a thread flag.
* Use `SizeBalancedTreeMethods` when searches dominate or memory matters: it
  searches as fast as the recursionless tree and faster than the AVL tree,
  stores only left, right and size, and attaches and detaches in 0.68–0.87 of
  the time of the recursionless tree.
* Use `RecursionlessSizeBalancedTreeMethods` when the stack is limited or the
  tree comes from data that other code may have linked badly: it builds the
  same trees as `SizeBalancedTreeMethods` and searches as fast, but its stack
  use does not depend on the tree, for 1.14–1.47 times the attach and detach
  time.
* Use a list when the order of the elements is the order they were added in
  and no search by key is needed: its attach and detach are O(1), 21 to 199 times
  faster than those of a tree with 1000 elements. The
  `*Open*` lists are about 0.8 of the time of the `*Circular*` ones.

## Static and dynamic versions

Both languages offer every tree and list in two versions that run one
implementation of the algorithm: a static version, whose accessor calls the
compiler resolves at compile time and usually inlines, and a dynamic version,
whose accessors are virtual so that one compiled algorithm serves storages
chosen at run time.

| Structure | C++ static (CRTP) | C++ dynamic (virtual) | C# static (struct) | C# dynamic (abstract class) |
| --- | --- | --- | --- | --- |
| Size balanced tree | `SizeBalancedTreeMethods<TSelf, TElement>` | `DynamicSizeBalancedTreeMethods<TElement>` | `ISizeBalancedTreeMethods<TSelf, TElement>` | `SizeBalancedTreeMethods<TElement>` |
| Recursionless size balanced tree | `RecursionlessSizeBalancedTreeMethods<TSelf, TElement>` | `DynamicRecursionlessSizeBalancedTreeMethods<TElement>` | `IRecursionlessSizeBalancedTreeMethods<TSelf, TElement>` | `RecursionlessSizeBalancedTreeMethods<TElement>` |
| AVL tree | `SizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>` | `DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>` | `ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>` | `SizedAndThreadedAVLBalancedTreeMethods<TElement>` |
| Absolute circular list | `AbsoluteCircularDoublyLinkedListMethods<TSelf, TElement>` | `DynamicAbsoluteCircularDoublyLinkedListMethods<TElement>` | `IAbsoluteCircularDoublyLinkedListMethods<TElement>` | `AbsoluteCircularDoublyLinkedListMethods<TElement>` |
| Absolute open list | `AbsoluteOpenDoublyLinkedListMethods<TSelf, TElement>` | `DynamicAbsoluteOpenDoublyLinkedListMethods<TElement>` | `IAbsoluteOpenDoublyLinkedListMethods<TElement>` | `AbsoluteOpenDoublyLinkedListMethods<TElement>` |
| Relative circular list | `RelativeCircularDoublyLinkedListMethods<TSelf, TElement>` | `DynamicRelativeCircularDoublyLinkedListMethods<TElement>` | `IRelativeCircularDoublyLinkedListMethods<TElement>` | `RelativeCircularDoublyLinkedListMethods<TElement>` |
| Relative open list | `RelativeOpenDoublyLinkedListMethods<TSelf, TElement>` | `DynamicRelativeOpenDoublyLinkedListMethods<TElement>` | `IRelativeOpenDoublyLinkedListMethods<TElement>` | `RelativeOpenDoublyLinkedListMethods<TElement>` |

### The C++ versions

Every C++ methods class is a CRTP template: `SizeBalancedTreeMethods<TSelf,
TElement>` reaches the storage of the nodes through
`Platform::Interfaces::Polymorph<TSelf>`, so the compiler resolves every
accessor (`GetLeft`, `SetSize`, ...) at compile time and usually inlines it.
Each class also has a dynamic version that instantiates the same template with
itself as `TSelf` and declares the accessors pure virtual. A storage chooses by
its base class, and the accessors stay the same; a storage that takes the base
as a template parameter, as the test trees do, offers both:

```cpp
using namespace Platform::Collections::Methods::Trees;

// Static: no virtual table, every accessor call is a direct (inlined) call.
class Tree : public SizeBalancedTreeMethods<Tree, std::uint32_t> { /* accessors */ };

// Dynamic: one compiled algorithm for storages chosen at run time.
class AnyTree : public DynamicSizeBalancedTreeMethods<std::uint32_t> { /* accessors and PrintNodeValue with override */ };
std::unique_ptr<DynamicSizeBalancedTreeMethods<std::uint32_t>> tree = std::make_unique<AnyTree>();
```

The dynamic trees also make virtual the members that are virtual in C#
(`GetLeftOrDefault`, `GetRightOrDefault`, `GetLeftest`, `GetRightest`,
`GetNext`, `GetPrevious`, `Contains`, `ClearNode`, `BeforeAttach`,
`AttachCore`, `AfterAttach`, `DetachCore`, `ValidateTree` and `PrintNode`), so
an inheritor overrides them as in C#, and declare `PrintNodeValue` pure
virtual, as it is abstract in C#. A static tree replaces the same members by
declaring them in `TSelf`, because the algorithm calls all of them through
`this->object()`; it implements `PrintNodeValue` only if it prints its nodes,
because a member of a template is compiled only when it is used.

### The C# versions

The abstract classes stay as they were, so the Links Platform packages that
inherit from them need no change. The static version is a `struct` that
implements an interface with C# 11 static abstract and static virtual members,
the C# counterpart of CRTP: the struct passes itself as `TSelf`, and the
generic methods of `SizedBinaryTreeExtensions` and of the
`*DoublyLinkedListExtensions` classes, which take the struct by reference, are
compiled for that struct, so the JIT calls its accessors directly and can
inline them. The abstract classes call the same generic methods through an
internal struct that forwards to their abstract and virtual members, so both
versions share one implementation of every algorithm:

```csharp
using Platform.Collections.Methods.Trees;

// Static: the accessors are public instance methods of the struct.
struct Tree : ISizeBalancedTreeMethods<Tree, uint> { /* accessors */ }

var tree = new Tree(/* storage */);
uint root = 0;
tree.Attach(ref root, 1u); // SizedBinaryTreeExtensions.Attach, no virtual calls

// Dynamic: the abstract class, as before.
class AnyTree : SizeBalancedTreeMethods<uint> { /* accessors with override */ }
```

The members that a C# class overrides (`GetLeftOrDefault`, ..., `BeforeAttach`,
`AttachCore`, `AfterAttach`, `DetachCore`, `ValidateTree` and `PrintNode`) are
static virtual members of the tree interfaces, so a struct replaces one by
declaring a public static method with the same signature that takes the tree by
reference, as `StructSizeBalancedTree` in the tests does with `BeforeAttach` and
`AfterAttach` to count its attaches like `attachCount`. A list struct
implements the accessors of `IAbsoluteDoublyLinkedListMethods<TElement>` or
`IRelativeDoublyLinkedListMethods<TElement>`; the interface of the list kind
adds no members and chooses its extension methods, `AttachBefore`,
`AttachAfter`, `AttachAsFirst`, `AttachAsLast` and `Detach`.

The tree classes search, attach and detach through separate instantiations of
the internal struct, so .NET dynamic PGO profiles the virtual calls of these
operations of each class apart, as it did when every class had its own methods;
with one shared instantiation, a process that used two tree classes optimized
the calls of one class for the other and ran up to about twice as long.

### Parity

C++ has every feature of the C# trees: `PrintNodes` and `PrintNode` print a
tree in the same format (a node per line in key order, a tab per level,
`22 s3` for node 22 of size 3, and the balance and threads of the AVL tree),
and `BeforeAttach` and `AfterAttach` are called at the start and the end of
every attach. Two differences remain on purpose:

* The C# tree class counts its attaches in the protected field `attachCount`;
  the C++ tree and the C# tree struct add no field, so that a tree stays as
  small as its accessors (the C++ tests check its size with `static_assert`).
  A tree that needs the counter keeps it in the hooks, as `TreeWithAttachCounter`
  in the C++ tests and `StructSizeBalancedTree` in the C# tests do.
* The C# validation mode also writes the tree before and after each change with
  `Debug.WriteLine`, which a debugger shows. The C++ validation mode only
  validates, so a storage need not implement `PrintNodeValue` for it; call
  `PrintNodes` to see a tree.

### Which to choose

Prefer the static versions: they make no virtual calls and need no virtual
table pointer (C++) or object (C#). Choose a dynamic version only when the
storage is chosen at run time or has to be used through a reference to a base
class. The difference is checked:

* `cpp/check-dispatch.sh` compiles every tree and list operation on both
  versions and counts the indirect calls in the disassembly of each operation
  and of every function that it reaches through direct calls and through the
  called slots of its virtual tables. CI (gcc and clang, `-O2`) fails if a
  static operation reaches one. The dynamic operations reach 7 (search) to 175
  (AVL detach) virtual call sites each, 808 in all, with g++ 13.3, and 4 to
  146, 620 in all, with clang 18.1; the static ones reach none.
* The tests of both languages run the same tree and list tests on both
  versions and check that both build the same trees, and the C++ tests run one
  compiled dynamic algorithm on storages chosen at run time. They also derive
  from each dynamic tree, override every virtual member and check that the
  algorithm calls the overrides; the C# tests also replace `BeforeAttach` and
  `AfterAttach` in a struct.
* The [static and dynamic polymorphism
  benchmarks](https://github.com/linksplatform/Collections.Methods#static-and-dynamic-polymorphism)
  run the same workload on both versions in both languages. The C# dynamic
  benchmark structures are classes that keep the static benchmark struct in a
  field and forward every accessor to it, so both versions use the same
  storage and comparisons and differ only in the dispatch.

Static dispatch is not a promise of faster C# code: the JIT can devirtualize
class calls, and passing a struct by reference can limit other optimizations.
In the recorded run the C# dynamic absolute circular list at N = 100000 was
faster (dynamic/static = 0.70); all other C# cases favored static dispatch.
All measured C++ cases favored static dispatch. Compare the versions on the
intended runtime and workload.

## Memory

The methods store nothing per node: the inheritor decides where the fields of
a node live (an array, memory mapped file and so on) and the methods read and
write them through abstract accessors. The bytes per node are those of the
test and benchmark storages, which keep the fields in an array of structs;
they double for `ulong` nodes.

| Structure | Fields of a node | Bytes per node (`uint`) | Memory besides the nodes |
| --- | --- | --- | --- |
| `SizeBalancedTreeMethods` | left, right, size | 12 | one stack frame per level of the path, at most 1.44 log₂(n + 2) levels |
| `RecursionlessSizeBalancedTreeMethods` | left, right, size | 12 | a reused path of steps (parent and two flags, 8 bytes for `uint`): C# allocates 64 + 8 steps with the tree and doubles them when a path is longer; C++ grows a `std::vector` on the first attach |
| `SizedAndThreadedAVLBalancedTreeMethods` | left, right, size, balance, two thread flags | 16 | a path of 11 · sizeof(TElement) + 4 nodes (192 bytes for `uint`): a field array allocated with the tree in C#, a `std::array` on the stack in C++ |
| Doubly linked lists | previous, next | 8 | first, last and size once (`Absolute*`) or per head element (`Relative*`) |

Attach and detach allocate nothing on the heap once the path buffers have
grown to the height of the tree; the tests count the allocated bytes in both
languages to prove it.

## Limits

* Nodes are the numbers 1..`TElement.MaxValue`, 0 means no node. A tree or a
  list holds at most 255 `byte`, 65 535 `ushort`, 4 294 967 295 `uint` or
  2⁶⁴ − 1 `ulong` nodes, and the size of a tree always fits in `TElement`.
  The tests fill `byte` trees with all 255 nodes. In practice the storage is
  the limit: 4 294 967 295 `uint` nodes take 48 GiB in the size balanced tree
  storage above.
* A tree of n nodes is at most 1.44 log₂(n + 2) levels high, which is 91
  levels for 2⁶⁴ − 1 nodes, so search, attach and detach are O(log n) in the
  worst case.
* Keys must be unique. The AVL tree refuses to attach a node whose key is in
  the tree; the size balanced trees attach it, but cannot detach nodes whose
  key is shared and throw `InvalidOperationException`.
* Detaching a node that is not in the tree throws `InvalidOperationException`
  and leaves the tree intact.
* A tree that other code linked deeper than any balanced tree: the size
  balanced trees rebuild it on the next attach or detach (the recursive tree
  recurses along that path once, so prefer the recursionless tree for such
  data); the AVL tree throws `IndexOutOfRangeException` in C# and
  `std::out_of_range` in C++ instead of overflowing its path.
* An instance is not thread-safe: the recursionless and AVL trees reuse their
  path buffers, and all structures write the nodes. Use an instance per
  thread or a lock.

## Tests

The C# and C++ tests run on every pull request and on `main`
([csharp](https://github.com/linksplatform/Collections.Methods/blob/main/.github/workflows/csharp.yml),
[Test cpp](https://github.com/linksplatform/Collections.Methods/blob/main/.github/workflows/cpp-test.yml)).
They check after every attach and detach that the trees keep their sizes, order
and balance property, that the height stays within the AVL bound, that the
recursive and the recursionless tree build identical trees with the minimum
number of rotations, and that every line of the libraries is executed (100%
line coverage for C# and C++).

`ValidateTree(root)` checks a whole tree like
[`g_tree_node_check`](https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388)
of GLib and throws (`InvalidOperationException` in C#, `std::runtime_error` in
C++) with the first broken rule: the size of every node, the order of the
nodes (equal keys are allowed only in the size balanced trees), the size
balanced property, and for the AVL tree the balance of every node (the height
of the right subtree minus the height of the left one, within -1..1) and the
threads (the left thread of a node points to the previous node and the right
thread to the next one, 0 at both ends). The tests run it after every attach
and detach, and check that it reports each broken rule. The tests also run
with `ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION`, which makes every tree validate
itself after each change:

```sh
cd csharp && dotnet test -c Release -p:TreeValidation=true
TREE_VALIDATION=1 BUILD_TYPE=Debug SANITIZERS='address;undefined' cpp/build-and-test.sh
```

The trees pay nothing for being inspected. The library has no counters or logs
for tests, and its attach hooks do nothing unless a tree replaces them: the
test trees inherit from the library trees and count rotations and size reads
in the node accessors (`GetSize`, `SetLeft`, `SetRight`) that every tree
implements anyway. `LeftRotate` and `RightRotate`
stay non-virtual in C#, and in C++ the test trees shadow them through CRTP,
which compiles to direct calls. The validation mode is a compile-time switch,
so it costs nothing when it is off.

## Benchmarks

The [unchecked performance comparison](https://github.com/linksplatform/Collections.Methods/blob/main/PERFORMANCE_ANALYSIS.md)
checks the current C# sources with and without explicit `unchecked` blocks.
Both variants emit identical IL under the default overflow settings. The
earlier claim of a 2–9% speedup is withdrawn; the existing blocks remain.

The benchmarks compare the three trees with each other and the four lists with
each other, in C# ([BenchmarkDotNet](https://benchmarkdotnet.org)) and C++
([Google Benchmark](https://github.com/google/benchmark)), with the same
storages as the tests: time and allocated bytes of attach and detach, of
search, and the memory of the storage itself. Shared runners are noisy, so
they run only on request: Actions >
[Benchmarks](https://github.com/linksplatform/Collections.Methods/actions/workflows/benchmarks.yml)
\> Run workflow. The run summary shows the tables below for that run; with
`commit-results` the workflow also commits them to this README and to
[benchmarks/results.json](https://github.com/linksplatform/Collections.Methods/blob/main/benchmarks/results.json).
Locally:

```sh
cd csharp && dotnet run -c Release --project Platform.Collections.Methods.Benchmarks -- --filter '*' --exporters json
BENCHMARKS=1 cpp/build-and-test.sh && cpp/build/bin/Platform.Collections.Methods.Benchmarks --benchmark_out=cpp.json --benchmark_out_format=json
node .github/scripts/render-benchmarks.mjs normalize --csharp csharp/BenchmarkDotNet.Artifacts/results --cpp cpp.json
node .github/scripts/render-benchmarks.mjs readme
```

The C# allocated column comes from BenchmarkDotNet's MemoryDiagnoser, which
also counts what the runtime allocates for itself (JIT, timers) during the
measurement and divides it by the invocations; the long benchmarks run few
invocations, so this noise shows as a few dozen bytes. The tests above prove
that attach and detach allocate nothing in both languages.

<!-- benchmarks:start -->
<!-- Generated by render-benchmarks.mjs from benchmarks/results.json. -->

Run the [Benchmarks
workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/benchmarks.yml)
with commit-results to update these results, which come from:

* C#: .NET 8.0.34 (8.0.3426.52217), BenchmarkDotNet 0.14.0, Ubuntu 24.04.5 LTS
  (Noble Numbat), AMD EPYC 9V45, 4 logical cores ([Benchmarks workflow
  run](https://github.com/linksplatform/Collections.Methods/actions/runs/47346614151)
  of commit `ca7433d` on 2026-12-04).
* C++: g++ (Ubuntu 13.3.0-6ubuntu2~24.04.1) 13.3.0, Google Benchmark v1.9.1, 4
  CPUs at 3705 MHz ([Benchmarks workflow
  run](https://github.com/linksplatform/Collections.Methods/actions/runs/47325919529)
  of commit `8b89d49` on 2026-12-04).

Mean is the time of one invocation, which handles all N nodes; ratio compares it
with the first structure of the same table, language and parameters; allocated
is the heap memory one invocation allocates. Shared runners are noisy, so
compare ratios rather than absolute times, and measure on your own hardware for
decisions.

### Trees: attach and detach

Attaches the nodes 1..N to an empty tree in the given order, then detaches all
of them (in another random order for Random).

| N | Order | Tree | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1000 | Ascending | SizeBalancedTree | 324 μs | 1.00 | 0 B | 91.4 μs | 1.00 | 0 B |
| 1000 | Ascending | RecursionlessSizeBalancedTree | 381 μs | 1.18 | 0 B | 124 μs | 1.35 | 0 B |
| 1000 | Ascending | SizedAndThreadedAVLBalancedTree | 201 μs | 0.62 | 0 B | 59.2 μs | 0.65 | 0 B |
| 1000 | Descending | SizeBalancedTree | 330 μs | 1.00 | 0 B | 90.3 μs | 1.00 | 0 B |
| 1000 | Descending | RecursionlessSizeBalancedTree | 384 μs | 1.16 | 0 B | 120 μs | 1.33 | 0 B |
| 1000 | Descending | SizedAndThreadedAVLBalancedTree | 203 μs | 0.61 | 0 B | 58.5 μs | 0.65 | 0 B |
| 1000 | Random | SizeBalancedTree | 389 μs | 1.00 | 0 B | 96.2 μs | 1.00 | 0 B |
| 1000 | Random | RecursionlessSizeBalancedTree | 569 μs | 1.46 | 1 B | 114 μs | 1.18 | 0 B |
| 1000 | Random | SizedAndThreadedAVLBalancedTree | 301 μs | 0.77 | 0 B | 63.1 μs | 0.66 | 0 B |
| 100000 | Ascending | SizeBalancedTree | 54.3 ms | 1.00 | 74 B | 20.5 ms | 1.00 | 0 B |
| 100000 | Ascending | RecursionlessSizeBalancedTree | 63.9 ms | 1.18 | 92 B | 23.9 ms | 1.17 | 0 B |
| 100000 | Ascending | SizedAndThreadedAVLBalancedTree | 29 ms | 0.53 | 23 B | 8.74 ms | 0.43 | 0 B |
| 100000 | Descending | SizeBalancedTree | 54.4 ms | 1.00 | 74 B | 21.4 ms | 1.00 | 0 B |
| 100000 | Descending | RecursionlessSizeBalancedTree | 62.3 ms | 1.14 | 82 B | 24.6 ms | 1.15 | 0 B |
| 100000 | Descending | SizedAndThreadedAVLBalancedTree | 27.7 ms | 0.51 | 23 B | 10 ms | 0.47 | 0 B |
| 100000 | Random | SizeBalancedTree | 71 ms | 1.00 | 105 B | 34.1 ms | 1.00 | 0 B |
| 100000 | Random | RecursionlessSizeBalancedTree | 104 ms | 1.47 | 147 B | 44.6 ms | 1.31 | 0 B |
| 100000 | Random | SizedAndThreadedAVLBalancedTree | 50.9 ms | 0.72 | 74 B | 25.3 ms | 0.74 | 0 B |

### Trees: search

Looks every one of the N nodes up (Contains) in a tree built by attaching them
in the given order.

| N | Order | Tree | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1000 | Ascending | SizeBalancedTree | 11.1 μs | 1.00 | 0 B | 6.2 μs | 1.00 | 0 B |
| 1000 | Ascending | RecursionlessSizeBalancedTree | 11 μs | 1.00 | 0 B | 6.13 μs | 0.99 | 0 B |
| 1000 | Ascending | SizedAndThreadedAVLBalancedTree | 18.9 μs | 1.70 | 0 B | 7.98 μs | 1.29 | 0 B |
| 1000 | Descending | SizeBalancedTree | 11.6 μs | 1.00 | 0 B | 5.85 μs | 1.00 | 0 B |
| 1000 | Descending | RecursionlessSizeBalancedTree | 11.2 μs | 0.96 | 0 B | 5.8 μs | 0.99 | 0 B |
| 1000 | Descending | SizedAndThreadedAVLBalancedTree | 19.4 μs | 1.67 | 0 B | 7.46 μs | 1.28 | 0 B |
| 1000 | Random | SizeBalancedTree | 11.3 μs | 1.00 | 0 B | 8.21 μs | 1.00 | 0 B |
| 1000 | Random | RecursionlessSizeBalancedTree | 11.4 μs | 1.01 | 0 B | 8.22 μs | 1.00 | 0 B |
| 1000 | Random | SizedAndThreadedAVLBalancedTree | 19.5 μs | 1.73 | 0 B | 9.6 μs | 1.17 | 0 B |
| 100000 | Ascending | SizeBalancedTree | 4.35 ms | 1.00 | 6 B | 3.48 ms | 1.00 | 0 B |
| 100000 | Ascending | RecursionlessSizeBalancedTree | 4.16 ms | 0.96 | 6 B | 3.44 ms | 0.99 | 0 B |
| 100000 | Ascending | SizedAndThreadedAVLBalancedTree | 5.62 ms | 1.29 | 6 B | 5.52 ms | 1.59 | 0 B |
| 100000 | Descending | SizeBalancedTree | 4.11 ms | 1.00 | 6 B | 3.43 ms | 1.00 | 0 B |
| 100000 | Descending | RecursionlessSizeBalancedTree | 4.07 ms | 0.99 | 6 B | 3.42 ms | 1.00 | 0 B |
| 100000 | Descending | SizedAndThreadedAVLBalancedTree | 5.71 ms | 1.39 | 6 B | 5.09 ms | 1.49 | 0 B |
| 100000 | Random | SizeBalancedTree | 9.83 ms | 1.00 | 12 B | 8.44 ms | 1.00 | 0 B |
| 100000 | Random | RecursionlessSizeBalancedTree | 9.55 ms | 0.97 | 12 B | 8.4 ms | 1.00 | 0 B |
| 100000 | Random | SizedAndThreadedAVLBalancedTree | 11.7 ms | 1.19 | 12 B | 9.34 ms | 1.11 | 0 B |

### Lists: attach and detach

Attaches the elements 1..N to an empty list as last ones, then detaches all of
them from the first one.

| N | List | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1000 | AbsoluteCircularDoublyLinkedList | 3.51 μs | 1.00 | 0 B | 2.73 μs | 1.00 | 0 B |
| 1000 | AbsoluteOpenDoublyLinkedList | 2.86 μs | 0.81 | 0 B | 2.2 μs | 0.81 | 0 B |
| 1000 | RelativeCircularDoublyLinkedList | 5.27 μs | 1.50 | 0 B | 2.73 μs | 1.00 | 0 B |
| 1000 | RelativeOpenDoublyLinkedList | 4.08 μs | 1.16 | 0 B | 2.19 μs | 0.80 | 0 B |
| 100000 | AbsoluteCircularDoublyLinkedList | 342 μs | 1.00 | 0 B | 274 μs | 1.00 | 0 B |
| 100000 | AbsoluteOpenDoublyLinkedList | 292 μs | 0.85 | 0 B | 219 μs | 0.80 | 0 B |
| 100000 | RelativeCircularDoublyLinkedList | 643 μs | 1.88 | 1 B | 274 μs | 1.00 | 0 B |
| 100000 | RelativeOpenDoublyLinkedList | 506 μs | 1.48 | 1 B | 219 μs | 0.80 | 0 B |

### Memory: storage of N nodes

Creates an empty tree or list that can hold N nodes besides the zero node; the
allocated bytes are the memory it uses, the bytes per node divide them by N + 1.

| N | Structure | C# allocated | C# bytes per node | C++ allocated | C++ bytes per node |
| --- | --- | ---: | ---: | ---: | ---: |
| 1000 | SizeBalancedTree | 11.83 KB | 12.1 | 11.74 KB | 12.0 |
| 1000 | RecursionlessSizeBalancedTree | 12.48 KB | 12.8 | 11.79 KB | 12.1 |
| 1000 | SizedAndThreadedAVLBalancedTree | 15.95 KB | 16.3 | 15.65 KB | 16.0 |
| 1000 | AbsoluteCircularDoublyLinkedList | 7.92 KB | 8.1 | 7.83 KB | 8.0 |
| 1000 | AbsoluteOpenDoublyLinkedList | 7.92 KB | 8.1 | 7.83 KB | 8.0 |
| 1000 | RelativeCircularDoublyLinkedList | 8.02 KB | 8.2 | 7.83 KB | 8.0 |
| 1000 | RelativeOpenDoublyLinkedList | 8.02 KB | 8.2 | 7.83 KB | 8.0 |
| 100000 | SizeBalancedTree | 1.14 MB | 12.0 | 1.14 MB | 12.0 |
| 100000 | RecursionlessSizeBalancedTree | 1.15 MB | 12.0 | 1.14 MB | 12.0 |
| 100000 | SizedAndThreadedAVLBalancedTree | 1.53 MB | 16.0 | 1.53 MB | 16.0 |
| 100000 | AbsoluteCircularDoublyLinkedList | 781.52 KB | 8.0 | 781.27 KB | 8.0 |
| 100000 | AbsoluteOpenDoublyLinkedList | 781.52 KB | 8.0 | 781.27 KB | 8.0 |
| 100000 | RelativeCircularDoublyLinkedList | 781.62 KB | 8.0 | 781.27 KB | 8.0 |
| 100000 | RelativeOpenDoublyLinkedList | 781.63 KB | 8.0 | 781.27 KB | 8.0 |

### Static and dynamic polymorphism

Runs the attach and detach of the tables above (in random order for the trees)
with static and with dynamic polymorphism over the same algorithms: in C++ the
static methods use CRTP and their dynamic versions virtual methods, in C# a
structure implements the static abstract members of its interface and a class
with virtual methods forwards to the same structure. The ratio divides the
dynamic mean by the static one.

| N | Structure | C# static mean | C# dynamic mean | C# dynamic / static | C++ static mean | C++ dynamic mean | C++ dynamic / static |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 1000 | SizeBalancedTree | 92.4 μs | 143 μs | 1.54 | 96.2 μs | 137 μs | 1.43 |
| 1000 | RecursionlessSizeBalancedTree | 185 μs | 245 μs | 1.33 | 114 μs | 182 μs | 1.60 |
| 1000 | SizedAndThreadedAVLBalancedTree | 51.3 μs | 72.5 μs | 1.41 | 63.2 μs | 94.3 μs | 1.49 |
| 1000 | AbsoluteCircularDoublyLinkedList | 2.93 μs | 3.34 μs | 1.14 | 2.73 μs | 6.84 μs | 2.50 |
| 1000 | AbsoluteOpenDoublyLinkedList | 2.39 μs | 2.74 μs | 1.15 | 2.19 μs | 5.53 μs | 2.52 |
| 1000 | RelativeCircularDoublyLinkedList | 4.29 μs | 5.21 μs | 1.21 | 2.73 μs | 7.08 μs | 2.59 |
| 1000 | RelativeOpenDoublyLinkedList | 3.26 μs | 3.95 μs | 1.21 | 2.19 μs | 5.54 μs | 2.53 |
| 100000 | SizeBalancedTree | 36.8 ms | 44.7 ms | 1.21 | 33.9 ms | 41 ms | 1.21 |
| 100000 | RecursionlessSizeBalancedTree | 52.1 ms | 63.8 ms | 1.22 | 44.6 ms | 59.7 ms | 1.34 |
| 100000 | SizedAndThreadedAVLBalancedTree | 28.5 ms | 31.6 ms | 1.11 | 25.4 ms | 30.4 ms | 1.20 |
| 100000 | AbsoluteCircularDoublyLinkedList | 468 μs | 327 μs | 0.70 | 276 μs | 694 μs | 2.52 |
| 100000 | AbsoluteOpenDoublyLinkedList | 235 μs | 280 μs | 1.19 | 219 μs | 562 μs | 2.56 |
| 100000 | RelativeCircularDoublyLinkedList | 394 μs | 627 μs | 1.59 | 274 μs | 713 μs | 2.60 |
| 100000 | RelativeOpenDoublyLinkedList | 341 μs | 495 μs | 1.45 | 220 μs | 564 μs | 2.57 |

<!-- benchmarks:end -->

## Credits

The structures implement ideas and algorithms of these authors:

* Size balanced tree: Chen Qifeng (陈启峰),
  ["Size Balanced Tree"][sbt], Zhongshan Memorial Middle School, Guangdong,
  China, December 29, 2006. `SizeBalancedTreeMethods` and
  `RecursionlessSizeBalancedTreeMethods` follow its properties, rotations and
  *Maintain*; the recursionless tree refines its `Maintain(t, flag)`.
* AVL tree: Georgy Adelson-Velsky and Evgenii Landis,
  ["An algorithm for the organization of information"][avl], Doklady Akademii
  Nauk SSSR 146, 263–266 (1962). The height bound of all trees is theirs.
* Threaded binary tree: Alan J. Perlis and Charles Thornton,
  ["Symbol manipulation by threaded lists"][threads], Communications of the
  ACM 3(4), 195–204 (1960).
* `SizedAndThreadedAVLBalancedTreeMethods` is based on
  [TreeLib.AVLTreeList][treelib] by Thomas R. Lawrence, which is adapted from
  [GLib's GTree][gtree] by Peter Mattis, Spencer Kimball, Josh MacDonald and
  the GLib Team; TreeLib attributes that threaded AVL tree to Maurizio Monge.
* Rebuilding a tree in linear time: the Day–Stout–Warren algorithm by
  Quentin F. Stout and Bette L. Warren, ["Tree rebalancing in optimal time and
  space"][dsw], Communications of the ACM 29(9), 902–908 (1986), based on
  A. Colin Day, ["Balancing a binary tree"][day], The Computer Journal 19(4),
  360–361 (1976).
* Linked lists: Allen Newell, Cliff Shaw and Herbert A. Simon, who developed
  them in 1955–1956 for their Information Processing Language
  ([Newell and Shaw, 1957][ipl]).
* The library itself is forked from
  [Konard/LinksPlatform][linksplatform] by Konard.

[sbt]: https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf
[avl]: https://en.wikipedia.org/wiki/AVL_tree
[threads]: https://doi.org/10.1145/367177.367202
[treelib]: https://github.com/programmatom/TreeLib/blob/master/TreeLib/TreeLib/Generated/AVLTreeList.cs
[gtree]: https://github.com/GNOME/glib/blob/main/glib/gtree.c
[dsw]: https://doi.org/10.1145/6592.6599
[day]: https://doi.org/10.1093/comjnl/19.4.360
[ipl]: https://doi.org/10.1145/1455567.1455606
[linksplatform]: https://github.com/Konard/LinksPlatform

## Releasing

A version bump in
`csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj` or
`cpp/Platform.Collections.Methods/Platform.Collections.Methods.TemplateLibrary.nuspec`
merged to `main` publishes the package to nuget.org and creates a GitHub
release, after the tests passed. Publishing uses
[trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
first:

1. On nuget.org, sign in as an individual who can publish the packages. Create
   policies for `linksplatform/Collections.Methods`. Select the package owner
   and grant __Push only new versions__ for `Platform.Collections.Methods`
   in `csharp.yml` and `Platform.Collections.Methods.TemplateLibrary` in
   `deploy-cpp.yml`. Leave the optional environment field blank.
2. Set the GitHub repository variable `NUGET_USER` to the NuGet username that
   created both policies. For organization-owned packages, use the individual
   policy creator's username.

To enable fallback, set `NUGET_TOKEN` to a NuGet API key with push scope for the
packages. The workflows use it when trusted publishing is unconfigured or NuGet
cannot issue or authorize its key. Pull requests verify the packed package with
an isolated consumer. The release verifies the public listing, and the C# release
also builds that consumer from nuget.org. If both credentials fail on `main`,
correct the policy or replace the key in the repository settings. Then rerun
the failed jobs or dispatch the workflow with __Retry publication from main__
selected. Dependabot pull requests are merged
automatically once "Allow auto-merge" is enabled and `DEPENDABOT_AUTO_MERGE_TOKEN`
is a Dependabot secret, since Dependabot pull requests do not receive Actions
secrets.
