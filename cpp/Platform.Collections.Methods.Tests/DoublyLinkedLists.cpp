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

    template <std::size_t N> class AbsoluteCircularDoublyLinkedList : public Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<AbsoluteCircularDoublyLinkedList<N>, std::uint32_t>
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

    template <std::size_t N> class AbsoluteOpenDoublyLinkedList : public Platform::Collections::Methods::Lists::AbsoluteOpenDoublyLinkedListMethods<AbsoluteOpenDoublyLinkedList<N>, std::uint32_t>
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
    /// <para>Several circular lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько кольцевых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    template <std::size_t N, std::size_t Heads> class RelativeCircularDoublyLinkedList : public Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<RelativeCircularDoublyLinkedList<N, Heads>, std::uint32_t>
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

    /// <summary>
    /// <para>Several open lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько незамкнутых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    template <std::size_t N, std::size_t Heads> class RelativeOpenDoublyLinkedList : public Platform::Collections::Methods::Lists::RelativeOpenDoublyLinkedListMethods<RelativeOpenDoublyLinkedList<N, Heads>, std::uint32_t>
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

    /// <summary>
    /// <para>One list of a test, absolute or relative to a head element, with a common interface for the list tests.</para>
    /// <para>Один список теста, абсолютный или относительный головного элемента, с общим интерфейсом для тестов списков.</para>
    /// </summary>
    template <typename TList, bool Relative> struct ListView
    {
        public: TList* List;
        public: std::uint32_t Head;

        // A list is circular exactly when it is built on one of the circular list methods.
        public: static constexpr bool Circular = std::is_base_of_v<Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>
            || std::is_base_of_v<Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>;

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
}
