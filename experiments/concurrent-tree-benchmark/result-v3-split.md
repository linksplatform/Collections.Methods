# Single-threaded split between lock-free attaches and balancing

Command: `dotnet run -c Release -- split`

1000000 nodes, one thread, microseconds per node

| Threshold | Lock-free attaches | Balancing |
| ---: | ---: | ---: |
| 64 | 1.44 | 1.37 |
| 1024 | 1.17 | 1.18 |
| 4096 | 1.15 | 1.31 |

Balancing costs about as much as the descents. It runs serially under the
exclusive gate, so by Amdahl's law insert-only throughput can grow by at most
about 2x however many threads attach in parallel.
