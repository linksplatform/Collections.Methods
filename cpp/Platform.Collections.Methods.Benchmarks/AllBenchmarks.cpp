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

/// <summary>
/// <para>Registers and runs the benchmarks of the trees and the lists.</para>
/// <para>Регистрирует и запускает бенчмарки деревьев и списков.</para>
/// </summary>
/// <param name="argc">
/// <para>The number of command line arguments.</para>
/// <para>Число аргументов командной строки.</para>
/// </param>
/// <param name="argv">
/// <para>The command line arguments, which Google Benchmark reads.</para>
/// <para>Аргументы командной строки, которые читает Google Benchmark.</para>
/// </param>
/// <returns>
/// <para>0 on success; 1 if there are unrecognized arguments.</para>
/// <para>0 при успехе; 1, если есть нераспознанные аргументы.</para>
/// </returns>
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
