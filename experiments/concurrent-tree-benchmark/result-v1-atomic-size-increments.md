1000000 nodes, 6 logical processors, .NET 10.0.12,
best of 3 runs, million operations per second

## Insert only

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.63 | - | - | - |
| SBT + lock | 0.59 | 0.35 | 0.34 | 0.41 |
| SBT + ReaderWriterLockSlim | 0.59 | 0.33 | 0.35 | 0.37 |
| Partially lock-free SBT, threshold 64 | 0.30 | 0.22 | 0.19 | 0.16 |
| Partially lock-free SBT, threshold 1024 | 0.32 | 0.24 | 0.21 | 0.18 |

## Read mostly (90% Contains, 10% Attach)

| Tree | 1 thread | 2 threads | 4 threads | 6 threads |
| --- | ---: | ---: | ---: | ---: |
| SBT, no synchronization | 0.84 | - | - | - |
| SBT + lock | 0.91 | 0.58 | 0.50 | 0.63 |
| SBT + ReaderWriterLockSlim | 0.84 | 0.58 | 0.50 | 0.40 |
| Partially lock-free SBT, threshold 64 | 0.73 | 0.47 | 0.38 | 0.34 |
| Partially lock-free SBT, threshold 1024 | 0.80 | 0.81 | 0.76 | 0.66 |
