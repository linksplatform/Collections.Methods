namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>The GoogleTest fixture of the tests that attach and detach many nodes in cycles of growing length.</para>
    /// <para>Тестовый класс GoogleTest для тестов, которые присоединяют и отсоединяют множество узлов циклами растущей длины.</para>
    /// </summary>
    class TreesTests : public ::testing::Test
    {
    protected:
        /// <summary>
        /// <para>The number of cycles plus one: cycle N, from 1 to _n - 1, attaches up to N nodes.</para>
        /// <para>Число циклов плюс один: цикл N, от 1 до _n - 1, присоединяет до N узлов.</para>
        /// </summary>
        inline static const std::int32_t _n = 500;
    };

    /// <summary>
    /// <para>Checks the node count of the recursionless size balanced tree of 10000 node slots while, in each cycle N, N newly allocated nodes are attached and then the nodes 1 to N are detached and freed.</para>
    /// <para>Проверяет число узлов в нерекурсивном дереве, сбалансированном по размеру из 10000 ячеек, пока в каждом цикле N присоединяются N новых выделенных узлов, а затем узлы от 1 до N отсоединяются и освобождаются.</para>
    /// </summary>
    TEST_F(TreesTests, RecursionlessSizeBalancedTreeMultipleAttachAndDetachTest)
    {
        RecursionlessSizeBalancedTree<10000, std::uint32_t> recursionlessSizeBalancedTree;
        TestExtensions::TestMultipleCreationsAndDeletions<RecursionlessSizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            recursionlessSizeBalancedTree,
            [&]() -> auto { return recursionlessSizeBalancedTree.Allocate(); },
            [&](std::uint32_t link) -> auto { recursionlessSizeBalancedTree.Free(link); },
            &recursionlessSizeBalancedTree.Root,
            [&]() -> auto { return recursionlessSizeBalancedTree.Count(); },
            _n);
    }

    /// <summary>
    /// <para>Checks the node count of the recursive size balanced tree of 10000 node slots while, in each cycle N, N newly allocated nodes are attached and then the nodes 1 to N are detached and freed.</para>
    /// <para>Проверяет число узлов в рекурсивном дереве, сбалансированном по размеру из 10000 ячеек, пока в каждом цикле N присоединяются N новых выделенных узлов, а затем узлы от 1 до N отсоединяются и освобождаются.</para>
    /// </summary>
    TEST_F(TreesTests, SizeBalancedTreeMultipleAttachAndDetachTest)
    {
        SizeBalancedTree<10000, std::uint32_t> sizeBalancedTree;
        TestExtensions::TestMultipleCreationsAndDeletions<SizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            sizeBalancedTree,
            [&]() -> auto { return sizeBalancedTree.Allocate(); },
            [&](std::uint32_t link) -> auto { sizeBalancedTree.Free(link); },
            &sizeBalancedTree.Root,
            [&]() -> auto { return sizeBalancedTree.Count(); },
            _n);
    }

    /// <summary>
    /// <para>Checks the node count of the sized and threaded AVL tree of 10000 node slots while, in each cycle N, N newly allocated nodes are attached and then the nodes 1 to N are detached and freed.</para>
    /// <para>Проверяет число узлов в АВЛ-дереве с размерами и нитями из 10000 ячеек, пока в каждом цикле N присоединяются N новых выделенных узлов, а затем узлы от 1 до N отсоединяются и освобождаются.</para>
    /// </summary>
    TEST_F(TreesTests, SizedAndThreadedAVLBalancedTreeMultipleAttachAndDetachTest)
    {
        SizedAndThreadedAVLBalancedTree<10000, std::uint32_t> avlTree;
        TestExtensions::TestMultipleCreationsAndDeletions<SizedAndThreadedAVLBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            avlTree,
            [&]() -> auto { return avlTree.Allocate(); },
            [&](std::uint32_t link) -> auto { avlTree.Free(link); },
            &avlTree.Root,
            [&]() -> auto { return avlTree.Count(); },
            _n);
    }

    /// <summary>
    /// <para>Checks the node count of the recursionless size balanced tree of 10000 node slots while, in each cycle N, random nodes from 1 to N are attached and detached.</para>
    /// <para>Проверяет число узлов в нерекурсивном дереве, сбалансированном по размеру из 10000 ячеек, пока в каждом цикле N присоединяются и отсоединяются случайные узлы от 1 до N.</para>
    /// </summary>
    TEST_F(TreesTests, RecursionlessSizeBalancedTreeMultipleRandomAttachAndDetachTest)
    {
        RecursionlessSizeBalancedTree<10000, std::uint32_t> recursionlessSizeBalancedTree;
        TestExtensions::TestMultipleRandomCreationsAndDeletions<RecursionlessSizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            recursionlessSizeBalancedTree,
            &recursionlessSizeBalancedTree.Root,
            [&]() -> auto { return recursionlessSizeBalancedTree.Count(); },
            _n);
    }

    /// <summary>
    /// <para>Checks the node count of the recursive size balanced tree of 10000 node slots while, in each cycle N, random nodes from 1 to N are attached and detached.</para>
    /// <para>Проверяет число узлов в рекурсивном дереве, сбалансированном по размеру из 10000 ячеек, пока в каждом цикле N присоединяются и отсоединяются случайные узлы от 1 до N.</para>
    /// </summary>
    TEST_F(TreesTests, SizeBalancedTreeMultipleRandomAttachAndDetachTest)
    {
        SizeBalancedTree<10000, std::uint32_t> sizeBalancedTree;
        TestExtensions::TestMultipleRandomCreationsAndDeletions<SizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            sizeBalancedTree,
            &sizeBalancedTree.Root,
            [&]() -> auto { return sizeBalancedTree.Count(); },
            _n);
    }

    /// <summary>
    /// <para>Checks the node count of the sized and threaded AVL tree of 10000 node slots while, in each cycle N, random nodes from 1 to N are attached and detached.</para>
    /// <para>Проверяет число узлов в АВЛ-дереве с размерами и нитями из 10000 ячеек, пока в каждом цикле N присоединяются и отсоединяются случайные узлы от 1 до N.</para>
    /// </summary>
    TEST_F(TreesTests, SizedAndThreadedAVLBalancedTreeMultipleRandomAttachAndDetachTest)
    {
        SizedAndThreadedAVLBalancedTree<10000, std::uint32_t> avlTree;
        TestExtensions::TestMultipleRandomCreationsAndDeletions<SizedAndThreadedAVLBalancedTree<10000, std::uint32_t>, std::uint32_t>(
            avlTree,
            &avlTree.Root,
            [&]() -> auto { return avlTree.Count(); },
            _n);
    }
}