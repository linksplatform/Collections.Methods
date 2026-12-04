namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A plain recursive size balanced tree that stores its N nodes in an array and does nothing but what the tree needs. TSelf is the most derived tree, which the library calls back: SizeBalancedTree for the benchmarks, InspectableTree for the tests. TMethods is the static SizeBalancedTreeMethods&lt;TSelf, TElement&gt; by default; with DynamicSizeBalancedTreeMethods&lt;TElement&gt; the accessors below override its pure virtual ones, so the same storage is reached by virtual calls.</para>
    /// <para>Простое рекурсивное дерево, сбалансированное по размеру, которое хранит свои N узлов в массиве и делает только то, что нужно дереву. TSelf — самое производное дерево, которое вызывает библиотека: SizeBalancedTree для бенчмарков, InspectableTree для тестов. TMethods по умолчанию — статический SizeBalancedTreeMethods&lt;TSelf, TElement&gt;; с DynamicSizeBalancedTreeMethods&lt;TElement&gt; методы доступа ниже переопределяют его чисто виртуальные методы, поэтому к тому же хранилищу обращаются виртуальные вызовы.</para>
    /// </summary>
    template <typename TSelf, std::size_t N, typename TElement, typename TMethods = Platform::Collections::Methods::Trees::SizeBalancedTreeMethods<TSelf, TElement>> class SizeBalancedTreeBase : public TMethods
    {
        protected: using base = TMethods;
        friend base;
        friend typename base::base;

        struct TreeElement
        {
            public: TElement Size = 0;
            public: TElement Left = 0;
            public: TElement Right = 0;
        };

        private: TreeElement _elements[N] = { {0} };
        private: TElement _allocated = 1;

        public: TElement Root = 0;

        public: TElement Count() { return this->GetSizeOrZero(Root); }

        public: TElement Allocate()
        {
            auto newNode = _allocated;
            if (!this->IsEmpty(newNode))
            {
                throw std::runtime_error("Allocated tree element is not empty.");
            }
            _allocated = _allocated + 1;
            return newNode;
        }

        public: void Free(TElement node)
        {
            while (_allocated != 1 && this->IsEmpty(node) && _allocated - 1 == node)
            {
                _allocated = node;
                node = node - 1;
            }
        }

        public: bool IsEmpty(TElement node) { return iszero(this->GetElement(node), sizeof(TreeElement)); }

        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return first < second; }

        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return first > second; }

        protected: TElement* GetLeftReference(TElement node) { return &GetElement(node)->Left; }

        protected: TElement GetLeft(TElement node) { return this->GetElement(node)->Left; }

        protected: TElement* GetRightReference(TElement node) { return &GetElement(node)->Right; }

        protected: TElement GetRight(TElement node) { return this->GetElement(node)->Right; }

        protected: TElement GetSize(TElement node) { return this->GetElement(node)->Size; }

        protected: void SetLeft(TElement node, TElement left) { this->GetElement(node)->Left = left; }

        protected: void SetRight(TElement node, TElement right) { this->GetElement(node)->Right = right; }

        protected: void SetSize(TElement node, TElement size) { this->GetElement(node)->Size = size; }

        private: TreeElement* GetElement(TElement node) { return &_elements[node]; }
    };

    /// <summary>
    /// <para>The plain recursive size balanced tree of N nodes, which the benchmarks measure.</para>
    /// <para>Простое рекурсивное дерево, сбалансированное по размеру из N узлов, которое измеряют бенчмарки.</para>
    /// </summary>
    template <std::size_t N, typename TElement> class SizeBalancedTree : public SizeBalancedTreeBase<SizeBalancedTree<N, TElement>, N, TElement>
    {
    };

    /// <summary>
    /// <para>The same tree with dynamic polymorphism: the algorithm reaches the same storage through virtual calls of DynamicSizeBalancedTreeMethods.</para>
    /// <para>То же дерево с динамическим полиморфизмом: алгоритм обращается к тому же хранилищу через виртуальные вызовы DynamicSizeBalancedTreeMethods.</para>
    /// </summary>
    template <std::size_t N, typename TElement> class DynamicSizeBalancedTree : public SizeBalancedTreeBase<DynamicSizeBalancedTree<N, TElement>, N, TElement, Platform::Collections::Methods::Trees::DynamicSizeBalancedTreeMethods<TElement>>
    {
    };
}
