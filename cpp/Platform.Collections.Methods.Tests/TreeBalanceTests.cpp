namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks that every tree keeps a near-optimal height for workloads that used to degenerate size-balanced trees.</para>
    /// <para>Проверяет, что каждое дерево сохраняет близкую к оптимальной высоту на нагрузках, которые раньше вырождали деревья, сбалансированные по размеру.</para>
    /// </summary>
    namespace TreeBalance
    {
        inline constexpr std::uint32_t N = 2048;
        inline constexpr std::size_t Capacity = (2 * N) + 2;

        /// <summary>
        /// <para>The largest number of levels that an AVL tree or a size balanced tree with the specified number of nodes can have.</para>
        /// <para>Наибольшее число уровней, которое может иметь АВЛ-дерево или дерево, сбалансированное по размеру, с указанным числом узлов.</para>
        /// </summary>
        /// <remarks>
        /// The sparsest tree of each kind with h levels has m(h) = m(h - 1) + m(h - 2) + 1 nodes, where m(1) = 1 and m(2) = 2,
        /// so both kinds are at most about 1.44 * log2(n) levels high.
        /// </remarks>
        inline int MaximumHeight(std::uint64_t count)
        {
            auto height = 0;
            std::uint64_t previous = 0;
            std::uint64_t current = 1;
            while (current <= count)
            {
                height++;
                auto next = current + previous + 1;
                previous = current;
                current = next;
            }
            return height;
        }

        template <typename TTree> int Height(TTree& tree, std::uint32_t node)
        {
            if (node == 0)
            {
                return 0;
            }
            return 1 + std::max(Height(tree, tree.LeftOf(node)), Height(tree, tree.RightOf(node)));
        }

        /// <summary>
        /// <para>Checks the sizes and Chen's property: each child is at least as large as both children of its sibling.</para>
        /// <para>Проверяет размеры и свойство Чена: каждый потомок не меньше обоих потомков своего брата.</para>
        /// </summary>
        template <typename TTree> std::uint32_t CheckSizeBalanced(TTree& tree, std::uint32_t node)
        {
            if (node == 0)
            {
                return 0;
            }
            auto left = tree.LeftOf(node);
            auto right = tree.RightOf(node);
            auto leftSize = CheckSizeBalanced(tree, left);
            auto rightSize = CheckSizeBalanced(tree, right);
            if (tree.SizeOf(node) != leftSize + rightSize + 1)
            {
                throw std::runtime_error("Node " + std::to_string(node) + " has a wrong size.");
            }
            if (leftSize < tree.SizeOf(tree.LeftOf(right)) || leftSize < tree.SizeOf(tree.RightOf(right))
                || rightSize < tree.SizeOf(tree.LeftOf(left)) || rightSize < tree.SizeOf(tree.RightOf(left)))
            {
                throw std::runtime_error("Node " + std::to_string(node) + " breaks the size balanced tree property.");
            }
            return leftSize + rightSize + 1;
        }

        template <typename TTree> void AssertBalanced(TTree& tree, bool sizeBalanced)
        {
            auto count = tree.Count();
            auto height = Height(tree, tree.Root);
            auto limit = MaximumHeight(count);
            ASSERT_LE(height, limit) << "height " << height << " exceeds " << limit << " for " << count << " nodes";
            // Sizes, order and, for the AVL tree, balances and threads (like g_tree_node_check of GLib).
            ASSERT_NO_THROW(tree.ValidateTree(tree.Root));
            if (sizeBalanced)
            {
                ASSERT_NO_THROW(CheckSizeBalanced(tree, tree.Root));
            }
        }

        template <typename TTree> std::string Shape(TTree& tree)
        {
            std::string shape = std::to_string(tree.Root);
            for (std::uint32_t node = 1; node < Capacity; node++)
            {
                if (tree.SizeOf(node) != 0)
                {
                    shape += " " + std::to_string(node) + ":" + std::to_string(tree.LeftOf(node)) + "," + std::to_string(tree.RightOf(node)) + "," + std::to_string(tree.SizeOf(node));
                }
            }
            return shape;
        }

        inline std::vector<std::uint32_t> Keys(const std::string& workload)
        {
            std::vector<std::uint32_t> keys;
            if (workload == "Ascending")
            {
                for (std::uint32_t i = 1; i <= N; i++) keys.push_back(i);
            }
            else if (workload == "Descending")
            {
                for (std::uint32_t i = N; i >= 1; i--) keys.push_back(i);
            }
            else if (workload == "Random")
            {
                for (std::uint32_t i = 1; i <= N; i++) keys.push_back(i);
                std::mt19937 random(577);
                std::shuffle(keys.begin(), keys.end(), random);
            }
            else if (workload == "InterleavedHotAndCold")
            {
                // The pattern of issue linksplatform/Data.Doublets#577: links that share one source
                // ("hot" keys in one narrow range) are created alternately with unrelated links ("cold" keys).
                for (std::uint32_t i = 1; i <= N; i++)
                {
                    keys.push_back(i);
                    keys.push_back(N + i);
                }
            }
            else if (workload == "InterleavedHotAndColdMirrored")
            {
                for (std::uint32_t i = N; i >= 1; i--)
                {
                    keys.push_back(N + i);
                    keys.push_back(i);
                }
            }
            else if (workload == "AlternatingEnds")
            {
                for (std::uint32_t i = 1; i <= N; i++)
                {
                    keys.push_back(i);
                    keys.push_back((2 * N) + 1 - i);
                }
            }
            return keys;
        }

        inline const std::string Workloads[] = { "Ascending", "Descending", "Random", "InterleavedHotAndCold", "InterleavedHotAndColdMirrored", "AlternatingEnds" };

        template <typename TTree> void AttachKeepsHeightNearOptimal(bool sizeBalanced)
        {
            for (const auto& workload : Workloads)
            {
                SCOPED_TRACE(workload);
                auto tree = std::make_unique<TTree>();
                for (auto key : Keys(workload))
                {
                    tree->Attach(&tree->Root, key);
                    AssertBalanced(*tree, sizeBalanced);
                    if (::testing::Test::HasFatalFailure())
                    {
                        return;
                    }
                }
            }
        }

        template <typename TTree> void DetachKeepsHeightNearOptimal(bool sizeBalanced)
        {
            auto tree = std::make_unique<TTree>();
            for (std::uint32_t key = 1; key <= N; key++)
            {
                tree->Attach(&tree->Root, key);
            }
            // Removing one whole side shifts all the weight to the other side of the root.
            for (std::uint32_t key = 1; key <= N - 8; key++)
            {
                tree->Detach(&tree->Root, key);
                AssertBalanced(*tree, sizeBalanced);
                if (::testing::Test::HasFatalFailure())
                {
                    return;
                }
            }
        }

        template <typename TTree> void RandomChurnKeepsHeightNearOptimal(bool sizeBalanced)
        {
            auto tree = std::make_unique<TTree>();
            std::mt19937 random(577);
            std::vector<std::uint32_t> present;
            std::vector<std::uint32_t> absent;
            for (std::uint32_t i = 1; i <= N; i++) absent.push_back(i);
            for (std::uint32_t step = 0; step < 8 * N; step++)
            {
                // Bias towards growth in the first half and towards shrinking in the second half.
                auto grow = present.empty() || (!absent.empty() && random() % 4 < (step < 4 * N ? 3u : 1u));
                auto& source = grow ? absent : present;
                auto index = random() % source.size();
                auto key = source[index];
                source[index] = source.back();
                source.pop_back();
                if (grow)
                {
                    tree->Attach(&tree->Root, key);
                    present.push_back(key);
                }
                else
                {
                    tree->Detach(&tree->Root, key);
                    absent.push_back(key);
                }
                AssertBalanced(*tree, sizeBalanced);
                if (::testing::Test::HasFatalFailure())
                {
                    return;
                }
            }
        }

        /// <summary>
        /// <para>A tree built by other code (here a path of right children, as older versions could build) is rebuilt by the first operation that finds a too long path.</para>
        /// <para>Дерево, построенное другим кодом (здесь путь из правых потомков, как могли строить старые версии), перестраивается первой операцией, нашедшей слишком длинный путь.</para>
        /// </summary>
        template <typename TTree> void TreesBuiltByOtherCodeAreRebuilt(bool attach)
        {
            for (std::uint32_t count = 1; count <= 200; count++)
            {
                SCOPED_TRACE(count);
                auto tree = std::make_unique<TTree>();
                for (std::uint32_t node = 1; node <= count; node++)
                {
                    ASSERT_EQ(node, tree->Allocate());
                    tree->SetNode(node, 0, node < count ? node + 1 : 0, count - node + 1);
                }
                tree->Root = 1;
                if (attach)
                {
                    tree->Attach(&tree->Root, count + 1);
                }
                else
                {
                    tree->Detach(&tree->Root, count);
                }
                auto expected = attach ? count + 1 : count - 1;
                ASSERT_EQ(expected, tree->Count());
                AssertBalanced(*tree, true);
                for (std::uint32_t key = 1; key <= expected; key++)
                {
                    ASSERT_TRUE(tree->Contains(key, tree->Root));
                }
            }
        }

        using SizeBalanced = InspectableSizeBalancedTree<Capacity, std::uint32_t>;
        using RecursionlessSizeBalanced = InspectableRecursionlessSizeBalancedTree<Capacity, std::uint32_t>;
        using AVL = InspectableSizedAndThreadedAVLBalancedTree<Capacity, std::uint32_t>;
    }

    TEST(TreeBalanceTests, SizeBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    TEST(TreeBalanceTests, SizeBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    TEST(TreeBalanceTests, SizeBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    TEST(TreeBalanceTests, RecursiveAndRecursionlessTreesHaveTheSameShape)
    {
        auto recursive = std::make_unique<TreeBalance::SizeBalanced>();
        auto recursionless = std::make_unique<TreeBalance::RecursionlessSizeBalanced>();
        std::mt19937 random(592);
        std::unordered_set<std::uint32_t> present;
        for (std::uint32_t step = 0; step < 8 * TreeBalance::N; step++)
        {
            std::uint32_t key = (random() % TreeBalance::N) + 1;
            if (present.erase(key) != 0)
            {
                recursive->Detach(&recursive->Root, key);
                recursionless->Detach(&recursionless->Root, key);
            }
            else
            {
                present.insert(key);
                recursive->Attach(&recursive->Root, key);
                recursionless->Attach(&recursionless->Root, key);
            }
            if (step % 64 == 0)
            {
                ASSERT_EQ(TreeBalance::Shape(*recursive), TreeBalance::Shape(*recursionless)) << "step " << step;
            }
        }
        ASSERT_EQ(TreeBalance::Shape(*recursive), TreeBalance::Shape(*recursionless));
    }

    TEST(TreeBalanceTests, SizeBalancedTreeBuiltByOtherCodeIsRebuiltOnAttach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::SizeBalanced>(true); }

    TEST(TreeBalanceTests, SizeBalancedTreeBuiltByOtherCodeIsRebuiltOnDetach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::SizeBalanced>(false); }

    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeBuiltByOtherCodeIsRebuiltOnAttach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::RecursionlessSizeBalanced>(true); }

    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeBuiltByOtherCodeIsRebuiltOnDetach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::RecursionlessSizeBalanced>(false); }
}
