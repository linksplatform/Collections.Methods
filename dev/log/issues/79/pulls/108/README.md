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
| Prove fewer virtual calls | `cpp/check-dispatch.sh` counts the indirect calls reached from each operation in the disassembly; CI fails if a static operation reaches one. It follows direct calls and, for virtual calls, the called slots of the virtual tables. In CI ([Test cpp run 47325775760][dispatch-run]) g++ 13.3 finds 0 static and 808 dynamic call sites and clang 18.1.3 finds 0 and 620; locally clang 21 finds 0 and 621. |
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
* CodeQL flagged two findings in the new C# code. A helper of
  `StructTreeTests` took four `ref` parameters; `RunRandomOperations` now runs
  the seeded (108) sequence on one tree and is called for the outer and the
  expected tree. The list field of `experiments/csharp-static-polymorphism`
  could be `readonly`, but a readonly struct field would make every mutating
  accessor run on a defensive copy; it is now set by an object initializer
  and a comment explains why it stays mutable.
* The dispatch checker undercounted clang: clang emitted no virtual tables
  for the probe, because nothing constructed the structures, and left the
  bodies of the virtual `AttachCore` and `DetachCore` out of the object file,
  so a dynamic tree operation stopped at its first virtual call. The probe now
  exports a `<Structure>Vtable` function per structure that constructs it, and
  the checker follows the relocations of those tables.
* Resolving the slot of each virtual call found false negatives in the first
  version of the checker, which read every call through a register as slot 0
  (a destructor):
  * gcc chooses between two neighboring slots by a bool with
    `call *0x10(%rax,%rcx,8)`, and clang between two slots with constant
    offsets with `call *(%rax,%r8,1)`; both now count both slots.
  * clang computes the slot address with `add $0x20,%rcx`,
    `sub $0xffffffffffffff80,%rcx` or `add %r15,%rcx` before `call *(%rcx)`;
    the added offset or constant counts when the register holds a vtable
    pointer.
  * gcc loads the vtable pointer with `mov 0x0(%r13),%rax` or, through a base
    subobject, `mov -0x8(%rdi),%rax`; both count as vtable pointer loads.
  * A call through a register whose slot no rule finds falls back to every
    slot that its function loads and prints a warning; neither compiler prints
    one. With these fixes the clang AVL `Contains` reaches 8 virtual call sites
    in 10 functions instead of 4 in 4.
  * `experiments/check-dispatch-wide/compare.sh` runs the checker with the
    fallback applied to every function: with both compilers the precise mode
    reaches no function that the wide mode misses, and each of the 27
    functions that only the wide mode reaches is unreachable in the source
    (destructors, `AttachCore` from a detach, `GetLast` from the open list
    `Detach` and similar). The precise mode still lists the destructor of the
    recursionless tree under its gcc attach and detach; it has no indirect
    call, so the counts are exact.
* The Benchmarks run 47313973178 (.NET 8) measured the abstract C# list
  classes 1.4 to 2 times slower than on `main`.
  `experiments/csharp-list-forwarder-regression` reproduced it locally on .NET
  8 (absolute circular list, N = 1000: 11–13 μs on `main`, 20–23 μs here).
  With dynamic PGO the JIT devirtualizes each accessor call behind a type
  guard. On `main` the algorithm was an instance method, so `this` stayed in a
  register. Here the algorithm took the forwarder by reference, so before each
  guard the JIT reloaded the class from the forwarder and its method table
  from the class (the array stores of the storage might alias the forwarder),
  and the class wrapper made one more call; `DOTNET_JitDisasm` showed both.
  The list algorithms are now `AggressiveInlining`, so each inlines into its
  class wrapper. The absolute lists became faster than on `main` (7.9–8.3 μs
  and 6.6–8.9 μs against 11–13 μs and 10.4–13 μs), and the relative lists
  stayed within the noise of `main`.
* The same reload remains in the abstract tree classes, which that run
  measured 1.02 to 1.21 times slower than on `main`. Their algorithms call
  helpers that take the forwarder by reference, so inlining the entry points
  cannot remove it; inlining the attach and detach cores of the AVL and the
  recursionless trees made the AVL tree slower and was reverted. With the
  forwarder sites below, the experiment measures the attach and detach of the
  tree classes at 1.03 to 1.12 times their time on `main` (the median of 5
  alternating runs at N = 1000 and 3 at N = 100000). This is the cost of
  sharing one implementation with the structs, which have no forwarder; it
  stays unresolved.
