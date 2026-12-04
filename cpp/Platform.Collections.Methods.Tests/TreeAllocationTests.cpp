namespace Platform::Collections::Methods::Tests
{
    namespace
    {
        constexpr std::uint32_t AllocationTestNodes = 1000;

        std::uint32_t Scatter(std::uint32_t node) { return node * 7 % AllocationTestNodes + 1; }

        // Attaches all nodes in a scattered order, then detaches them all, and returns the root, which is zero again.
        template <typename TTree> std::uint32_t AttachAndDetachAll(TTree& tree)
        {
            for (std::uint32_t node = 1; node <= AllocationTestNodes; node++)
            {
                tree.Attach(&tree.Root, Scatter(node));
            }
            for (std::uint32_t node = 1; node <= AllocationTestNodes; node++)
            {
                tree.Detach(&tree.Root, Scatter(node));
            }
            return tree.Root;
        }

        // A plain tree, as a user of the library writes it, allocates nothing per attach and detach once it is warmed up:
        // the recursionless tree grows its path and maintenance stacks only up to the deepest path it has seen.
        template <typename TTree> void ExpectNoAllocationsAfterWarmUp()
        {
#ifdef ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            GTEST_SKIP() << "The tree validation allocates.";
#else
            auto tree = std::make_unique<TTree>();
            for (std::uint32_t node = 1; node <= AllocationTestNodes; node++)
            {
                tree->Allocate();
            }
            ASSERT_EQ(0u, AttachAndDetachAll(*tree));
            auto before = GetAllocatedBytes();
            auto root = AttachAndDetachAll(*tree);
            auto allocated = GetAllocatedBytes() - before;
            ASSERT_EQ(0u, root);
            ASSERT_EQ(0u, allocated);
#endif
        }
    }

    TEST(TreeAllocationTests, SizeBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<SizeBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    TEST(TreeAllocationTests, RecursionlessSizeBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<RecursionlessSizeBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    TEST(TreeAllocationTests, SizedAndThreadedAVLBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<SizedAndThreadedAVLBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    TEST(TreeAllocationTests, CountsAllocations)
    {
        auto before = GetAllocatedBytes();
        auto buffer = std::make_unique<std::uint64_t[]>(4);
        auto allocated = GetAllocatedBytes() - before;
        buffer[0] = allocated;
        ASSERT_EQ(4 * sizeof(std::uint64_t), buffer[0]);
    }
}
