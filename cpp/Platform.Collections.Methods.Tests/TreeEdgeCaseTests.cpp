namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks failed operations, the helper methods of the trees and the rotations of the AVL tree.</para>
    /// <para>Проверяет неудачные операции, вспомогательные методы деревьев и повороты АВЛ-дерева.</para>
    /// </summary>
    namespace TreeEdgeCase
    {
        /// <summary>
        /// <para>Runs the action and returns the message of the std::runtime_error it throws.</para>
        /// <para>Выполняет действие и возвращает сообщение исключения std::runtime_error, которое оно выбрасывает.</para>
        /// </summary>
        /// <typeparam name="TAction">
        /// <para>The type of the action.</para>
        /// <para>Тип действия.</para>
        /// </typeparam>
        /// <param name="action">
        /// <para>The action to run.</para>
        /// <para>Выполняемое действие.</para>
        /// </param>
        /// <returns>
        /// <para>The message of the exception, or "no exception" if the action throws nothing.</para>
        /// <para>Сообщение исключения или "no exception", если действие ничего не выбрасывает.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Checks that detaching a node that is not in the tree, from an empty tree or from a tree of the even nodes 2 to 12, throws "The node … is not in the tree." and leaves the shape of the tree unchanged.</para>
        /// <para>Проверяет, что отсоединение узла, которого нет в дереве, из пустого дерева или из дерева чётных узлов от 2 до 12, выбрасывает "The node … is not in the tree." и оставляет форму дерева неизменной.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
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

        /// <summary>
        /// <para>Checks that with KeyShift = 1, so that nodes 2 and 3 share the key 1, detaching node 3 throws "Duplicate link found in the tree." and leaves the tree unchanged, and that both nodes can then be detached in order.</para>
        /// <para>Проверяет, что при KeyShift = 1, когда узлы 2 и 3 имеют общий ключ 1, отсоединение узла 3 выбрасывает "Duplicate link found in the tree." и оставляет дерево неизменным, а затем оба узла можно отсоединить по порядку.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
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

        /// <summary>
        /// <para>Checks that Rebuild of an empty tree returns 0 and that rebuilding a path of 1 to 128 left children makes a valid size balanced tree whose height is the smallest possible, std::bit_width(count).</para>
        /// <para>Проверяет, что Rebuild пустого дерева возвращает 0 и что перестройка пути из 1–128 левых потомков создаёт корректное дерево, сбалансированное по размеру, высота которого наименьшая возможная, std::bit_width(count).</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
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

        /// <summary>
        /// <para>Checks ValidateSizes, ValidateSize and FixSizes: an empty tree passes, a wrong size of the root is reported by both validations with the expected message, a wrong size deeper down is reported only by ValidateSizes, and FixSizes repairs both.</para>
        /// <para>Проверяет ValidateSizes, ValidateSize и FixSizes: пустое дерево проходит проверку, неверный размер корня обнаруживают обе проверки с ожидаемым сообщением, неверный размер глубже обнаруживает только ValidateSizes, а FixSizes исправляет оба случая.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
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

        /// <summary>
        /// <para>Attaches the nodes 1 to 100 in a random order (seed 605) and checks the leftmost and rightmost nodes, and the next and previous nodes of every node that has a right or a left child, since without threads only the neighbours inside the subtree can be found.</para>
        /// <para>Присоединяет узлы от 1 до 100 в случайном порядке (начальное значение 605) и проверяет самый левый и самый правый узлы, а также следующий и предыдущий узлы каждого узла, у которого есть правый или левый потомок, так как без нитей можно найти только соседей внутри поддерева.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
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

        /// <summary>
        /// <para>Asserts that an AVL tree of the nodes 1 to count has the right balances and sizes, holds the nodes in key order, and that every link that is not a child is the thread to the previous or next node.</para>
        /// <para>Проверяет, что у АВЛ-дерева из узлов от 1 до count правильные показатели баланса и размеры, узлы расположены в порядке ключей, а каждая ссылка, не являющаяся потомком, — нить к предыдущему или следующему узлу.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable AVL tree type.</para>
        /// <para>Тип исследуемого АВЛ-дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="count">
        /// <para>The number of nodes, which must be the nodes 1 to count.</para>
        /// <para>Число узлов, которыми должны быть узлы от 1 до count.</para>
        /// </param>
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

        /// <summary>
        /// <para>Describes the exact state of an AVL tree whose nodes are 1 to count, including threads and balances, so that it can be compared before and after an operation.</para>
        /// <para>Описывает точное состояние АВЛ-дерева с узлами от 1 до count, включая нити и показатели баланса, чтобы его можно было сравнить до и после операции.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable AVL tree type.</para>
        /// <para>Тип исследуемого АВЛ-дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="count">
        /// <para>The number of node slots to describe.</para>
        /// <para>Число описываемых ячеек узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The root followed by the links, child flags, size and balance of each node from 1 to count.</para>
        /// <para>Корень, за которым следуют ссылки, флаги потомков, размер и показатель баланса каждого узла от 1 до count.</para>
        /// </returns>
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
        /// <param name="count">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The largest number of levels of an AVL tree or a size balanced tree with count nodes.</para>
        /// <para>Наибольшее число уровней АВЛ-дерева или дерева, сбалансированного по размеру, с count узлами.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Counts the levels of the subtree rooted at a node of a byte tree.</para>
        /// <para>Считает уровни поддерева с корнем в узле дерева с байтовыми узлами.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type with std::uint8_t nodes.</para>
        /// <para>Тип исследуемого дерева с узлами типа std::uint8_t.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="node">
        /// <para>The root of the subtree, or 0.</para>
        /// <para>Корень поддерева или 0.</para>
        /// </param>
        /// <returns>
        /// <para>The number of levels, or 0 for the node 0.</para>
        /// <para>Число уровней или 0 для узла 0.</para>
        /// </returns>
        template <typename TTree> int HeightOf(TTree& tree, std::uint8_t node)
        {
            return node == 0 ? 0 : 1 + std::max(HeightOf(tree, tree.LeftOf(node)), HeightOf(tree, tree.RightOf(node)));
        }

        /// <summary>
        /// <para>Attaches all the nodes 1 to 255 of a byte tree in a random order (seed 115) and checks that the size of the root reaches UINT8_MAX, that the height is between 8 and GetMaximumBalancedHeight(UINT8_MAX), that every node is found, and that all nodes can be detached.</para>
        /// <para>Присоединяет все узлы от 1 до 255 дерева с байтовыми узлами в случайном порядке (начальное значение 115) и проверяет, что размер корня достигает UINT8_MAX, что высота находится между 8 и GetMaximumBalancedHeight(UINT8_MAX), что каждый узел находится и что все узлы можно отсоединить.</para>
        /// </summary>
        /// <remarks>
        /// <para>Node 0 is the null node, so byte trees hold the nodes 1..255 and the size of their root reaches UINT8_MAX.</para>
        /// <para>Узел 0 — нулевой узел, поэтому деревья с байтовыми узлами содержат узлы 1..255, и размер их корня достигает UINT8_MAX.</para>
        /// </remarks>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type with std::uint8_t nodes and 256 node slots.</para>
        /// <para>Тип исследуемого дерева с узлами типа std::uint8_t и 256 ячейками для узлов.</para>
        /// </typeparam>
        template <typename TTree> void TreeHoldsAsManyNodesAsItsElementTypeCanCount()
        {
            auto tree = std::make_unique<TTree>();
            std::vector<std::uint8_t> nodes;
            for (unsigned node = 1; node <= UINT8_MAX; node++)
            {
                nodes.push_back(static_cast<std::uint8_t>(node));
            }
            std::mt19937 random(115);
            std::shuffle(nodes.begin(), nodes.end(), random);
            for (auto node : nodes)
            {
                tree->Attach(&tree->Root, node);
            }
            ASSERT_EQ(UINT8_MAX, tree->SizeOf(tree->Root));
            auto height = HeightOf(*tree, tree->Root);
            ASSERT_GE(height, 8);
            ASSERT_LE(height, TTree::GetMaximumBalancedHeight(UINT8_MAX));
            for (auto node : nodes)
            {
                ASSERT_TRUE(tree->Contains(node, tree->Root));
            }
            for (auto node = nodes.rbegin(); node != nodes.rend(); ++node)
            {
                tree->Detach(&tree->Root, *node);
            }
            ASSERT_EQ(0, tree->Root);
        }

        /// <summary>
        /// <para>A byte AVL tree that can link its nodes into a path of right children that no AVL tree has.</para>
        /// <para>АВЛ-дерево из байтовых узлов, которое может связать узлы в путь из правых потомков, которого нет ни в одном АВЛ-дереве.</para>
        /// </summary>
        class ChainedAVLTree : public InspectableSizedAndThreadedAVLBalancedTree<UINT8_MAX + 1, std::uint8_t>
        {
            /// <summary>
            /// <para>Links the nodes 1 to count into a path of right children with left threads, right sizes and balances of 1, and makes node 1 the root.</para>
            /// <para>Связывает узлы от 1 до count в путь из правых потомков с левыми нитями, правильными размерами и показателями баланса 1 и делает узел 1 корнем.</para>
            /// </summary>
            /// <param name="count">
            /// <para>The number of nodes in the path.</para>
            /// <para>Число узлов в пути.</para>
            /// </param>
            public: void LinkRightChain(std::uint8_t count)
            {
                for (std::uint8_t node = 1; node <= count; node++)
                {
                    this->SetLeft(node, node - 1);
                    this->SetLeftIsChild(node, false);
                    this->SetRight(node, node < count ? node + 1 : 0);
                    this->SetRightIsChild(node, node < count);
                    this->SetSize(node, count - node + 1);
                    this->SetBalance(node, node < count ? 1 : 0);
                }
                this->Root = 1;
            }
        };

        /// <summary>
        /// <para>The tested recursive size balanced tree with 130 node slots.</para>
        /// <para>Тестируемое рекурсивное дерево, сбалансированное по размеру, со 130 ячейками для узлов.</para>
        /// </summary>
        using SizeBalanced = InspectableSizeBalancedTree<130, std::uint32_t>;
        /// <summary>
        /// <para>The tested recursionless size balanced tree with 130 node slots.</para>
        /// <para>Тестируемое нерекурсивное дерево, сбалансированное по размеру, со 130 ячейками для узлов.</para>
        /// </summary>
        using RecursionlessSizeBalanced = InspectableRecursionlessSizeBalancedTree<130, std::uint32_t>;

        /// <summary>
        /// <para>A tree that also prints a node into a given string with the protected PrintNode(node, sb), as PrintNodeTo of the C# tests does.</para>
        /// <para>Дерево, которое также выводит узел в заданную строку защищённым PrintNode(node, sb), как PrintNodeTo тестов C#.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree storage, on the static or the dynamic methods.</para>
        /// <para>Хранилище дерева на статических или динамических методах.</para>
        /// </typeparam>
        template <typename TTree> class PrintingTree : public TTree
        {
            /// <summary>
            /// <para>Appends the text of the node to the string and returns the string.</para>
            /// <para>Добавляет текст узла к строке и возвращает строку.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <param name="sb">
            /// <para>The text to append to.</para>
            /// <para>Текст, к которому выполняется добавление.</para>
            /// </param>
            /// <returns>
            /// <para>The text with the node appended.</para>
            /// <para>Текст с добавленным узлом.</para>
            /// </returns>
            public: std::string PrintNodeTo(std::uint32_t node, std::string sb)
            {
                this->PrintNode(node, sb);
                return sb;
            }
        };

        /// <summary>
        /// <para>Attaches the nodes 1, 2 and 3, which makes the node 2 the root, and checks the text of the nodes and of the tree, as the NodesArePrinted and NodesOfTheAVLTreeArePrinted tests of C# do; the text of the nodes of the tree in key order is the expected one without its last line break.</para>
        /// <para>Присоединяет узлы 1, 2 и 3, после чего корнем становится узел 2, и проверяет текст узлов и дерева, как тесты C# NodesArePrinted и NodesOfTheAVLTreeArePrinted; текст узлов дерева в порядке ключей — ожидаемый без последнего перевода строки.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree storage with at least four node slots, on the static or the dynamic methods.</para>
        /// <para>Хранилище дерева не менее чем с четырьмя ячейками для узлов на статических или динамических методах.</para>
        /// </typeparam>
        /// <param name="first">
        /// <para>The expected text of the node 1.</para>
        /// <para>Ожидаемый текст узла 1.</para>
        /// </param>
        /// <param name="second">
        /// <para>The expected text of the node 2, the root.</para>
        /// <para>Ожидаемый текст узла 2, корня.</para>
        /// </param>
        /// <param name="third">
        /// <para>The expected text of the node 3.</para>
        /// <para>Ожидаемый текст узла 3.</para>
        /// </param>
        template <typename TTree> void NodesArePrinted(const std::string& first, const std::string& second, const std::string& third)
        {
            auto tree = std::make_unique<PrintingTree<TTree>>();
            ASSERT_EQ("", tree->PrintNodes(tree->Root));
            for (std::uint32_t node = 1; node <= 3; node++)
            {
                tree->Attach(&tree->Root, node);
            }
            ASSERT_EQ(2u, tree->Root);
            ASSERT_EQ(first, tree->PrintNode(1));
            ASSERT_EQ(second, tree->PrintNode(2));
            ASSERT_EQ(third, tree->PrintNode(3));
            ASSERT_EQ("\t" + first + "\n" + second + "\n\t" + third + "\n", tree->PrintNodes(tree->Root));
            ASSERT_EQ(third, tree->PrintNodeTo(3, ""));
            ASSERT_EQ("text " + third, tree->PrintNodeTo(3, "text "));
            std::string sb = "tree:\n";
            tree->PrintNodes(tree->Root, sb);
            ASSERT_EQ("tree:\n\t" + first + "\n" + second + "\n\t" + third + "\n", sb);
            sb.clear();
            tree->PrintNodes(tree->Root, sb, 1);
            ASSERT_EQ("\t\t" + first + "\n\t" + second + "\n\t\t" + third + "\n", sb);
            tree->PrintNodes(0, sb);
            ASSERT_EQ("\t\t" + first + "\n\t" + second + "\n\t\t" + third + "\n", sb);
            ASSERT_EQ("", tree->PrintNodes(0));
        }

        /// <summary>
        /// <para>Checks the text of the nodes of a size balanced tree: the index, the key and the size, such as "22 s3".</para>
        /// <para>Проверяет текст узлов дерева, сбалансированного по размеру: индекс, ключ и размер, например "22 s3".</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The size balanced tree storage, on the static or the dynamic methods.</para>
        /// <para>Хранилище дерева, сбалансированного по размеру, на статических или динамических методах.</para>
        /// </typeparam>
        template <typename TTree> void NodesOfTheSizeBalancedTreeArePrinted() { NodesArePrinted<TTree>("11 s1", "22 s3", "33 s1"); }

        /// <summary>
        /// <para>Checks the text of the nodes of the AVL tree: also whether the left and right links are children (l, r) or threads (L, R), the balance and, like g_tree_node_dump of GLib, the nodes that the threads point to.</para>
        /// <para>Проверяет текст узлов АВЛ-дерева: также являются ли левая и правая ссылки потомками (l, r) или нитями (L, R), показатель баланса и, как g_tree_node_dump из GLib, узлы, на которые указывают нити.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The AVL tree storage, on the static or the dynamic methods.</para>
        /// <para>Хранилище АВЛ-дерева на статических или динамических методах.</para>
        /// </typeparam>
        template <typename TTree> void NodesOfTheAVLTreeArePrinted() { NodesArePrinted<TTree>("11 s1 LR 0 >2", "22 s3 lr 0", "33 s1 LR 0 <2"); }
    }

    /// <summary>
    /// <para>Checks that detaching a missing node from the recursive size balanced tree fails and leaves the tree intact.</para>
    /// <para>Проверяет, что отсоединение отсутствующего узла от рекурсивного дерева, сбалансированного по размеру, завершается ошибкой и оставляет дерево нетронутым.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeDetachOfAMissingNodeLeavesTheTreeIntact) { TreeEdgeCase::DetachOfAMissingNodeLeavesTheTreeIntact<TreeEdgeCase::SizeBalanced>(); }

    /// <summary>
    /// <para>Checks that detaching a missing node from the recursionless size balanced tree fails and leaves the tree intact.</para>
    /// <para>Проверяет, что отсоединение отсутствующего узла от нерекурсивного дерева, сбалансированного по размеру, завершается ошибкой и оставляет дерево нетронутым.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeDetachOfAMissingNodeLeavesTheTreeIntact) { TreeEdgeCase::DetachOfAMissingNodeLeavesTheTreeIntact<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>Checks that detaching a node whose key another node shares from the recursive size balanced tree fails and leaves the tree intact.</para>
    /// <para>Проверяет, что отсоединение узла, ключ которого есть и у другого узла, от рекурсивного дерева, сбалансированного по размеру, завершается ошибкой и оставляет дерево нетронутым.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeDetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact) { TreeEdgeCase::DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact<TreeEdgeCase::SizeBalanced>(); }

    /// <summary>
    /// <para>Checks that detaching a node whose key another node shares from the recursionless size balanced tree fails and leaves the tree intact.</para>
    /// <para>Проверяет, что отсоединение узла, ключ которого есть и у другого узла, от нерекурсивного дерева, сбалансированного по размеру, завершается ошибкой и оставляет дерево нетронутым.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeDetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact) { TreeEdgeCase::DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>Checks that the recursive size balanced tree of byte nodes holds all the 255 nodes that its element type can count.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, с байтовыми узлами вмещает все 255 узлов, которые может сосчитать тип его элементов.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeHoldsAsManyNodesAsItsElementTypeCanCount) { TreeEdgeCase::TreeHoldsAsManyNodesAsItsElementTypeCanCount<InspectableSizeBalancedTree<UINT8_MAX + 1, std::uint8_t>>(); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree of byte nodes holds all the 255 nodes that its element type can count.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, с байтовыми узлами вмещает все 255 узлов, которые может сосчитать тип его элементов.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeHoldsAsManyNodesAsItsElementTypeCanCount) { TreeEdgeCase::TreeHoldsAsManyNodesAsItsElementTypeCanCount<InspectableRecursionlessSizeBalancedTree<UINT8_MAX + 1, std::uint8_t>>(); }

    /// <summary>
    /// <para>Checks that the sized and threaded AVL tree of byte nodes holds all the 255 nodes that its element type can count.</para>
    /// <para>Проверяет, что АВЛ-дерево с размерами и нитями с байтовыми узлами вмещает все 255 узлов, которые может сосчитать тип его элементов.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, AVLTreeHoldsAsManyNodesAsItsElementTypeCanCount) { TreeEdgeCase::TreeHoldsAsManyNodesAsItsElementTypeCanCount<InspectableSizedAndThreadedAVLBalancedTree<UINT8_MAX + 1, std::uint8_t>>(); }

    /// <summary>
    /// <para>Checks that attach and detach throw std::out_of_range on a byte AVL tree linked by other code into a path of 20 right children, instead of writing past the end of their path buffer.</para>
    /// <para>Проверяет, что присоединение и отсоединение выбрасывают std::out_of_range на АВЛ-дереве с байтовыми узлами, которое другой код связал в путь из 20 правых потомков, вместо записи за конец своего буфера пути.</para>
    /// </summary>
    /// <remarks>
    /// <para>No AVL tree of byte nodes is deeper than 15 levels, so the path buffer holds 15 nodes. A chain of 20 nodes is only possible when other code links the nodes.</para>
    /// <para>Ни одно АВЛ-дерево с байтовыми узлами не глубже 15 уровней, поэтому буфер пути вмещает 15 узлов. Цепочка из 20 узлов возможна, только если узлы связал другой код.</para>
    /// </remarks>
    TEST(TreeEdgeCaseTests, AVLTreeDeeperThanAnyAVLTreeThrowsInsteadOfOverflowingItsPath)
    {
        auto tree = std::make_unique<TreeEdgeCase::ChainedAVLTree>();
        tree->LinkRightChain(20);
        ASSERT_THROW(tree->Attach(&tree->Root, 21), std::out_of_range);
        tree->LinkRightChain(20);
        ASSERT_THROW(tree->Detach(&tree->Root, 20), std::out_of_range);
    }

    /// <summary>
    /// <para>Checks that Rebuild of the recursive size balanced tree makes a complete tree out of a path.</para>
    /// <para>Проверяет, что Rebuild рекурсивного дерева, сбалансированного по размеру, делает из пути полное дерево.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeRebuildMakesACompleteTree) { TreeEdgeCase::RebuildMakesACompleteTree<TreeEdgeCase::SizeBalanced>(); }

    /// <summary>
    /// <para>Checks that Rebuild of the recursionless size balanced tree makes a complete tree out of a path.</para>
    /// <para>Проверяет, что Rebuild нерекурсивного дерева, сбалансированного по размеру, делает из пути полное дерево.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeRebuildMakesACompleteTree) { TreeEdgeCase::RebuildMakesACompleteTree<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>Checks the validation and the fixing of the sizes of the recursive size balanced tree.</para>
    /// <para>Проверяет валидацию и исправление размеров рекурсивного дерева, сбалансированного по размеру.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeSizesAreValidatedAndFixed) { TreeEdgeCase::SizesAreValidatedAndFixed<TreeEdgeCase::SizeBalanced>(); }

    /// <summary>
    /// <para>Checks the validation and the fixing of the sizes of the recursionless size balanced tree.</para>
    /// <para>Проверяет валидацию и исправление размеров нерекурсивного дерева, сбалансированного по размеру.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeSizesAreValidatedAndFixed) { TreeEdgeCase::SizesAreValidatedAndFixed<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>Checks the leftmost, rightmost, next and previous nodes that the recursive size balanced tree finds.</para>
    /// <para>Проверяет самый левый, самый правый, следующий и предыдущий узлы, которые находит рекурсивное дерево, сбалансированное по размеру.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, SizeBalancedTreeNeighboursAreFound) { TreeEdgeCase::NeighboursAreFound<TreeEdgeCase::SizeBalanced>(); }

    /// <summary>
    /// <para>Checks the leftmost, rightmost, next and previous nodes that the recursionless size balanced tree finds.</para>
    /// <para>Проверяет самый левый, самый правый, следующий и предыдущий узлы, которые находит нерекурсивное дерево, сбалансированное по размеру.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, RecursionlessSizeBalancedTreeNeighboursAreFound) { TreeEdgeCase::NeighboursAreFound<TreeEdgeCase::RecursionlessSizeBalanced>(); }

    /// <summary>
    /// <para>Checks that in the AVL tree a detach of a missing node throws "Cannot find a node." and an attach of a present node throws "Node with the same key already attached to a tree.", both leaving the links, threads, sizes and balances unchanged.</para>
    /// <para>Проверяет, что в АВЛ-дереве отсоединение отсутствующего узла выбрасывает "Cannot find a node.", а присоединение уже присутствующего узла выбрасывает "Node with the same key already attached to a tree.", и оба оставляют ссылки, нити, размеры и показатели баланса неизменными.</para>
    /// </summary>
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

    /// <summary>
    /// <para>Checks that GetMaximumBalancedHeight matches TreeBalance::MaximumHeight for the counts 0 to 5000 and the reference computation for the largest counts of byte, 32-bit and 64-bit trees, where it stops before overflowing.</para>
    /// <para>Проверяет, что GetMaximumBalancedHeight совпадает с TreeBalance::MaximumHeight для количеств от 0 до 5000 и с эталонным вычислением для наибольших количеств деревьев с 8-, 32- и 64-битными узлами, где вычисление останавливается до переполнения.</para>
    /// </summary>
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

    /// <summary>
    /// <para>Checks that FixSizes and ValidateSizes work on the AVL tree and keep its sizes right.</para>
    /// <para>Проверяет, что FixSizes и ValidateSizes работают на АВЛ-дереве и сохраняют его размеры правильными.</para>
    /// </summary>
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

    /// <summary>
    /// <para>Checks that in the AVL tree the threads lead to the next and previous nodes of every node, and that the leftmost and rightmost nodes are found.</para>
    /// <para>Проверяет, что в АВЛ-дереве нити ведут к следующему и предыдущему узлам каждого узла и что самый левый и самый правый узлы находятся.</para>
    /// </summary>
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

    /// <summary>
    /// <para>Checks the text of the nodes of the recursive and the recursionless size balanced trees on the static and the dynamic methods.</para>
    /// <para>Проверяет текст узлов рекурсивного и нерекурсивного деревьев, сбалансированных по размеру, на статических и динамических методах.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, NodesOfTheSizeBalancedTreesArePrinted)
    {
        TreeEdgeCase::NodesOfTheSizeBalancedTreeArePrinted<SizeBalancedTree<4, std::uint32_t>>();
        TreeEdgeCase::NodesOfTheSizeBalancedTreeArePrinted<DynamicSizeBalancedTree<4, std::uint32_t>>();
        TreeEdgeCase::NodesOfTheSizeBalancedTreeArePrinted<RecursionlessSizeBalancedTree<4, std::uint32_t>>();
        TreeEdgeCase::NodesOfTheSizeBalancedTreeArePrinted<DynamicRecursionlessSizeBalancedTree<4, std::uint32_t>>();
    }

    /// <summary>
    /// <para>Checks the text of the nodes of the AVL tree on the static and the dynamic methods.</para>
    /// <para>Проверяет текст узлов АВЛ-дерева на статических и динамических методах.</para>
    /// </summary>
    TEST(TreeEdgeCaseTests, NodesOfTheAVLTreeArePrinted)
    {
        TreeEdgeCase::NodesOfTheAVLTreeArePrinted<SizedAndThreadedAVLBalancedTree<4, std::uint32_t>>();
        TreeEdgeCase::NodesOfTheAVLTreeArePrinted<DynamicSizedAndThreadedAVLBalancedTree<4, std::uint32_t>>();
    }
}