* The Benchmarks run 47325919529 measured the search of the abstract size
  balanced trees 2.07 to 2.18 times as long as on `main` at N = 100000 in
  sorted order. `DOTNET_JitDisasm` showed that the `AggressiveInlining` loop
  of `SizedBinaryTreeAlgorithms.Contains` inlined into the class method
  `Contains`, whose tier-0 code has no loop and so no profile; its tier-1 code
  reported "No PGO data". `Contains`, `GetLeftest` and `GetRightest` are no
  longer `AggressiveInlining`, so the class methods call algorithms compiled
  with their own profile. That was not the cause: the Benchmarks run
  47335749354 on that commit still measured the size balanced search 2.13 to
  2.19 times as long as on `main` at N = 100000 in sorted order, and both size
  balanced searches 1.41 to 1.42 times at N = 1000 in random order.
* The cause was a profile shared between classes. Tier-0 code does not inline,
  so dynamic PGO records the receivers of the accessor calls in the bodies of
  the forwarder members, and the size balanced and the recursionless trees
  shared one forwarder type. The setup of `TreeSearchBenchmarks` attaches to
  the size balanced, the recursionless and the AVL tree, so the type guards of
  a search tested whichever size balanced class dominated the profile when
  the search was compiled. Locally (.NET 8, N = 100000) the tier-1 `Contains`
  of the recursionless search guarded 3 of its 4 accessor calls on the method
  table of the other class and took 20.6 to 22.3 ms, against 10.7 to 12.7 ms
  for the size balanced search, whose guards were right; on the runner the
  size balanced tree lost. The AVL tree has its own forwarder type and was not
  slower. The same sharing made the attach and detach of the recursionless
  tree take 458 to 494 ms at N = 100000 after the setup of all three trees,
  against 336 ms on `main`.
* The fix makes the forwarder generic, `Forwarder<TSite>`, over an empty
  struct of the internal `ForwarderSites`. The JIT compiles a generic type
  separately for every struct argument, so each site has its own copy of the
  forwarder and of the algorithms, and its own profile. The sites follow the
  methods of `main`, which kept a profile per method: each class attaches and
  detaches through its own site, the size balanced trees search through one
  site, as they shared `Contains` on `main`, and the other operations run
  through `Other`. With it, the tier-1 `Contains` of each search guards all 4
  accessor calls on its own class: the size balanced search took 11.2 to 12.2
  ms and the recursionless one 12.2 ms; after the setup of all three trees, the
  attach and detach of the recursionless tree took 330 to 333 ms.
  `experiments/csharp-list-forwarder-regression` reproduces all of this.
* Codacy reported 179 new issues on the PR: 158 SonarC# findings (S3874 `ref`
  parameters, S3898 `IEquatable` on structs, S2933 `readonly` fields, S121
  braces and 6 others), 15 pydocstyle findings in the migration scripts and 1
  ESLint finding. The S3874 findings were already suppressed in
  `GlobalSuppressions.cs`, but Codacy compiles every C# file on its own and
  does not see assembly-level attributes; the `codacy/codacy-sonar-csharp`
  image run locally confirmed that an attribute on the type is seen. The
  library, test, benchmark and experiment types now carry `[SuppressMessage]`
  attributes with their reasons (`experiments/codacy-suppressions` inserts
  them). A `ref` parameter keeps the changes of a struct, an `IEquatable`
  would never be called, and a readonly struct field would make every
  mutating accessor work on a defensive copy. The rest were fixed in the
  code. One was an unused parameter of the recursionless tree helper
  `PushPath`. The others were the braces, comments that read as code, a
  public field, an unused return value, a class with only private
  constructors, the docstrings and an object-injection sink. The same image
  reports none of these rules on the 45 changed C# files, and 13 on the
  unsuppressed `SizedBinaryTreeExtensions.cs` as a control.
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
* Local results on the final commit: the C# tests pass in Release (132 of
  132, 100% line coverage of the library) and with `-p:TreeValidation=true
  -warnaserror` (126 passed and 2 skipped of 128; the 2 measure allocations,
  which validation adds); the XML documentation and Doxygen coverage checks
  pass; the 210 node tests of the scripts pass; markdownlint passes; the
  `codacy/codacy-sonar-csharp` image finds none of the reported rules.

The pre-commit tool is not installed here, so the hooks did not run; instead
`node .github/scripts/check-file-sizes.mjs` and `git diff --cached --check`
ran before every commit, and the checks above ran before pushing.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/79
[pull]: https://github.com/linksplatform/Collections.Methods/pull/108
[comment-proof]: https://github.com/linksplatform/Collections.Methods/pull/108#issuecomment-7395247310
[comment-parity]: https://github.com/linksplatform/Collections.Methods/pull/108#issuecomment-7404762930
[dispatch-run]: https://github.com/linksplatform/Collections.Methods/actions/runs/47325775760
