namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks every doubly linked list against a reference list after each operation.</para>
    /// <para>Проверяет каждый двусвязный список по эталонному списку после каждой операции.</para>
    /// </summary>
    namespace DoublyLinkedList
    {
        inline constexpr std::size_t Capacity = 64;
        inline constexpr std::size_t Heads = 3;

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

        inline std::uint32_t Take(std::vector<std::uint32_t>& free, std::mt19937& random)
        {
            auto index = std::uniform_int_distribution<std::size_t>(0, free.size() - 1)(random);
            auto element = free[index];
            free[index] = free.back();
            free.pop_back();
            return element;
        }

        inline std::size_t Below(std::size_t count, std::mt19937& random) { return std::uniform_int_distribution<std::size_t>(0, count - 1)(random); }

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

        template <typename TList> std::vector<ListView<TList, false>> Absolute(TList& list) { return { { &list, 0 } }; }

        template <typename TList> std::vector<ListView<TList, true>> Relative(TList& list)
        {
            std::vector<ListView<TList, true>> views;
            for (std::uint32_t head = 0; head < Heads; head++)
            {
                views.push_back({ &list, head });
            }
            return views;
        }

        using AbsoluteCircular = AbsoluteCircularDoublyLinkedList<Capacity>;
        using AbsoluteOpen = AbsoluteOpenDoublyLinkedList<Capacity>;
        using RelativeCircular = RelativeCircularDoublyLinkedList<Capacity, Heads>;
        using RelativeOpen = RelativeOpenDoublyLinkedList<Capacity, Heads>;
    }

    TEST(DoublyLinkedListTests, AbsoluteCircularListKeepsConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<AbsoluteCircular>();
        EveryOperationKeepsTheListConsistent(Absolute(*list));
    }

    TEST(DoublyLinkedListTests, AbsoluteOpenListKeepsConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<AbsoluteOpen>();
        EveryOperationKeepsTheListConsistent(Absolute(*list));
    }

    TEST(DoublyLinkedListTests, RelativeCircularListsKeepConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<RelativeCircular>();
        EveryOperationKeepsTheListConsistent(Relative(*list));
    }

    TEST(DoublyLinkedListTests, RelativeOpenListsKeepConsistent)
    {
        using namespace DoublyLinkedList;
        auto list = std::make_unique<RelativeOpen>();
        EveryOperationKeepsTheListConsistent(Relative(*list));
    }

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
