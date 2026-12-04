#include <benchmark/benchmark.h>
#include <algorithm>
#include <atomic>
#include <cstdint>
#include <cstdlib>
#include <memory>
#include <new>
#include <numeric>
#include <random>
#include <string>
#include <utility>
#include <vector>

#include <Platform.Collections.Methods.h>
#include "../Platform.Collections.Methods.Tests/Trees.h"

#include "../Platform.Collections.Methods.Tests/AllocationCounter.cpp"
#include "Measurement.cpp"
#include "TreesBenchmark.cpp"
#include "ListsBenchmark.cpp"
#include "DispatchBenchmark.cpp"

int main(int argc, char** argv)
{
    Platform::Collections::Methods::Benchmarks::RegisterTrees();
    Platform::Collections::Methods::Benchmarks::RegisterLists();
    Platform::Collections::Methods::Benchmarks::RegisterDispatch();
    benchmark::Initialize(&argc, argv);
    if (benchmark::ReportUnrecognizedArguments(argc, argv))
    {
        return 1;
    }
    benchmark::RunSpecifiedBenchmarks();
    benchmark::Shutdown();
    return 0;
}
