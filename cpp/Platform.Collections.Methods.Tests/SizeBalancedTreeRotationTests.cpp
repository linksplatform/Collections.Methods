namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks that size balanced trees rotate only when the size balanced tree properties require it and that both implementations make the same rotations.</para>
    /// <para>Проверяет, что деревья, сбалансированные по размеру, делают повороты только тогда, когда этого требуют свойства дерева, и что обе реализации делают одинаковые повороты.</para>
    /// </summary>
    namespace SizeBalancedTreeRotation
    {
        /// <summary>
        /// <para>The number of node slots of the tested trees, the same as in the TreeBalance tests.</para>
        /// <para>Число ячеек для узлов тестируемых деревьев, такое же, как в тестах TreeBalance.</para>
        /// </summary>
        using TreeBalance::Capacity;
        /// <summary>
        /// <para>The number of keys in most workloads, the same as in the TreeBalance tests.</para>
        /// <para>Число ключей в большинстве нагрузок, такое же, как в тестах TreeBalance.</para>
        /// </summary>
        using TreeBalance::N;

        // The trees pay nothing for being inspected: the library trees have no virtual functions, so no table
        // pointer and only direct calls, and the plain trees are exactly the size of their nodes and root. Only
        // the inspectable test trees, which inherit the plain ones, count rotations and size reads, by shadowing
        // LeftRotate, RightRotate and GetSize, which the library calls through CRTP and the compiler resolves statically.
        using Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods;
        using Platform::Collections::Methods::Trees::SizeBalancedTreeMethods;
        using Platform::Collections::Methods::Trees::SizedAndThreadedAVLBalancedTreeMethods;
        static_assert(!std::is_polymorphic_v<SizeBalancedTreeMethods<SizeBalancedTree<Capacity, std::uint32_t>, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<RecursionlessSizeBalancedTreeMethods<RecursionlessSizeBalancedTree<Capacity, std::uint32_t>, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<SizedAndThreadedAVLBalancedTreeMethods<SizedAndThreadedAVLBalancedTree<Capacity, std::uint32_t>, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<InspectableSizeBalancedTree<Capacity, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<InspectableRecursionlessSizeBalancedTree<Capacity, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<InspectableSizedAndThreadedAVLBalancedTree<Capacity, std::uint32_t>>);
        static_assert(sizeof(SizeBalancedTree<Capacity, std::uint32_t>) == Capacity * 3 * sizeof(std::uint32_t) + 2 * sizeof(std::uint32_t));

        /// <summary>
        /// <para>Whether inserting the key with a plain binary search tree insertion would break a size balanced tree property.</para>
        /// <para>Нарушила бы вставка ключа простой вставкой в двоичное дерево поиска свойство дерева, сбалансированного по размеру.</para>
        /// </summary>
        /// <remarks>
        /// <para>Only the sizes of the nodes on the path grow, so only the checks of a grandparent g against its child p on the path and the sibling of p can fail: the sibling must stay at least as large as the grown child c of p.</para>
        /// <para>Растут только размеры узлов на пути, поэтому могут нарушиться только проверки деда g по его потомку p на пути и брату p: брат должен оставаться не меньше выросшего потомка c узла p.</para>
        /// </remarks>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type.</para>
        /// <para>Тип исследуемого дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree.</para>
        /// <para>Корень дерева.</para>
        /// </param>
        /// <param name="key">
        /// <para>The key to insert, which must not be in the tree.</para>
        /// <para>Вставляемый ключ, которого не должно быть в дереве.</para>
        /// </param>
        /// <returns>
        /// <para>true if the insertion would break a size balanced tree property; otherwise, false.</para>
        /// <para>true, если вставка нарушила бы свойство дерева, сбалансированного по размеру; иначе false.</para>
        /// </returns>
        template <typename TTree> bool InsertionBreaksSizeBalance(TTree& tree, std::uint32_t root, std::uint32_t key)
        {
            std::vector<std::uint32_t> path;
            for (auto node = root; node != 0; node = key < node ? tree.LeftOf(node) : tree.RightOf(node))
            {
                path.push_back(node);
            }
            path.push_back(0); // The new node.
            for (std::size_t i = 2; i < path.size(); i++)
            {
                auto grandparent = path[i - 2];
                auto parent = path[i - 1];
                auto sibling = tree.LeftOf(grandparent) == parent ? tree.RightOf(grandparent) : tree.LeftOf(grandparent);
                auto grownChildSize = tree.SizeOf(path[i]) + 1;
                if (tree.SizeOf(sibling) < grownChildSize)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// <para>Checks the sizes, the order of the keys, the height bound and, for size balanced trees, Chen's properties.</para>
        /// <para>Проверяет размеры, порядок ключей, ограничение высоты и, для деревьев, сбалансированных по размеру, свойства Чена.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type.</para>
        /// <para>Тип исследуемого дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree.</para>
        /// <para>Корень дерева.</para>
        /// </param>
        /// <param name="count">
        /// <para>The expected number of nodes.</para>
        /// <para>Ожидаемое число узлов.</para>
        /// </param>
        /// <param name="sizeBalanced">
        /// <para>Whether to also check the size balanced tree properties.</para>
        /// <para>Проверять ли также свойства дерева, сбалансированного по размеру.</para>
        /// </param>
        template <typename TTree> void AssertValid(TTree& tree, std::uint32_t root, std::uint32_t count, bool sizeBalanced = true)
        {
            ASSERT_EQ(count, tree.SizeOf(root));
            ASSERT_LE(TreeBalance::Height(tree, root), TreeBalance::MaximumHeight(count));
            std::vector<std::uint32_t> keys;
            std::function<void(std::uint32_t)> walk = [&](std::uint32_t node)
            {
                if (node == 0)
                {
                    return;
                }
                auto left = tree.LeftOf(node);
                auto right = tree.RightOf(node);
                ASSERT_EQ(tree.SizeOf(left) + tree.SizeOf(right) + 1, tree.SizeOf(node));
                if (sizeBalanced)
                {
                    ASSERT_GE(tree.SizeOf(left), std::max(tree.SizeOf(tree.LeftOf(right)), tree.SizeOf(tree.RightOf(right))));
                    ASSERT_GE(tree.SizeOf(right), std::max(tree.SizeOf(tree.LeftOf(left)), tree.SizeOf(tree.RightOf(left))));
                }
                walk(left);
                keys.push_back(node);
                walk(right);
            };
            walk(root);
            ASSERT_TRUE(std::is_sorted(keys.begin(), keys.end()));
        }

        /// <summary>
        /// <para>Describes the exact shape of a tree whose nodes are 1 to count, so that two trees can be compared.</para>
        /// <para>Описывает точную форму дерева с узлами от 1 до count, чтобы два дерева можно было сравнить.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The inspectable tree type.</para>
        /// <para>Тип исследуемого дерева.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The tree.</para>
        /// <para>Дерево.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree.</para>
        /// <para>Корень дерева.</para>
        /// </param>
        /// <param name="count">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The root followed by "left,right,size;" for each node from 1 to count.</para>
        /// <para>Корень, за которым следует "left,right,size;" для каждого узла от 1 до count.</para>
        /// </returns>
        template <typename TTree> std::string Shape(TTree& tree, std::uint32_t root, std::uint32_t count)
        {
            auto shape = std::to_string(root) + ";";
            for (std::uint32_t node = 1; node <= count; node++)
            {
                shape += std::to_string(tree.LeftOf(node)) + "," + std::to_string(tree.RightOf(node)) + "," + std::to_string(tree.SizeOf(node)) + ";";
            }
            return shape;
        }

        /// <summary>
        /// <para>The names of the TreeBalance::Keys workloads that the rotation tests use.</para>
        /// <para>Имена нагрузок TreeBalance::Keys, которые используют тесты поворотов.</para>
        /// </summary>
        inline const std::string Workloads[] = { "Ascending", "Descending", "Random", "InterleavedHotAndCold", "AlternatingEnds" };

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
        /// <para>A size balanced tree with four node slots that counts its attaches with the BeforeAttach and AfterAttach hooks exactly as the protected attachCount field of the C# SizeBalancedTreeMethods does: BeforeAttach increases the counter and AfterAttach resets it to zero when it is greater than one.</para>
        /// <para>Дерево, сбалансированное по размеру, с четырьмя ячейками для узлов, которое считает присоединения хуками BeforeAttach и AfterAttach точно так же, как защищённое поле attachCount в SizeBalancedTreeMethods на C#: BeforeAttach увеличивает счётчик, а AfterAttach сбрасывает его в ноль, когда он больше единицы.</para>
        /// </summary>
        /// <remarks>
        /// <para>The C++ trees do not have the field, because the balancing does not use it and the plain trees stay exactly the size of their nodes and root; a derived tree that needs the counter adds it as here. On the dynamic methods the hooks override the virtual BeforeAttach and AfterAttach, on the static methods the library calls them through CRTP.</para>
        /// <para>У деревьев C++ нет этого поля, потому что балансировка его не использует, а простые деревья остаются ровно того размера, что их узлы и корень; производное дерево, которому нужен счётчик, добавляет его, как здесь. На динамических методах хуки переопределяют виртуальные BeforeAttach и AfterAttach, на статических библиотека вызывает их через CRTP.</para>
        /// </remarks>
        /// <typeparam name="TSelf">
        /// <para>The derived tree type, the CRTP parameter of the static methods.</para>
        /// <para>Тип производного дерева, параметр CRTP статических методов.</para>
        /// </typeparam>
        /// <typeparam name="TMethods">
        /// <para>The static or the dynamic size balanced tree methods.</para>
        /// <para>Статические или динамические методы дерева, сбалансированного по размеру.</para>
        /// </typeparam>
        template <typename TSelf, typename TMethods> class TreeWithAttachCounterBase : public SizeBalancedTreeBase<TSelf, 4, std::uint32_t, TMethods>
        {
            // Lets the library call the hooks through this->object() of the static methods.
            friend Platform::Collections::Methods::Trees::SizedBinaryTreeMethodsBase<TSelf, std::uint32_t>;

            /// <summary>
            /// <para>The attach counter, as attachCount of the C# trees.</para>
            /// <para>Счётчик присоединений, как attachCount деревьев C#.</para>
            /// </summary>
            protected: int attachCount = 0;

            /// <summary>
            /// <para>Returns the attach counter.</para>
            /// <para>Возвращает счётчик присоединений.</para>
            /// </summary>
            /// <returns>
            /// <para>The attach counter.</para>
            /// <para>Счётчик присоединений.</para>
            /// </returns>
            public: int AttachCount() const { return attachCount; }

            /// <summary>
            /// <para>Increases the attach counter by one at the start of every attach.</para>
            /// <para>Увеличивает счётчик присоединений на единицу в начале каждого присоединения.</para>
            /// </summary>
            protected: void BeforeAttach() { attachCount++; }

            /// <summary>
            /// <para>Resets the attach counter to zero at the end of an attach when it is greater than one.</para>
            /// <para>Сбрасывает счётчик присоединений в ноль в конце присоединения, когда он больше единицы.</para>
            /// </summary>
            protected: void AfterAttach()
            {
                if (attachCount > 1)
                {
                    attachCount = 0;
                }
            }
        };

        /// <summary>
        /// <para>The size balanced tree with the attach counter on the static methods.</para>
        /// <para>Дерево, сбалансированное по размеру, со счётчиком присоединений на статических методах.</para>
        /// </summary>
        class TreeWithAttachCounter : public TreeWithAttachCounterBase<TreeWithAttachCounter, SizeBalancedTreeMethods<TreeWithAttachCounter, std::uint32_t>>
        {
        };

        /// <summary>
        /// <para>The size balanced tree with the attach counter on the dynamic methods.</para>
        /// <para>Дерево, сбалансированное по размеру, со счётчиком присоединений на динамических методах.</para>
        /// </summary>
        class DynamicTreeWithAttachCounter : public TreeWithAttachCounterBase<DynamicTreeWithAttachCounter, Platform::Collections::Methods::Trees::DynamicSizeBalancedTreeMethods<std::uint32_t>>
        {
        };

        /// <summary>
        /// <para>Attaches the nodes 1, 2 and 3 through the tree methods and expects the attach counter to be 0, 1, 0 and 1, as the C# test AttachCounterRemainsAvailableToDerivedTrees does.</para>
        /// <para>Присоединяет узлы 1, 2 и 3 через методы дерева и ожидает, что счётчик присоединений будет равен 0, 1, 0 и 1, как в тесте C# AttachCounterRemainsAvailableToDerivedTrees.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree with the attach counter.</para>
        /// <para>Дерево со счётчиком присоединений.</para>
        /// </typeparam>
        /// <typeparam name="TMethods">
        /// <para>The methods of the tree, through which the attaches run.</para>
        /// <para>Методы дерева, через которые выполняются присоединения.</para>
        /// </typeparam>
        template <typename TTree, typename TMethods> void AttachCounterIsCountedByTheHooks()
        {
            auto storage = std::make_unique<TTree>();
            TMethods& tree = *storage;
            ASSERT_EQ(0, storage->AttachCount());
            tree.Attach(&storage->Root, 1);
            ASSERT_EQ(1, storage->AttachCount());
            tree.Attach(&storage->Root, 2);
            ASSERT_EQ(0, storage->AttachCount());
            tree.Attach(&storage->Root, 3);
            ASSERT_EQ(1, storage->AttachCount());
            ASSERT_EQ(2u, storage->Root);
        }
    }

    /// <summary>
    /// <para>A derived size balanced tree keeps an attach counter with the BeforeAttach and AfterAttach hooks, on the static and the dynamic methods, as the C# trees keep their protected attachCount.</para>
    /// <para>Производное дерево, сбалансированное по размеру, ведёт счётчик присоединений хуками BeforeAttach и AfterAttach на статических и динамических методах, как деревья C# ведут своё защищённое поле attachCount.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, AttachCounterIsAvailableToDerivedTrees)
    {
        using namespace SizeBalancedTreeRotation;
        AttachCounterIsCountedByTheHooks<TreeWithAttachCounter, SizeBalancedTreeMethods<TreeWithAttachCounter, std::uint32_t>>();
        AttachCounterIsCountedByTheHooks<DynamicTreeWithAttachCounter, Platform::Collections::Methods::Trees::DynamicSizeBalancedTreeMethods<std::uint32_t>>();
    }

    /// <summary>
    /// <para>An attach rotates if and only if the plain binary search tree insertion would break a size balanced tree property.</para>
    /// <para>Присоединение делает поворот тогда и только тогда, когда простая вставка в двоичное дерево поиска нарушила бы свойство дерева, сбалансированного по размеру.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, AttachRotatesOnlyWhenThePropertiesRequireIt)
    {
        using namespace SizeBalancedTreeRotation;
        for (const auto& workload : Workloads)
        {
            SCOPED_TRACE(workload);
            auto recursive = std::make_unique<SizeBalanced>();
            auto recursionless = std::make_unique<RecursionlessSizeBalanced>();
            recursive->LogRotations = recursionless->LogRotations = true;
            auto keys = TreeBalance::Keys(workload);
            auto attachesWithRotations = 0;
            for (auto key : keys)
            {
                auto needsRotations = InsertionBreaksSizeBalance(*recursive, recursive->Root, key);
                recursive->RotationLog.clear();
                recursionless->RotationLog.clear();
                recursive->Attach(&recursive->Root, key);
                recursionless->Attach(&recursionless->Root, key);
                ASSERT_EQ(needsRotations, !recursive->RotationLog.empty()) << "key " << key;
                ASSERT_EQ(recursive->RotationLog, recursionless->RotationLog) << "key " << key;
                attachesWithRotations += needsRotations ? 1 : 0;
            }
            auto count = static_cast<std::uint32_t>(keys.size());
            ASSERT_EQ(Shape(*recursive, recursive->Root, count), Shape(*recursionless, recursionless->Root, count));
            std::cout << workload << ": " << attachesWithRotations << " of " << count << " attaches rotated, " << recursive->Rotations << " rotations in total." << std::endl;
        }
    }

    /// <summary>
    /// <para>Inserting the keys of a complete tree level by level never breaks the properties, so no rotations happen and the tree stays complete.</para>
    /// <para>Вставка ключей полного дерева по уровням никогда не нарушает свойств, поэтому поворотов нет и дерево остаётся полным.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, LevelOrderAttachOfACompleteTreeMakesNoRotations)
    {
        using namespace SizeBalancedTreeRotation;
        const std::uint32_t count = 1023;
        auto recursive = std::make_unique<SizeBalanced>();
        auto recursionless = std::make_unique<RecursionlessSizeBalanced>();
        std::vector<std::pair<std::uint32_t, std::uint32_t>> level { { 1, count } };
        while (!level.empty())
        {
            std::vector<std::pair<std::uint32_t, std::uint32_t>> next;
            for (auto [low, high] : level)
            {
                auto middle = (low + high) / 2;
                recursive->Attach(&recursive->Root, middle);
                recursionless->Attach(&recursionless->Root, middle);
                if (low < middle)
                {
                    next.emplace_back(low, middle - 1);
                }
                if (middle < high)
                {
                    next.emplace_back(middle + 1, high);
                }
            }
            level = next;
        }
        ASSERT_EQ(0, recursive->Rotations);
        ASSERT_EQ(0, recursionless->Rotations);
        ASSERT_EQ(10, TreeBalance::Height(*recursive, recursive->Root));
        ASSERT_EQ(Shape(*recursive, recursive->Root, count), Shape(*recursionless, recursionless->Root, count));
    }

    /// <summary>
    /// <para>Both implementations make exactly the same rotations in any mix of attaches and detaches.</para>
    /// <para>Обе реализации делают в точности одинаковые повороты при любом сочетании присоединений и отсоединений.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, RecursiveAndRecursionlessTreesMakeTheSameRotations)
    {
        using namespace SizeBalancedTreeRotation;
        auto recursive = std::make_unique<SizeBalanced>();
        auto recursionless = std::make_unique<RecursionlessSizeBalanced>();
        recursive->LogRotations = recursionless->LogRotations = true;
        std::mt19937 random(116);
        std::uniform_int_distribution<std::uint32_t> keys(1, N);
        std::unordered_set<std::uint32_t> present;
        for (std::uint32_t step = 0; step < 16 * N; step++)
        {
            auto key = keys(random);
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
            ASSERT_EQ(recursive->RotationLog.size(), recursionless->RotationLog.size()) << "step " << step;
        }
        ASSERT_EQ(recursive->RotationLog, recursionless->RotationLog);
        ASSERT_GT(recursive->Rotations, 0);
    }

    /// <summary>
    /// <para>Size balanced trees make O(1) rotations per attach on average (Chen, 2006), so the total stays linear even for sorted input.</para>
    /// <para>Деревья, сбалансированные по размеру, делают в среднем O(1) поворотов на присоединение (Чэнь, 2006), поэтому общее число остаётся линейным даже для упорядоченного ввода.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, RotationsPerAttachAreConstantOnAverage)
    {
        using namespace SizeBalancedTreeRotation;
        for (const auto& workload : Workloads)
        {
            SCOPED_TRACE(workload);
            auto tree = std::make_unique<RecursionlessSizeBalanced>();
            auto keys = TreeBalance::Keys(workload);
            for (auto key : keys)
            {
                tree->Attach(&tree->Root, key);
            }
            std::cout << workload << ": " << tree->Rotations << " rotations for " << keys.size() << " attaches." << std::endl;
            ASSERT_LE(tree->Rotations, static_cast<std::int64_t>(2 * keys.size()));
        }
    }

    /// <summary>
    /// <para>The recursionless attach uses the direction of the attach to skip the checks that cannot fail, so it reads fewer sizes than Chen's Maintain.</para>
    /// <para>Нерекурсивное присоединение использует направление присоединения, чтобы пропускать проверки, которые не могут не пройти, поэтому читает меньше размеров, чем Maintain Чэня.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, RecursionlessAttachReadsFewerSizes)
    {
        using namespace SizeBalancedTreeRotation;
        for (const auto& workload : Workloads)
        {
            SCOPED_TRACE(workload);
            auto recursive = std::make_unique<SizeBalanced>();
            auto recursionless = std::make_unique<RecursionlessSizeBalanced>();
            for (auto key : TreeBalance::Keys(workload))
            {
                recursive->Attach(&recursive->Root, key);
                recursionless->Attach(&recursionless->Root, key);
            }
            std::cout << workload << ": recursive " << recursive->SizeReads << ", recursionless " << recursionless->SizeReads << " size reads." << std::endl;
            ASSERT_LT(recursionless->SizeReads, recursive->SizeReads);
        }
    }

    /// <summary>
    /// <para>Every order of attaches and detaches of up to 8 nodes keeps the properties and gives the same tree in both implementations.</para>
    /// <para>Любой порядок присоединений и отсоединений до 8 узлов сохраняет свойства и даёт одинаковое дерево в обеих реализациях.</para>
    /// </summary>
    TEST(SizeBalancedTreeRotationTests, EveryOrderOfUpToEightNodesKeepsTheProperties)
    {
        using namespace SizeBalancedTreeRotation;
        for (std::uint32_t count = 1; count <= 8; count++)
        {
            std::vector<std::uint32_t> order(count);
            std::iota(order.begin(), order.end(), 1u);
            do
            {
                auto recursive = std::make_unique<InspectableSizeBalancedTree<10, std::uint32_t>>();
                auto recursionless = std::make_unique<InspectableRecursionlessSizeBalancedTree<10, std::uint32_t>>();
                auto avl = std::make_unique<InspectableSizedAndThreadedAVLBalancedTree<10, std::uint32_t>>();
                recursive->LogRotations = recursionless->LogRotations = true;
                for (std::uint32_t i = 0; i < count; i++)
                {
                    auto needsRotations = InsertionBreaksSizeBalance(*recursive, recursive->Root, order[i]);
                    auto rotations = recursive->Rotations;
                    recursive->Attach(&recursive->Root, order[i]);
                    recursionless->Attach(&recursionless->Root, order[i]);
                    avl->Attach(&avl->Root, order[i]);
                    ASSERT_EQ(needsRotations, recursive->Rotations > rotations);
                    AssertValid(*recursive, recursive->Root, i + 1);
                    AssertValid(*avl, avl->Root, i + 1, false);
                    ASSERT_EQ(Shape(*recursive, recursive->Root, count), Shape(*recursionless, recursionless->Root, count));
                }
                // Detach in the same order, so that every order of detaches is also checked.
                for (std::uint32_t i = 0; i < count; i++)
                {
                    recursive->Detach(&recursive->Root, order[i]);
                    recursionless->Detach(&recursionless->Root, order[i]);
                    avl->Detach(&avl->Root, order[i]);
                    AssertValid(*recursive, recursive->Root, count - i - 1);
                    AssertValid(*avl, avl->Root, count - i - 1, false);
                    ASSERT_EQ(Shape(*recursive, recursive->Root, count), Shape(*recursionless, recursionless->Root, count));
                }
                ASSERT_EQ(recursive->RotationLog, recursionless->RotationLog);
            }
            while (std::next_permutation(order.begin(), order.end()));
        }
    }
}
