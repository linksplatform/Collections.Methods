namespace Platform::Collections::Methods::Benchmarks
{
    using namespace Platform::Collections::Methods::Tests;

    // The relative lists of the benchmarks hold one list, whose head is this element.
    constexpr std::uint32_t Head = 0;

    template <std::size_t N> using RelativeCircularList = RelativeCircularDoublyLinkedList<N, 1>;

    template <std::size_t N> using RelativeOpenList = RelativeOpenDoublyLinkedList<N, 1>;

    // Attaches the elements 1..n to a list as last ones and then detaches all of them from the first one.
    template <typename TList, bool Relative> void AttachAndDetachList(benchmark::State& state, std::size_t n)
    {
        auto list = std::make_unique<TList>();
        Measure(state, [&]
        {
            for (std::uint32_t element = 1; element <= n; element++)
            {
                if constexpr (Relative) { list->AttachAsLast(Head, element); } else { list->AttachAsLast(element); }
            }
            benchmark::DoNotOptimize(list.get());
            for (std::uint32_t element = 1; element <= n; element++)
            {
                if constexpr (Relative) { list->Detach(Head, element); } else { list->Detach(element); }
            }
        });
    }

    // Creates an empty list storage that can hold n elements besides the zero element.
    template <typename TList> void CreateList(benchmark::State& state)
    {
        Measure(state, [&]
        {
            auto list = std::make_unique<TList>();
            benchmark::DoNotOptimize(list.get());
        });
    }

    template <template <std::size_t> typename TList, bool Relative> void RegisterList(const std::string& name)
    {
        for (auto n : { SmallN, LargeN })
        {
            Register("ListBenchmarks", name, "N:" + std::to_string(n), [n](benchmark::State& state) { AttachAndDetachList<TList<LargeN + 1>, Relative>(state, n); });
        }
        Register("StorageBenchmarks", name, "N:" + std::to_string(SmallN), CreateList<TList<SmallN + 1>>);
        Register("StorageBenchmarks", name, "N:" + std::to_string(LargeN), CreateList<TList<LargeN + 1>>);
    }

    inline void RegisterLists()
    {
        RegisterList<AbsoluteCircularDoublyLinkedList, false>("AbsoluteCircularDoublyLinkedList");
        RegisterList<AbsoluteOpenDoublyLinkedList, false>("AbsoluteOpenDoublyLinkedList");
        RegisterList<RelativeCircularList, true>("RelativeCircularDoublyLinkedList");
        RegisterList<RelativeOpenList, true>("RelativeOpenDoublyLinkedList");
    }
}
