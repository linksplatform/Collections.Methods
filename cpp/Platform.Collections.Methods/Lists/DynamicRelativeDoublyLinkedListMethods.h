namespace Platform::Collections::Methods::Lists
{
    /// <summary>
    /// <para>Dynamic polymorphism for lists that share one storage and are identified by their head elements: TMethods (RelativeCircularDoublyLinkedListMethods or RelativeOpenDoublyLinkedListMethods) is instantiated with this class as TSelf, so every call of the algorithm to the storage is a virtual call of one of the pure virtual accessors below.</para>
    /// <para>Динамический полиморфизм для списков с общим хранилищем, которые определяются своими головными элементами: TMethods (RelativeCircularDoublyLinkedListMethods или RelativeOpenDoublyLinkedListMethods) инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища — виртуальный вызов одного из чисто виртуальных методов доступа ниже.</para>
    /// </summary>
    /// <remarks>
    /// <para>The algorithm is the same code as with static polymorphism (CRTP); see Trees::DynamicSizedBinaryTreeMethods for the trade-off.</para>
    /// <para>Алгоритм — тот же код, что и при статическом полиморфизме (CRTP); компромисс описан в Trees::DynamicSizedBinaryTreeMethods.</para>
    /// </remarks>
    template <template <typename ...> class TMethods, typename TElement> class DynamicRelativeDoublyLinkedListMethods : public TMethods<DynamicRelativeDoublyLinkedListMethods<TMethods, TElement>, TElement>
    {
        public: using base = TMethods<DynamicRelativeDoublyLinkedListMethods<TMethods, TElement>, TElement>;
        friend base;
        friend RelativeDoublyLinkedListMethodsBase<DynamicRelativeDoublyLinkedListMethods<TMethods, TElement>, TElement>;

        public: virtual ~DynamicRelativeDoublyLinkedListMethods() = default;

        protected: virtual TElement GetFirst(TElement headElement) = 0;

        protected: virtual TElement GetLast(TElement headElement) = 0;

        protected: virtual TElement GetPrevious(TElement element) = 0;

        protected: virtual TElement GetNext(TElement element) = 0;

        protected: virtual TElement GetSize(TElement headElement) = 0;

        protected: virtual void SetFirst(TElement headElement, TElement element) = 0;

        protected: virtual void SetLast(TElement headElement, TElement element) = 0;

        protected: virtual void SetPrevious(TElement element, TElement previous) = 0;

        protected: virtual void SetNext(TElement element, TElement next) = 0;

        protected: virtual void SetSize(TElement headElement, TElement size) = 0;
    };

    /// <summary>
    /// <para>The circular lists relative to head elements with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Кольцевые списки относительно головных элементов с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicRelativeCircularDoublyLinkedListMethods = DynamicRelativeDoublyLinkedListMethods<RelativeCircularDoublyLinkedListMethods, TElement>;

    /// <summary>
    /// <para>The open lists relative to head elements with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Незамкнутые списки относительно головных элементов с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicRelativeOpenDoublyLinkedListMethods = DynamicRelativeDoublyLinkedListMethods<RelativeOpenDoublyLinkedListMethods, TElement>;
}
