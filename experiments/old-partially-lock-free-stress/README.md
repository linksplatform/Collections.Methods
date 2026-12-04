# Failed attempt #1: the first partially lock-free tree (commit bb183b7)

The first attempt (`PartiallyLockFreeSizeBalancedTreeMethods` in commit
`bb183b7`) did attaches "without locking" by calling the ordinary, non-atomic
size balanced tree insert (`AttachCore` with plain
`SetSize`/`SetLeft`/`SetRight` writes) from several threads, guarded only by a
lock-free counter of attaches.

This experiment attaches 30000 distinct nodes from 6 threads and then validates
the tree.

```bash
git worktree add /tmp/collections-methods-bb183b7 bb183b7
cd experiments/old-partially-lock-free-stress
DOTNET_ROLL_FORWARD=Major dotnet run -c Release
# or point at another checkout:
# dotnet run -c Release -p:LibraryProject=/path/to/csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj
```

Results (`stress-result.txt`, `stress-result-rerun.txt`): 9/10 and 10/10 rounds
produced a broken tree: the root size does not match the number of reachable
nodes (lost non-atomic size increments). Such size corruption silently breaks
every later balancing (rotations rely on sizes) and every size based lookup
(`GetByIndex`-like operations). Links can in principle be lost as well, because
two threads may overwrite the same empty child slot with plain writes (not
observed in these particular runs, where only sizes were lost).

Conclusion: plain writes are not enough; the attach path must publish nodes
with compare-and-swap, must not let concurrent attaches race on shared sizes,
and rotations must never run concurrently with attaches. The current
implementation publishes nodes with compare-and-swap, leaves sizes untouched
during attaches and fixes them while balancing under the exclusive gate (see
`docs/concurrent-trees.md`).
