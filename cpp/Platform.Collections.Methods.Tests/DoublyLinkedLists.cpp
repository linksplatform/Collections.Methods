namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Storage of the links of the test lists: one array of previous and one array of next elements, shared by all lists of a test.</para>
    /// <para>Хранилище связей тестовых списков: один массив предыдущих и один массив следующих элементов, общие для всех списков теста.</para>
    /// </summary>
    template <std::size_t N> struct ListLinks
    {
        public: std::uint32_t Previous[N] = { 0 };
        public: std::uint32_t Next[N] = { 0 };
    };

    /// <summary>
    /// <para>A list that is the only one in its storage. TMethods is the list methods class: a static one with the most derived list as TSelf, or a dynamic one, whose pure virtual accessors the accessors below override.</para>
    /// <para>Список, единственный в своём хранилище. TMethods — класс методов списка: статический с самым производным списком в качестве TSelf или динамический, чисто виртуальные методы доступа которого переопределяют методы доступа ниже.</para>
    /// </summary>
    template <typename TMethods, std::size_t N> class AbsoluteDoublyLinkedList : public TMethods
    {
        public: ListLinks<N> Links;
        public: std::uint32_t First = 0;
        public: std::uint32_t Last = 0;
        public: std::uint32_t Size = 0;

        public: std::uint32_t GetFirst() { return First; }

        public: std::uint32_t GetLast() { return Last; }

        public: std::uint32_t GetSize() { return Size; }

        public: void SetFirst(std::uint32_t element) { First = element; }

        public: void SetLast(std::uint32_t element) { Last = element; }

        public: void SetSize(std::uint32_t size) { Size = size; }

        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    /// <summary>
    /// <para>Several lists that share one storage; each list is identified by its head element. TMethods is the list methods class, as in AbsoluteDoublyLinkedList.</para>
    /// <para>Несколько списков с общим хранилищем; каждый список определяется своим головным элементом. TMethods — класс методов списка, как в AbsoluteDoublyLinkedList.</para>
    /// </summary>
    template <typename TMethods, std::size_t N, std::size_t Heads> class RelativeDoublyLinkedList : public TMethods
    {
        public: ListLinks<N> Links;
        public: std::uint32_t First[Heads] = { 0 };
        public: std::uint32_t Last[Heads] = { 0 };
        public: std::uint32_t Size[Heads] = { 0 };

        public: std::uint32_t GetFirst(std::uint32_t headElement) { return First[headElement]; }

        public: std::uint32_t GetLast(std::uint32_t headElement) { return Last[headElement]; }

        public: std::uint32_t GetSize(std::uint32_t headElement) { return Size[headElement]; }

        public: void SetFirst(std::uint32_t headElement, std::uint32_t element) { First[headElement] = element; }

        public: void SetLast(std::uint32_t headElement, std::uint32_t element) { Last[headElement] = element; }

        public: void SetSize(std::uint32_t headElement, std::uint32_t size) { Size[headElement] = size; }

        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    template <std::size_t N> class AbsoluteCircularDoublyLinkedList : public AbsoluteDoublyLinkedList<Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<AbsoluteCircularDoublyLinkedList<N>, std::uint32_t>, N>
    {
    };

    template <std::size_t N> class AbsoluteOpenDoublyLinkedList : public AbsoluteDoublyLinkedList<Platform::Collections::Methods::Lists::AbsoluteOpenDoublyLinkedListMethods<AbsoluteOpenDoublyLinkedList<N>, std::uint32_t>, N>
    {
    };

    template <std::size_t N, std::size_t Heads> class RelativeCircularDoublyLinkedList : public RelativeDoublyLinkedList<Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<RelativeCircularDoublyLinkedList<N, Heads>, std::uint32_t>, N, Heads>
    {
    };

    template <std::size_t N, std::size_t Heads> class RelativeOpenDoublyLinkedList : public RelativeDoublyLinkedList<Platform::Collections::Methods::Lists::RelativeOpenDoublyLinkedListMethods<RelativeOpenDoublyLinkedList<N, Heads>, std::uint32_t>, N, Heads>
    {
    };

    /// <summary>
    /// <para>The same lists with dynamic polymorphism: the algorithms reach the same storage through virtual calls.</para>
    /// <para>Те же списки с динамическим полиморфизмом: алгоритмы обращаются к тому же хранилищу через виртуальные вызовы.</para>
    /// </summary>
    template <std::size_t N> using DynamicAbsoluteCircularDoublyLinkedList = AbsoluteDoublyLinkedList<Platform::Collections::Methods::Lists::DynamicAbsoluteCircularDoublyLinkedListMethods<std::uint32_t>, N>;

    template <std::size_t N> using DynamicAbsoluteOpenDoublyLinkedList = AbsoluteDoublyLinkedList<Platform::Collections::Methods::Lists::DynamicAbsoluteOpenDoublyLinkedListMethods<std::uint32_t>, N>;

    template <std::size_t N, std::size_t Heads> using DynamicRelativeCircularDoublyLinkedList = RelativeDoublyLinkedList<Platform::Collections::Methods::Lists::DynamicRelativeCircularDoublyLinkedListMethods<std::uint32_t>, N, Heads>;

    template <std::size_t N, std::size_t Heads> using DynamicRelativeOpenDoublyLinkedList = RelativeDoublyLinkedList<Platform::Collections::Methods::Lists::DynamicRelativeOpenDoublyLinkedListMethods<std::uint32_t>, N, Heads>;

    /// <summary>
    /// <para>One list of a test, absolute or relative to a head element, with a common interface for the list tests.</para>
    /// <para>Один список теста, абсолютный или относительный головного элемента, с общим интерфейсом для тестов списков.</para>
    /// </summary>
    template <typename TList, bool Relative> struct ListView
    {
        public: TList* List;
        public: std::uint32_t Head;

        // A list is circular exactly when it is built on one of the circular list methods.
        // The dynamic lists are built on the circular methods of their dynamic methods class.
        public: static constexpr bool Circular = std::is_base_of_v<Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>
            || std::is_base_of_v<Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>
            || std::is_base_of_v<Platform::Collections::Methods::Lists::DynamicAbsoluteCircularDoublyLinkedListMethods<std::uint32_t>, TList>
            || std::is_base_of_v<Platform::Collections::Methods::Lists::DynamicRelativeCircularDoublyLinkedListMethods<std::uint32_t>, TList>;

        public: bool IsCircular() const { return Circular; }

        public: std::uint32_t First() const { if constexpr (Relative) { return List->GetFirst(Head); } else { return List->GetFirst(); } }

        public: std::uint32_t Last() const { if constexpr (Relative) { return List->GetLast(Head); } else { return List->GetLast(); } }

        public: std::uint32_t Size() const { if constexpr (Relative) { return List->GetSize(Head); } else { return List->GetSize(); } }

        public: std::uint32_t PreviousOf(std::uint32_t element) const { return List->Links.Previous[element]; }

        public: std::uint32_t NextOf(std::uint32_t element) const { return List->Links.Next[element]; }

        public: void AttachBefore(std::uint32_t baseElement, std::uint32_t newElement) { if constexpr (Relative) { List->AttachBefore(Head, baseElement, newElement); } else { List->AttachBefore(baseElement, newElement); } }

        public: void AttachAfter(std::uint32_t baseElement, std::uint32_t newElement) { if constexpr (Relative) { List->AttachAfter(Head, baseElement, newElement); } else { List->AttachAfter(baseElement, newElement); } }

        public: void AttachAsFirst(std::uint32_t element) { if constexpr (Relative) { List->AttachAsFirst(Head, element); } else { List->AttachAsFirst(element); } }

        public: void AttachAsLast(std::uint32_t element) { if constexpr (Relative) { List->AttachAsLast(Head, element); } else { List->AttachAsLast(element); } }

        public: void Detach(std::uint32_t element) { if constexpr (Relative) { List->Detach(Head, element); } else { List->Detach(element); } }
    };
}

namespace Platform::Collections::Methods::Tests
{
    static_assert(ListView<AbsoluteCircularDoublyLinkedList<2>, false>::Circular);
    static_assert(!ListView<AbsoluteOpenDoublyLinkedList<2>, false>::Circular);
    static_assert(ListView<RelativeCircularDoublyLinkedList<2, 1>, true>::Circular);
    static_assert(!ListView<RelativeOpenDoublyLinkedList<2, 1>, true>::Circular);
    static_assert(ListView<DynamicAbsoluteCircularDoublyLinkedList<2>, false>::Circular);
    static_assert(!ListView<DynamicAbsoluteOpenDoublyLinkedList<2>, false>::Circular);
    static_assert(ListView<DynamicRelativeCircularDoublyLinkedList<2, 1>, true>::Circular);
    static_assert(!ListView<DynamicRelativeOpenDoublyLinkedList<2, 1>, true>::Circular);
}
