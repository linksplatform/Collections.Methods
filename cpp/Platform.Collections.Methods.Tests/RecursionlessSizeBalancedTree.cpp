namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A plain recursionless size balanced tree that stores its N nodes in an array and does nothing but what the tree needs. TSelf is the most derived tree, which the library calls back: RecursionlessSizeBalancedTree for the benchmarks, InspectableTree for the tests.</para>
    /// <para>Простое нерекурсивное дерево, сбалансированное по размеру, которое хранит свои N узлов в массиве и делает только то, что нужно дереву. TSelf — самое производное дерево, которое вызывает библиотека: RecursionlessSizeBalancedTree для бенчмарков, InspectableTree для тестов.</para>
    /// </summary>
    template <typename TSelf, std::size_t N, typename TElement> class RecursionlessSizeBalancedTreeBase : public Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods<TSelf, TElement>
    {
        protected: using base = Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods<TSelf, TElement>;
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
    /// <para>The plain recursionless size balanced tree of N nodes, which the benchmarks measure.</para>
    /// <para>Простое нерекурсивное дерево, сбалансированное по размеру из N узлов, которое измеряют бенчмарки.</para>
    /// </summary>
    template <std::size_t N, typename TElement> class RecursionlessSizeBalancedTree : public RecursionlessSizeBalancedTreeBase<RecursionlessSizeBalancedTree<N, TElement>, N, TElement>
    {
    };
}
