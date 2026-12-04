namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks that ValidateTree accepts valid trees and reports each broken rule, like g_tree_node_check of GLib.</para>
    /// <para>Проверяет, что ValidateTree принимает верные деревья и сообщает о каждом нарушенном правиле, подобно g_tree_node_check из GLib.</para>
    /// </summary>
    namespace TreeValidation
    {
        /// <summary>
        /// <para>The AVL tree with room for the nodes 1..64.</para>
        /// <para>АВЛ-дерево с местом для узлов 1..64.</para>
        /// </summary>
        using AVL = InspectableSizedAndThreadedAVLBalancedTree<65, std::uint32_t>;
        /// <summary>
        /// <para>The size balanced tree with room for the nodes 1..64.</para>
        /// <para>Дерево, сбалансированное по размеру, с местом для узлов 1..64.</para>
        /// </summary>
        using SizeBalanced = InspectableSizeBalancedTree<65, std::uint32_t>;
        /// <summary>
        /// <para>The recursionless size balanced tree with room for the nodes 1..64.</para>
        /// <para>Безрекурсивное дерево, сбалансированное по размеру, с местом для узлов 1..64.</para>
        /// </summary>
        using RecursionlessSizeBalanced = InspectableRecursionlessSizeBalancedTree<65, std::uint32_t>;

        using TreeEdgeCase::MessageOf;

        /// <summary>
        /// <para>The tree passes the validation when it is empty and after each of 64 attaches and 64 detaches in a random order.</para>
        /// <para>Дерево проходит проверку, когда оно пусто, и после каждого из 64 присоединений и 64 отсоединений в случайном порядке.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree type to test: an inspectable tree or a tree on the dynamic methods, whose validation reads the nodes through virtual calls.</para>
        /// <para>Тип дерева для теста: исследуемое дерево или дерево на динамических методах, проверка которого читает узлы через виртуальные вызовы.</para>
        /// </typeparam>
        template <typename TTree> void ValidTreesPassTheValidation()
        {
            auto tree = std::make_unique<TTree>();
            tree->ValidateTree(0);
            std::vector<std::uint32_t> nodes(64);
            std::iota(nodes.begin(), nodes.end(), 1u);
            std::shuffle(nodes.begin(), nodes.end(), std::mt19937(12));
            for (auto node : nodes)
            {
                tree->Attach(&tree->Root, node);
                ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
            }
            for (auto node : nodes)
            {
                tree->Detach(&tree->Root, node);
                ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
            }
            ASSERT_EQ(0u, tree->Root);
        }

        /// <summary>
        /// <para>A size balanced tree may keep several nodes with the same key, so equal keys are in order.</para>
        /// <para>Дерево, сбалансированное по размеру, может хранить несколько узлов с одним ключом, поэтому равные ключи упорядочены.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
        template <typename TTree> void EqualKeysOfASizeBalancedTreeAreInOrder()
        {
            auto tree = std::make_unique<TTree>();
            // The key of a node is half of the node: the nodes 2 and 3 share the key 1, the nodes 4 and 5 share the key 2.
            tree->KeyShift = 1;
            for (std::uint32_t node : { 2u, 3u, 4u, 5u })
            {
                tree->Attach(&tree->Root, node);
                ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
            }
        }

        /// <summary>
        /// <para>A size balanced tree reports nodes out of order, a wrong size before everything else, and a node that is not size balanced on either side.</para>
        /// <para>Дерево, сбалансированное по размеру, сообщает об узлах не по порядку, о неверном размере раньше всего остального и об узле, не сбалансированном по размеру с любой стороны.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
        template <typename TTree> void SizeBalancedTreesReportBrokenRules()
        {
            auto tree = std::make_unique<TTree>();
            // 3 <- 2 -> 1: the nodes are out of order.
            tree->SetNode(2, 3, 1, 3);
            tree->SetNode(3, 0, 0, 1);
            tree->SetNode(1, 0, 0, 1);
            ASSERT_EQ("Nodes 3 and 2 are not in order.", MessageOf([&] { tree->ValidateTree(2); }));
            // A wrong size is reported before everything else.
            tree->SetNode(2, 3, 1, 2);
            ASSERT_EQ("Size of 2 is not valid. Expected size: 3, actual size: 2.", MessageOf([&] { tree->ValidateTree(2); }));
            // 1 -> 2 -> 3: the left side of 1 is smaller than the right child of its right child.
            tree->SetNode(1, 0, 2, 3);
            tree->SetNode(2, 0, 3, 2);
            tree->SetNode(3, 0, 0, 1);
            ASSERT_EQ("Node 1 is not size balanced.", MessageOf([&] { tree->ValidateTree(1); }));
            // 1 <- 2 <- 3: the right side of 3 is smaller than the left child of its left child.
            tree->SetNode(3, 2, 0, 3);
            tree->SetNode(2, 1, 0, 2);
            tree->SetNode(1, 0, 0, 1);
            ASSERT_EQ("Node 3 is not size balanced.", MessageOf([&] { tree->ValidateTree(3); }));
            // 1 <- 2 -> 3 is valid.
            tree->SetNode(2, 1, 3, 3);
            tree->SetNode(3, 0, 0, 1);
            ASSERT_NO_THROW(tree->ValidateTree(2));
        }

        /// <summary>
        /// <para>1..7 attached in order give the perfect tree 4 (2 (1, 3), 6 (5, 7)).</para>
        /// <para>1..7, присоединённые по порядку, дают идеальное дерево 4 (2 (1, 3), 6 (5, 7)).</para>
        /// </summary>
        /// <returns>
        /// <para>The perfect tree; its root is 4.</para>
        /// <para>Идеальное дерево; его корень равен 4.</para>
        /// </returns>
        inline std::unique_ptr<AVL> CreatePerfectAVLTree()
        {
            auto tree = std::make_unique<AVL>();
            for (std::uint32_t node = 1; node <= 7; node++)
            {
                tree->Attach(&tree->Root, node);
            }
            EXPECT_EQ(4u, tree->Root);
            return tree;
        }

        /// <summary>
        /// <para>Points the left link of the node to the target, validates the tree and restores the link.</para>
        /// <para>Направляет левую ссылку узла на цель, проверяет дерево и восстанавливает ссылку.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The tree to break.</para>
        /// <para>Ломаемое дерево.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node whose left thread is broken.</para>
        /// <para>Узел, левой нить которого ломается.</para>
        /// </param>
        /// <param name="target">
        /// <para>The wrong node for the left thread.</para>
        /// <para>Неверный узел для левой нити.</para>
        /// </param>
        /// <returns>
        /// <para>The message of the error that the validation reports.</para>
        /// <para>Сообщение ошибки, о которой сообщает проверка.</para>
        /// </returns>
        inline std::string BreakLeftThread(AVL& tree, std::uint32_t node, std::uint32_t target)
        {
            auto thread = tree.LeftLinkOf(node);
            tree.SetLeftLinkOf(node, target);
            auto message = MessageOf([&] { tree.ValidateTree(tree.Root); });
            tree.SetLeftLinkOf(node, thread);
            return message;
        }

        /// <summary>
        /// <para>Points the right link of the node to the target, validates the tree and restores the link.</para>
        /// <para>Направляет правую ссылку узла на цель, проверяет дерево и восстанавливает ссылку.</para>
        /// </summary>
        /// <param name="tree">
        /// <para>The tree to break.</para>
        /// <para>Ломаемое дерево.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node whose right thread is broken.</para>
        /// <para>Узел, правой нить которого ломается.</para>
        /// </param>
        /// <param name="target">
        /// <para>The wrong node for the right thread.</para>
        /// <para>Неверный узел для правой нити.</para>
        /// </param>
        /// <returns>
        /// <para>The message of the error that the validation reports.</para>
        /// <para>Сообщение ошибки, о которой сообщает проверка.</para>
        /// </returns>
        inline std::string BreakRightThread(AVL& tree, std::uint32_t node, std::uint32_t target)
        {
            auto thread = tree.RightLinkOf(node);
            tree.SetRightLinkOf(node, target);
            auto message = MessageOf([&] { tree.ValidateTree(tree.Root); });
            tree.SetRightLinkOf(node, thread);
            return message;
        }
    }

    TEST(TreeValidationTests, ValidAVLTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<TreeValidation::AVL>(); }

    TEST(TreeValidationTests, ValidSizeBalancedTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<TreeValidation::SizeBalanced>(); }

    TEST(TreeValidationTests, ValidRecursionlessSizeBalancedTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<TreeValidation::RecursionlessSizeBalanced>(); }

    TEST(TreeValidationTests, ValidDynamicAVLTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<DynamicSizedAndThreadedAVLBalancedTree<65, std::uint32_t>>(); }

    TEST(TreeValidationTests, ValidDynamicSizeBalancedTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<DynamicSizeBalancedTree<65, std::uint32_t>>(); }

    TEST(TreeValidationTests, ValidDynamicRecursionlessSizeBalancedTreesPassTheValidation) { TreeValidation::ValidTreesPassTheValidation<DynamicRecursionlessSizeBalancedTree<65, std::uint32_t>>(); }

    TEST(TreeValidationTests, EqualKeysOfASizeBalancedTreeAreInOrder) { TreeValidation::EqualKeysOfASizeBalancedTreeAreInOrder<TreeValidation::SizeBalanced>(); }

    TEST(TreeValidationTests, EqualKeysOfARecursionlessSizeBalancedTreeAreInOrder) { TreeValidation::EqualKeysOfASizeBalancedTreeAreInOrder<TreeValidation::RecursionlessSizeBalanced>(); }

    TEST(TreeValidationTests, SizeBalancedTreeReportsBrokenRules) { TreeValidation::SizeBalancedTreesReportBrokenRules<TreeValidation::SizeBalanced>(); }

    TEST(TreeValidationTests, RecursionlessSizeBalancedTreeReportsBrokenRules) { TreeValidation::SizeBalancedTreesReportBrokenRules<TreeValidation::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>The checks of g_tree_node_check: the left thread of the next node and the right thread of the previous node point back to the node.</para>
    /// <para>Проверки g_tree_node_check: левая нить следующего узла и правая нить предыдущего узла указывают обратно на узел.</para>
    /// </summary>
    TEST(TreeValidationTests, AVLTreeReportsBrokenThreads)
    {
        using namespace TreeValidation;
        auto tree = CreatePerfectAVLTree();
        ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
        ASSERT_EQ("Right thread of 3 is not valid. Expected node: 4, actual node: 5.", BreakRightThread(*tree, 3, 5));
        ASSERT_EQ("Left thread of 5 is not valid. Expected node: 4, actual node: 7.", BreakLeftThread(*tree, 5, 7));
        ASSERT_EQ("Left thread of 3 is not valid. Expected node: 2, actual node: 1.", BreakLeftThread(*tree, 3, 1));
        ASSERT_EQ("Right thread of 1 is not valid. Expected node: 2, actual node: 3.", BreakRightThread(*tree, 1, 3));
        // The threads at both ends point to no node.
        ASSERT_EQ("Left thread of 1 is not valid. Expected node: 0, actual node: 5.", BreakLeftThread(*tree, 1, 5));
        ASSERT_EQ("Right thread of 7 is not valid. Expected node: 0, actual node: 1.", BreakRightThread(*tree, 7, 1));
        ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
    }

    TEST(TreeValidationTests, AVLTreeReportsBrokenBalances)
    {
        using namespace TreeValidation;
        auto tree = CreatePerfectAVLTree();
        tree->SetBalanceOf(2, 1);
        ASSERT_EQ("Balance of 2 is not valid. Expected balance: 0, actual balance: 1.", MessageOf([&] { tree->ValidateTree(tree->Root); }));
        tree->SetBalanceOf(2, 0);
        tree->SetBalanceOf(4, -1);
        ASSERT_EQ("Balance of 4 is not valid. Expected balance: 0, actual balance: -1.", MessageOf([&] { tree->ValidateTree(tree->Root); }));
        tree->SetBalanceOf(4, 0);
        tree->SetSizeOf(6, 4);
        ASSERT_EQ("Size of 4 is not valid. Expected size: 8, actual size: 7.", MessageOf([&] { tree->ValidateTree(tree->Root); }));
        tree->SetSizeOf(6, 3);
        ASSERT_NO_THROW(tree->ValidateTree(tree->Root));
        // 1 -> 2 -> 3 with the right balances, which break the AVL property.
        auto chain = std::make_unique<AVL>();
        chain->SetNode(1, 0, false, 2, true, 3, 2);
        chain->SetNode(2, 1, false, 3, true, 2, 1);
        chain->SetNode(3, 2, false, 0, false, 1, 0);
        ASSERT_EQ("Node 1 is not AVL balanced. Balance: 2.", MessageOf([&] { chain->ValidateTree(1); }));
    }

    /// <summary>
    /// <para>The AVL tree keeps no two nodes with the same key, so the order is strict.</para>
    /// <para>АВЛ-дерево не хранит двух узлов с одним ключом, поэтому порядок строгий.</para>
    /// </summary>
    TEST(TreeValidationTests, AVLTreeReportsNodesOutOfOrder)
    {
        using namespace TreeValidation;
        auto tree = std::make_unique<AVL>();
        // 3 <- 2 -> 1 with the threads of the order 3, 2, 1.
        tree->SetNode(2, 3, true, 1, true, 3, 0);
        tree->SetNode(3, 0, false, 2, false, 1, 0);
        tree->SetNode(1, 2, false, 0, false, 1, 0);
        ASSERT_EQ("Nodes 3 and 2 are not in order.", MessageOf([&] { tree->ValidateTree(2); }));
        // Two nodes with the same key break the strict order too.
        tree->KeyShift = 1;
        tree->SetNode(2, 0, false, 3, true, 2, 1);
        tree->SetNode(3, 2, false, 0, false, 1, 0);
        ASSERT_EQ("Nodes 2 and 3 are not in order.", MessageOf([&] { tree->ValidateTree(2); }));
        // A single node is always valid.
        tree->SetNode(3, 0, false, 0, false, 1, 0);
        ASSERT_NO_THROW(tree->ValidateTree(3));
    }
}
