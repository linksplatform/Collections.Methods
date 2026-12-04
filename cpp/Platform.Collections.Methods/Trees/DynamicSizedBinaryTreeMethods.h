namespace Platform::Collections::Methods::Trees
{
    /// <summary>
    /// <para>Dynamic polymorphism for a size balanced tree: TMethods (SizeBalancedTreeMethods or RecursionlessSizeBalancedTreeMethods) is instantiated with this class as TSelf, so every call of the algorithm to the storage of the nodes is a virtual call of one of the pure virtual accessors below.</para>
    /// <para>Динамический полиморфизм для дерева, сбалансированного по размеру: TMethods (SizeBalancedTreeMethods или RecursionlessSizeBalancedTreeMethods) инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища узлов — виртуальный вызов одного из чисто виртуальных методов доступа ниже.</para>
    /// </summary>
    /// <remarks>
    /// <para>The algorithm is the same code as with static polymorphism (CRTP), where TSelf is the most derived class and every accessor call is resolved and usually inlined at compile time. Choose this class when the storage is chosen at run time or has to be used through a pointer to a base class; it costs an indirect call for every access of a node and a virtual table pointer per tree.</para>
    /// <para>Алгоритм — тот же код, что и при статическом полиморфизме (CRTP), где TSelf — самый производный класс, и каждый вызов метода доступа разрешается и обычно встраивается во время компиляции. Выбирайте этот класс, если хранилище выбирается во время выполнения или должно использоваться через указатель на базовый класс; он стоит косвенного вызова при каждом обращении к узлу и указателя на таблицу виртуальных методов в каждом дереве.</para>
    /// </remarks>
    template <template <typename ...> class TMethods, typename TElement> class DynamicSizedBinaryTreeMethods : public TMethods<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>
    {
        public: using base = TMethods<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>;
        friend base;
        friend SizedBinaryTreeMethodsBase<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>;

        public: virtual ~DynamicSizedBinaryTreeMethods() = default;

        protected: virtual TElement* GetLeftReference(TElement node) = 0;

        protected: virtual TElement* GetRightReference(TElement node) = 0;

        protected: virtual TElement GetLeft(TElement node) = 0;

        protected: virtual TElement GetRight(TElement node) = 0;

        protected: virtual TElement GetSize(TElement node) = 0;

        protected: virtual void SetLeft(TElement node, TElement left) = 0;

        protected: virtual void SetRight(TElement node, TElement right) = 0;

        protected: virtual void SetSize(TElement node, TElement size) = 0;

        protected: virtual bool FirstIsToTheLeftOfSecond(TElement first, TElement second) = 0;

        protected: virtual bool FirstIsToTheRightOfSecond(TElement first, TElement second) = 0;
    };

    /// <summary>
    /// <para>The recursive size balanced tree with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Рекурсивное дерево, сбалансированное по размеру, с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicSizeBalancedTreeMethods = DynamicSizedBinaryTreeMethods<SizeBalancedTreeMethods, TElement>;

    /// <summary>
    /// <para>The recursionless size balanced tree with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Нерекурсивное дерево, сбалансированное по размеру, с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    template <typename TElement> using DynamicRecursionlessSizeBalancedTreeMethods = DynamicSizedBinaryTreeMethods<RecursionlessSizeBalancedTreeMethods, TElement>;
}
