#include <benchmark/benchmark.h>
#include <algorithm>
#include <cstdint>
#include <memory>
#include <numeric>
#include <random>
#include <vector>

#include <Platform.Collections.Methods.h>
#include "../Platform.Collections.Methods.Tests/Trees.h"

using namespace Platform::Collections::Methods::Tests;

namespace
{
    // The trees hold this many nodes; the largest benchmark uses all of them but the zero node.
    constexpr std::size_t Capacity = 100001;

    enum Order : std::int64_t { Ascending, Descending, Random };

    // The attach and the detach orders of the nodes 1..n.
    std::pair<std::vector<std::uint32_t>, std::vector<std::uint32_t>> Orders(std::size_t n, std::int64_t order)
    {
        std::vector<std::uint32_t> nodes(n);
        std::iota(nodes.begin(), nodes.end(), 1u);
        if (order == Descending)
        {
            std::reverse(nodes.begin(), nodes.end());
        }
        if (order != Random)
        {
            return { nodes, nodes };
        }
        std::mt19937 random(115);
        auto detach = nodes;
        std::shuffle(nodes.begin(), nodes.end(), random);
        std::shuffle(detach.begin(), detach.end(), random);
        return { nodes, detach };
    }

    // Attaches the nodes 1..n to a tree and then detaches all of them.
    template <typename TTree> void AttachAndDetach(benchmark::State& state)
    {
        auto n = static_cast<std::size_t>(state.range(0));
        auto [attach, detach] = Orders(n, state.range(1));
        auto tree = std::make_unique<TTree>();
        for (std::size_t i = 0; i < n; i++)
        {
            tree->Allocate();
        }
        for (auto _ : state)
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
        }
        state.SetItemsProcessed(state.iterations() * static_cast<std::int64_t>(n) * 2);
    }

    void Arguments(benchmark::internal::Benchmark* benchmark)
    {
        benchmark->ArgNames({ "N", "Order" });
        for (auto n : { 1000, 100000 })
        {
            for (auto order : { Ascending, Descending, Random })
            {
                benchmark->Args({ n, order });
            }
        }
    }
}

static void BM_SizeBalancedTree(benchmark::State& state) { AttachAndDetach<SizeBalancedTree<Capacity, std::uint32_t>>(state); }

static void BM_RecursionlessSizeBalancedTree(benchmark::State& state) { AttachAndDetach<RecursionlessSizeBalancedTree<Capacity, std::uint32_t>>(state); }

static void BM_SizedAndThreadedAVLBalancedTree(benchmark::State& state) { AttachAndDetach<SizedAndThreadedAVLBalancedTree<Capacity, std::uint32_t>>(state); }

BENCHMARK(BM_SizeBalancedTree)->Apply(Arguments);
BENCHMARK(BM_RecursionlessSizeBalancedTree)->Apply(Arguments);
BENCHMARK(BM_SizedAndThreadedAVLBalancedTree)->Apply(Arguments);

BENCHMARK_MAIN();
