# Static polymorphism for issue 79

See [issue #79][issue] and [PR #108][pull]. The issue asks to try static
polymorphism (CRTP) in the C++ version. Two comments on the PR widen it:

* [Comment of 2026-12-03][comment-proof]: prove that static polymorphism makes
  fewer virtual calls and is faster; if it is, have static versions of all the
  C++ code, ideally with static and dynamic polymorphism at the same time or
  configurable.
* [Comment of 2026-12-04][comment-parity]: double check the results and that
  the static and dynamic pattern covers the whole C++ code; fix every bug that
  a test proves, also in C#; keep C++ at full parity with C#; add static
  polymorphism to C# if C# supports it; apply every change everywhere in the
  code and the docs.

## Requirements and where they are met

| Requirement | Where |
| --- | --- |
| Static polymorphism (CRTP) in C++ | All 7 C++ methods classes are CRTP templates over `Platform::Interfaces::Polymorph<TSelf>`. |
| Both static and dynamic, configurable | Each C++ class has a `Dynamic*Methods<TElement>` version that instantiates the same template with itself as `TSelf`; a storage chooses by its base class. |
| Prove fewer virtual calls | `cpp/check-dispatch.sh` counts the indirect calls reached from each operation in the disassembly; CI fails if a static operation reaches one. Locally g++ 13.3 finds 0 static and 724 dynamic call sites, clang 21 finds 0 and 146. |
| Prove better performance | `DispatchBenchmarks` in C++ and C# run the same workload on both versions; the README renders them side by side. |
| C++ parity with C# | The C++ trees got `PrintNodes`/`PrintNode` in the C# format, `BeforeAttach`/`AfterAttach` hooks and, in the dynamic versions, virtual members wherever C# has virtual members. The two remaining differences are documented in the README under "Parity". |
| Static polymorphism in C# | C# 11 static abstract and static virtual interface members: a struct implements `ISizeBalancedTreeMethods<TSelf, TElement>` (and the other tree and list interfaces) and gets the algorithms as generic extension methods, without virtual calls. |
| Every change in all places | The abstract C# classes run the same generic algorithms through an internal forwarder struct, so both C# versions share one implementation, as both C++ versions do. The README, the XML documentation, the package release notes and tags describe both languages. |

## How C# got static polymorphism without breaking its API

The abstract classes that the Links Platform packages inherit from keep every
public and protected member. The algorithms moved into static generic classes
(`SizeBalancedTreeAlgorithms`, `SizedBinaryTreeAlgorithms`, ...) constrained to
`TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>`. The JIT compiles a
copy of them for every struct, so the accessor calls are direct and can be
inlined; this is the C# counterpart of CRTP.

The members that a class overrides became static virtual members of the
interfaces, so a struct replaces one by declaring a public static method that
takes the tree by reference. `experiments/csharp-static-virtual-design` checked
before the migration that such a replacement is seen by the algorithm in both
versions, and that a struct passed by reference keeps its state (a struct
passed by value would lose it).

## Measurements

* `experiments/csharp-static-polymorphism` measured a doubly linked list before
  the migration: with dynamic PGO off, the abstract class was about 4 times
  slower than a struct; with dynamic PGO on and a sealed class, the JIT
  devirtualized the calls and both were equal. Through the base class with two
  storage types, the realistic case of a library, the class stayed 3.6 to 4.8
  times slower.
* The C# `DispatchBenchmarks` compare a struct with a class that keeps the same
  struct in a field and forwards every accessor to it, so the storage and the
  comparisons are identical and only the dispatch differs.
  `experiments/csharp-dispatch-benchmarks` checks that both sides return the
  same roots and leave their structures empty. A short local BenchmarkDotNet
  run (`--job short`, 3 iterations) found the dynamic lists 1.45 to 1.88 times
  slower and the dynamic trees 0.96 to 1.49 times as slow. Its error margins
  were often larger than the means, so it only shows the direction; the
  Benchmarks workflow produces the committed numbers.

## Bugs and fixes found on the way

* The dispatch checker matched `call *` with a pattern that awk read as a
  regular expression; it now matches `[*]`, so it cannot pass by accident.
* The Benchmarks report job extracted a single artifact without its directory,
  so a run of one language failed; each artifact now gets its own directory.
* With `-p:TreeValidation=true` the comparison budget of the new
  `StructTreeTests` was too small, because every attach and detach validates
  the whole tree; the budget is 100 million comparisons in that mode and 10
  million otherwise.
* No test proved a bug in the existing algorithms of either language, so the
  library code needed no fix beyond the changes above.

## Tests and checks

* C++ `PolymorphismTests.cpp`: both versions build identical trees and lists;
  one compiled dynamic algorithm runs on storages chosen at run time;
  `RecordingTree<TTree>` overrides every virtual member of each dynamic tree
  and checks that the algorithm calls it.
* C# `StructTreeTests`, `DoublyLinkedListTests` and `ForwarderTests`: the
  structs build the same trees as the classes, allocate nothing, keep their
  state through nested operations and failed operations; the recording trees
  check that the forwarders of all three tree classes reach every override.
* Local results on the final commit: C# tests pass in Release (132 tests,
  100% line coverage of the library) and with `-p:TreeValidation=true
  -warnaserror`; the XML documentation and Doxygen coverage checks pass; the
  node tests of the scripts pass; markdownlint passes.

The pre-commit tool is not installed here, so the hooks did not run; instead
`node .github/scripts/check-file-sizes.mjs` and `git diff --cached --check`
ran before every commit, and the checks above ran before pushing.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/79
[pull]: https://github.com/linksplatform/Collections.Methods/pull/108
[comment-proof]: https://github.com/linksplatform/Collections.Methods/pull/108#issuecomment-7395247310
[comment-parity]: https://github.com/linksplatform/Collections.Methods/pull/108#issuecomment-7404762930
