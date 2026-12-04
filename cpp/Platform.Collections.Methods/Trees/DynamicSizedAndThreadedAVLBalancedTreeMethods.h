namespace Platform::Collections::Methods::Trees
{
    /// <summary>
    /// <para>The sized and threaded AVL tree with dynamic polymorphism: SizedAndThreadedAVLBalancedTreeMethods is instantiated with this class as TSelf, so every call of the algorithm to the storage of the nodes is a virtual call of one of the pure virtual accessors below. Inherit it and override the accessors.</para>
    /// <para>АВЛ-дерево с размерами и нитями с динамическим полиморфизмом: SizedAndThreadedAVLBalancedTreeMethods инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища узлов — виртуальный вызов одного из чисто виртуальных методов доступа ниже. Унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <remarks>
    /// <para>See DynamicSizedBinaryTreeMethods for the trade-off between static and dynamic polymorphism. The threaded tree never takes the address of a link, so it needs no GetLeftReference and GetRightReference.</para>
    /// <para>Компромисс между статическим и динамическим полиморфизмом описан в DynamicSizedBinaryTreeMethods. Прошитое дерево никогда не берёт адрес ссылки, поэтому ему не нужны GetLeftReference и GetRightReference.</para>
    /// </remarks>
    template <typename TElement> class DynamicSizedAndThreadedAVLBalancedTreeMethods : public SizedAndThreadedAVLBalancedTreeMethods<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>
    {
        public: using base = SizedAndThreadedAVLBalancedTreeMethods<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>;
        friend base;
        friend SizedBinaryTreeMethodsBase<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>;

        public: virtual ~DynamicSizedAndThreadedAVLBalancedTreeMethods() = default;

        protected: virtual TElement GetLeft(TElement node) = 0;

        protected: virtual TElement GetRight(TElement node) = 0;

        protected: virtual TElement GetSize(TElement node) = 0;

        protected: virtual std::int8_t GetBalance(TElement node) = 0;

        protected: virtual bool GetLeftIsChild(TElement node) = 0;

        protected: virtual bool GetRightIsChild(TElement node) = 0;

        protected: virtual void SetLeft(TElement node, TElement left) = 0;

        protected: virtual void SetRight(TElement node, TElement right) = 0;

        protected: virtual void SetSize(TElement node, TElement size) = 0;

        protected: virtual void SetBalance(TElement node, std::int8_t value) = 0;

        protected: virtual void SetLeftIsChild(TElement node, bool value) = 0;

        protected: virtual void SetRightIsChild(TElement node, bool value) = 0;

        protected: virtual bool FirstIsToTheLeftOfSecond(TElement first, TElement second) = 0;

        protected: virtual bool FirstIsToTheRightOfSecond(TElement first, TElement second) = 0;
    };
}
