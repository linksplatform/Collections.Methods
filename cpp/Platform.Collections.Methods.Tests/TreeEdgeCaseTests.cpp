namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks failed operations, the helper methods of the trees and the rotations of the AVL tree.</para>
    /// <para>Проверяет неудачные операции, вспомогательные методы деревьев и повороты АВЛ-дерева.</para>
    /// </summary>
    namespace TreeEdgeCase
    {
        template <typename TAction> std::string MessageOf(TAction action)
        {
            try
            {
                action();
            }
            catch (const std::runtime_error& exception)
            {
                return exception.what();
            }
            return "no exception";
        }

        template <typename TTree> void DetachOfAMissingNodeLeavesTheTreeIntact()
        {
            auto tree = std::make_unique<TTree>();
            ASSERT_EQ("The node 1 is not in the tree.", MessageOf([&] { tree->Detach(&tree->Root, 1); }));
            for (std::uint32_t node = 2; node <= 12; node += 2)
            {
                tree->Attach(&tree->Root, node);
            }
            auto shape = SizeBalancedTreeRotation::Shape(*tree, tree->Root, 14);
            for (std::uint32_t missing : { 1u, 5u, 13u })
            {
                ASSERT_EQ("The node " + std::to_string(missing) + " is not in the tree.", MessageOf([&] { tree->Detach(&tree->Root, missing); }));
                ASSERT_EQ(shape, SizeBalancedTreeRotation::Shape(*tree, tree->Root, 14));
            }
        }

        template <typename TTree> void DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact()
        {
            auto tree = std::make_unique<TTree>();
            // The key of a node is half of the node, so nodes 2 and 3 have the same key 1 and the second one goes to the right of the first one.
            tree->KeyShift = 1;
            tree->Attach(&tree->Root, 2);
            tree->Attach(&tree->Root, 3);
            ASSERT_EQ(2u, tree->Root);
            auto shape = SizeBalancedTreeRotation::Shape(*tree, tree->Root, 5);
            ASSERT_EQ("Duplicate link found in the tree.", MessageOf([&] { tree->Detach(&tree->Root, 3); }));
            ASSERT_EQ(shape, SizeBalancedTreeRotation::Shape(*tree, tree->Root, 5));
            ASSERT_TRUE(tree->Contains(3, tree->Root));
            tree->Detach(&tree->Root, 2);
            tree->Detach(&tree->Root, 3);
            ASSERT_EQ(0u, tree->Root);
        }

        template <typename TTree> void RebuildMakesACompleteTree()
        {
            auto tree = std::make_unique<TTree>();
            ASSERT_EQ(0u, tree->Rebuild(0));
            for (std::uint32_t count = 1; count <= 128; count++)
            {
                // A path of left children: the largest key is the root.
                for (std::uint32_t node = 1; node <= count; node++)
                {
                    tree->SetNode(node, node > 1 ? node - 1 : 0, 0, node);
                }
                auto root = tree->Rebuild(count);
                SizeBalancedTreeRotation::AssertValid(*tree, root, count);
                ASSERT_EQ(std::bit_width(count), TreeBalance::Height(*tree, root));
            }
        }

        template <typename TTree> void SizesAreValidatedAndFixed()
        {
            auto tree = std::make_unique<TTree>();
            tree->FixSizes(0);
            tree->ValidateSizes(0);
            for (std::uint32_t node = 1; node <= 7; node++)
            {
                tree->Attach(&tree->Root, node);
            }
            tree->ValidateSizes(tree->Root);
            tree->ValidateSize(tree->Root);
            auto root = tree->Root;
            ASSERT_EQ(4u, root);
            tree->SetNode(root, tree->LeftOf(root), tree->RightOf(root), 1);
            ASSERT_EQ("Size of 4 is not valid. Expected size: 7, actual size: 1.", MessageOf([&] { tree->ValidateSizes(root); }));
            ASSERT_EQ("Size of 4 is not valid. Expected size: 7, actual size: 1.", MessageOf([&] { tree->ValidateSize(root); }));
            tree->FixSizes(root);
            tree->ValidateSizes(root);
            // A wrong size below is found by the validation of the whole subtree, but not by the validation of the node alone.
            tree->SetNode(1, 0, 0, 2);
            tree->ValidateSize(root);
            ASSERT_EQ("Size of 2 is not valid. Expected size: 4, actual size: 3.", MessageOf([&] { tree->ValidateSizes(root); }));
            tree->FixSizes(root);
            tree->ValidateSizes(root);
            ASSERT_EQ(7u, tree->SizeOf(root));
        }

        template <typename TTree> void NeighboursAreFound()
        {
            const std::uint32_t count = 100;
            auto tree = std::make_unique<TTree>();
            std::vector<std::uint32_t> nodes(count);
            std::iota(nodes.begin(), nodes.end(), 1u);
            std::mt19937 random(605);
            std::shuffle(nodes.begin(), nodes.end(), random);
            for (auto node : nodes)
            {
                tree->Attach(&tree->Root, node);
            }
            ASSERT_EQ(1u, tree->LeftestOf(tree->Root));
            ASSERT_EQ(count, tree->RightestOf(tree->Root));
            for (std::uint32_t node = 1; node <= count; node++)
            {
                // Without threads only the neighbours inside the subtree of the node can be found.
                if (tree->RightOf(node) != 0)
                {
                    ASSERT_EQ(node + 1, tree->NextOf(node));
                }
                if (tree->LeftOf(node) != 0)
                {
                    ASSERT_EQ(node - 1, tree->PreviousOf(node));
                }
            }
        }

        template <typename TTree> void AssertAvlLinks(TTree& tree, std::uint32_t count)
        {
            std::vector<std::uint32_t> keys;
            std::function<int(std::uint32_t)> height = [&](std::uint32_t node)
            {
                if (node == 0)
                {
                    return 0;
                }
                auto left = height(tree.LeftOf(node));
                keys.push_back(node);
                auto right = height(tree.RightOf(node));
                EXPECT_EQ(right - left, tree.BalanceOf(node)) << "node " << node;
                EXPECT_EQ(tree.SizeOf(tree.LeftOf(node)) + tree.SizeOf(tree.RightOf(node)) + 1, tree.SizeOf(node)) << "node " << node;
                return 1 + std::max(left, right);
            };
            height(tree.Root);
            std::vector<std::uint32_t> expected(count);
            std::iota(expected.begin(), expected.end(), 1u);
            ASSERT_EQ(expected, keys);
            for (std::uint32_t node = 1; node <= count; node++)
            {
                if (!tree.LeftIsChildOf(node))
                {
                    ASSERT_EQ(node - 1, tree.LeftLinkOf(node));
                }
                if (!tree.RightIsChildOf(node))
                {
                    ASSERT_EQ(node < count ? node + 1 : 0, tree.RightLinkOf(node));
                }
            }
        }

        template <typename TTree> std::string AvlShape(TTree& tree, std::uint32_t count)
        {
            auto shape = std::to_string(tree.Root) + ";";
            for (std::uint32_t node = 1; node <= count; node++)
            {
                shape += std::to_string(tree.LeftLinkOf(node)) + (tree.LeftIsChildOf(node) ? "l," : "L,")
                    + std::to_string(tree.RightLinkOf(node)) + (tree.RightIsChildOf(node) ? "r," : "R,")
                    + std::to_string(tree.SizeOf(node)) + "," + std::to_string(tree.BalanceOf(node)) + ";";
            }
            return shape;
        }

        /// <summary>
        /// <para>The maximum balanced height computed without the overflow check; doubles are exact enough to tell the terms of the sequence near the largest sizes apart.</para>
        /// <para>Наибольшая сбалансированная высота, вычисленная без проверки переполнения; точности double достаточно, чтобы различить члены последовательности около наибольших размеров.</para>
        /// </summary>
        inline int ReferenceMaximumBalancedHeight(double count)
        {
            auto height = 0;
            double previous = 0;
            double current = 1;
            while (current <= count)
            {
                height++;
                auto next = current + previous + 1;
                previous = current;
                current = next;
            }
            return height;
        }

        using SizeBalanced = InspectableSizeBalancedTree<130, std::uint32_t>;
        using RecursionlessSizeBalanced = InspectableRecursionlessSizeBalancedTree<130, std::uint32_t>;
    }

    TEST(TreeEdgeCaseTests, SizeBalancedTreeDetachOfAMissingNodeLeavesTheTreeIntact) { TreeEdgeCase::DetachOfAMissingNodeLeavesTheTreeIntact<TreeEdgeCase::SizeBalanced>(); }

    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeDetachOfAMissingNodeLeavesTheTreeIntact) { TreeEdgeCase::DetachOfAMissingNodeLeavesTheTreeIntact<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    TEST(TreeEdgeCaseTests, SizeBalancedTreeDetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact) { TreeEdgeCase::DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact<TreeEdgeCase::SizeBalanced>(); }

    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeDetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact) { TreeEdgeCase::DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    TEST(TreeEdgeCaseTests, SizeBalancedTreeRebuildMakesACompleteTree) { TreeEdgeCase::RebuildMakesACompleteTree<TreeEdgeCase::SizeBalanced>(); }

    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeRebuildMakesACompleteTree) { TreeEdgeCase::RebuildMakesACompleteTree<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    TEST(TreeEdgeCaseTests, SizeBalancedTreeSizesAreValidatedAndFixed) { TreeEdgeCase::SizesAreValidatedAndFixed<TreeEdgeCase::SizeBalanced>(); }

    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeSizesAreValidatedAndFixed) { TreeEdgeCase::SizesAreValidatedAndFixed<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    TEST(TreeEdgeCaseTests, SizeBalancedTreeNeighboursAreFound) { TreeEdgeCase::NeighboursAreFound<TreeEdgeCase::SizeBalanced>(); }

    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeNeighboursAreFound) { TreeEdgeCase::NeighboursAreFound<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    TEST(TreeEdgeCaseTests, FailedAttachAndDetachOfTheAVLTreeLeaveTheTreeIntact)
    {
        using namespace TreeEdgeCase;
        auto tree = std::make_unique<InspectableSizedAndThreadedAVLBalancedTree<34, std::uint32_t>>();
        ASSERT_EQ("Cannot find a node.", MessageOf([&] { tree->Detach(&tree->Root, 1); }));
        for (std::uint32_t node = 2; node <= 32; node += 2)
        {
            tree->Attach(&tree->Root, node);
        }
        auto shape = AvlShape(*tree, 33);
        for (std::uint32_t node : { 2u, 16u, 32u, 10u })
        {
            ASSERT_EQ("Node with the same key already attached to a tree.", MessageOf([&] { tree->Attach(&tree->Root, node); }));
            ASSERT_EQ(shape, AvlShape(*tree, 33));
        }
        for (std::uint32_t node : { 1u, 15u, 17u, 33u })
        {
            ASSERT_EQ("Cannot find a node.", MessageOf([&] { tree->Detach(&tree->Root, node); }));
            ASSERT_EQ(shape, AvlShape(*tree, 33));
        }
        tree->ValidateSizes(tree->Root);
    }

    TEST(TreeEdgeCaseTests, MaximumBalancedHeightMatchesTheSparsestTrees)
    {
        using namespace TreeEdgeCase;
        using Base = Platform::Collections::Methods::Trees::SizedBinaryTreeMethodsBase<SizeBalanced, std::uint32_t>;
        ASSERT_EQ(0, Base::GetMaximumBalancedHeight(0));
        ASSERT_EQ(1, Base::GetMaximumBalancedHeight(1));
        ASSERT_EQ(2, Base::GetMaximumBalancedHeight(2));
        ASSERT_EQ(2, Base::GetMaximumBalancedHeight(3));
        ASSERT_EQ(3, Base::GetMaximumBalancedHeight(4));
        for (std::uint32_t count = 0; count <= 5000; count++)
        {
            ASSERT_EQ(TreeBalance::MaximumHeight(count), Base::GetMaximumBalancedHeight(count));
        }
        // The largest sizes stop the sequence before it overflows.
        using ByteBase = Platform::Collections::Methods::Trees::SizedBinaryTreeMethodsBase<InspectableSizeBalancedTree<2, std::uint8_t>, std::uint8_t>;
        using LongBase = Platform::Collections::Methods::Trees::SizedBinaryTreeMethodsBase<InspectableSizeBalancedTree<2, std::uint64_t>, std::uint64_t>;
        ASSERT_EQ(ReferenceMaximumBalancedHeight(static_cast<double>(UINT8_MAX)), ByteBase::GetMaximumBalancedHeight(UINT8_MAX));
        ASSERT_EQ(ReferenceMaximumBalancedHeight(static_cast<double>(UINT32_MAX)), Base::GetMaximumBalancedHeight(UINT32_MAX));
        ASSERT_EQ(ReferenceMaximumBalancedHeight(static_cast<double>(UINT64_MAX)), LongBase::GetMaximumBalancedHeight(UINT64_MAX));
        ASSERT_EQ(91, LongBase::GetMaximumBalancedHeight(UINT64_MAX));
    }

    TEST(TreeEdgeCaseTests, SizesOfTheAVLTreeAreValidatedAndFixed)
    {
        auto tree = std::make_unique<InspectableSizedAndThreadedAVLBalancedTree<8, std::uint32_t>>();
        for (std::uint32_t node = 1; node <= 7; node++)
        {
            tree->Attach(&tree->Root, node);
        }
        tree->FixSizes(tree->Root);
        tree->ValidateSizes(tree->Root);
        ASSERT_EQ(7u, tree->SizeOf(tree->Root));
    }

    TEST(TreeEdgeCaseTests, NeighboursAreFoundInTheAVLTree)
    {
        const std::uint32_t count = 100;
        auto tree = std::make_unique<InspectableSizedAndThreadedAVLBalancedTree<count + 1, std::uint32_t>>();
        std::vector<std::uint32_t> nodes(count);
        std::iota(nodes.begin(), nodes.end(), 1u);
        std::mt19937 random(605);
        std::shuffle(nodes.begin(), nodes.end(), random);
        for (auto node : nodes)
        {
            tree->Attach(&tree->Root, node);
        }
        ASSERT_EQ(1u, tree->LeftestOf(tree->Root));
        ASSERT_EQ(count, tree->RightestOf(tree->Root));
        for (std::uint32_t node = 1; node <= count; node++)
        {
            // Threads lead to the neighbours of every node.
            ASSERT_EQ(node < count ? node + 1 : 0, tree->NextOf(node));
            ASSERT_EQ(node - 1, tree->PreviousOf(node));
        }
    }

    /// <summary>
    /// <para>Rotations of the AVL tree keep the sizes, the threads and the balances right whatever the balances before the rotation are.</para>
    /// <para>Повороты АВЛ-дерева сохраняют правильными размеры, нити и показатели баланса, какими бы ни были показатели баланса до поворота.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, AVLRotationsKeepBalancesSizesAndThreads)
    {
        using namespace TreeEdgeCase;
        std::mt19937 random(476);
        std::set<std::string> branches;
        for (auto trial = 0; trial < 300; trial++)
        {
            auto count = std::uniform_int_distribution<std::uint32_t>(2, 39)(random);
            auto tree = std::make_unique<InspectableSizedAndThreadedAVLBalancedTree<40, std::uint32_t>>();
            std::vector<std::uint32_t> nodes(count);
            std::iota(nodes.begin(), nodes.end(), 1u);
            std::shuffle(nodes.begin(), nodes.end(), random);
            for (auto node : nodes)
            {
                tree->Attach(&tree->Root, node);
            }
            for (auto rotation = 0; rotation < 8; rotation++)
            {
                auto root = tree->Root;
                auto left = (random() & 1) == 0;
                auto child = left ? tree->RightOf(root) : tree->LeftOf(root);
                if (child == 0)
                {
                    left = !left;
                    child = left ? tree->RightOf(root) : tree->LeftOf(root);
                }
                int rootBalance = tree->BalanceOf(root);
                int childBalance = tree->BalanceOf(child);
                auto sign = [](int value) { return std::to_string((value > 0) - (value < 0)); };
                branches.insert((left ? "L" : "R") + sign(childBalance) + sign(rootBalance));
                tree->Root = left ? tree->RotateLeftWithBalance(root) : tree->RotateRightWithBalance(root);
                ASSERT_EQ(child, tree->Root);
                AssertAvlLinks(*tree, count);
                if (::testing::Test::HasFailure())
                {
                    return;
                }
            }
        }
        // Every sign of the balance of the child was met with every sign of the balance of the root, in both directions.
        ASSERT_EQ(2u * 3 * 3, branches.size());
    }
}
