# Concurrent trees

This note records the research, the design and the failed attempts behind
`PartiallyLockFreeSizeBalancedTreeMethods` ([issue #78][issue],
[PR #109][pull]). The issue asks for a tree that "should be locked only for
balancing" and where "each N inserts can be done without any locking or
balancing". The PR review asked to check that concurrent operations survive
stress, to survey the published concurrent and lock-free trees, to reimplement
the best ones that fit, and to record attempts that do not work.

## Constraints of this library

Every tree here is a set of *methods* over storage owned by the inheritor:

* nodes are numbers 1..`TElement.MaxValue` (0 is no node) and their fields
  are read and written through abstract accessors, so the methods cannot
  allocate nodes, descriptors or versions;
* trees are *internal* (every node holds a key) and *augmented* with the
  subtree size, which `GetByIndex`-like code and the balancing rely on;
* the storage may be a memory mapped file shared by other code, so every
  field must stay a plain unsigned number.

## Survey

| Work | Technique | Kind | Size field | Fit |
| --- | --- | --- | --- | --- |
| Ellen, Fatourou, Ruppert, van Breugel, PODC 2010 ([report][efrb]) | flag/mark + helping descriptors, single-word CAS | external, lock-free, unbalanced | no | needs leaf/routing nodes and descriptor objects |
| Natarajan, Mittal, PPoPP 2014 ([doi][nm]) | edge marking, no descriptors | external, lock-free, unbalanced | no | routing nodes, unbalanced |
| Howley, Jones, SPAA 2012 ([doi][hj]) | per-node operation pointers + helping | internal, lock-free, unbalanced | no | needs an operation field per node, unbalanced |
| Ramachandran, Mittal, ICDCN 2015 ([doi][rm]); CASTLE, PPoPP 2015 ([doi][castle]) | edge marking / edge locking | internal, lock-free or lock-based, unbalanced | no | unbalanced, no sizes |
| Bronson, Casper, Chafi, Olukotun, PPoPP 2010 | optimistic versions, hand-over-hand validation | partially external, relaxed AVL | no | routing nodes after deletes, version field per node |
| Drachsler, Vechev, Yahav, PPoPP 2014 ([doi][dvy]) | logical ordering (predecessor/successor list) | lock-based, AVL variant | no | two more links and a lock per node |
| Brown, Ellen, Ruppert, PODC 2013 / PPoPP 2014 ([arXiv][llx]) | LLX/SCX, chromatic tree | external, lock-free, relaxed balance | no | descriptors, routing nodes |
| Sagonas, Winblad, ISPDC 2015 / JPDC 2018 ([doi][ca]) | contention adapting containers | lock-based | no | containers instead of one tree |
| Leis, Scheibner, Kemper, Neumann, DaMoN 2016 ([doi][olc]) | optimistic lock coupling (OLC), ROWEX | lock-based, any tree | any | needs a version word per node |
| Srivastava, Brown, PPoPP 2022 ([arXiv][abtree]) | OCC (a,b)-tree, elimination | lock-based, relaxed (a,b)-tree | no | B-tree nodes |
| Fatourou, Ruppert, DISC 2024 ([arXiv][augmented]) | lock-free augmentation, version objects | external, lock-free, unbalanced | yes | allocates versions, external |
| Kokorin, Yudov, Aksenov, Alistarh, IPDPS 2024 ([arXiv][waitfree]) | per-node operation queues, subtree rebuilding | external, wait-free | yes | queues per node, allocations |
| Sela, Petrank, OOPSLA 2022 ([arXiv][size]) | per-thread counters | any set | global size only | gives no subtree sizes |
| Wrench et al., PPoPP 2026 ([arXiv][cbat]) | chromatic tree + propagated versions | external, lock-free, balanced | yes | allocates versions, external |
| Nurmi, Soisalon-Soininen 1996 ([doi][chromatic]); Larsen 2000/2002 ([doi][larsen]); Kung, Lehman 1980 ([doi][kl]) | relaxed balancing: updates first, rebalancing later | any | — | the idea of the issue |

Benchmarking advice came from Arbel-Raviv, Brown and Morrison
([ATC 2018][root]) and Kharal and Brown ([OPODIS 2022][anomalies]): the
results of concurrent trees vary by 10–100 times with the way the benchmark
itself is written, so the numbers below compare implementations on the same
harness only.

.NET itself has no concurrent sorted tree: `SortedDictionary` and
`SortedList` are not thread-safe, and the documented advice is to sort on top
of the hash-based `ConcurrentDictionary`.

Conclusions:

* Every lock-free tree that keeps sizes (Fatourou–Ruppert, Kokorin et al.,
  CBAT) is external and allocates version or descriptor objects. None updates
  sizes in place in an internal tree whose nodes are fixed storage indices,
  so none can be reimplemented over this library's accessors without changing
  the storage format.
* Unbalanced lock-free internal trees (Howley–Jones, Ramachandran–Mittal)
  have no sizes; adding them hits the update-to-root bottleneck that the
  augmented trees above were designed to avoid: every insert must change the
  size of the root.
* What fits is relaxed balancing (updates first, rebalancing later, as the
  issue asks) with a lock-free attach path, and optimistic lock coupling if a
  fully concurrent detach is ever needed (it needs a version word per node).

## Design

`Attach` is lock-free with respect to other attaches and reads:

1. Reserve a slot in the pending nodes array with one CAS on its counter.
2. Descend from the root as an ordinary binary search tree insert, reading
   links with acquire semantics.
3. Set the node to a leaf (`left = right = 0`, `size = 1`) and publish it
   with one CAS of the empty child slot from 0 to the node. On failure,
   another thread has attached a node there: continue the descent from it.
4. Record the node in its pending slot.

Sizes are *lazy*: an attach writes no field of an existing node, so attaches
never contend on the root. The sizes of the ancestors of pending nodes are
fixed by the balancing.

`Balance` runs when the attach that took the slot `threshold - 1` finishes,
when `Balance` is called, and before every `Detach`:

1. Take the exclusive gate: set the exclusive flag and wait until all striped
   reader counters are zero. New attaches and reads wait while it is set.
2. Sort the pending nodes and walk, in post-order, only the nodes that are on
   the paths from the root to them. Each subtree got exactly the pending
   nodes of its key range, so a node's size grows by their number without
   reading the child that is off these paths.
3. Restore the size balanced tree property with the grown-side check of
   Chen's *Maintain*: the node was balanced before the attaches, so only the
   grandchildren on a grown side can have become too large, and that is
   possible only if that side is larger than the other by more than one node.
   When the check fails, a general *Maintain* (it handles any degree of
   imbalance; each rotation decreases the sum of node depths) fixes the node.
4. Clear the pending nodes and release the gate.

The gate is a reader counter per cache line, selected by the managed thread
id, plus an exclusive flag. Shared entry increments its counter and then reads
the flag (both full fences), and exclusive entry sets the flag and then reads
the counters, so either the reader sees the flag and backs off, or the
balancing sees the reader and waits for it. Waiting threads only read the
flags, and never sleep for a whole millisecond.

`Detach` takes the gate, balances the pending nodes and runs the same detach
as `SizeBalancedTreeMethods`, so it keeps exact sizes. `Contains` runs in the
shared mode and so never sees a rotation half done.

### Guarantees

* Concurrent `Attach` and `Contains` calls do not wait for each other; they
  wait only for a running balancing or detach, and when `2 · threshold`
  attaches already wait for the balancing.
* Each node is linked exactly once: the CAS publishes it into an empty slot
  only, and attaching a node that is already in the tree throws without
  changing it.
* After `Balance` or `Detach` the whole tree is size balanced and every size
  is exact. Between balancings the root size misses the
  `PendingBalancingCount` pending nodes.
* Between balancings the pending nodes can form chains, at most
  `2 · threshold` long, so the threshold is limited to 4096 to bound the
  recursion of the balancing.
* `IsLockFree` is true for 32- and 64-bit elements. .NET has no
  compare-and-swap for 8- and 16-bit numbers, so these fall back to a global
  lock for the atomic operations (correct, but not lock-free).

## Verification

* `PartiallyLockFreeSizeBalancedTreeTests` runs 6–8 threads of attaches with
  thresholds 1, 7, 64 and 4096 for `uint`, `ulong` and the `ushort` fallback,
  and attaches, detaches and searches concurrently with thresholds 1, 16 and
  256. After every run it checks the links, the key order, the sizes, the
  size balanced tree property and that every attached node is found.
* Deterministic tests pause threads inside comparisons to prove that a
  balancing waits for attaches that are in progress, blocks new ones, that
  attaches wait when the pending capacity is full, and that a 4096-node chain
  of sorted attaches is balanced on a thread with a 1 MB stack.
* The `treeValidation` CI job runs all tests with
  `ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION`, which validates every size after
  each balancing.
* [`experiments/mutation-check`](../experiments/mutation-check) breaks each
  synchronization step on purpose. The unchanged code passes the concurrent
  tests, and each of the five mutations fails them
  ([result](../experiments/mutation-check/result.txt)). The mutations are a
  plain write
  instead of the CAS that publishes a node, a non-atomic reservation of a
  pending slot, a balancing that does not wait for attaches and reads,
  attaches and reads that do not wait for a balancing, and an attach that
  does not record its node for the balancing.

## Failed attempts

### 1. Plain writes guarded by a counter (`bb183b7`)

The first version called the ordinary insert from several threads, guarded
only by an atomic counter of attaches. In
[`experiments/old-partially-lock-free-stress`](../experiments/old-partially-lock-free-stress)
9 of 10 and 10 of 10 rounds of 6 threads × 5000 attaches produced a tree
whose root size differs from the number of reachable nodes (lost size
increments); two threads can also overwrite the same empty slot and lose a
node. Not thread-safe.

### 2. Atomic size increments on the way down (`b523130`)

The second version published nodes with CAS (as now) but incremented the size
of every ancestor with `Interlocked.Increment` during the descent, and used one
reader counter. It was correct under all stress tests, but every attach
incremented the size of the root and the reader counter, so all threads
fought for the same two cache lines, and it was slower than a tree behind a
`lock` at every thread count
([results](../experiments/concurrent-tree-benchmark/result-v1-atomic-size-increments.md)):
0.16 vs 0.41 million inserts per second with 6 threads.

### 3. Lazy sizes recomputed from both children (`2fc5e50`)

Removing the size increments and striping the reader counter made attaches
write-free, and read-mostly workloads with threshold 4096 scaled to 2.8 times
the throughput of a `lock`, but inserts did not
([results](../experiments/concurrent-tree-benchmark/result-v2-lazy-sizes-striped-gate.md)).
The balancing is serial and recomputed each size from both children and ran
the two-sided *Maintain*, which read about four nodes off the paths per
level: the balancing cost more than the inserts it replaced. Waiting attaches
also kept writing their reader counters and slept in 1 ms steps. The current
design counts the pending nodes instead, checks only the grown side and waits
read-only.

## Benchmarks

[`experiments/concurrent-tree-benchmark`](../experiments/concurrent-tree-benchmark)
attaches a random permutation of 1 000 000 `uint` nodes split between the
threads (insert only), and runs 2 000 000 operations, 90 % `Contains` of a
random node and 10 % `Attach`, on a tree that already has half of the nodes
(read mostly). Million operations per second, best of three runs:

The current design
([results](../experiments/concurrent-tree-benchmark/result-v3-path-only-balancing.md)),
on a shared 6-CPU host where other processes were also running, so the
multi-thread numbers vary by about 20 % between runs:

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| Insert: SBT, no synchronization | 0.45 | - | - | - |
| Insert: SBT + `lock` | 0.53 | 0.33 | 0.34 | 0.36 |
| Insert: SBT + `ReaderWriterLockSlim` | 0.48 | 0.28 | 0.30 | 0.32 |
| Insert: partially lock-free, threshold 64 | 0.40 | 0.31 | 0.26 | 0.39 |
| Insert: partially lock-free, threshold 1024 | 0.42 | 0.45 | 0.43 | 0.45 |
| Insert: partially lock-free, threshold 4096 | 0.41 | 0.39 | 0.47 | 0.39 |
| Read mostly: SBT, no synchronization | 0.85 | - | - | - |
| Read mostly: SBT + `lock` | 0.79 | 0.54 | 0.60 | 0.48 |
| Read mostly: SBT + `ReaderWriterLockSlim` | 0.81 | 0.52 | 0.44 | 0.37 |
| Read mostly: partially lock-free, threshold 64 | 0.86 | 1.21 | 1.55 | 1.36 |
| Read mostly: partially lock-free, threshold 1024 | 0.76 | 1.49 | 1.89 | 1.82 |
| Read mostly: partially lock-free, threshold 4096 | 0.80 | 1.50 | 2.13 | 1.90 |

* Read-mostly workloads scale: with threshold 4096 the tree serves 2.4–4
  times the operations of a tree behind a `lock` on 2–6 threads, while the
  locked trees get slower with every thread.
* Inserts with threshold 1024 or more are faster than with a `lock` on 2–6
  threads (0.45 vs 0.33–0.36), but they do not grow with the threads. The
  `split` mode of the benchmark
  ([results](../experiments/concurrent-tree-benchmark/result-v3-split.md))
  shows why: on one thread the balancing takes 1.2–1.4 µs per node, as much
  as the lock-free descents (1.1–1.4 µs). The balancing is serial, so by
  Amdahl's law inserts can at most double, whatever the number of threads.
  On one thread the tree costs about 10 % more than an unsynchronized one.

## Limitations and future work

* `Detach` and `Balance` are exclusive: they wait for in-flight attaches and
  reads, and stop new ones while they run. A detach that runs concurrently
  with attaches would need a version word per node (optimistic lock
  coupling), which changes the storage format.
* The balancing is serial, so inserts scale only while the balancing costs
  less than the descents that it follows; the root of every tree is on every
  path, which is why no published lock-free tree keeps in-place sizes.
* `Contains(node, root)` takes the root by value, so it can miss a rotation
  that changed the root after the call has started; pass the root by
  reference to search the current tree.
* Keys should be unique, as for `SizeBalancedTreeMethods`: duplicate keys are
  attached and balanced, but a node whose key is shared cannot be detached.

[issue]: https://github.com/linksplatform/Collections.Methods/issues/78
[pull]: https://github.com/linksplatform/Collections.Methods/pull/109
[efrb]: https://www.eecs.yorku.ca/research/techreports/2010/CSE-2010-04.pdf
[nm]: https://doi.org/10.1145/2555243.2555256
[hj]: https://doi.org/10.1145/2312005.2312036
[rm]: https://doi.org/10.1145/2684464.2684472
[castle]: https://doi.org/10.1145/2688500.2688551
[dvy]: https://doi.org/10.1145/2555243.2555269
[llx]: https://arxiv.org/abs/1712.06687
[ca]: https://doi.org/10.1016/j.jpdc.2017.11.007
[olc]: https://doi.org/10.1145/2933349.2933352
[abtree]: https://arxiv.org/abs/2112.15259
[augmented]: https://arxiv.org/abs/2405.10506
[waitfree]: https://arxiv.org/abs/2310.05293
[size]: https://arxiv.org/abs/2209.07100
[cbat]: https://arxiv.org/abs/2601.05225
[chromatic]: https://doi.org/10.1007/BF03036462
[larsen]: https://doi.org/10.1007/s00236-002-0086-3
[kl]: https://doi.org/10.1145/320613.320619
[root]: https://www.usenix.org/conference/atc18/presentation/arbel-raviv
[anomalies]: https://arxiv.org/abs/2208.08469
