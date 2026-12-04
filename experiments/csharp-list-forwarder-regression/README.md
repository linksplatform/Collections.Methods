# The C# forwarder regression

The abstract C# list and tree classes run the generic algorithms through a
private `Forwarder` struct that holds the class. The Benchmarks workflow (run
47313973178, .NET 8) measured the list classes about 1.4 to 2 times slower than
on `main` and the tree classes 1.02 to 1.21 times slower. This experiment
reproduces that, checks the fix of the lists and measures what remains for the
trees.

## Usage

```sh
bash experiments/csharp-list-forwarder-regression/run.sh <main worktree> <dotnet 8 root> [N] [repeats] [kind ...] > run.log
node experiments/csharp-list-forwarder-regression/summarize.mjs < run.log
bash experiments/csharp-list-forwarder-regression/run-trees.sh <main worktree> <dotnet 8 root> [group]
```

`run.sh` builds `Program.cs` against the library and the test storages of a
worktree of `main` and of this repository. It times one attach-and-detach pass
of each kind (`circular`, `open`, `relative-circular`, `relative-open`, and the
trees `sbt`, `recursionless`, `avl` in the random orders of `TreeBenchmarks`,
and `sbt-search`, `recursionless-search`, `avl-search`, which search a tree of
the nodes 1 to N attached in ascending order for every node, as the Ascending
order of `TreeSearchBenchmarks` does),
one structure per process, alternating the trees. One structure per process
matters: the structures share base classes, so a process that ran two of them
would give its call sites two receiver types and change what dynamic PGO
devirtualizes. `summarize.mjs` prints the median of the per-run medians and
their ratio.

`run-trees.sh` runs the `TreeBenchmarks` of both trees in process with
BenchmarkDotNet, one method per process. Its short job had error margins as
large as the differences, so `run.sh` gives the numbers below.

## Root cause

With dynamic PGO, .NET 8 devirtualizes the calls to the abstract accessors
behind a type guard. On `main` the algorithm is an instance method of the
class, so `this` stays in a register and every guard is a register compare.
Before the fix the algorithm took the forwarder by reference, so before every
accessor the JIT reloaded the class from the forwarder and its method table
from the class (the array stores of the storage might alias the forwarder),
and the wrapper made one more call. `DOTNET_JitDisasm` showed both.

## Fix of the lists

The list algorithms are `[MethodImpl(MethodImplOptions.AggressiveInlining)]`,
so each inlines into its class wrapper, the forwarder becomes a local of the
wrapper and the extra call disappears.

## What remains for the trees

The tree algorithms call helpers (`Balance`, the rotations, `Maintain`) that
take the forwarder by reference, so the reload stays in them; the AVL
`AttachCore` reloads the class before each guard (`mov rdi,[rbx]`,
`cmp [rdi],rcx`) where `main` compares a method table kept on the stack.
Making the attach and detach cores of the AVL and the recursionless trees
`AggressiveInlining` made the AVL tree slower (870–895 μs against 640–730 μs on
`main`), so it was reverted. The reload comes from the parameter that takes
the structure by reference, which the algorithms need so that a struct keeps
the changes to its own fields.

## The search lost its profile

The Benchmarks run 47325919529 measured the search of the abstract size
balanced trees 2.07 to 2.18 times as long as on `main` at N = 100000 in sorted
order and 1.36 to 1.43 times at N = 1000 in random order; the AVL search, whose
algorithm was not `AggressiveInlining`, was not slower. `DOTNET_JitDisasm` of
the `sbt-search` kind on .NET 8 showed why:

* `SizedBinaryTreeAlgorithms.Contains` was `AggressiveInlining`, so the tier-1
  JIT inlined its loop into the class method `Contains`. The tier-0 code of
  that method has no loop and only calls the algorithm, so its tier-1 code
  reported "No PGO data"; the JIT devirtualized the accessors behind type
  guards but called `SizeBalancedTree<uint>.GetElement` of the test storage
  instead of inlining it.
* On `main` the class method holds the loop itself, so its tier-1 code is
  "optimized using Dynamic PGO" and inlines `GetElement` into an array access.
* With the attribute removed, the class method calls the algorithm, whose
  tier-1 code is "optimized using Dynamic PGO" and inlines `GetElement` as
  `main` does.

`GetLeftest` and `GetRightest` of both algorithm classes, the only other
`AggressiveInlining` algorithms with a loop, showed the same: their class
methods reported "No PGO data" and called `GetElement`. They are no longer
`AggressiveInlining` either, and their algorithms now inline `GetElement`.

This machine could not time the difference: a search at N = 100000 misses the
cache, so `main` and this branch before and after the change all took 9.1–12.1
ms, with run-to-run noise of about 20%. The attach-and-detach times of the trees
stayed within the noise: at N = 1000 the size balanced, recursionless and AVL
trees took 1.17, 1.13 and 1.13 times their time on `main` before the change and
1.16, 1.17 and 1.13 times after it. The Benchmarks workflow measures the result
on its runner.

## Results

The lists, N = 1000, median of 21 rounds, three alternating runs, .NET 8.0
runtime:

| List | `main` | Before the fix | After the fix |
| --- | --- | --- | --- |
| Absolute circular | 11–13 μs | 20–23 μs | 7.9–8.3 μs |
| Absolute open | 10.4–13.0 μs | 18.5–19.4 μs | 6.6–8.9 μs |
| Relative circular | 15.2–16.6 μs | | 16.2–17.9 μs |
| Relative open | 14.1 μs | | 12.6–19.9 μs |

The relative lists stay within the run-to-run noise of `main`; the absolute
lists are faster than on `main`.

All kinds after the fix, the median of the per-run medians (21 rounds at N =
1000 over 5 runs, 21 rounds at N = 100000 over 3 runs):

| Kind | N | `main` | Here | Here / `main` |
| --- | ---: | ---: | ---: | ---: |
| Absolute circular list | 1000 | 13.4 μs | 12.7 μs | 0.95 |
| Absolute open list | 1000 | 11.0 μs | 6.5 μs | 0.59 |
| Relative circular list | 1000 | 17.9 μs | 17.8 μs | 0.99 |
| Relative open list | 1000 | 15.7 μs | 13.6 μs | 0.87 |
| Size balanced tree | 1000 | 957 μs | 1038 μs | 1.08 |
| Recursionless tree | 1000 | 1332 μs | 1401 μs | 1.05 |
| AVL tree | 1000 | 688 μs | 735 μs | 1.07 |
| Size balanced tree | 100000 | 237 ms | 229 ms | 0.97 |
| Recursionless tree | 100000 | 270 ms | 295 ms | 1.09 |
| AVL tree | 100000 | 146 ms | 159 ms | 1.09 |

The abstract tree classes stay up to about 1.1 times slower than on `main`.
The structs have no forwarder and no virtual calls; the C#
`DispatchBenchmarks` compare them with the classes.
