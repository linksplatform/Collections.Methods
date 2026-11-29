namespace Platform::Collections::Methods::Tests
{
    template <std::size_t N, typename ...> class RecursionlessSizeBalancedTree;
    template <std::size_t N, typename TElement> class RecursionlessSizeBalancedTree<N, TElement> : public Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods<RecursionlessSizeBalancedTree<N, TElement>, TElement>
    {
        using base = Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods<RecursionlessSizeBalancedTree<N, TElement>, TElement>;
        friend base;
        friend base::base;

        struct TreeElement
        {
            public: TElement Size = 0;
            public: TElement Left = 0;
            public: TElement Right = 0;
        };

        private: TreeElement _elements[N] = { {0} };
        private: TElement _allocated = 0;

        public: TElement Root = 0;

        public: TElement Count() { return this->GetSizeOrZero(Root); }

        public: TElement LeftOf(TElement node) { return this->GetLeftOrDefault(node); }

        public: TElement RightOf(TElement node) { return this->GetRightOrDefault(node); }

        public: TElement SizeOf(TElement node) { return this->GetSizeOrZero(node); }

        /// <summary>
        /// <para>The number of rotations and of size reads, and the log of the rotations when LogRotations is set.</para>
        /// <para>Число поворотов и чтений размера, а также журнал поворотов, если установлен LogRotations.</para>
        /// </summary>
        public: std::int64_t Rotations = 0;

        public: std::int64_t SizeReads = 0;

        public: bool LogRotations = false;

        public: std::vector<std::string> RotationLog;

        public: TElement NextOf(TElement node) { return this->GetNext(node); }

        public: TElement PreviousOf(TElement node) { return this->GetPrevious(node); }

        public: TElement LeftestOf(TElement node) { return this->GetLeftest(node); }

        public: TElement RightestOf(TElement node) { return this->GetRightest(node); }

        /// <summary>
        /// <para>Nodes are compared by node >> KeyShift, so that tests can give several nodes the same key.</para>
        /// <para>Узлы сравниваются по node >> KeyShift, чтобы тесты могли дать нескольким узлам один ключ.</para>
        /// </summary>
        public: int KeyShift = 0;

        public: TElement Rebuild(TElement root)
        {
            this->RebuildComplete(&root);
            return root;
        }

        public: using base::LeftRotate;

        public: using base::RightRotate;

        public: TElement LeftRotate(TElement root)
        {
            this->CountRotation("L", root);
            return base::LeftRotate(root);
        }

        public: TElement RightRotate(TElement root)
        {
            this->CountRotation("R", root);
            return base::RightRotate(root);
        }

        private: void CountRotation(const char* direction, TElement root)
        {
            Rotations++;
            if (LogRotations)
            {
                RotationLog.push_back(direction + std::to_string(root));
            }
        }

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that other code could have built.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, которые мог построить другой код.</para>
        /// </summary>
        public: void SetNode(TElement node, TElement left, TElement right, TElement size)
        {
            this->SetLeft(node, left);
            this->SetRight(node, right);
            this->SetSize(node, size);
        }

        public: RecursionlessSizeBalancedTree() { _allocated = 1; }

        public: TElement Allocate()
        {
            auto newNode = _allocated;
            if (this->IsEmpty(newNode))
            {
                _allocated = _allocated + 1;
                return newNode;
            }
            else
            {
                throw std::runtime_error("Allocated tree element is not empty.");
            }
        }

        public: void Free(TElement node)
        {
            while (_allocated != 1 && this->IsEmpty(node))
            {
                auto lastNode = _allocated - 1;
                if (lastNode == node)
                {
                    _allocated = lastNode;
                    node = node - 1;
                }
                else
                {
                    return;
                }
            }
        }

        public: bool IsEmpty(TElement node) { return iszero(this->GetElement(node), sizeof(TreeElement)); }

        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return (first >> KeyShift) < (second >> KeyShift); }

        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return (first >> KeyShift) > (second >> KeyShift); }

        protected: TElement* GetLeftReference(TElement node) { return &GetElement(node)->Left; }

        protected: TElement GetLeft(TElement node) { return this->GetElement(node)->Left; }

        protected: TElement* GetRightReference(TElement node) { return &GetElement(node)->Right; }

        protected: TElement GetRight(TElement node) { return this->GetElement(node)->Right; }

        protected: TElement GetSize(TElement node)
        {
            SizeReads++;
            return this->GetElement(node)->Size;
        }

        protected: void SetLeft(TElement node, TElement left) { this->GetElement(node)->Left = left; }

        protected: void SetRight(TElement node, TElement right) { this->GetElement(node)->Right = right; }

        protected: void SetSize(TElement node, TElement size) { this->GetElement(node)->Size = size; }

        private: TreeElement* GetElement(TElement node) { return &_elements[node]; }
    };
}
