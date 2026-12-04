namespace Platform::Collections::Methods::Benchmarks
{
    using namespace Platform::Collections::Methods::Tests;

    /// <summary>
    /// <para>Gets the attach and the detach orders of the nodes 1..n.</para>
    /// <para>Возвращает порядки присоединения и отсоединения узлов 1..n.</para>
    /// </summary>
    /// <remarks>
    /// <para>The random orders are produced by a std::mt19937 generator seeded with 115, so every run uses the same orders.</para>
    /// <para>Случайные порядки создаются генератором std::mt19937 с начальным значением 115, поэтому при каждом запуске используются одни и те же порядки.</para>
    /// </remarks>
    /// <param name="n">
    /// <para>The number of nodes.</para>
    /// <para>Число узлов.</para>
    /// </param>
    /// <param name="order">
    /// <para>The order of the nodes.</para>
    /// <para>Порядок узлов.</para>
    /// </param>
    /// <returns>
    /// <para>The attach order followed by the detach order.</para>
    /// <para>Порядок присоединения, за которым следует порядок отсоединения.</para>
    /// </returns>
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

    /// <summary>
    /// <para>Creates a tree with the nodes 1..n allocated.</para>
    /// <para>Создаёт дерево с выделенными узлами 1..n.</para>
    /// </summary>
    /// <remarks>
    /// <para>The tree is created on the heap, because the trees are too large for the stack.</para>
    /// <para>Дерево создаётся в куче, потому что деревья слишком велики для стека.</para>
    /// </remarks>
    /// <typeparam name="TTree">
    /// <para>The type of the tree.</para>
    /// <para>Тип дерева.</para>
    /// </typeparam>
    /// <param name="n">
    /// <para>The number of nodes to allocate.</para>
    /// <para>Число выделяемых узлов.</para>
    /// </param>
    /// <returns>
    /// <para>The created tree.</para>
    /// <para>Созданное дерево.</para>
    /// </returns>
    template <typename TTree> std::unique_ptr<TTree> CreateTree(std::size_t n)
    {
        auto tree = std::make_unique<TTree>();
        for (std::size_t i = 0; i < n; i++)
        {
            tree->Allocate();
        }
        return tree;
    }

    /// <summary>
    /// <para>Attaches the nodes 1..n to a tree and then detaches all of them.</para>
    /// <para>Присоединяет узлы 1..n к дереву, а затем отсоединяет их все.</para>
    /// </summary>
    /// <typeparam name="TTree">
    /// <para>The type of the tree.</para>
    /// <para>Тип дерева.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    /// <param name="n">
    /// <para>The number of nodes.</para>
    /// <para>Число узлов.</para>
    /// </param>
    /// <param name="order">
    /// <para>The order of the nodes.</para>
    /// <para>Порядок узлов.</para>
    /// </param>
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

    /// <summary>
    /// <para>Looks every one of the nodes 1..n up in a tree built in the given order.</para>
    /// <para>Ищет каждый из узлов 1..n в дереве, построенном в заданном порядке.</para>
    /// </summary>
    /// <typeparam name="TTree">
    /// <para>The type of the tree.</para>
    /// <para>Тип дерева.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    /// <param name="n">
    /// <para>The number of nodes.</para>
    /// <para>Число узлов.</para>
    /// </param>
    /// <param name="order">
    /// <para>The order of the nodes.</para>
    /// <para>Порядок узлов.</para>
    /// </param>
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

    /// <summary>
    /// <para>Creates an empty tree that can hold n nodes besides the zero node, so the allocated bytes are the storage of the tree.</para>
    /// <para>Создаёт пустое дерево, способное хранить n узлов помимо нулевого, так что выделенные байты составляют хранилище дерева.</para>
    /// </summary>
    /// <typeparam name="TTree">
    /// <para>The type of the tree.</para>
    /// <para>Тип дерева.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    template <typename TTree> void Create(benchmark::State& state)
    {
        Measure(state, [&]
        {
            auto tree = std::make_unique<TTree>();
            benchmark::DoNotOptimize(tree.get());
        });
    }

    /// <summary>
    /// <para>Registers the attach and detach, search and storage benchmarks of a tree.</para>
    /// <para>Регистрирует бенчмарки присоединения и отсоединения, поиска и хранилища дерева.</para>
    /// </summary>
    /// <typeparam name="TTree">
    /// <para>The tree template, whose arguments are the capacity and the type of the node indices.</para>
    /// <para>Шаблон дерева, аргументами которого являются ёмкость и тип индексов узлов.</para>
    /// </typeparam>
    /// <param name="name">
    /// <para>The name of the tree in the names of the benchmarks.</para>
    /// <para>Имя дерева в именах бенчмарков.</para>
    /// </param>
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

    /// <summary>
    /// <para>Registers the benchmarks of all the trees.</para>
    /// <para>Регистрирует бенчмарки всех деревьев.</para>
    /// </summary>
    inline void RegisterTrees()
    {
        RegisterTree<SizeBalancedTree>("SizeBalancedTree");
        RegisterTree<RecursionlessSizeBalancedTree>("RecursionlessSizeBalancedTree");
        RegisterTree<SizedAndThreadedAVLBalancedTree>("SizedAndThreadedAVLBalancedTree");
    }
}
