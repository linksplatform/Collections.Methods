[![Codacy Badge](https://api.codacy.com/project/badge/Grade/93884a3e5b184aafbf9e900369766972)](https://app.codacy.com/gh/linksplatform/Collections.Methods?utm_source=github.com&utm_medium=referral&utm_content=linksplatform/Collections.Methods&utm_campaign=Badge_Grade_Settings)
[![CodeFactor](https://www.codefactor.io/repository/github/linksplatform/collections.methods/badge)](https://www.codefactor.io/repository/github/linksplatform/collections.methods)
[![CodeQL](https://github.com/linksplatform/Collections.Methods/actions/workflows/codeql.yml/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions/workflows/codeql.yml)

| [![Actions Status](https://github.com/linksplatform/Collections.Methods/workflows/csharp/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions?workflow=csharp) | [![NuGet Version and Downloads count](https://img.shields.io/nuget/v/Platform.Collections.Methods?label=nuget&style=flat)](https://www.nuget.org/packages/Platform.Collections.Methods) | C# |
|-|-|-|
| [![Actions Status](https://github.com/linksplatform/Collections.Methods/workflows/Test%20cpp/badge.svg)](https://github.com/linksplatform/Collections.Methods/actions?workflow=Test%20cpp) | [![NuGet Version and Downloads count](https://img.shields.io/nuget/v/Platform.Collections.Methods.TemplateLibrary?label=nuget&style=flat)](https://www.nuget.org/packages/Platform.Collections.Methods.TemplateLibrary) | __C++__ |

# [Collections.Methods](https://github.com/linksplatform/Collections.Methods)

LinksPlatform's Platform.Collections.Methods Class Library.

Namespaces:
[Platform.Collections.Methods.Lists](https://linksplatform.github.io/Collections.Methods/csharp/api/Platform.Collections.Methods.Lists.html),
[Platform.Collections.Methods.Trees](https://linksplatform.github.io/Collections.Methods/csharp/api/Platform.Collections.Methods.Trees.html)

Forked from: [Konard/LinksPlatform/Platform/Platform.Data.Core/Collections](https://github.com/Konard/LinksPlatform/tree/b6866f278712c317b4c895e27e49f2d0b3fe561f/Platform/Platform.Data.Core/Collections)

NuGet package: [Platform.Collections.Methods](https://www.nuget.org/packages/Platform.Collections.Methods)

## [Documentation](https://linksplatform.github.io/Collections.Methods)
[PDF file](https://linksplatform.github.io/Collections.Methods/csharp/Platform.Collections.Methods.pdf)
with code for e-readers.

The
[C# workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/csharp.yml)
builds the DocFX site on every pull request and publishes it from `main`,
including the
[API documentation PDF](https://linksplatform.github.io/Collections.Methods/csharp/Platform.Collections.Methods.Documentation.pdf).

## Depend on
*   [Platform.Numbers](https://github.com/linksplatform/Numbers)

## Dependent libraries
*   [Platform.Data.Doublets](https://github.com/linksplatform/Data.Doublets)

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

* Use `RecursionlessSizeBalancedTreeMethods` as the default tree: it is the
  size balanced tree without recursion, so its stack use does not depend on
  the tree.
* Use `SizeBalancedTreeMethods` when the simplest code matters more than the
  stack: it is the same algorithm, written recursively.
* Use `SizedAndThreadedAVLBalancedTreeMethods` when the inheritor walks the
  nodes in order: its threads give the next and previous node (`GetNext`,
  `GetPrevious`) without a stack, at the price of a balance factor and two
  thread flags per node.
* Use a list when the order of the elements is the order they were added in
  and no search by key is needed.

The [benchmarks](https://github.com/linksplatform/Collections.Methods#benchmarks)
below compare their speed and memory.

## Memory

The methods store nothing per node: the inheritor decides where the fields of
a node live (an array, memory mapped file and so on) and the methods read and
write them through abstract accessors. The bytes per node are those of the
test and benchmark storages, which keep the fields in an array of structs;
they double for `ulong` nodes.

| Structure | Fields of a node | Bytes per node (`uint`) | Memory besides the nodes |
|-|-|-|-|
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
line coverage for C# and C++). They also run with
`ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION`, which makes every tree validate itself
after each change:

```sh
cd csharp && dotnet test -c Release -p:TreeValidation=true
TREE_VALIDATION=1 BUILD_TYPE=Debug SANITIZERS='address;undefined' cpp/build-and-test.sh
```

The trees pay nothing for being inspected. The library has no counters, logs
or hooks for tests: the test trees inherit from the library trees and count
rotations and size reads in the node accessors (`GetSize`, `SetLeft`,
`SetRight`) that every tree implements anyway. `LeftRotate` and `RightRotate`
stay non-virtual in C#, and in C++ the test trees shadow them through CRTP,
which compiles to direct calls. The validation mode is a compile-time switch,
so it costs nothing when it is off.

## Benchmarks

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

<!-- benchmarks:start -->
<!-- Generated by .github/scripts/render-benchmarks.mjs from benchmarks/results.json; do not edit by hand. -->

Run the [Benchmarks workflow](https://github.com/linksplatform/Collections.Methods/actions/workflows/benchmarks.yml) with commit-results to update these results, which come from:

- C#: not measured yet.
- C++: not measured yet.

Mean is the time of one invocation, which handles all N nodes; ratio compares it with the first structure of the same table, language and parameters; allocated is the heap memory one invocation allocates. Shared runners are noisy, so compare ratios rather than absolute times, and measure on your own hardware for decisions.

#### Trees: attach and detach

Attaches the nodes 1..N to an empty tree in the given order, then detaches all of them (in another random order for Random).

| N | Order | Tree | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |

#### Trees: search

Looks every one of the N nodes up (Contains) in a tree built by attaching them in the given order.

| N | Order | Tree | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |

#### Lists: attach and detach

Attaches the elements 1..N to an empty list as last ones, then detaches all of them from the first one.

| N | List | C# mean | C# ratio | C# allocated | C++ mean | C++ ratio | C++ allocated |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |

#### Memory: storage of N nodes

Creates an empty tree or list that can hold N nodes besides the zero node; the allocated bytes are the memory it uses, the bytes per node divide them by N + 1.

| N | Structure | C# allocated | C# bytes per node | C++ allocated | C++ bytes per node |
| --- | --- | ---: | ---: | ---: | ---: |

<!-- benchmarks:end -->

## Releasing

A version bump in
`csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj` or
`cpp/Platform.Collections.Methods/Platform.Collections.Methods.TemplateLibrary.nuspec`
merged to `main` publishes the package to nuget.org and creates a GitHub
release, after the tests passed. Publishing uses
[trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)
first:

1. On nuget.org, add trusted publishing policies for the repository
   `linksplatform/Collections.Methods` with the workflows `csharp.yml` and
   `deploy-cpp.yml`.
2. Set the repository variable `NUGET_USER` to the nuget.org user that owns
   the policies.

Without `NUGET_USER` the workflows fall back to the `NUGET_TOKEN` secret (a
nuget.org API key with push scope). A release preflight fails early with an
explanation when neither works. Dependabot pull requests are merged
automatically with the `DEPENDABOT_AUTO_MERGE_TOKEN` secret once "Allow
auto-merge" is enabled.
