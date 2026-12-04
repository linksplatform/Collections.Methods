1000000 nodes, 6 logical processors, .NET 10.0.12,
best of 3 runs, million operations per second

## Insert only

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.54 | - | - | - |
| SBT + lock | 0.52 | 0.37 | 0.31 | 0.35 |
| SBT + ReaderWriterLockSlim | 0.55 | 0.26 | 0.31 | 0.33 |
| Partially lock-free SBT, threshold 64 | 0.28 | 0.21 | 0.17 | 0.14 |
| Partially lock-free SBT, threshold 1024 | 0.25 | 0.20 | 0.19 | 0.19 |
| Partially lock-free SBT, threshold 4096 | 0.34 | 0.33 | 0.32 | 0.31 |

## Read mostly (90% Contains, 10% Attach)

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.83 | - | - | - |
| SBT + lock | 0.93 | 0.57 | 0.54 | 0.47 |
| SBT + ReaderWriterLockSlim | 0.78 | 0.56 | 0.38 | 0.32 |
| Partially lock-free SBT, threshold 64 | 0.70 | 0.42 | 0.32 | 0.34 |
| Partially lock-free SBT, threshold 1024 | 0.67 | 0.74 | 0.78 | 0.58 |
| Partially lock-free SBT, threshold 4096 | 0.76 | 1.08 | 1.30 | 1.32 |
