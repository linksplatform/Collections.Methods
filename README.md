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

*   `SizeBalancedTreeMethods` runs Chen's recursive *Maintain* on the way back
    from every attach and detach. Its height is at most the AVL bound
    1.44 log₂(n + 2).
*   `RecursionlessSizeBalancedTreeMethods` makes the same rotations as the
    recursive tree, without recursion: the attach path is remembered while
    descending and only its nodes are maintained. It builds identical trees to
    `SizeBalancedTreeMethods`.
*   `SizedAndThreadedAVLBalancedTreeMethods` keeps AVL balance factors and
    threaded leaves. Its height is at most the AVL bound.

Every node `t` of a size balanced tree satisfies Chen's property:
`size(t.left) >= size(t.right.left), size(t.right.right)` and
`size(t.right) >= size(t.left.left), size(t.left.right)`. Trees that an older
version left unbalanced are rebuilt once, in linear time, when an attach or
detach passes more levels than any size balanced tree of their size has.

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

Benchmarks are noisy on shared runners, so they run only on request: Actions >
[Benchmarks](https://github.com/linksplatform/Collections.Methods/blob/main/.github/workflows/benchmarks.yml)
\> Run workflow. Results are in the run summary and its artifacts. Locally:

```sh
cd csharp && dotnet run -c Release --project Platform.Collections.Methods.Benchmarks
BENCHMARKS=1 cpp/build-and-test.sh && cpp/build/bin/Platform.Collections.Methods.Benchmarks
```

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
