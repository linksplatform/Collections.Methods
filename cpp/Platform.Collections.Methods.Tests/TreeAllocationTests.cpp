namespace Platform::Collections::Methods::Tests
{
    namespace
    {
        /// <summary>
        /// <para>The number of nodes that the allocation tests attach and detach.</para>
        /// <para>Число узлов, которые присоединяют и отсоединяют тесты выделения памяти.</para>
        /// </summary>
        constexpr std::uint32_t AllocationTestNodes = 1000;

        /// <summary>
        /// <para>Maps the numbers 1 to AllocationTestNodes onto the nodes 1 to AllocationTestNodes in a scattered order.</para>
        /// <para>Отображает числа от 1 до AllocationTestNodes на узлы от 1 до AllocationTestNodes в разбросанном порядке.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The number, from 1 to AllocationTestNodes.</para>
        /// <para>Число от 1 до AllocationTestNodes.</para>
        /// </param>
        /// <returns>
        /// <para>The node node * 7 % AllocationTestNodes + 1.</para>
        /// <para>Узел node * 7 % AllocationTestNodes + 1.</para>
        /// </returns>
        std::uint32_t Scatter(std::uint32_t node) { return node * 7 % AllocationTestNodes + 1; }

        /// <summary>
        /// <para>Attaches all nodes in a scattered order, then detaches them all.</para>
        /// <para>Присоединяет все узлы в разбросанном порядке, затем отсоединяет их все.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The plain tree type.</para>
        /// <para>Тип простого дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The empty tree.</para>
        /// <para>Пустое дерево.</para>
        /// </param>
        /// <returns>
        /// <para>The root of the tree, which is 0 again.</para>
        /// <para>Корень дерева, который снова равен 0.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Expects that a plain tree, as a user of the library writes it, allocates nothing on the heap during a second round of attaching and detaching all nodes; skipped when the tree validation is enabled, because the validation allocates.</para>
        /// <para>Ожидает, что простое дерево, написанное так, как его пишет пользователь библиотеки, ничего не выделяет в куче во время второго круга присоединения и отсоединения всех узлов; пропускается, если включена проверка дерева, так как проверка выделяет память.</para>
        /// </summary>
        /// <remarks>
        /// <para>The first round warms the tree up: the recursionless tree grows its path and maintenance stacks only up to the deepest path it has seen.</para>
        /// <para>Первый круг разогревает дерево: нерекурсивное дерево наращивает свои стеки пути и обслуживания только до самого глубокого увиденного пути.</para>
        /// </remarks>
        /// <typeparam name="TTree">
        /// <para>The plain tree type with AllocationTestNodes + 1 node slots.</para>
        /// <para>Тип простого дерева с AllocationTestNodes + 1 ячейками для узлов.</para>
        /// </typeparam>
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

    /// <summary>
    /// <para>Checks that the recursive size balanced tree allocates nothing on the heap per attach and detach once it is warmed up.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, после разогрева ничего не выделяет в куче при присоединении и отсоединении.</para>
    /// </summary>
    TEST(TreeAllocationTests, SizeBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<SizeBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree allocates nothing on the heap per attach and detach once it is warmed up.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, после разогрева ничего не выделяет в куче при присоединении и отсоединении.</para>
    /// </summary>
    TEST(TreeAllocationTests, RecursionlessSizeBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<RecursionlessSizeBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    /// <summary>
    /// <para>Checks that the sized and threaded AVL tree allocates nothing on the heap per attach and detach once it is warmed up.</para>
    /// <para>Проверяет, что АВЛ-дерево с размерами и нитями после разогрева ничего не выделяет в куче при присоединении и отсоединении.</para>
    /// </summary>
    TEST(TreeAllocationTests, SizedAndThreadedAVLBalancedTreeAllocatesNothing) { ExpectNoAllocationsAfterWarmUp<SizedAndThreadedAVLBalancedTree<AllocationTestNodes + 1, std::uint32_t>>(); }

    /// <summary>
    /// <para>Checks that the allocation counter sees an allocation: an array of four std::uint64_t counts as 4 * sizeof(std::uint64_t) bytes.</para>
    /// <para>Проверяет, что счётчик выделений памяти замечает выделение: массив из четырёх std::uint64_t учитывается как 4 * sizeof(std::uint64_t) байт.</para>
    /// </summary>
    TEST(TreeAllocationTests, CountsAllocations)
    {
        auto before = GetAllocatedBytes();
        auto buffer = std::make_unique<std::uint64_t[]>(4);
        auto allocated = GetAllocatedBytes() - before;
        buffer[0] = allocated;
        ASSERT_EQ(4 * sizeof(std::uint64_t), buffer[0]);
    }
}
