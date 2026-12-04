namespace Platform::Collections::Methods::Benchmarks
{
    using namespace Platform::Collections::Methods::Tests;

    /// <summary>
    /// <para>The element that is the head of the only list held by the relative lists of the benchmarks.</para>
    /// <para>Элемент, являющийся головой единственного списка, который хранят относительные списки бенчмарков.</para>
    /// </summary>
    constexpr std::uint32_t Head = 0;

    /// <summary>
    /// <para>A relative circular doubly linked list with N elements and one head, so it has the same template arguments as the absolute lists.</para>
    /// <para>Относительный кольцевой двусвязный список из N элементов с одной головой, имеющий те же аргументы шаблона, что и абсолютные списки.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of element slots, including the null element 0, which is also the head of the only list.</para>
    /// <para>Число ячеек для элементов, включая нулевой элемент 0, который также является головой единственного списка.</para>
    /// </typeparam>
    template <std::size_t N> using RelativeCircularList = RelativeCircularDoublyLinkedList<N, 1>;

    /// <summary>
    /// <para>A relative open doubly linked list with N elements and one head, so it has the same template arguments as the absolute lists.</para>
    /// <para>Относительный незамкнутый двусвязный список из N элементов с одной головой, имеющий те же аргументы шаблона, что и абсолютные списки.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of element slots, including the null element 0, which is also the head of the only list.</para>
    /// <para>Число ячеек для элементов, включая нулевой элемент 0, который также является головой единственного списка.</para>
    /// </typeparam>
    template <std::size_t N> using RelativeOpenList = RelativeOpenDoublyLinkedList<N, 1>;

    /// <summary>
    /// <para>Attaches the elements 1..n to a list as last ones and then detaches all of them from the first one.</para>
    /// <para>Присоединяет элементы 1..n к списку в качестве последних, а затем отсоединяет их все, начиная с первого.</para>
    /// </summary>
    /// <typeparam name="TList">
    /// <para>The type of the list.</para>
    /// <para>Тип списка.</para>
    /// </typeparam>
    /// <typeparam name="Relative">
    /// <para>Whether the list is relative, so its methods take the head.</para>
    /// <para>Является ли список относительным, то есть принимают ли его методы голову.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    /// <param name="n">
    /// <para>The number of elements.</para>
    /// <para>Число элементов.</para>
    /// </param>
    template <typename TList, bool Relative> void AttachAndDetachList(benchmark::State& state, std::size_t n)
    {
        auto list = std::make_unique<TList>();
        Measure(state, [&]
        {
            for (std::uint32_t element = 1; element <= n; element++)
            {
                if constexpr (Relative) { list->AttachAsLast(Head, element); } else { list->AttachAsLast(element); }
            }
            benchmark::DoNotOptimize(list.get());
            for (std::uint32_t element = 1; element <= n; element++)
            {
                if constexpr (Relative) { list->Detach(Head, element); } else { list->Detach(element); }
            }
        });
    }

    /// <summary>
    /// <para>Creates an empty list storage that can hold N elements besides the zero element.</para>
    /// <para>Создаёт пустое хранилище списка, способное хранить N элементов помимо нулевого.</para>
    /// </summary>
    /// <typeparam name="TList">
    /// <para>The type of the list.</para>
    /// <para>Тип списка.</para>
    /// </typeparam>
    /// <param name="state">
    /// <para>The state of the benchmark run.</para>
    /// <para>Состояние запуска бенчмарка.</para>
    /// </param>
    template <typename TList> void CreateList(benchmark::State& state)
    {
        Measure(state, [&]
        {
            auto list = std::make_unique<TList>();
            benchmark::DoNotOptimize(list.get());
        });
    }

    /// <summary>
    /// <para>Registers the attach and detach and the storage benchmarks of a list.</para>
    /// <para>Регистрирует бенчмарки присоединения и отсоединения и бенчмарки хранилища списка.</para>
    /// </summary>
    /// <typeparam name="TList">
    /// <para>The list template, whose argument is the capacity.</para>
    /// <para>Шаблон списка, аргументом которого является ёмкость.</para>
    /// </typeparam>
    /// <typeparam name="Relative">
    /// <para>Whether the list is relative, so its methods take the head.</para>
    /// <para>Является ли список относительным, то есть принимают ли его методы голову.</para>
    /// </typeparam>
    /// <param name="name">
    /// <para>The name of the list in the names of the benchmarks.</para>
    /// <para>Имя списка в именах бенчмарков.</para>
    /// </param>
    template <template <std::size_t> typename TList, bool Relative> void RegisterList(const std::string& name)
    {
        for (auto n : { SmallN, LargeN })
        {
            Register("ListBenchmarks", name, "N:" + std::to_string(n), [n](benchmark::State& state) { AttachAndDetachList<TList<LargeN + 1>, Relative>(state, n); });
        }
        Register("StorageBenchmarks", name, "N:" + std::to_string(SmallN), CreateList<TList<SmallN + 1>>);
        Register("StorageBenchmarks", name, "N:" + std::to_string(LargeN), CreateList<TList<LargeN + 1>>);
    }

    /// <summary>
    /// <para>Registers the benchmarks of all the lists.</para>
    /// <para>Регистрирует бенчмарки всех списков.</para>
    /// </summary>
    inline void RegisterLists()
    {
        RegisterList<AbsoluteCircularDoublyLinkedList, false>("AbsoluteCircularDoublyLinkedList");
        RegisterList<AbsoluteOpenDoublyLinkedList, false>("AbsoluteOpenDoublyLinkedList");
        RegisterList<RelativeCircularList, true>("RelativeCircularDoublyLinkedList");
        RegisterList<RelativeOpenList, true>("RelativeOpenDoublyLinkedList");
    }
}
