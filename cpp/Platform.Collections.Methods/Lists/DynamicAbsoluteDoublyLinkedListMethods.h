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
    template <template <typename ...> class TMethods, typename TElement> class DynamicAbsoluteDoublyLinkedListMethods : public TMethods<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>
    {
        public: using base = TMethods<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>;
        friend base;
        friend AbsoluteDoublyLinkedListMethodsBase<DynamicAbsoluteDoublyLinkedListMethods<TMethods, TElement>, TElement>;

        public: virtual ~DynamicAbsoluteDoublyLinkedListMethods() = default;

        protected: virtual TElement GetFirst() = 0;

        protected: virtual TElement GetLast() = 0;

        protected: virtual TElement GetPrevious(TElement element) = 0;

        protected: virtual TElement GetNext(TElement element) = 0;

        protected: virtual TElement GetSize() = 0;

        protected: virtual void SetFirst(TElement element) = 0;

        protected: virtual void SetLast(TElement element) = 0;

        protected: virtual void SetPrevious(TElement element, TElement previous) = 0;

        protected: virtual void SetNext(TElement element, TElement next) = 0;

        protected: virtual void SetSize(TElement size) = 0;
    };

    /// <summary>
    /// <para>The circular list with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Кольцевой список с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicAbsoluteCircularDoublyLinkedListMethods = DynamicAbsoluteDoublyLinkedListMethods<AbsoluteCircularDoublyLinkedListMethods, TElement>;

    /// <summary>
    /// <para>The open list with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Незамкнутый список с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicAbsoluteOpenDoublyLinkedListMethods = DynamicAbsoluteDoublyLinkedListMethods<AbsoluteOpenDoublyLinkedListMethods, TElement>;
}
