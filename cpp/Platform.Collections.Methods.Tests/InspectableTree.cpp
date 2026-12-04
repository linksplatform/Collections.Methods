namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A test tree that the tests can inspect: it inherits the plain tree TTree, counts rotations and size reads, compares nodes by node >> KeyShift and exposes the protected helpers. Only this inheritor pays for the inspection; the plain trees do not.</para>
    /// <para>Тестовое дерево, которое тесты могут исследовать: оно наследует простое дерево TTree, считает повороты и чтения размеров, сравнивает узлы по node >> KeyShift и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; простые деревья не платят.</para>
    /// </summary>
    /// <remarks>
    /// <para>CRTP resolves the library calls at compile time, so shadowing GetSize, LeftRotate and RightRotate here counts every call the library makes without any virtual function.</para>
    /// <para>CRTP разрешает вызовы библиотеки во время компиляции, поэтому скрытие GetSize, LeftRotate и RightRotate здесь учитывает каждый вызов библиотеки без виртуальных функций.</para>
    /// </remarks>
    template <template <typename, std::size_t, typename> typename TTree, std::size_t N, typename TElement> class InspectableTree : public TTree<InspectableTree<TTree, N, TElement>, N, TElement>
    {
        using base = TTree<InspectableTree<TTree, N, TElement>, N, TElement>;
        using methods = typename base::base;
        friend methods;
        friend typename methods::base;

        /// <summary>
        /// <para>The number of rotations and of size reads, and the log of the rotations when LogRotations is set.</para>
        /// <para>Число поворотов и чтений размера, а также журнал поворотов, если установлен LogRotations.</para>
        /// </summary>
        public: std::int64_t Rotations = 0;

        public: std::int64_t SizeReads = 0;

        public: bool LogRotations = false;

        public: std::vector<std::string> RotationLog;

        /// <summary>
        /// <para>Nodes are compared by node >> KeyShift, so that tests can give several nodes the same key.</para>
        /// <para>Узлы сравниваются по node >> KeyShift, чтобы тесты могли дать нескольким узлам один ключ.</para>
        /// </summary>
        public: int KeyShift = 0;

        public: TElement LeftOf(TElement node) { return node == 0 ? 0 : this->GetLeftOrDefault(node); }

        public: TElement RightOf(TElement node) { return node == 0 ? 0 : this->GetRightOrDefault(node); }

        public: TElement SizeOf(TElement node) { return this->GetSizeOrZero(node); }

        public: TElement NextOf(TElement node) { return this->GetNext(node); }

        public: TElement PreviousOf(TElement node) { return this->GetPrevious(node); }

        public: TElement LeftestOf(TElement node) { return this->GetLeftest(node); }

        public: TElement RightestOf(TElement node) { return this->GetRightest(node); }

        public: std::int8_t BalanceOf(TElement node) { return this->GetBalance(node); }

        public: bool LeftIsChildOf(TElement node) { return this->GetLeftIsChild(node); }

        public: bool RightIsChildOf(TElement node) { return this->GetRightIsChild(node); }

        /// <summary>
        /// <para>The links of an AVL node: a child or, when there is no child on that side, the thread to the neighbouring node.</para>
        /// <para>Ссылки узла АВЛ-дерева: потомок или, если на этой стороне потомка нет, нить к соседнему узлу.</para>
        /// </summary>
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

        /// <summary>
        /// <para>Writes an AVL node directly, so that tests can build trees that break the rules of the AVL tree.</para>
        /// <para>Записывает узел АВЛ-дерева напрямую, чтобы тесты могли строить деревья, нарушающие правила АВЛ-дерева.</para>
        /// </summary>
        public: void SetNode(TElement node, TElement left, bool leftIsChild, TElement right, bool rightIsChild, TElement size, std::int8_t balance)
        {
            this->SetLeft(node, left);
            this->SetLeftIsChild(node, leftIsChild);
            this->SetRight(node, right);
            this->SetRightIsChild(node, rightIsChild);
            this->SetSize(node, size);
            this->SetBalance(node, balance);
        }

        public: void SetLeftLinkOf(TElement node, TElement left) { this->SetLeft(node, left); }

        public: void SetRightLinkOf(TElement node, TElement right) { this->SetRight(node, right); }

        public: void SetBalanceOf(TElement node, std::int8_t balance) { this->SetBalance(node, balance); }

        public: void SetSizeOf(TElement node, TElement size) { this->SetSize(node, size); }

        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return (first >> KeyShift) < (second >> KeyShift); }

        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return (first >> KeyShift) > (second >> KeyShift); }

        protected: TElement GetSize(TElement node)
        {
            SizeReads++;
            return base::GetSize(node);
        }

        private: void CountRotation(const char* direction, TElement root)
        {
            Rotations++;
            if (LogRotations)
            {
                RotationLog.push_back(direction + std::to_string(root));
            }
        }
    };

    template <std::size_t N, typename TElement> using InspectableSizeBalancedTree = InspectableTree<SizeBalancedTreeBase, N, TElement>;

    template <std::size_t N, typename TElement> using InspectableRecursionlessSizeBalancedTree = InspectableTree<RecursionlessSizeBalancedTreeBase, N, TElement>;

    template <std::size_t N, typename TElement> using InspectableSizedAndThreadedAVLBalancedTree = InspectableTree<SizedAndThreadedAVLBalancedTreeBase, N, TElement>;
}
