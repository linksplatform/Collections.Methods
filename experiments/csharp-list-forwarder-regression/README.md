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
trees `sbt`, `recursionless`, `avl` in the random orders of `TreeBenchmarks`),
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
