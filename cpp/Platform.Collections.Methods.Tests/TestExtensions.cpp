namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A minimal assertion helper for the tests that run without GoogleTest assertions.</para>
    /// <para>Минимальный вспомогательный класс проверок для тестов, которые работают без проверок GoogleTest.</para>
    /// </summary>
    class Assert
    {
    public:
        /// <summary>
        /// <para>Checks that two values are equal.</para>
        /// <para>Проверяет, что два значения равны.</para>
        /// </summary>
        /// <typeparam name="T1">
        /// <para>The type of the first value.</para>
        /// <para>Тип первого значения.</para>
        /// </typeparam>
        /// <typeparam name="T2">
        /// <para>The type of the second value.</para>
        /// <para>Тип второго значения.</para>
        /// </typeparam>
        /// <param name="a">
        /// <para>The first value.</para>
        /// <para>Первое значение.</para>
        /// </param>
        /// <param name="b">
        /// <para>The second value.</para>
        /// <para>Второе значение.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>The values are not equal ("Values are not equal").</para>
        /// <para>Значения не равны ("Values are not equal").</para>
        /// </exception>
        template<typename T1, typename T2>
        static void AreEqual(T1 a, T2 b)
        {
            if (a != b)
            {
                throw std::runtime_error("Values are not equal");
            }
        }
    };
    
    /// <summary>
    /// <para>Tests that attach and detach many nodes of a tree and check its node count after every operation.</para>
    /// <para>Тесты, которые присоединяют и отсоединяют множество узлов дерева и проверяют число его узлов после каждой операции.</para>
    /// </summary>
    class TestExtensions
    {
        /// <summary>
        /// <para>In each cycle N allocates and attaches N nodes, then detaches and frees the nodes 1 to N that are in the tree, checking the node count after every attach and detach.</para>
        /// <para>В каждом цикле N выделяет и присоединяет N узлов, затем отсоединяет и освобождает узлы от 1 до N, которые есть в дереве, проверяя число узлов после каждого присоединения и отсоединения.</para>
        /// </summary>
        /// <typeparam name="impl_t">
        /// <para>The type of the tree.</para>
        /// <para>Тип дерева.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The type of the node indices.</para>
        /// <para>Тип индексов узлов.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The empty tree.</para>
        /// <para>Пустое дерево.</para>
        /// </param>
        /// <param name="allocate">
        /// <para>The function that allocates a node and returns it.</para>
        /// <para>Функция, которая выделяет узел и возвращает его.</para>
        /// </param>
        /// <param name="free">
        /// <para>The function that frees a detached node.</para>
        /// <para>Функция, которая освобождает отсоединённый узел.</para>
        /// </param>
        /// <param name="root">
        /// <para>The pointer to the root of the tree.</para>
        /// <para>Указатель на корень дерева.</para>
        /// </param>
        /// <param name="treeCount">
        /// <para>The function that returns the number of nodes in the tree.</para>
        /// <para>Функция, которая возвращает число узлов в дереве.</para>
        /// </param>
        /// <param name="maximumOperationsPerCycle">
        /// <para>The number of cycles plus one: cycle N runs from 1 to maximumOperationsPerCycle - 1.</para>
        /// <para>Число циклов плюс один: цикл N выполняется от 1 до maximumOperationsPerCycle - 1.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>The node count of the tree differs from the expected one.</para>
        /// <para>Число узлов дерева отличается от ожидаемого.</para>
        /// </exception>
        public: template <typename impl_t, typename TElement> static void TestMultipleCreationsAndDeletions(impl_t& tree, auto allocate, auto free, TElement* root, auto treeCount, std::int32_t maximumOperationsPerCycle)
        {
            for (auto N = 1; N < maximumOperationsPerCycle; N++)
            {
                auto currentCount = 0;
                for (auto i = 0; i < N; i++)
                {
                    auto node = allocate();
                    tree.Attach(root, node);
                    currentCount++;
                    Assert::AreEqual(currentCount, (std::int32_t)treeCount());
                }
                for (auto i = 1; i <= N; i++)
                {
                    TElement node = i;
                    if (tree.Contains(node, *root))
                    {
                        tree.Detach(root, node);
                        free(node);
                        currentCount--;
                        Assert::AreEqual(currentCount, (std::int32_t)treeCount());
                    }
                }
            }
        }

        /// <summary>
        /// <para>In each cycle N makes N attempts to attach a random node from 1 to N that is not in the tree yet, then N attempts to detach a random node from 1 to N that is in the tree, checking the node count after every attach and detach; std::rand is seeded with 0, so the run is repeatable.</para>
        /// <para>В каждом цикле N делает N попыток присоединить случайный узел от 1 до N, которого ещё нет в дереве, затем N попыток отсоединить случайный узел от 1 до N, который есть в дереве, проверяя число узлов после каждого присоединения и отсоединения; std::rand инициализируется значением 0, поэтому запуск воспроизводим.</para>
        /// </summary>
        /// <typeparam name="impl_t">
        /// <para>The type of the tree.</para>
        /// <para>Тип дерева.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The type of the node indices.</para>
        /// <para>Тип индексов узлов.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The empty tree, whose nodes 1 to maximumOperationsPerCycle - 1 need no allocation.</para>
        /// <para>Пустое дерево, узлы которого от 1 до maximumOperationsPerCycle - 1 не требуют выделения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The pointer to the root of the tree.</para>
        /// <para>Указатель на корень дерева.</para>
        /// </param>
        /// <param name="treeCount">
        /// <para>The function that returns the number of nodes in the tree.</para>
        /// <para>Функция, которая возвращает число узлов в дереве.</para>
        /// </param>
        /// <param name="maximumOperationsPerCycle">
        /// <para>The number of cycles plus one: cycle N runs from 1 to maximumOperationsPerCycle - 1.</para>
        /// <para>Число циклов плюс один: цикл N выполняется от 1 до maximumOperationsPerCycle - 1.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>The node count of the tree differs from the expected one.</para>
        /// <para>Число узлов дерева отличается от ожидаемого.</para>
        /// </exception>
        public: template <typename impl_t, typename TElement> static void TestMultipleRandomCreationsAndDeletions(impl_t& tree, TElement* root, auto treeCount, std::int32_t maximumOperationsPerCycle)
        {
            std::srand(0);
            std::unordered_set<TElement> added;
            auto currentCount = 0;
            for (auto N = 1; N < maximumOperationsPerCycle; N++)
            {
                for (auto i = 0; i < N; i++)
                {
                    auto node = (std::rand() % N) + 1;
                    if (!added.contains(node))
                    {
                        added.insert(node);
                        tree.Attach(root, node);
                        currentCount++;
                        Assert::AreEqual(currentCount, (std::int32_t)treeCount());
                    }
                }
                for (auto i = 1; i <= N; i++)
                {
                    TElement node = (std::rand() % N) + 1;
                    if (tree.Contains(node, *root))
                    {
                        tree.Detach(root, node);
                        currentCount--;
                        Assert::AreEqual(currentCount, (std::int32_t)treeCount());
                        added.erase(node);
                    }
                }
            }
        }
    };
}
