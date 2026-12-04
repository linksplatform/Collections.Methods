namespace Platform::Collections::Methods::Benchmarks
{
    using namespace Platform::Collections::Methods::Tests;

    template <std::size_t N> using DynamicRelativeCircularList = DynamicRelativeCircularDoublyLinkedList<N, 1>;

    template <std::size_t N> using DynamicRelativeOpenList = DynamicRelativeOpenDoublyLinkedList<N, 1>;

    // Measures the same tree algorithm with static (CRTP) and with dynamic (virtual) calls of the storage accessors.
    template <template <std::size_t, typename> typename TStaticTree, template <std::size_t, typename> typename TDynamicTree> void RegisterTreeDispatch(const std::string& name)
    {
        for (auto n : { SmallN, LargeN })
        {
            auto parameters = "N:" + std::to_string(n) + "/Order:Random/Dispatch:";
            Register("DispatchBenchmarks", name, parameters + "Static", [n](benchmark::State& state) { AttachAndDetach<TStaticTree<LargeN + 1, std::uint32_t>>(state, n, Order::Random); });
            Register("DispatchBenchmarks", name, parameters + "Dynamic", [n](benchmark::State& state) { AttachAndDetach<TDynamicTree<LargeN + 1, std::uint32_t>>(state, n, Order::Random); });
        }
    }

    // Measures the same list algorithm with static (CRTP) and with dynamic (virtual) calls of the storage accessors.
    template <template <std::size_t> typename TStaticList, template <std::size_t> typename TDynamicList, bool Relative> void RegisterListDispatch(const std::string& name)
    {
        for (auto n : { SmallN, LargeN })
        {
            auto parameters = "N:" + std::to_string(n) + "/Dispatch:";
            Register("DispatchBenchmarks", name, parameters + "Static", [n](benchmark::State& state) { AttachAndDetachList<TStaticList<LargeN + 1>, Relative>(state, n); });
            Register("DispatchBenchmarks", name, parameters + "Dynamic", [n](benchmark::State& state) { AttachAndDetachList<TDynamicList<LargeN + 1>, Relative>(state, n); });
        }
    }

    inline void RegisterDispatch()
    {
        RegisterTreeDispatch<SizeBalancedTree, DynamicSizeBalancedTree>("SizeBalancedTree");
        RegisterTreeDispatch<RecursionlessSizeBalancedTree, DynamicRecursionlessSizeBalancedTree>("RecursionlessSizeBalancedTree");
        RegisterTreeDispatch<SizedAndThreadedAVLBalancedTree, DynamicSizedAndThreadedAVLBalancedTree>("SizedAndThreadedAVLBalancedTree");
        RegisterListDispatch<AbsoluteCircularDoublyLinkedList, DynamicAbsoluteCircularDoublyLinkedList, false>("AbsoluteCircularDoublyLinkedList");
        RegisterListDispatch<AbsoluteOpenDoublyLinkedList, DynamicAbsoluteOpenDoublyLinkedList, false>("AbsoluteOpenDoublyLinkedList");
        RegisterListDispatch<RelativeCircularList, DynamicRelativeCircularList, true>("RelativeCircularDoublyLinkedList");
        RegisterListDispatch<RelativeOpenList, DynamicRelativeOpenList, true>("RelativeOpenDoublyLinkedList");
    }
}
