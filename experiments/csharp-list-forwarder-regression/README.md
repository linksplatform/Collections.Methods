# The C# forwarder regression

The abstract C# list and tree classes run the generic algorithms through a
private `Forwarder` struct that holds the class. The Benchmarks workflow (run
47313973178, .NET 8) measured the list classes about 1.4 to 2 times slower than
on `main` and the tree classes 1.02 to 1.21 times slower. This experiment
reproduces that, checks the fix of the lists and measures what remains for the
trees. It also reproduces the slower search of the size balanced tree classes
that the runs 47325919529 and 47335749354 measured, and checks its fix.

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
one structure per process, alternating the trees.
Before a search, the setup attaches the nodes to all three trees, as the setup
of `TreeSearchBenchmarks` does; a fourth argument `one` after the rounds of
`Program.cs` attaches them only to the searched tree. The kinds
`sbt-after-all`, `recursionless-after-all` and `avl-after-all` time the attach
and detach of one tree after that setup of all three trees, as in a process
that uses several tree classes. With `PRINT_TYPE_HANDLES=1` the program prints
the method table address of each tree class, which names the class that a type
guard of a `DOTNET_JitDisasm` listing tests. One structure per process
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
order and 1.36 to 1.43 times at N = 1000 in random order; the AVL search was
not slower. `DOTNET_JitDisasm` of the `sbt-search` kind on .NET 8 showed that
`SizedBinaryTreeAlgorithms.Contains` was `AggressiveInlining`, so the tier-1
JIT inlined its loop into the class method `Contains`, whose tier-0 code has
no loop and so reported "No PGO data"; on `main` the class method holds the
loop and is "optimized using Dynamic PGO". `Contains`, `GetLeftest` and
`GetRightest` are no longer `AggressiveInlining`, so the class methods call
algorithms compiled with their own profile.

That was not the cause of the regression: the Benchmarks run 47335749354 on
that commit still measured the size balanced tree search 2.13 to 2.19 times as
long as on `main` at N = 100000 in sorted order, while the recursionless search
there took 1.02 to 1.04 times; at N = 1000 in random order both took 1.41 to
1.42 times.

## Profiles shared between classes

Tier-0 code does not inline, so the virtual calls to the accessors of a class
are made in the bodies of the members of the forwarder struct, and dynamic PGO
records their receivers there. The size balanced and the recursionless trees
shared one forwarder type, `SizedBinaryTreeMethodsBase<TElement>.Forwarder`,
and so one profile for every accessor. The setup of `TreeSearchBenchmarks`
attaches nodes to the size balanced, the recursionless and the AVL tree in this
order, so when a search was compiled at tier 1, the profile of its accessors
held mostly the other size balanced class, and the type guards tested that
class. The AVL tree has its own forwarder type and was not slower.

Locally (.NET 8, N = 100000, setup of all three trees), the tier-1
`SizedBinaryTreeAlgorithms.Contains` of `recursionless-search` guarded 3 of
its 4 accessor calls on the method table of `SizeBalancedTree<uint>` and took
20.6 to 22.3 ms, while `sbt-search`, whose guards tested its own class, took
10.7 to 12.7 ms. Which class loses depends on when the search is compiled: on
the runner it was the size balanced tree. At N = 1000 the guards were right
locally. The lists are not affected, because `ListBenchmarks` uses one storage
per list base class.

The same sharing slowed the attach and detach of one class in a process that
also used the other: after the setup of all three trees, the
`recursionless-after-all` kind took 458 to 494 ms at N = 100000 against 336 ms
on `main`.

## Fix of the shared profiles

The forwarder is generic, `Forwarder<TSite>`, over an empty struct of
`ForwarderSites`. The JIT compiles a generic type separately for every struct
argument, so each site gets its own copy of the forwarder and of the algorithms
that it runs, and with them its own profile. The sites follow the methods of
`main`, which kept a profile per method: each class attaches and detaches
through its own site (`SizeBalancedAttach`, `RecursionlessDetach`, ...), the
size balanced trees search through `Search`, as they shared the method
`Contains` on `main`, and the other operations run through `Other`.

With the fix, the tier-1 `Contains` of each search guards all 4 accessor calls
on its own class; `sbt-search` took 11.2 to 12.2 ms and `recursionless-search`
12.2 ms in two runs each. After the setup of all three trees, at N = 100000:

| Kind | `main` | One forwarder | Forwarder per site |
| --- | ---: | ---: | ---: |
| `sbt-after-all` | 236–237 ms | 255–264 ms | 242–251 ms |
| `recursionless-after-all` | 336–337 ms | 458–494 ms | 330–333 ms |
| `avl-after-all` | 182–186 ms | 175–192 ms | 177–183 ms |

At N = 1000 the medians of two runs were 1.03 to 1.13 times `main` with the
fix and 1.03 to 1.24 times with one forwarder, within the noise of each other.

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

All kinds after the fixes, the median of the per-run medians (21 rounds; the
lists at N = 1000 over 5 runs before the forwarder sites, which did not change
them; the trees at N = 1000 over 5 runs and at N = 100000 over 3 runs with the
forwarder sites; the searches after the setup of all three trees):

| Kind | N | `main` | Here | Here / `main` |
| --- | ---: | ---: | ---: | ---: |
| Absolute circular list | 1000 | 13.4 μs | 12.7 μs | 0.95 |
| Absolute open list | 1000 | 11.0 μs | 6.5 μs | 0.59 |
| Relative circular list | 1000 | 17.9 μs | 17.8 μs | 0.99 |
| Relative open list | 1000 | 15.7 μs | 13.6 μs | 0.87 |
| Size balanced tree | 1000 | 1068 μs | 1159 μs | 1.09 |
| Recursionless tree | 1000 | 1320 μs | 1459 μs | 1.10 |
| AVL tree | 1000 | 699 μs | 759 μs | 1.08 |
| Size balanced tree | 100000 | 232 ms | 240 ms | 1.03 |
| Recursionless tree | 100000 | 291 ms | 300 ms | 1.03 |
| AVL tree | 100000 | 158 ms | 177 ms | 1.12 |
| Size balanced search | 100000 | 10.1 ms | 10.6 ms | 1.06 |
| Recursionless search | 100000 | 11.9 ms | 12.0 ms | 1.01 |
| AVL search | 100000 | 16.6 ms | 16.3 ms | 0.98 |

The abstract tree classes stay up to about 1.1 times slower than on `main` in
attach and detach, and search in 0.98 to 1.06 times their time on `main`.
The structs have no forwarder and no virtual calls; the C#
`DispatchBenchmarks` compare them with the classes.
