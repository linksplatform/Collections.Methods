namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks every doubly linked list against a reference list after each operation.</para>
    /// <para>Проверяет каждый двусвязный список по эталонному списку после каждой операции.</para>
    /// </summary>
    namespace DoublyLinkedList
    {
        /// <summary>
        /// <para>The number of elements in the storage of a test list, including the element 0 that means no element.</para>
        /// <para>Число элементов в хранилище тестового списка, включая элемент 0, означающий отсутствие элемента.</para>
        /// </summary>
        inline constexpr std::size_t Capacity = 64;
        /// <summary>
        /// <para>The number of lists that a relative list storage holds in the tests.</para>
        /// <para>Число списков, которые хранит хранилище относительных списков в тестах.</para>
        /// </summary>
        inline constexpr std::size_t Heads = 3;

        /// <summary>
        /// <para>Asserts that the list holds exactly the expected elements in order: its size, first and last elements, and the previous and next links of every element, which wrap around in a circular list and end with 0 in an open one.</para>
        /// <para>Проверяет, что список содержит ровно ожидаемые элементы в нужном порядке: его размер, первый и последний элементы, а также связи каждого элемента с предыдущим и следующим, которые замыкаются в кольцевом списке и заканчиваются 0 в незамкнутом.</para>
        /// </summary>
        /// <typeparam name="TView">
        /// <para>The ListView type of the list.</para>
        /// <para>Тип ListView списка.</para>
        /// </typeparam>
        /// <param name="expected">
        /// <para>The expected elements, from the first to the last.</para>
        /// <para>Ожидаемые элементы от первого до последнего.</para>
        /// </param>
        /// <param name="list">
        /// <para>The view of the list to check.</para>
        /// <para>Представление проверяемого списка.</para>
        /// </param>
        template <typename TView> void AssertEqual(const std::vector<std::uint32_t>& expected, const TView& list)
        {
            ASSERT_EQ(expected.size(), list.Size());
            if (expected.empty())
            {
                ASSERT_EQ(0u, list.First());
                ASSERT_EQ(0u, list.Last());
                return;
            }
            ASSERT_EQ(expected.front(), list.First());
            ASSERT_EQ(expected.back(), list.Last());
            for (std::size_t i = 0; i < expected.size(); i++)
            {
                auto element = expected[i];
                auto previous = i > 0 ? expected[i - 1] : list.IsCircular() ? expected.back() : 0u;
                auto next = i < expected.size() - 1 ? expected[i + 1] : list.IsCircular() ? expected.front() : 0u;
                ASSERT_EQ(previous, list.PreviousOf(element)) << "element " << element;
                ASSERT_EQ(next, list.NextOf(element)) << "element " << element;
            }
        }

        /// <summary>
        /// <para>Removes a uniformly random element from the pool of free elements.</para>
        /// <para>Удаляет равномерно случайный элемент из пула свободных элементов.</para>
        /// </summary>
        /// <param name="free">
        /// <para>The elements that are in no list; must not be empty.</para>
        /// <para>Элементы, которые не находятся ни в одном списке; не должен быть пустым.</para>
        /// </param>
        /// <param name="random">
        /// <para>The random number generator.</para>
        /// <para>Генератор случайных чисел.</para>
        /// </param>
        /// <returns>
        /// <para>The removed element.</para>
        /// <para>Удалённый элемент.</para>
        /// </returns>
        inline std::uint32_t Take(std::vector<std::uint32_t>& free, std::mt19937& random)
        {
            auto index = std::uniform_int_distribution<std::size_t>(0, free.size() - 1)(random);
            auto element = free[index];
            free[index] = free.back();
            free.pop_back();
            return element;
        }

        /// <summary>
        /// <para>Returns a uniformly random number from 0 to count - 1.</para>
        /// <para>Возвращает равномерно случайное число от 0 до count - 1.</para>
        /// </summary>
        /// <param name="count">
        /// <para>The number of possible values; must be positive.</para>
        /// <para>Число возможных значений; должно быть положительным.</para>
        /// </param>
        /// <param name="random">
        /// <para>The random number generator.</para>
        /// <para>Генератор случайных чисел.</para>
        /// </param>
        /// <returns>
        /// <para>The random number.</para>
        /// <para>Случайное число.</para>
        /// </returns>
        inline std::size_t Below(std::size_t count, std::mt19937& random) { return std::uniform_int_distribution<std::size_t>(0, count - 1)(random); }

        /// <summary>
        /// <para>Makes 20000 random operations (attach as first, as last, before, after, and detach) with seed 115 on lists that share one storage of Capacity elements, and after each operation checks the changed list against a std::vector model.</para>
        /// <para>Выполняет 20000 случайных операций (присоединение первым, последним, перед, после и отсоединение) с начальным значением 115 над списками с общим хранилищем из Capacity элементов и после каждой операции сверяет изменённый список с моделью на основе std::vector.</para>
        /// </summary>
        /// <remarks>
        /// <para>Also checks that a detached element keeps no links and that every kind of operation was made more than 1000 times.</para>
        /// <para>Также проверяет, что у отсоединённого элемента не остаётся связей и что каждый вид операций был выполнен более 1000 раз.</para>
        /// </remarks>
        /// <typeparam name="TView">
        /// <para>The ListView type of the lists.</para>
        /// <para>Тип ListView списков.</para>
        /// </typeparam>
        /// <param name="lists">
        /// <para>The views of the initially empty lists to test.</para>
        /// <para>Представления изначально пустых тестируемых списков.</para>
        /// </param>
        template <typename TView> void EveryOperationKeepsTheListConsistent(std::vector<TView> lists)
        {
            std::vector<std::vector<std::uint32_t>> models(lists.size());
            std::vector<std::uint32_t> free;
            for (std::uint32_t element = 1; element < Capacity; element++)
            {
                free.push_back(element);
            }
            std::mt19937 random(115);
            int operations[5] = { 0 };
            for (auto step = 0; step < 20000; step++)
            {
                auto index = Below(lists.size(), random);
                auto& list = lists[index];
                auto& model = models[index];
                if (model.empty() && free.empty())
                {
                    // The other lists hold every element, so this list can neither grow nor shrink.
                    continue;
                }
                auto operation = model.empty() ? Below(2, random) : free.empty() ? 4 : Below(5, random);
                operations[operation]++;
                switch (operation)
                {
                    case 0:
                    {
                        auto element = Take(free, random);
                        list.AttachAsFirst(element);
                        model.insert(model.begin(), element);
                        break;
                    }
                    case 1:
                    {
                        auto element = Take(free, random);
                        list.AttachAsLast(element);
                        model.push_back(element);
                        break;
                    }
                    case 2:
                    {
                        auto position = Below(model.size(), random);
                        auto element = Take(free, random);
                        list.AttachBefore(model[position], element);
                        model.insert(model.begin() + position, element);
                        break;
                    }
                    case 3:
                    {
                        auto position = Below(model.size(), random);
                        auto element = Take(free, random);
                        list.AttachAfter(model[position], element);
                        model.insert(model.begin() + position + 1, element);
                        break;
                    }
                    default:
                    {
                        auto position = Below(model.size(), random);
                        auto element = model[position];
                        list.Detach(element);
                        model.erase(model.begin() + position);
                        ASSERT_EQ(0u, list.PreviousOf(element));
                        ASSERT_EQ(0u, list.NextOf(element));
                        free.push_back(element);
                        break;
                    }
                }
                AssertEqual(model, list);
                if (::testing::Test::HasFatalFailure())
                {
                    return;
                }
            }
            for (auto count : operations)
            {
                ASSERT_GT(count, 1000);
            }
        }

        /// <summary>
        /// <para>Checks that the only element of a list links to itself in a circular list and to 0 in an open one, and that the list can be emptied and filled again.</para>
        /// <para>Проверяет, что единственный элемент списка связан сам с собой в кольцевом списке и с 0 в незамкнутом, и что список можно опустошить и снова заполнить.</para>
        /// </summary>
        /// <typeparam name="TView">
        /// <para>The ListView type of the list.</para>
        /// <para>Тип ListView списка.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The view of the initially empty list to test.</para>
        /// <para>Представление изначально пустого тестируемого списка.</para>
        /// </param>
        template <typename TView> void SingleElementListsAreLinkedToThemselvesOrToNothing(TView list)
        {
            list.AttachAsLast(7);
            AssertEqual({ 7 }, list);
            auto expectedLink = list.IsCircular() ? 7u : 0u;
            ASSERT_EQ(expectedLink, list.PreviousOf(7));
            ASSERT_EQ(expectedLink, list.NextOf(7));
            list.Detach(7);
            AssertEqual({}, list);
            list.AttachAsFirst(9);
            AssertEqual({ 9 }, list);
        }

        /// <summary>
        /// <para>Makes the only view of an absolute list.</para>
        /// <para>Создаёт единственное представление абсолютного списка.</para>
        /// </summary>
        /// <typeparam name="TList">
        /// <para>The absolute list type.</para>
        /// <para>Тип абсолютного списка.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The list storage.</para>
        /// <para>Хранилище списка.</para>
        /// </param>
        /// <returns>
        /// <para>One view of the list with the head element 0, which is unused.</para>
        /// <para>Одно представление списка с неиспользуемым головным элементом 0.</para>
        /// </returns>
        template <typename TList> std::vector<ListView<TList, false>> Absolute(TList& list) { return { { &list, 0 } }; }

        /// <summary>
        /// <para>Makes a view of each of the Heads lists of a relative list storage.</para>
        /// <para>Создаёт представление каждого из Heads списков хранилища относительных списков.</para>
        /// </summary>
        /// <typeparam name="TList">
        /// <para>The relative list type.</para>
        /// <para>Тип относительного списка.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The storage of the lists.</para>
        /// <para>Хранилище списков.</para>
        /// </param>
        /// <returns>
        /// <para>The views of the lists with the head elements 0 to Heads - 1.</para>
        /// <para>Представления списков с головными элементами от 0 до Heads - 1.</para>
        /// </returns>
        template <typename TList> std::vector<ListView<TList, true>> Relative(TList& list)
        {
            std::vector<ListView<TList, true>> views;
            for (std::uint32_t head = 0; head < Heads; head++)
            {
                views.push_back({ &list, head });
            }
            return views;
        }

        /// <summary>
        /// <para>The storage of the tested absolute circular list.</para>
        /// <para>Хранилище тестируемого абсолютного кольцевого списка.</para>
        /// </summary>
        using AbsoluteCircular = AbsoluteCircularDoublyLinkedList<Capacity>;
        /// <summary>
        /// <para>The storage of the tested absolute open list.</para>
        /// <para>Хранилище тестируемого абсолютного незамкнутого списка.</para>
        /// </summary>
        using AbsoluteOpen = AbsoluteOpenDoublyLinkedList<Capacity>;
        /// <summary>
        /// <para>The storage of the tested relative circular lists.</para>
        /// <para>Хранилище тестируемых относительных кольцевых списков.</para>
        /// </summary>
        using RelativeCircular = RelativeCircularDoublyLinkedList<Capacity, Heads>;
        /// <summary>
        /// <para>The storage of the tested relative open lists.</para>
        /// <para>Хранилище тестируемых относительных незамкнутых списков.</para>
        /// </summary>
        using RelativeOpen = RelativeOpenDoublyLinkedList<Capacity, Heads>;
    }

    /// <summary>
    /// <para>Checks that an absolute circular list stays consistent with its model through 20000 random operations.</para>
    /// <para>Проверяет, что абсолютный кольцевой список остаётся согласованным со своей моделью на протяжении 20000 случайных операций.</para>
    /// </summary>
    TEST(DoublyLinkedListTests, AbsoluteCircularListKeepsConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<AbsoluteCircular>();
        EveryOperationKeepsTheListConsistent(Absolute(*list));
    }

    /// <summary>
    /// <para>Checks that an absolute open list stays consistent with its model through 20000 random operations.</para>
    /// <para>Проверяет, что абсолютный незамкнутый список остаётся согласованным со своей моделью на протяжении 20000 случайных операций.</para>
    /// </summary>
    TEST(DoublyLinkedListTests, AbsoluteOpenListKeepsConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<AbsoluteOpen>();
        EveryOperationKeepsTheListConsistent(Absolute(*list));
    }

    /// <summary>
    /// <para>Checks that three relative circular lists sharing one storage stay consistent with their models through 20000 random operations.</para>
    /// <para>Проверяет, что три относительных кольцевых списка с общим хранилищем остаются согласованными со своими моделями на протяжении 20000 случайных операций.</para>
    /// </summary>
    TEST(DoublyLinkedListTests, RelativeCircularListsKeepConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<RelativeCircular>();
        EveryOperationKeepsTheListConsistent(Relative(*list));
    }

    /// <summary>
    /// <para>Checks that three relative open lists sharing one storage stay consistent with their models through 20000 random operations.</para>
    /// <para>Проверяет, что три относительных незамкнутых списка с общим хранилищем остаются согласованными со своими моделями на протяжении 20000 случайных операций.</para>
    /// </summary>
    TEST(DoublyLinkedListTests, RelativeOpenListsKeepConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<RelativeOpen>();
        EveryOperationKeepsTheListConsistent(Relative(*list));
    }

    /// <summary>
    /// <para>Checks the links of a single element in each of the four kinds of lists.</para>
    /// <para>Проверяет связи единственного элемента в каждом из четырёх видов списков.</para>
    /// </summary>
    TEST(DoublyLinkedListTests, SingleElementListsAreLinkedToThemselvesOrToNothing)
    {
        using namespace DoublyLinkedList;
        auto absoluteCircular = std::make_unique<AbsoluteCircular>();
        SingleElementListsAreLinkedToThemselvesOrToNothing(Absolute(*absoluteCircular)[0]);
        auto absoluteOpen = std::make_unique<AbsoluteOpen>();
        SingleElementListsAreLinkedToThemselvesOrToNothing(Absolute(*absoluteOpen)[0]);
        auto relativeCircular = std::make_unique<RelativeCircular>();
        SingleElementListsAreLinkedToThemselvesOrToNothing(Relative(*relativeCircular)[0]);
        auto relativeOpen = std::make_unique<RelativeOpen>();
        SingleElementListsAreLinkedToThemselvesOrToNothing(Relative(*relativeOpen)[0]);
    }
}
