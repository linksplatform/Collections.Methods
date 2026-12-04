namespace Platform::Collections::Methods::Benchmarks
{
    using namespace Platform::Collections::Methods::Tests;

    // The attach and the detach orders of the nodes 1..n.
    inline std::pair<std::vector<std::uint32_t>, std::vector<std::uint32_t>> TreeOrders(std::size_t n, Order order)
    {
        std::vector<std::uint32_t> nodes(n);
        std::iota(nodes.begin(), nodes.end(), 1u);
        if (order == Order::Descending)
        {
            std::reverse(nodes.begin(), nodes.end());
        }
        if (order != Order::Random)
        {
            return { nodes, nodes };
        }
        std::mt19937 random(115);
        auto detach = nodes;
        std::shuffle(nodes.begin(), nodes.end(), random);
        std::shuffle(detach.begin(), detach.end(), random);
        return { nodes, detach };
    }

    // A tree with nodes 1..n allocated; the trees are too large for the stack.
    template <typename TTree> std::unique_ptr<TTree> CreateTree(std::size_t n)
    {
        auto tree = std::make_unique<TTree>();
        for (std::size_t i = 0; i < n; i++)
        {
            tree->Allocate();
        }
        return tree;
    }

    // Attaches the nodes 1..n to a tree and then detaches all of them.
    template <typename TTree> void AttachAndDetach(benchmark::State& state, std::size_t n, Order order)
    {
        auto [attach, detach] = TreeOrders(n, order);
        auto tree = CreateTree<TTree>(n);
        Measure(state, [&]
        {
            for (auto node : attach)
            {
                tree->Attach(&tree->Root, node);
            }
            benchmark::DoNotOptimize(tree->Root);
            for (auto node : detach)
            {
                tree->Detach(&tree->Root, node);
            }
        });
    }

    // Looks every one of the nodes 1..n up in a tree built in the given order.
    template <typename TTree> void Search(benchmark::State& state, std::size_t n, Order order)
    {
        auto [attach, lookup] = TreeOrders(n, order);
        auto tree = CreateTree<TTree>(n);
        for (auto node : attach)
        {
            tree->Attach(&tree->Root, node);
        }
        Measure(state, [&]
        {
            std::size_t found = 0;
            for (auto node : lookup)
            {
                found += tree->Contains(node, tree->Root) ? 1 : 0;
            }
            benchmark::DoNotOptimize(found);
        });
    }

    // Creates an empty tree that can hold n nodes besides the zero node, so the allocated bytes are the storage of the tree.
    template <typename TTree> void Create(benchmark::State& state)
    {
        Measure(state, [&]
        {
            auto tree = std::make_unique<TTree>();
            benchmark::DoNotOptimize(tree.get());
        });
    }

    template <template <std::size_t, typename> typename TTree> void RegisterTree(const std::string& name)
    {
        for (auto order : { Order::Ascending, Order::Descending, Order::Random })
        {
            for (auto n : { SmallN, LargeN })
            {
                auto parameters = "N:" + std::to_string(n) + "/Order:" + NameOf(order);
                Register("TreeBenchmarks", name, parameters, [n, order](benchmark::State& state) { AttachAndDetach<TTree<LargeN + 1, std::uint32_t>>(state, n, order); });
                Register("TreeSearchBenchmarks", name, parameters, [n, order](benchmark::State& state) { Search<TTree<LargeN + 1, std::uint32_t>>(state, n, order); });
            }
        }
        Register("StorageBenchmarks", name, "N:" + std::to_string(SmallN), Create<TTree<SmallN + 1, std::uint32_t>>);
        Register("StorageBenchmarks", name, "N:" + std::to_string(LargeN), Create<TTree<LargeN + 1, std::uint32_t>>);
    }

    inline void RegisterTrees()
    {
        RegisterTree<SizeBalancedTree>("SizeBalancedTree");
        RegisterTree<RecursionlessSizeBalancedTree>("RecursionlessSizeBalancedTree");
        RegisterTree<SizedAndThreadedAVLBalancedTree>("SizedAndThreadedAVLBalancedTree");
    }
}
