namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks that every tree keeps a near-optimal height for workloads that used to degenerate size-balanced trees.</para>
    /// <para>Проверяет, что каждое дерево сохраняет близкую к оптимальной высоту на нагрузках, которые раньше вырождали деревья, сбалансированные по размеру.</para>
    /// </summary>
    namespace TreeBalance
    {
        /// <summary>
        /// <para>The number of keys in most workloads.</para>
        /// <para>Число ключей в большинстве нагрузок.</para>
        /// </summary>
        inline constexpr std::uint32_t N = 2048;
        /// <summary>
        /// <para>The number of node slots of the tested trees: enough for the 2N keys of the interleaved workloads, plus the null node 0 and one spare slot.</para>
        /// <para>Число ячеек для узлов тестируемых деревьев: достаточно для 2N ключей чередующихся нагрузок, плюс нулевой узел 0 и одна запасная ячейка.</para>
        /// </summary>
        inline constexpr std::size_t Capacity = (2 * N) + 2;

        /// <summary>
        /// <para>The largest number of levels that an AVL tree or a size balanced tree with the specified number of nodes can have.</para>
        /// <para>Наибольшее число уровней, которое может иметь АВЛ-дерево или дерево, сбалансированное по размеру, с указанным числом узлов.</para>
        /// </summary>
        /// <remarks>
        /// <para>The sparsest tree of each kind with h levels has m(h) = m(h - 1) + m(h - 2) + 1 nodes, where m(1) = 1 and m(2) = 2, so both kinds are at most about 1.44 * log2(n) levels high.</para>
        /// <para>Самое разреженное дерево каждого вида с h уровнями имеет m(h) = m(h - 1) + m(h - 2) + 1 узлов, где m(1) = 1 и m(2) = 2, поэтому высота деревьев обоих видов не превышает примерно 1.44 * log2(n) уровней.</para>
        /// </remarks>
        /// <param name="count">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The largest h with m(h) not greater than count, or 0 for no nodes.</para>
        /// <para>Наибольшее h, при котором m(h) не больше count, или 0, если узлов нет.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Counts the levels of the subtree rooted at the node.</para>
        /// <para>Считает уровни поддерева с корнем в узле.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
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
        /// <para>The number of nodes on the longest path from the node down to a leaf, or 0 for the node 0.</para>
        /// <para>Число узлов на самом длинном пути от узла вниз до листа или 0 для узла 0.</para>
        /// </returns>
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
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="node">
        /// <para>The root of the subtree to check, or 0.</para>
        /// <para>Корень проверяемого поддерева или 0.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree.</para>
        /// <para>Число узлов в поддереве.</para>
        /// </returns>
        /// <exception cref="std::runtime_error">
        /// <para>A node has a wrong size or breaks the size balanced tree property.</para>
        /// <para>Узел имеет неверный размер или нарушает свойство дерева, сбалансированного по размеру.</para>
        /// </exception>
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

        /// <summary>
        /// <para>Asserts that the tree is not higher than MaximumHeight allows for its node count and, for a size balanced tree, that CheckSizeBalanced passes.</para>
        /// <para>Проверяет, что дерево не выше, чем допускает MaximumHeight для его числа узлов, и, для дерева, сбалансированного по размеру, что CheckSizeBalanced проходит успешно.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="sizeBalanced">
        /// <para>Whether to also check the sizes and the size balanced tree property.</para>
        /// <para>Проверять ли также размеры и свойство дерева, сбалансированного по размеру.</para>
        /// </param>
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

        /// <summary>
        /// <para>Describes the exact shape of the tree, so that two trees can be compared.</para>
        /// <para>Описывает точную форму дерева, чтобы два дерева можно было сравнить.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <returns>
        /// <para>The root followed by "node:left,right,size" for every node slot whose size is not zero.</para>
        /// <para>Корень, за которым следует "node:left,right,size" для каждой ячейки узла с ненулевым размером.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Returns the keys of a workload in the order of attaching.</para>
        /// <para>Возвращает ключи нагрузки в порядке присоединения.</para>
        /// </summary>
        /// <remarks>
        /// <para>Ascending and Descending give 1 to N in order; Random gives them shuffled with seed 577; InterleavedHotAndCold alternates hot keys 1 to N with cold keys N + 1 to 2N, as in issue linksplatform/Data.Doublets#577; InterleavedHotAndColdMirrored does the same from the other end; AlternatingEnds alternates keys from both ends of 1 to 2N.</para>
        /// <para>Ascending и Descending дают ключи от 1 до N по порядку; Random даёт их перемешанными с начальным значением 577; InterleavedHotAndCold чередует горячие ключи от 1 до N с холодными ключами от N + 1 до 2N, как в задаче linksplatform/Data.Doublets#577; InterleavedHotAndColdMirrored делает то же с другого конца; AlternatingEnds чередует ключи с обоих концов диапазона от 1 до 2N.</para>
        /// </remarks>
        /// <param name="workload">
        /// <para>The name of the workload, one of Workloads.</para>
        /// <para>Имя нагрузки, одно из Workloads.</para>
        /// </param>
        /// <returns>
        /// <para>The keys, or no keys for an unknown name.</para>
        /// <para>Ключи или пустой набор для неизвестного имени.</para>
        /// </returns>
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

        /// <summary>
        /// <para>The names of all the workloads that Keys knows.</para>
        /// <para>Имена всех нагрузок, которые знает Keys.</para>
        /// </summary>
        inline const std::string Workloads[] = { "Ascending", "Descending", "Random", "InterleavedHotAndCold", "InterleavedHotAndColdMirrored", "AlternatingEnds" };

        /// <summary>
        /// <para>Attaches the keys of every workload to an empty tree and asserts after each attach that the tree is balanced.</para>
        /// <para>Присоединяет ключи каждой нагрузки к пустому дереву и после каждого присоединения проверяет, что дерево сбалансировано.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="sizeBalanced">
        /// <para>Whether the tree is a size balanced tree, whose sizes and size balanced tree property are also checked after each step.</para>
        /// <para>Является ли дерево деревом, сбалансированным по размеру, у которого после каждого шага также проверяются размеры и свойство дерева, сбалансированного по размеру.</para>
        /// </param>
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

        /// <summary>
        /// <para>Attaches the keys 1 to N, then detaches the keys 1 to N - 8, which shifts all the weight to one side of the root, and asserts after each detach that the tree is balanced.</para>
        /// <para>Присоединяет ключи от 1 до N, затем отсоединяет ключи от 1 до N - 8, что смещает весь вес на одну сторону корня, и после каждого отсоединения проверяет, что дерево сбалансировано.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="sizeBalanced">
        /// <para>Whether the tree is a size balanced tree, whose sizes and size balanced tree property are also checked after each step.</para>
        /// <para>Является ли дерево деревом, сбалансированным по размеру, у которого после каждого шага также проверяются размеры и свойство дерева, сбалансированного по размеру.</para>
        /// </param>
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

        /// <summary>
        /// <para>Makes 8N random attaches and detaches of the keys 1 to N with seed 577, mostly growing in the first half and mostly shrinking in the second, and asserts after each step that the tree is balanced.</para>
        /// <para>Выполняет 8N случайных присоединений и отсоединений ключей от 1 до N с начальным значением 577, в основном наращивая дерево в первой половине и в основном сокращая во второй, и после каждого шага проверяет, что дерево сбалансировано.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type to test.</para>
        /// <para>Тип исследуемого дерева для теста.</para>
        /// </typeparam>
        /// <param name="sizeBalanced">
        /// <para>Whether the tree is a size balanced tree, whose sizes and size balanced tree property are also checked after each step.</para>
        /// <para>Является ли дерево деревом, сбалансированным по размеру, у которого после каждого шага также проверяются размеры и свойство дерева, сбалансированного по размеру.</para>
        /// </param>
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
        /// <remarks>
        /// <para>For every count from 1 to 200 it writes the path with SetNode, then attaches the key count + 1 or detaches the key count and asserts the node count, the balance and that every remaining key is found.</para>
        /// <para>Для каждого количества от 1 до 200 записывает путь через SetNode, затем присоединяет ключ count + 1 или отсоединяет ключ count и проверяет число узлов, сбалансированность и то, что каждый оставшийся ключ находится.</para>
        /// </remarks>
        /// <typeparam name="TTree">
        /// <para>The inspectable size balanced tree type to test.</para>
        /// <para>Тип исследуемого дерева, сбалансированного по размеру, для теста.</para>
        /// </typeparam>
        /// <param name="attach">
        /// <para>true to attach a key to the path; false to detach one.</para>
        /// <para>true, чтобы присоединить ключ к пути; false, чтобы отсоединить ключ.</para>
        /// </param>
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

        /// <summary>
        /// <para>The tested recursive size balanced tree.</para>
        /// <para>Тестируемое рекурсивное дерево, сбалансированное по размеру.</para>
        /// </summary>
        using SizeBalanced = InspectableSizeBalancedTree<Capacity, std::uint32_t>;
        /// <summary>
        /// <para>The tested recursionless size balanced tree.</para>
        /// <para>Тестируемое нерекурсивное дерево, сбалансированное по размеру.</para>
        /// </summary>
        using RecursionlessSizeBalanced = InspectableRecursionlessSizeBalancedTree<Capacity, std::uint32_t>;
        /// <summary>
        /// <para>The tested sized and threaded AVL tree.</para>
        /// <para>Тестируемое АВЛ-дерево с размерами и нитями.</para>
        /// </summary>
        using AVL = InspectableSizedAndThreadedAVLBalancedTree<Capacity, std::uint32_t>;
    }

    /// <summary>
    /// <para>Checks that the recursive size balanced tree stays near-optimally high while the keys of every workload are attached.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту, пока присоединяются ключи каждой нагрузки.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizeBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree stays near-optimally high while the keys of every workload are attached.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту, пока присоединяются ключи каждой нагрузки.</para>
    /// </summary>
    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the sized and threaded AVL tree stays near-optimally high while the keys of every workload are attached.</para>
    /// <para>Проверяет, что АВЛ-дерево с размерами и нитями сохраняет близкую к оптимальной высоту, пока присоединяются ключи каждой нагрузки.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeAttachKeepsHeightNearOptimal) { TreeBalance::AttachKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    /// <summary>
    /// <para>Checks that the recursive size balanced tree stays near-optimally high while one whole side of it is detached.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту, пока отсоединяется целиком одна его сторона.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizeBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree stays near-optimally high while one whole side of it is detached.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту, пока отсоединяется целиком одна его сторона.</para>
    /// </summary>
    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the sized and threaded AVL tree stays near-optimally high while one whole side of it is detached.</para>
    /// <para>Проверяет, что АВЛ-дерево с размерами и нитями сохраняет близкую к оптимальной высоту, пока отсоединяется целиком одна его сторона.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeDetachKeepsHeightNearOptimal) { TreeBalance::DetachKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    /// <summary>
    /// <para>Checks that the recursive size balanced tree stays near-optimally high through random attaches and detaches.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту при случайных присоединениях и отсоединениях.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizeBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::SizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree stays near-optimally high through random attaches and detaches.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, сохраняет близкую к оптимальной высоту при случайных присоединениях и отсоединениях.</para>
    /// </summary>
    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::RecursionlessSizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the sized and threaded AVL tree stays near-optimally high through random attaches and detaches.</para>
    /// <para>Проверяет, что АВЛ-дерево с размерами и нитями сохраняет близкую к оптимальной высоту при случайных присоединениях и отсоединениях.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizedAndThreadedAVLBalancedTreeRandomChurnKeepsHeightNearOptimal) { TreeBalance::RandomChurnKeepsHeightNearOptimal<TreeBalance::AVL>(false); }

    /// <summary>
    /// <para>Checks that the recursive and the recursionless size balanced trees build exactly the same shape: 8N random attaches and detaches of keys 1 to N with seed 592, comparing the shapes every 64 steps and at the end.</para>
    /// <para>Проверяет, что рекурсивное и нерекурсивное деревья, сбалансированные по размеру, строят в точности одинаковую форму: 8N случайных присоединений и отсоединений ключей от 1 до N с начальным значением 592, со сравнением форм каждые 64 шага и в конце.</para>
    /// </summary>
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

    /// <summary>
    /// <para>Checks that the recursive size balanced tree, when built by other code as a path of right children, is rebuilt and balanced on attach.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, построенное другим кодом в виде пути из правых потомков, перестраивается и становится сбалансированным при присоединении.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizeBalancedTreeBuiltByOtherCodeIsRebuiltOnAttach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::SizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the recursive size balanced tree, when built by other code as a path of right children, is rebuilt and balanced on detach.</para>
    /// <para>Проверяет, что рекурсивное дерево, сбалансированное по размеру, построенное другим кодом в виде пути из правых потомков, перестраивается и становится сбалансированным при отсоединении.</para>
    /// </summary>
    TEST(TreeBalanceTests, SizeBalancedTreeBuiltByOtherCodeIsRebuiltOnDetach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::SizeBalanced>(false); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree, when built by other code as a path of right children, is rebuilt and balanced on attach.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, построенное другим кодом в виде пути из правых потомков, перестраивается и становится сбалансированным при присоединении.</para>
    /// </summary>
    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeBuiltByOtherCodeIsRebuiltOnAttach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::RecursionlessSizeBalanced>(true); }

    /// <summary>
    /// <para>Checks that the recursionless size balanced tree, when built by other code as a path of right children, is rebuilt and balanced on detach.</para>
    /// <para>Проверяет, что нерекурсивное дерево, сбалансированное по размеру, построенное другим кодом в виде пути из правых потомков, перестраивается и становится сбалансированным при отсоединении.</para>
    /// </summary>
    TEST(TreeBalanceTests, RecursionlessSizeBalancedTreeBuiltByOtherCodeIsRebuiltOnDetach) { TreeBalance::TreesBuiltByOtherCodeAreRebuilt<TreeBalance::RecursionlessSizeBalanced>(false); }
}
