namespace Platform::Collections::Methods::Lists
{
    /// <summary>
    /// <para>Dynamic polymorphism for a list that is the only one in its storage: TMethods (AbsoluteCircularDoublyLinkedListMethods or AbsoluteOpenDoublyLinkedListMethods) is instantiated with this class as TSelf, so every call of the algorithm to the storage is a virtual call of one of the pure virtual accessors below.</para>
    /// <para>Динамический полиморфизм для списка, единственного в своём хранилище: TMethods (AbsoluteCircularDoublyLinkedListMethods или AbsoluteOpenDoublyLinkedListMethods) инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища — виртуальный вызов одного из чисто виртуальных методов доступа ниже.</para>
    /// </summary>
    /// <remarks>
    /// <para>The algorithm is the same code as with static polymorphism (CRTP); see Trees::DynamicSizedBinaryTreeMethods for the trade-off.</para>
    /// <para>Алгоритм — тот же код, что и при статическом полиморфизме (CRTP); компромисс описан в Trees::DynamicSizedBinaryTreeMethods.</para>
    /// </remarks>
    /// <typeparam name="TMethods">
    /// <para>The class template of the static list methods, AbsoluteCircularDoublyLinkedListMethods or AbsoluteOpenDoublyLinkedListMethods, which is instantiated with this class as TSelf.</para>
    /// <para>Шаблон класса статических методов списка, AbsoluteCircularDoublyLinkedListMethods или AbsoluteOpenDoublyLinkedListMethods, который инстанцируется с этим классом в качестве TSelf.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the elements; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <template <typename ...> class TMethods, typename TElement> class DynamicAbsoluteDoublyLinkedListMethods : public TMethods<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>
    {
        /// <summary>
        /// <para>The static methods class that this class instantiates with itself as TSelf.</para>
        /// <para>Класс статических методов, который этот класс инстанцирует с собой в качестве TSelf.</para>
        /// </summary>
        public: using base = TMethods<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>;
        /// <summary>
        /// <para>Lets the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет статическим методам вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend base;
        /// <summary>
        /// <para>Lets the common base of the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет общей основе статических методов вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend AbsoluteDoublyLinkedListMethodsBase<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>;

        /// <summary>
        /// <para>Destroys the storage through a pointer to these methods.</para>
        /// <para>Уничтожает хранилище через указатель на эти методы.</para>
        /// </summary>
        public: virtual ~DynamicAbsoluteDoublyLinkedListMethods() = default;

        /// <summary>
        /// <para>Returns the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or zero if the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </returns>
        protected: virtual TElement GetFirst() = 0;

        /// <summary>
        /// <para>Returns the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or zero if the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        protected: virtual TElement GetLast() = 0;

        /// <summary>
        /// <para>Returns the element before the element.</para>
        /// <para>Возвращает элемент перед элементом.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element; zero if there is none in an open list.</para>
        /// <para>Предыдущий элемент; ноль, если его нет в незамкнутом списке.</para>
        /// </returns>
        protected: virtual TElement GetPrevious(TElement element) = 0;

        /// <summary>
        /// <para>Returns the element after the element.</para>
        /// <para>Возвращает элемент после элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <returns>
        /// <para>The next element; zero if there is none in an open list.</para>
        /// <para>Следующий элемент; ноль, если его нет в незамкнутом списке.</para>
        /// </returns>
        protected: virtual TElement GetNext(TElement element) = 0;

        /// <summary>
        /// <para>Returns the number of elements in the list.</para>
        /// <para>Возвращает число элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        protected: virtual TElement GetSize() = 0;

        /// <summary>
        /// <para>Sets the first element of the list.</para>
        /// <para>Устанавливает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or zero for an empty list.</para>
        /// <para>Новый первый элемент или ноль для пустого списка.</para>
        /// </param>
        protected: virtual void SetFirst(TElement element) = 0;

        /// <summary>
        /// <para>Sets the last element of the list.</para>
        /// <para>Устанавливает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or zero for an empty list.</para>
        /// <para>Новый последний элемент или ноль для пустого списка.</para>
        /// </param>
        protected: virtual void SetLast(TElement element) = 0;

        /// <summary>
        /// <para>Sets the element before the element.</para>
        /// <para>Устанавливает элемент перед элементом.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new previous element, or zero.</para>
        /// <para>Новый предыдущий элемент или ноль.</para>
        /// </param>
        protected: virtual void SetPrevious(TElement element, TElement previous) = 0;

        /// <summary>
        /// <para>Sets the element after the element.</para>
        /// <para>Устанавливает элемент после элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element.</para>
        /// <para>Элемент.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new next element, or zero.</para>
        /// <para>Новый следующий элемент или ноль.</para>
        /// </param>
        protected: virtual void SetNext(TElement element, TElement next) = 0;

        /// <summary>
        /// <para>Sets the number of elements in the list.</para>
        /// <para>Устанавливает число элементов в списке.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements.</para>
        /// <para>Новое число элементов.</para>
        /// </param>
        protected: virtual void SetSize(TElement size) = 0;
    };

    /// <summary>
    /// <para>The circular list with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Кольцевой список с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the elements; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <typename TElement> using DynamicAbsoluteCircularDoublyLinkedListMethods = DynamicAbsoluteDoublyLinkedListMethods<AbsoluteCircularDoublyLinkedListMethods, TElement>;

    /// <summary>
    /// <para>The open list with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Незамкнутый список с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the elements; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <typename TElement> using DynamicAbsoluteOpenDoublyLinkedListMethods = DynamicAbsoluteDoublyLinkedListMethods<AbsoluteOpenDoublyLinkedListMethods, TElement>;
}
