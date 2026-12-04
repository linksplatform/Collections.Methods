# The C# list forwarder regression

The abstract C# list classes run the generic list algorithms through a private
`Forwarder` struct that holds the class. The Benchmarks workflow (run
47313973178, .NET 8) measured those classes about 1.4 to 2 times slower than on
`main`. This experiment reproduces that and checks the fix.

## Usage

```sh
bash experiments/csharp-list-forwarder-regression/run.sh <main worktree> <dotnet 8 root> [N] [repeats]
bash experiments/csharp-list-forwarder-regression/run-trees.sh <main worktree> <dotnet 8 root> [group]
```

`run.sh` builds `Program.cs` against the library of a worktree of `main` and
of this repository and times one attach-and-detach pass of each list kind
(`circular`, `open`, `relative-circular`, `relative-open`), one list per
process, alternating the trees. One list per process matters: the lists share a
base class, so a process that ran two of them would give its call sites two
receiver types and change what dynamic PGO devirtualizes.

`run-trees.sh` runs the `TreeBenchmarks` of both trees in process with
BenchmarkDotNet, one method per process.

## Root cause

With dynamic PGO, .NET 8 devirtualizes the calls to the abstract accessors
behind a type guard. On `main` the algorithm is an instance method of the
class, so `this` stays in a register and every guard is a register compare.
Before the fix the algorithm took the forwarder by reference, so before every
accessor the JIT reloaded the class from the forwarder and its method table
from the class (the array stores of the storage might alias the forwarder),
and the wrapper made one more call. `DOTNET_JitDisasm` showed both.

## Fix

The list algorithms are `[MethodImpl(MethodImplOptions.AggressiveInlining)]`,
so each inlines into its class wrapper, the forwarder becomes a local of the
wrapper and the extra call disappears.

## Results

N = 1000, median of 21 rounds, three alternating runs, .NET 8.0 runtime:

| List | `main` | Before the fix | After the fix |
| --- | --- | --- | --- |
| Absolute circular | 11–13 μs | 20–23 μs | 7.9–8.3 μs |
| Absolute open | 10.4–13.0 μs | 18.5–19.4 μs | 6.6–8.9 μs |
| Relative circular | 15.2–16.6 μs | | 16.2–17.9 μs |
| Relative open | 14.1 μs | | 12.6–19.9 μs |

The relative lists stay within the run-to-run noise of `main`; the absolute
lists are faster than on `main`.
