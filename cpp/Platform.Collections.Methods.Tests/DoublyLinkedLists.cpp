namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Storage of the links of the test lists: one array of previous and one array of next elements, shared by all lists of a test.</para>
    /// <para>Хранилище связей тестовых списков: один массив предыдущих и один массив следующих элементов, общие для всех списков теста.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of elements in the storage, including the element 0 that means no element.</para>
    /// <para>Число элементов в хранилище, включая элемент 0, означающий отсутствие элемента.</para>
    /// </typeparam>
    template <std::size_t N> struct ListLinks
    {
        /// <summary>
        /// <para>The previous element of each element, 0 meaning none.</para>
        /// <para>Предыдущий элемент каждого элемента, где 0 означает отсутствие элемента.</para>
        /// </summary>
        public: std::uint32_t Previous[N] = { 0 };
        /// <summary>
        /// <para>The next element of each element, 0 meaning none.</para>
        /// <para>Следующий элемент каждого элемента, где 0 означает отсутствие элемента.</para>
        /// </summary>
        public: std::uint32_t Next[N] = { 0 };
    };

    /// <summary>
    /// <para>One circular doubly linked list of the list tests, which keeps its links in ListLinks and its first element, last element and size in fields.</para>
    /// <para>Один кольцевой двусвязный список тестов списков, который хранит свои связи в ListLinks, а первый элемент, последний элемент и размер — в полях.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of elements in the storage, including the element 0 that means no element.</para>
    /// <para>Число элементов в хранилище, включая элемент 0, означающий отсутствие элемента.</para>
    /// </typeparam>
    template <std::size_t N> class AbsoluteCircularDoublyLinkedList : public Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<AbsoluteCircularDoublyLinkedList<N>, std::uint32_t>
    {
        /// <summary>
        /// <para>The previous and next links of the elements.</para>
        /// <para>Связи элементов с предыдущими и следующими элементами.</para>
        /// </summary>
        public: ListLinks<N> Links;
        /// <summary>
        /// <para>The first element of the list, or 0 if the list is empty.</para>
        /// <para>Первый элемент списка или 0, если список пуст.</para>
        /// </summary>
        public: std::uint32_t First = 0;
        /// <summary>
        /// <para>The last element of the list, or 0 if the list is empty.</para>
        /// <para>Последний элемент списка или 0, если список пуст.</para>
        /// </summary>
        public: std::uint32_t Last = 0;
        /// <summary>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </summary>
        public: std::uint32_t Size = 0;

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or 0 if the list is empty.</para>
        /// <para>Первый элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetFirst() { return First; }

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or 0 if the list is empty.</para>
        /// <para>Последний элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetLast() { return Last; }

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements.</para>
        /// <para>Число элементов.</para>
        /// </returns>
        public: std::uint32_t GetSize() { return Size; }

        /// <summary>
        /// <para>Sets the first element of the list.</para>
        /// <para>Устанавливает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or 0 if the list becomes empty.</para>
        /// <para>Новый первый элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetFirst(std::uint32_t element) { First = element; }

        /// <summary>
        /// <para>Sets the last element of the list.</para>
        /// <para>Устанавливает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or 0 if the list becomes empty.</para>
        /// <para>Новый последний элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetLast(std::uint32_t element) { Last = element; }

        /// <summary>
        /// <para>Sets the number of elements in the list.</para>
        /// <para>Устанавливает число элементов в списке.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements.</para>
        /// <para>Новое число элементов.</para>
        /// </param>
        public: void SetSize(std::uint32_t size) { Size = size; }

        /// <summary>
        /// <para>Returns the previous element of the element.</para>
        /// <para>Возвращает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or 0 if there is none.</para>
        /// <para>Предыдущий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        /// <summary>
        /// <para>Returns the next element of the element.</para>
        /// <para>Возвращает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or 0 if there is none.</para>
        /// <para>Следующий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        /// <summary>
        /// <para>Sets the previous element of the element.</para>
        /// <para>Устанавливает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new previous element, or 0 for none.</para>
        /// <para>Новый предыдущий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        /// <summary>
        /// <para>Sets the next element of the element.</para>
        /// <para>Устанавливает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new next element, or 0 for none.</para>
        /// <para>Новый следующий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    /// <summary>
    /// <para>One open doubly linked list of the list tests, which keeps its links in ListLinks and its first element, last element and size in fields.</para>
    /// <para>Один незамкнутый двусвязный список тестов списков, который хранит свои связи в ListLinks, а первый элемент, последний элемент и размер — в полях.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of elements in the storage, including the element 0 that means no element.</para>
    /// <para>Число элементов в хранилище, включая элемент 0, означающий отсутствие элемента.</para>
    /// </typeparam>
    template <std::size_t N> class AbsoluteOpenDoublyLinkedList : public Platform::Collections::Methods::Lists::AbsoluteOpenDoublyLinkedListMethods<AbsoluteOpenDoublyLinkedList<N>, std::uint32_t>
    {
        /// <summary>
        /// <para>The previous and next links of the elements.</para>
        /// <para>Связи элементов с предыдущими и следующими элементами.</para>
        /// </summary>
        public: ListLinks<N> Links;
        /// <summary>
        /// <para>The first element of the list, or 0 if the list is empty.</para>
        /// <para>Первый элемент списка или 0, если список пуст.</para>
        /// </summary>
        public: std::uint32_t First = 0;
        /// <summary>
        /// <para>The last element of the list, or 0 if the list is empty.</para>
        /// <para>Последний элемент списка или 0, если список пуст.</para>
        /// </summary>
        public: std::uint32_t Last = 0;
        /// <summary>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </summary>
        public: std::uint32_t Size = 0;

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or 0 if the list is empty.</para>
        /// <para>Первый элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetFirst() { return First; }

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or 0 if the list is empty.</para>
        /// <para>Последний элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetLast() { return Last; }

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements.</para>
        /// <para>Число элементов.</para>
        /// </returns>
        public: std::uint32_t GetSize() { return Size; }

        /// <summary>
        /// <para>Sets the first element of the list.</para>
        /// <para>Устанавливает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or 0 if the list becomes empty.</para>
        /// <para>Новый первый элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetFirst(std::uint32_t element) { First = element; }

        /// <summary>
        /// <para>Sets the last element of the list.</para>
        /// <para>Устанавливает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or 0 if the list becomes empty.</para>
        /// <para>Новый последний элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetLast(std::uint32_t element) { Last = element; }

        /// <summary>
        /// <para>Sets the number of elements in the list.</para>
        /// <para>Устанавливает число элементов в списке.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements.</para>
        /// <para>Новое число элементов.</para>
        /// </param>
        public: void SetSize(std::uint32_t size) { Size = size; }

        /// <summary>
        /// <para>Returns the previous element of the element.</para>
        /// <para>Возвращает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or 0 if there is none.</para>
        /// <para>Предыдущий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        /// <summary>
        /// <para>Returns the next element of the element.</para>
        /// <para>Возвращает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or 0 if there is none.</para>
        /// <para>Следующий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        /// <summary>
        /// <para>Sets the previous element of the element.</para>
        /// <para>Устанавливает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new previous element, or 0 for none.</para>
        /// <para>Новый предыдущий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        /// <summary>
        /// <para>Sets the next element of the element.</para>
        /// <para>Устанавливает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new next element, or 0 for none.</para>
        /// <para>Новый следующий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    /// <summary>
    /// <para>Several circular lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько кольцевых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of elements in the storage, including the element 0 that means no element.</para>
    /// <para>Число элементов в хранилище, включая элемент 0, означающий отсутствие элемента.</para>
    /// </typeparam>
    /// <typeparam name="Heads">
    /// <para>The number of lists, each identified by a head element from 0 to Heads - 1.</para>
    /// <para>Число списков, каждый из которых определяется головным элементом от 0 до Heads - 1.</para>
    /// </typeparam>
    template <std::size_t N, std::size_t Heads> class RelativeCircularDoublyLinkedList : public Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<RelativeCircularDoublyLinkedList<N, Heads>, std::uint32_t>
    {
        /// <summary>
        /// <para>The previous and next links of the elements, shared by all the lists.</para>
        /// <para>Связи элементов с предыдущими и следующими элементами, общие для всех списков.</para>
        /// </summary>
        public: ListLinks<N> Links;
        /// <summary>
        /// <para>The first element of each list, or 0 if that list is empty.</para>
        /// <para>Первый элемент каждого списка или 0, если этот список пуст.</para>
        /// </summary>
        public: std::uint32_t First[Heads] = { 0 };
        /// <summary>
        /// <para>The last element of each list, or 0 if that list is empty.</para>
        /// <para>Последний элемент каждого списка или 0, если этот список пуст.</para>
        /// </summary>
        public: std::uint32_t Last[Heads] = { 0 };
        /// <summary>
        /// <para>The number of elements in each list.</para>
        /// <para>Число элементов в каждом списке.</para>
        /// </summary>
        public: std::uint32_t Size[Heads] = { 0 };

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The first element, or 0 if the list is empty.</para>
        /// <para>Первый элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetFirst(std::uint32_t headElement) { return First[headElement]; }

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The last element, or 0 if the list is empty.</para>
        /// <para>Последний элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetLast(std::uint32_t headElement) { return Last[headElement]; }

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements.</para>
        /// <para>Число элементов.</para>
        /// </returns>
        public: std::uint32_t GetSize(std::uint32_t headElement) { return Size[headElement]; }

        /// <summary>
        /// <para>Sets the first element of the list.</para>
        /// <para>Устанавливает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new first element, or 0 if the list becomes empty.</para>
        /// <para>Новый первый элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetFirst(std::uint32_t headElement, std::uint32_t element) { First[headElement] = element; }

        /// <summary>
        /// <para>Sets the last element of the list.</para>
        /// <para>Устанавливает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new last element, or 0 if the list becomes empty.</para>
        /// <para>Новый последний элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetLast(std::uint32_t headElement, std::uint32_t element) { Last[headElement] = element; }

        /// <summary>
        /// <para>Sets the number of elements in the list.</para>
        /// <para>Устанавливает число элементов в списке.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of elements.</para>
        /// <para>Новое число элементов.</para>
        /// </param>
        public: void SetSize(std::uint32_t headElement, std::uint32_t size) { Size[headElement] = size; }

        /// <summary>
        /// <para>Returns the previous element of the element.</para>
        /// <para>Возвращает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or 0 if there is none.</para>
        /// <para>Предыдущий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        /// <summary>
        /// <para>Returns the next element of the element.</para>
        /// <para>Возвращает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or 0 if there is none.</para>
        /// <para>Следующий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        /// <summary>
        /// <para>Sets the previous element of the element.</para>
        /// <para>Устанавливает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new previous element, or 0 for none.</para>
        /// <para>Новый предыдущий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        /// <summary>
        /// <para>Sets the next element of the element.</para>
        /// <para>Устанавливает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new next element, or 0 for none.</para>
        /// <para>Новый следующий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    /// <summary>
    /// <para>Several open lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько незамкнутых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of elements in the storage, including the element 0 that means no element.</para>
    /// <para>Число элементов в хранилище, включая элемент 0, означающий отсутствие элемента.</para>
    /// </typeparam>
    /// <typeparam name="Heads">
    /// <para>The number of lists, each identified by a head element from 0 to Heads - 1.</para>
    /// <para>Число списков, каждый из которых определяется головным элементом от 0 до Heads - 1.</para>
    /// </typeparam>
    template <std::size_t N, std::size_t Heads> class RelativeOpenDoublyLinkedList : public Platform::Collections::Methods::Lists::RelativeOpenDoublyLinkedListMethods<RelativeOpenDoublyLinkedList<N, Heads>, std::uint32_t>
    {
        /// <summary>
        /// <para>The previous and next links of the elements, shared by all the lists.</para>
        /// <para>Связи элементов с предыдущими и следующими элементами, общие для всех списков.</para>
        /// </summary>
        public: ListLinks<N> Links;
        /// <summary>
        /// <para>The first element of each list, or 0 if that list is empty.</para>
        /// <para>Первый элемент каждого списка или 0, если этот список пуст.</para>
        /// </summary>
        public: std::uint32_t First[Heads] = { 0 };
        /// <summary>
        /// <para>The last element of each list, or 0 if that list is empty.</para>
        /// <para>Последний элемент каждого списка или 0, если этот список пуст.</para>
        /// </summary>
        public: std::uint32_t Last[Heads] = { 0 };
        /// <summary>
        /// <para>The number of elements in each list.</para>
        /// <para>Число элементов в каждом списке.</para>
        /// </summary>
        public: std::uint32_t Size[Heads] = { 0 };

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The first element, or 0 if the list is empty.</para>
        /// <para>Первый элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetFirst(std::uint32_t headElement) { return First[headElement]; }

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The last element, or 0 if the list is empty.</para>
        /// <para>Последний элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t GetLast(std::uint32_t headElement) { return Last[headElement]; }

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements.</para>
        /// <para>Число элементов.</para>
        /// </returns>
        public: std::uint32_t GetSize(std::uint32_t headElement) { return Size[headElement]; }

        /// <summary>
        /// <para>Sets the first element of the list.</para>
        /// <para>Устанавливает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new first element, or 0 if the list becomes empty.</para>
        /// <para>Новый первый элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetFirst(std::uint32_t headElement, std::uint32_t element) { First[headElement] = element; }

        /// <summary>
        /// <para>Sets the last element of the list.</para>
        /// <para>Устанавливает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new last element, or 0 if the list becomes empty.</para>
        /// <para>Новый последний элемент или 0, если список становится пустым.</para>
        /// </param>
        public: void SetLast(std::uint32_t headElement, std::uint32_t element) { Last[headElement] = element; }

        /// <summary>
        /// <para>Sets the number of elements in the list.</para>
        /// <para>Устанавливает число элементов в списке.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of elements.</para>
        /// <para>Новое число элементов.</para>
        /// </param>
        public: void SetSize(std::uint32_t headElement, std::uint32_t size) { Size[headElement] = size; }

        /// <summary>
        /// <para>Returns the previous element of the element.</para>
        /// <para>Возвращает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or 0 if there is none.</para>
        /// <para>Предыдущий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetPrevious(std::uint32_t element) { return Links.Previous[element]; }

        /// <summary>
        /// <para>Returns the next element of the element.</para>
        /// <para>Возвращает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or 0 if there is none.</para>
        /// <para>Следующий элемент или 0, если его нет.</para>
        /// </returns>
        public: std::uint32_t GetNext(std::uint32_t element) { return Links.Next[element]; }

        /// <summary>
        /// <para>Sets the previous element of the element.</para>
        /// <para>Устанавливает предыдущий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new previous element, or 0 for none.</para>
        /// <para>Новый предыдущий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetPrevious(std::uint32_t element, std::uint32_t previous) { Links.Previous[element] = previous; }

        /// <summary>
        /// <para>Sets the next element of the element.</para>
        /// <para>Устанавливает следующий элемент элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new next element, or 0 for none.</para>
        /// <para>Новый следующий элемент или 0, если его нет.</para>
        /// </param>
        public: void SetNext(std::uint32_t element, std::uint32_t next) { Links.Next[element] = next; }
    };

    /// <summary>
    /// <para>One list of a test, absolute or relative to a head element, with a common interface for the list tests.</para>
    /// <para>Один список теста, абсолютный или относительный головного элемента, с общим интерфейсом для тестов списков.</para>
    /// </summary>
    /// <typeparam name="TList">
    /// <para>The list type that the view works with.</para>
    /// <para>Тип списка, с которым работает представление.</para>
    /// </typeparam>
    /// <typeparam name="Relative">
    /// <para>Whether TList is a relative list, whose methods take the head element of the list.</para>
    /// <para>Является ли TList относительным списком, методы которого принимают головной элемент списка.</para>
    /// </typeparam>
    template <typename TList, bool Relative> struct ListView
    {
        /// <summary>
        /// <para>The list storage.</para>
        /// <para>Хранилище списка.</para>
        /// </summary>
        public: TList* List;
        /// <summary>
        /// <para>The head element of the list for a relative list; unused for an absolute list.</para>
        /// <para>Головной элемент списка для относительного списка; не используется для абсолютного списка.</para>
        /// </summary>
        public: std::uint32_t Head;

        /// <summary>
        /// <para>Whether the list is circular, which is exactly when it is built on one of the circular list methods.</para>
        /// <para>Является ли список кольцевым, что верно ровно тогда, когда он построен на одном из классов методов кольцевых списков.</para>
        /// </summary>
        public: static constexpr bool Circular = std::is_base_of_v<Platform::Collections::Methods::Lists::AbsoluteCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>
            || std::is_base_of_v<Platform::Collections::Methods::Lists::RelativeCircularDoublyLinkedListMethods<TList, std::uint32_t>, TList>;

        /// <summary>
        /// <para>Determines whether the list is circular.</para>
        /// <para>Определяет, является ли список кольцевым.</para>
        /// </summary>
        /// <returns>
        /// <para>The value of Circular.</para>
        /// <para>Значение Circular.</para>
        /// </returns>
        public: bool IsCircular() const { return Circular; }

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or 0 if the list is empty.</para>
        /// <para>Первый элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t First() const { if constexpr (Relative) { return List->GetFirst(Head); } else { return List->GetFirst(); } }

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or 0 if the list is empty.</para>
        /// <para>Последний элемент или 0, если список пуст.</para>
        /// </returns>
        public: std::uint32_t Last() const { if constexpr (Relative) { return List->GetLast(Head); } else { return List->GetLast(); } }

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements.</para>
        /// <para>Число элементов.</para>
        /// </returns>
        public: std::uint32_t Size() const { if constexpr (Relative) { return List->GetSize(Head); } else { return List->GetSize(); } }

        /// <summary>
        /// <para>Returns the stored previous link of the element.</para>
        /// <para>Возвращает сохранённую связь элемента с предыдущим элементом.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or 0.</para>
        /// <para>Предыдущий элемент или 0.</para>
        /// </returns>
        public: std::uint32_t PreviousOf(std::uint32_t element) const { return List->Links.Previous[element]; }

        /// <summary>
        /// <para>Returns the stored next link of the element.</para>
        /// <para>Возвращает сохранённую связь элемента со следующим элементом.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or 0.</para>
        /// <para>Следующий элемент или 0.</para>
        /// </returns>
        public: std::uint32_t NextOf(std::uint32_t element) const { return List->Links.Next[element]; }

        /// <summary>
        /// <para>Attaches the new element right before the base element.</para>
        /// <para>Присоединяет новый элемент непосредственно перед базовым элементом.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>The element of the list next to which the new element is attached.</para>
        /// <para>Элемент списка, рядом с которым присоединяется новый элемент.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The element to attach, which must not be in any list.</para>
        /// <para>Присоединяемый элемент, который не должен быть ни в одном списке.</para>
        /// </param>
        public: void AttachBefore(std::uint32_t baseElement, std::uint32_t newElement) { if constexpr (Relative) { List->AttachBefore(Head, baseElement, newElement); } else { List->AttachBefore(baseElement, newElement); } }

        /// <summary>
        /// <para>Attaches the new element right after the base element.</para>
        /// <para>Присоединяет новый элемент непосредственно после базового элемента.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>The element of the list next to which the new element is attached.</para>
        /// <para>Элемент списка, рядом с которым присоединяется новый элемент.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The element to attach, which must not be in any list.</para>
        /// <para>Присоединяемый элемент, который не должен быть ни в одном списке.</para>
        /// </param>
        public: void AttachAfter(std::uint32_t baseElement, std::uint32_t newElement) { if constexpr (Relative) { List->AttachAfter(Head, baseElement, newElement); } else { List->AttachAfter(baseElement, newElement); } }

        /// <summary>
        /// <para>Attaches the element as the first element of the list.</para>
        /// <para>Присоединяет элемент как первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element to attach, which must not be in any list.</para>
        /// <para>Присоединяемый элемент, который не должен быть ни в одном списке.</para>
        /// </param>
        public: void AttachAsFirst(std::uint32_t element) { if constexpr (Relative) { List->AttachAsFirst(Head, element); } else { List->AttachAsFirst(element); } }

        /// <summary>
        /// <para>Attaches the element as the last element of the list.</para>
        /// <para>Присоединяет элемент как последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element to attach, which must not be in any list.</para>
        /// <para>Присоединяемый элемент, который не должен быть ни в одном списке.</para>
        /// </param>
        public: void AttachAsLast(std::uint32_t element) { if constexpr (Relative) { List->AttachAsLast(Head, element); } else { List->AttachAsLast(element); } }

        /// <summary>
        /// <para>Detaches the element from the list.</para>
        /// <para>Отсоединяет элемент от списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element of the list to detach.</para>
        /// <para>Отсоединяемый элемент списка.</para>
        /// </param>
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
