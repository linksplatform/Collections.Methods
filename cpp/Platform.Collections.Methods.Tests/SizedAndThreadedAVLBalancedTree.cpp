namespace Platform::Collections::Methods::Tests
{
    template <std::size_t N, typename ...> class SizedAndThreadedAVLBalancedTree;
    template <std::size_t N, typename TElement> class SizedAndThreadedAVLBalancedTree<N, TElement> : public Platform::Collections::Methods::Trees::SizedAndThreadedAVLBalancedTreeMethods<SizedAndThreadedAVLBalancedTree<N, TElement>, TElement>
    {
        using base = Platform::Collections::Methods::Trees::SizedAndThreadedAVLBalancedTreeMethods<SizedAndThreadedAVLBalancedTree<N, TElement>, TElement>;
        friend base;
        friend base::base;

        struct TreeElement
        {
            public: TElement Size = 0;
            public: TElement Left = 0;
            public: TElement Right = 0;
            public: std::int8_t Balance = 0;
            public: bool LeftIsChild = 0;
            public: bool RightIsChild = 0;
        };

        private: TreeElement _elements[N] = { {0} };
        private: TElement _allocated = 0;

        public: TElement Root = 0;

        public: TElement Count() { return this->GetSizeOrZero(Root); }

        public: TElement LeftOf(TElement node) { return node != 0 && this->GetLeftIsChild(node) ? this->GetLeft(node) : 0; }

        public: TElement RightOf(TElement node) { return node != 0 && this->GetRightIsChild(node) ? this->GetRight(node) : 0; }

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

        public: std::int8_t BalanceOf(TElement node) { return this->GetBalance(node); }

        public: bool LeftIsChildOf(TElement node) { return this->GetLeftIsChild(node); }

        public: bool RightIsChildOf(TElement node) { return this->GetRightIsChild(node); }

        public: TElement LeftLinkOf(TElement node) { return this->GetLeft(node); }

        public: TElement RightLinkOf(TElement node) { return this->GetRight(node); }

        public: TElement RotateLeftWithBalance(TElement node)
        {
            this->CountRotation("L", node);
            return this->LeftRotateWithBalance(node);
        }

        public: TElement RotateRightWithBalance(TElement node)
        {
            this->CountRotation("R", node);
            return this->RightRotateWithBalance(node);
        }

        private: void CountRotation(const char* direction, TElement root)
        {
            Rotations++;
            if (LogRotations)
            {
                RotationLog.push_back(direction + std::to_string(root));
            }
        }

        public: SizedAndThreadedAVLBalancedTree() { _allocated = 1; }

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

        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return first < second; }

        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return first > second; }

        protected: std::int8_t GetBalance(TElement node) { return this->GetElement(node)->Balance; }

        protected: bool GetLeftIsChild(TElement node) { return this->GetElement(node)->LeftIsChild; }

        protected: TElement* GetLeftReference(TElement node) { return &GetElement(node)->Left; }

        protected: TElement GetLeft(TElement node) { return this->GetElement(node)->Left; }

        protected: bool GetRightIsChild(TElement node) { return this->GetElement(node)->RightIsChild; }

        protected: TElement* GetRightReference(TElement node) { return &GetElement(node)->Right; }

        protected: TElement GetRight(TElement node) { return this->GetElement(node)->Right; }

        protected: TElement GetSize(TElement node)
        {
            SizeReads++;
            return this->GetElement(node)->Size;
        }

        protected: void SetBalance(TElement node, std::int8_t value) { this->GetElement(node)->Balance = value; }

        protected: void SetLeft(TElement node, TElement left) { this->GetElement(node)->Left = left; }

        protected: void SetLeftIsChild(TElement node, bool value) { this->GetElement(node)->LeftIsChild = value; }

        protected: void SetRight(TElement node, TElement right) { this->GetElement(node)->Right = right; }

        protected: void SetRightIsChild(TElement node, bool value) { this->GetElement(node)->RightIsChild = value; }

        protected: void SetSize(TElement node, TElement size) { this->GetElement(node)->Size = size; }

        private: TreeElement* GetElement(TElement node) { return &_elements[node]; }
    };
}
