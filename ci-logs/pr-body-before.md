Prove static polymorphism (CRTP) in C++ and add configurable dynamic versions
true
## Summary

Resolves #79.

The C++ methods classes already used static polymorphism (CRTP) through `Platform::Interfaces::Polymorph<TSelf>` from the Platform.Interfaces dependency. This PR answers the review question ([comment](https://github.com/linksplatform/Collections.Methods/pull/108#issuecomment-7395247310)): *prove that the approach removes virtual calls in the compiled code and improves performance, have static versions of all the C++ code, and ideally both static and dynamic polymorphism at the same time, or configurable.*

* **Both, configurable.** Every tree and list methods class now has a dynamic (virtual) version. It instantiates the same CRTP template with itself as `TSelf` and declares the storage accessors pure virtual, so the algorithm source is shared and only the dispatch differs. A storage chooses by its base class, and the test storages take the base as a template parameter, so one storage class offers both versions.

  | Static (CRTP) | Dynamic (virtual) |
  | --- | --- |
  | `SizeBalancedTreeMethods<TSelf, TElement>` | `DynamicSizeBalancedTreeMethods<TElement>` |
  | `RecursionlessSizeBalancedTreeMethods<TSelf, TElement>` | `DynamicRecursionlessSizeBalancedTreeMethods<TElement>` |
  | `SizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>` | `DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>` |
  | `Absolute{Circular,Open}DoublyLinkedListMethods<TSelf, TElement>` | `DynamicAbsolute{Circular,Open}DoublyLinkedListMethods<TElement>` |
  | `Relative{Circular,Open}DoublyLinkedListMethods<TSelf, TElement>` | `DynamicRelative{Circular,Open}DoublyLinkedListMethods<TElement>` |

* **All C++ code is static.** All 7 methods classes are CRTP templates. The toy `Polymorph.h` that an earlier commit of this PR added (it shadowed the dependency) and the toy CRTP experiments are removed. The library uses the real `Platform.Interfaces` `Polymorph`.

## Proof 1: no virtual calls in the compiled static code

`cpp/check-dispatch.sh` compiles `cpp/Platform.Collections.Methods.Dispatch/DispatchProbe.cpp` twice at `-O2`, once on the static and once on the dynamic methods. The probe exports one `extern "C"` function per operation. The script disassembles both object files (`objdump -dr`) and follows the direct calls from each operation through the relocations. It counts the indirect calls and jumps (`call *`, `jmp *`, AArch64 `blr`/`br`) in every function reached. It fails if a static operation reaches any, or if a dynamic one reaches none, so it cannot pass by accident. CI runs it on gcc and clang (the `linux-gcc` and `linux-clang` jobs of Test cpp) and writes the table to the job summary.

CI results ([Test cpp run 47236175913](https://github.com/linksplatform/Collections.Methods/actions/runs/47236175913), jobs `linux-gcc` and `linux-clang`, commit `059a21c`):

| Operation | g++ 13.3 static | g++ 13.3 dynamic | clang 18.1 static | clang 18.1 dynamic |
| --- | ---: | ---: | ---: | ---: |
| SizeBalancedTreeAttach | 0 | 85 | 0 | 56 |
| SizeBalancedTreeDetach | 0 | 77 | 0 | 78 |
| SizeBalancedTreeContains | 0 | 4 | 0 | 3 |
| RecursionlessSizeBalancedTreeAttach | 0 | 73 | 0 | 69 |
| RecursionlessSizeBalancedTreeDetach | 0 | 96 | 0 | 83 |
| RecursionlessSizeBalancedTreeContains | 0 | 4 | 0 | 3 |
| SizedAndThreadedAVLBalancedTreeAttach | 0 | 130 | 0 | 110 |
| SizedAndThreadedAVLBalancedTreeDetach | 0 | 171 | 0 | 147 |
| SizedAndThreadedAVLBalancedTreeContains | 0 | 6 | 0 | 5 |
| AbsoluteCircularDoublyLinkedList attach / detach | 0 / 0 | 21 / 15 | 0 / 0 | 21 / 13 |
| AbsoluteOpenDoublyLinkedList attach / detach | 0 / 0 | 22 / 10 | 0 / 0 | 22 / 10 |
| RelativeCircularDoublyLinkedList attach / detach | 0 / 0 | 21 / 15 | 0 / 0 | 21 / 13 |
| RelativeOpenDoublyLinkedList attach / detach | 0 / 0 | 22 / 10 | 0 / 0 | 20 / 8 |
| **Whole object file** | **0** | **623** | **0** | **526** |

The type-level facts are `static_assert`s in `PolymorphismTests.cpp`: the static storages are not polymorphic and are smaller (no vtable pointer), while the dynamic methods are abstract and have virtual destructors.

## Proof 2: performance

`DispatchBenchmarks` (in `cpp/Platform.Collections.Methods.Benchmarks/DispatchBenchmark.cpp`) runs the same attach and detach workloads as the tree (random order) and list benchmarks. It runs them on the same storage once with the static and once with the dynamic methods. The README renders them as a new table, "C++: static and dynamic polymorphism".

CI run ([Benchmarks run 47236150581](https://github.com/linksplatform/Collections.Methods/actions/runs/47236150581), g++ 13.3, Release, 5 repetitions), committed to `benchmarks/results.json` and the README:

| N | Structure | Static mean | Dynamic mean | Dynamic / static |
| --- | --- | ---: | ---: | ---: |
| 1000 | SizeBalancedTree | 99.7 μs | 137 μs | 1.38 |
| 1000 | RecursionlessSizeBalancedTree | 115 μs | 176 μs | 1.53 |
| 1000 | SizedAndThreadedAVLBalancedTree | 63.4 μs | 92.4 μs | 1.46 |
| 1000 | AbsoluteCircularDoublyLinkedList | 2.77 μs | 7.07 μs | 2.55 |
| 1000 | AbsoluteOpenDoublyLinkedList | 2.19 μs | 5.8 μs | 2.65 |
| 1000 | RelativeCircularDoublyLinkedList | 2.73 μs | 7.14 μs | 2.61 |
| 1000 | RelativeOpenDoublyLinkedList | 2.2 μs | 5.79 μs | 2.64 |
| 100000 | SizeBalancedTree | 34.4 ms | 41.1 ms | 1.19 |
| 100000 | RecursionlessSizeBalancedTree | 45.2 ms | 58.7 ms | 1.30 |
| 100000 | SizedAndThreadedAVLBalancedTree | 25.7 ms | 30.9 ms | 1.20 |
| 100000 | AbsoluteCircularDoublyLinkedList | 274 μs | 687 μs | 2.50 |
| 100000 | AbsoluteOpenDoublyLinkedList | 223 μs | 565 μs | 2.53 |
| 100000 | RelativeCircularDoublyLinkedList | 275 μs | 702 μs | 2.55 |
| 100000 | RelativeOpenDoublyLinkedList | 220 μs | 560 μs | 2.55 |

The dynamic versions are 1.2–1.5 times slower for the trees and 2.5–2.65 times slower for the lists, whose O(1) operations are almost nothing but accessor calls. A local run with clang 21 showed larger gaps (1.7–2.6 for the trees and 5.7–7.7 for the lists), so the exact cost depends on the compiler and the machine. The static version was faster in every case.

## Tests

`cpp/Platform.Collections.Methods.Tests/PolymorphismTests.cpp`:

* Each of the 3 trees: the static and dynamic versions build identical trees (root, count and every link) over 5000 random attach and detach steps.
* All 4 lists: both versions run the same consistency scenario and end with identical links. The dynamic lists are also used through their methods directly.
* The dynamic trees keep their sizes through attach and detach.
* One compiled dynamic algorithm works on two storages chosen at run time: an array, and a `std::deque` storage written only against `DynamicSizeBalancedTreeMethods<std::uint32_t>`.

The existing suites also ran locally and passed with clang (Release) and with gcc under AddressSanitizer and UBSan plus tree validation (Debug).

## Other changes

* README: a new section, "Static and dynamic polymorphism in C++", covers how to choose and how the choice is checked. The benchmark renderer gains the dispatch table, with tests.
* CI: a new step, "Count the virtual calls of the static and dynamic methods", runs on linux-gcc and linux-clang, and there is a policy test for it.
* `benchmarks/results.json` and the README tables come from the CI run above. The ratio ranges in "Choosing a structure" are recomputed from it with `experiments/choosing-ranges.mjs`. Run `node experiments/choosing-ranges.mjs` from the repository root. That script and `experiments/list-vs-tree.mjs` read the fixed path `benchmarks/results.json`, print through `process.stdout` and brace every loop. The first versions had 12 Codacy ESLint findings (`no-console`, `curly`, `security/detect-non-literal-fs-filename`), and [Codacy](https://app.codacy.com/gh/linksplatform/Collections.Methods/pull-requests/108) now reports none. Their output is unchanged.
* Benchmarks workflow: the report job now downloads each language's artifact into its own directory. With a pattern, `download-artifact` extracted a single matching artifact without its directory, so a one-language run always failed to report ([failed run](https://github.com/linksplatform/Collections.Methods/actions/runs/47234705561)). A policy test covers this.
* zizmor: the `actions/setup-node` `v7` tag moved to v7.2.0, so the `# v7` comment on the pinned v7.1.0 commit failed the audit. That would fail on `main` too. The comments now say `v7.1.0`, and the pin is unchanged.
* `Platform.Collections.Methods.TemplateLibrary` is now 0.5.0, with release notes, because of the new public classes. 0.4.0 was never published to nuget.org.

## How to reproduce

```sh
cpp/build-and-test.sh                     # builds, fetches Platform.Interfaces, runs the tests
CXX=g++ cpp/check-dispatch.sh build       # the virtual call table; fails if a static operation makes one
BENCHMARKS=1 cpp/build-and-test.sh && cpp/build/bin/Platform.Collections.Methods.Benchmarks --benchmark_filter=DispatchBenchmarks
```

## Notes

The `auto-merge` workflow ends with `startup_failure` on this PR and on #109 at the same time. It is a `pull_request_target` workflow, which always runs the copy on `main`, so this PR neither causes nor can fix it. Its job is skipped for any author other than Dependabot anyway.


