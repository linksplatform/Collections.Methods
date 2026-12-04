namespace Platform::Collections::Methods::Benchmarks
{
    /// <summary>
    /// <para>The order in which the nodes are attached to and detached from a tree, as in the C# benchmarks.</para>
    /// <para>Порядок, в котором узлы присоединяются к дереву и отсоединяются от него, как в бенчмарках на C#.</para>
    /// </summary>
    /// <remarks>
    /// <para>Ascending attaches and detaches the nodes 1..n in increasing order, Descending in decreasing order, and Random in two independent pseudo-random orders.</para>
    /// <para>Ascending присоединяет и отсоединяет узлы 1..n в порядке возрастания, Descending — в порядке убывания, а Random — в двух независимых псевдослучайных порядках.</para>
    /// </remarks>
    enum class Order : std::int64_t { Ascending, Descending, Random };

    /// <summary>
    /// <para>The small size of the benchmarks, as in the C# benchmarks.</para>
    /// <para>Малый размер бенчмарков, как в бенчмарках на C#.</para>
    /// </summary>
    constexpr std::size_t SmallN = 1000;
    /// <summary>
    /// <para>The large size of the benchmarks, as in the C# benchmarks.</para>
    /// <para>Большой размер бенчмарков, как в бенчмарках на C#.</para>
    /// </summary>
    constexpr std::size_t LargeN = 100000;

    /// <summary>
    /// <para>Runs the measured body once per benchmark iteration and reports the bytes it allocates per iteration.</para>
    /// <para>Выполняет измеряемое тело один раз за итерацию бенчмарка и сообщает, сколько байт оно выделяет за итерацию.</para>
    /// </summary>
    /// <remarks>
    /// <para>The body runs once before, to warm up, as BenchmarkDotNet does, so the lazily grown stacks of the recursionless tree are reported only by the storage of the trees, not by every operation.</para>
    /// <para>Тело сначала выполняется один раз для прогрева, как это делает BenchmarkDotNet, поэтому лениво растущие стеки безрекурсивного дерева учитываются только в бенчмарках хранилища деревьев, а не в каждой операции.</para>
    /// </remarks>
    /// <typeparam name="TBody">
    /// <para>The type of the measured body.</para>
    /// <para>Тип измеряемого тела.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    /// <param name="body">
    /// <para>The measured body.</para>
    /// <para>Измеряемое тело.</para>
    /// </param>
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

    /// <summary>
    /// <para>Registers a benchmark under the same group, structure and parameter names as its C# counterpart.</para>
    /// <para>Регистрирует бенчмарк под теми же именами группы, структуры и параметров, что и его аналог на C#.</para>
    /// </summary>
    /// <typeparam name="TFunction">
    /// <para>The type of the benchmark function.</para>
    /// <para>Тип функции бенчмарка.</para>
    /// </typeparam>
    /// <param name="group">
    /// <para>The name of the benchmark group.</para>
    /// <para>Имя группы бенчмарков.</para>
    /// </param>
    /// <param name="structure">
    /// <para>The name of the benchmarked structure.</para>
    /// <para>Имя измеряемой структуры.</para>
    /// </param>
    /// <param name="parameters">
    /// <para>The parameters of the benchmark, such as N:1000.</para>
    /// <para>Параметры бенчмарка, например N:1000.</para>
    /// </param>
    /// <param name="function">
    /// <para>The function that runs the benchmark.</para>
    /// <para>Функция, выполняющая бенчмарк.</para>
    /// </param>
    template <typename TFunction> void Register(const std::string& group, const std::string& structure, const std::string& parameters, TFunction&& function)
    {
        benchmark::RegisterBenchmark(group + "/" + structure + "/" + parameters, std::forward<TFunction>(function));
    }

    /// <summary>
    /// <para>Gets the name of an order as it appears in the names of the benchmarks.</para>
    /// <para>Возвращает имя порядка в том виде, в каком оно входит в имена бенчмарков.</para>
    /// </summary>
    /// <param name="order">
    /// <para>The order.</para>
    /// <para>Порядок.</para>
    /// </param>
    /// <returns>
    /// <para>Ascending, Descending or Random.</para>
    /// <para>Ascending, Descending или Random.</para>
    /// </returns>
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
