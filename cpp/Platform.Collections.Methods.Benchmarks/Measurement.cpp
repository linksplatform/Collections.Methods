namespace Platform::Collections::Methods::Benchmarks
{
    // The order in which the nodes are attached to and detached from a tree, as in the C# benchmarks.
    enum class Order : std::int64_t { Ascending, Descending, Random };

    // The sizes of the benchmarks, as in the C# benchmarks.
    constexpr std::size_t SmallN = 1000;
    constexpr std::size_t LargeN = 100000;

    // Runs the measured body once per benchmark iteration and reports the bytes it allocates per iteration.
    // The body runs once before, to warm up, as BenchmarkDotNet does, so the lazily grown stacks of the
    // recursionless tree are reported only by the storage of the trees, not by every operation.
    template <typename TBody> void Measure(benchmark::State& state, TBody&& body)
    {
        body();
        auto allocatedBefore = Tests::GetAllocatedBytes();
        for (auto _ : state)
        {
            body();
        }
        auto allocated = static_cast<double>(Tests::GetAllocatedBytes() - allocatedBefore);
        state.counters["AllocatedBytes"] = benchmark::Counter(allocated, benchmark::Counter::kAvgIterations);
    }

    // Registers a benchmark under the same group, structure and parameter names as its C# counterpart.
    template <typename TFunction> void Register(const std::string& group, const std::string& structure, const std::string& parameters, TFunction&& function)
    {
        benchmark::RegisterBenchmark(group + "/" + structure + "/" + parameters, std::forward<TFunction>(function));
    }

    inline std::string NameOf(Order order)
    {
        switch (order)
        {
            case Order::Ascending: return "Ascending";
            case Order::Descending: return "Descending";
            default: return "Random";
        }
    }
}
