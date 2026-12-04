1000000 nodes, 6 logical processors, .NET 10.0.12,
best of 3 runs, million operations per second

## Insert only

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.45 | - | - | - |
| SBT + lock | 0.53 | 0.33 | 0.34 | 0.36 |
| SBT + ReaderWriterLockSlim | 0.48 | 0.28 | 0.30 | 0.32 |
| Partially lock-free SBT, threshold 64 | 0.40 | 0.31 | 0.26 | 0.39 |
| Partially lock-free SBT, threshold 1024 | 0.42 | 0.45 | 0.43 | 0.45 |
| Partially lock-free SBT, threshold 4096 | 0.41 | 0.39 | 0.47 | 0.39 |

## Read mostly (90% Contains, 10% Attach)

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.85 | - | - | - |
| SBT + lock | 0.79 | 0.54 | 0.60 | 0.48 |
| SBT + ReaderWriterLockSlim | 0.81 | 0.52 | 0.44 | 0.37 |
| Partially lock-free SBT, threshold 64 | 0.86 | 1.21 | 1.55 | 1.36 |
| Partially lock-free SBT, threshold 1024 | 0.76 | 1.49 | 1.89 | 1.82 |
| Partially lock-free SBT, threshold 4096 | 0.80 | 1.50 | 2.13 | 1.90 |
