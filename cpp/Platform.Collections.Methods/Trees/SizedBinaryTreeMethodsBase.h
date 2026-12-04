namespace Platform::Collections::Methods::Trees
{
    template <typename TSelf, typename ...> class SizedBinaryTreeMethodsBase;
    template <typename TSelf, typename TElement> class SizedBinaryTreeMethodsBase<TSelf, TElement> : public GenericCollectionMethodsBase<TSelf, TElement>
    {
        protected: TElement GetLeftOrDefault(TElement node) { return node == 0 ? 0 : this->object().GetLeft(node); }

        protected: TElement GetRightOrDefault(TElement node) { return node == 0 ? 0 : this->object().GetRight(node); }

        protected: void IncrementSize(TElement node) { this->object().SetSize(node, this->object().GetSize(node) + 1); }

        protected: void DecrementSize(TElement node) { this->object().SetSize(node, this->object().GetSize(node) - 1); }

        protected: TElement GetLeftSize(TElement node) { return this->object().GetSizeOrZero(this->object().GetLeftOrDefault(node)); }

        protected: TElement GetRightSize(TElement node) { return this->object().GetSizeOrZero(this->object().GetRightOrDefault(node)); }

        protected: TElement GetSizeOrZero(TElement node) { return node == 0 ? 0 : this->object().GetSize(node); }

        protected: void FixSize(TElement node) { this->object().SetSize(node, (this->object().GetLeftSize(node) + this->object().GetRightSize(node)) + 1); }

        protected: void LeftRotate(TElement* root) { *root = this->object().LeftRotate(*root); }

        protected: TElement LeftRotate(TElement root)
        {
            auto right = this->object().GetRight(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (right == 0)
            {
                throw std::runtime_error("Right is null.");
            }
#endif
            this->object().SetRight(root, this->object().GetLeft(right));
            this->object().SetLeft(right, root);
            this->object().SetSize(right, this->object().GetSize(root));
            this->object().FixSize(root);
            return right;
        }

        protected: void RightRotate(TElement* root) { *root = this->object().RightRotate(*root); }

        protected: TElement RightRotate(TElement root)
        {
            auto left = this->object().GetLeft(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (left == 0)
            {
                throw std::runtime_error("Left is null.");
            }
#endif
            this->object().SetLeft(root, this->object().GetRight(left));
            this->object().SetRight(left, root);
            this->object().SetSize(left, this->object().GetSize(root));
            this->object().FixSize(root);
            return left;
        }

        /// <summary>
        /// <para>Returns the largest height that a size balanced tree with the given number of nodes can have.</para>
        /// <para>Возвращает наибольшую высоту, которую может иметь дерево, сбалансированное по размеру, с заданным числом узлов.</para>
        /// </summary>
        /// <remarks>
        /// <para>The bound was proved for the AVL tree by Georgy Adelson-Velsky and Evgenii Landis, "An algorithm for the organization of information" (1962), https://en.wikipedia.org/wiki/AVL_tree, and for the size balanced tree by Chen Qifeng in section 6.1 of "Size Balanced Tree" (2006).</para>
        /// <para>The smallest size balanced tree of height h has m(h) = m(h - 1) + m(h - 2) + 1 nodes, the same bound as for AVL trees, so the height never exceeds about 1.44 * log2(n).</para>
        /// <para>Наименьшее дерево, сбалансированное по размеру, высоты h содержит m(h) = m(h - 1) + m(h - 2) + 1 узлов, как и AVL-дерево, поэтому высота не превышает примерно 1.44 * log2(n).</para>
        /// </remarks>
        public: static int GetMaximumBalancedHeight(TElement size)
        {
            auto count = static_cast<std::uint64_t>(size);
            auto height = 0;
            std::uint64_t previous = 0;
            std::uint64_t current = 1;
            while (current <= count)
            {
                height++;
                if (current > UINT64_MAX - previous - 1)
                {
                    break;
                }
                auto next = current + previous + 1;
                previous = current;
                current = next;
            }
            return height;
        }

        /// <summary>
        /// <para>Rebuilds the tree into a complete tree in linear time with the Day-Stout-Warren algorithm, using only rotations.</para>
        /// <para>Перестраивает дерево в полное за линейное время алгоритмом Day-Stout-Warren, используя только повороты.</para>
        /// </summary>
        /// <remarks>
        /// <para>The algorithm was published by Quentin F. Stout and Bette L. Warren, "Tree rebalancing in optimal time and space", Communications of the ACM 29(9), 902–908 (1986), https://doi.org/10.1145/6592.6599, based on the work of A. Colin Day, "Balancing a binary tree", The Computer Journal 19(4), 360–361 (1976), https://doi.org/10.1093/comjnl/19.4.360.</para>
        /// <para>The last level is filled from the left, so the result is also a size balanced tree. Not for threaded trees.</para>
        /// <para>Последний уровень заполняется слева, поэтому результат также является деревом, сбалансированным по размеру. Не для прошитых деревьев.</para>
        /// </remarks>
        protected: void RebuildComplete(TElement* root)
        {
            if (*root == 0)
            {
                return;
            }
            // Turn the tree into a vine: a path of right children in key order.
            auto* position = root;
            while (*position != 0)
            {
                if (this->object().GetLeft(*position) != 0)
                {
                    this->object().RightRotate(position);
                }
                else
                {
                    position = this->object().GetRightReference(*position);
                }
            }
            // Fold the vine: first the nodes of the incomplete last level, then halve the rest until one node is left.
            auto size = static_cast<std::uint64_t>(this->object().GetSize(*root));
            auto lastLevel = size + 1 - std::bit_floor(size + 1);
            this->Fold(root, lastLevel);
            auto vine = size - lastLevel;
            while (vine > 1)
            {
                vine /= 2;
                this->Fold(root, vine);
            }
        }

        private: void Fold(TElement* root, std::uint64_t rotations)
        {
            auto* position = root;
            for (std::uint64_t i = 0; i < rotations; i++)
            {
                this->object().LeftRotate(position);
                position = this->object().GetRightReference(*position);
            }
        }

        protected: TElement GetRightest(TElement current)
        {
            auto currentRight = this->object().GetRight(current);
            while (currentRight != 0)
            {
                current = currentRight;
                currentRight = this->object().GetRight(current);
            }
            return current;
        }

        protected: TElement GetLeftest(TElement current)
        {
            auto currentLeft = this->object().GetLeft(current);
            while (currentLeft != 0)
            {
                current = currentLeft;
                currentLeft = this->object().GetLeft(current);
            }
            return current;
        }

        protected: TElement GetNext(TElement node) { return this->object().GetLeftest(this->object().GetRight(node)); }

        protected: TElement GetPrevious(TElement node) { return this->object().GetRightest(this->object().GetLeft(node)); }

        public: bool Contains(TElement node, TElement root)
        {
            while (root != 0)
            {
                if (this->object().FirstIsToTheLeftOfSecond(node, root))
                {
                    root = this->object().GetLeft(root);
                }
                else if (this->object().FirstIsToTheRightOfSecond(node, root))
                {
                    root = this->object().GetRight(root);
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        protected: void ClearNode(TElement node)
        {
            this->object().SetLeft(node, 0);
            this->object().SetRight(node, 0);
            this->object().SetSize(node, 0);
        }

        public: void Attach(TElement* root, TElement node)
        {
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            this->object().ValidateSizes(*root);
            auto sizeBefore = this->object().GetSizeOrZero(*root);
#endif
            if (*root == 0)
            {
                this->object().SetSize(node, 1);
                *root = node;
            }
            else
            {
                this->object().AttachCore(root, node);
            }
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            this->object().ValidateTree(*root);
            auto sizeAfter = this->object().GetSize(*root);
            if ((sizeBefore + 1) != sizeAfter)
            {
                throw std::runtime_error("Tree was broken after attach.");
            }
#endif
        }

        public: void Detach(TElement* root, TElement node)
        {
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            this->object().ValidateSizes(*root);
            // DetachCore reports a missing node (also in an empty tree) with the
            // same exception as without validation.
            auto sizeBefore = this->object().GetSizeOrZero(*root);
#endif
            this->object().DetachCore(root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            this->object().ValidateTree(*root);
            auto sizeAfter = this->object().GetSizeOrZero(*root);
            if ((sizeBefore - 1) != sizeAfter)
            {
                throw std::runtime_error("Tree was broken after detach.");
            }
#endif
        }

        /// <summary>
        /// <para>Recalculates the sizes of all nodes of the subtree from the sizes of their children.</para>
        /// <para>Пересчитывает размеры всех узлов поддерева по размерам их потомков.</para>
        /// </summary>
        public: void FixSizes(TElement node)
        {
            if (node == 0)
            {
                return;
            }
            this->object().FixSizes(this->object().GetLeftOrDefault(node));
            this->object().FixSizes(this->object().GetRightOrDefault(node));
            this->object().FixSize(node);
        }

        /// <summary>
        /// <para>Throws an exception if the size of any node of the subtree is not the sum of the sizes of its children plus one.</para>
        /// <para>Выбрасывает исключение, если размер любого узла поддерева не равен сумме размеров его потомков плюс один.</para>
        /// </summary>
        public: void ValidateSizes(TElement node)
        {
            if (node == 0)
            {
                return;
            }
            this->object().ValidateSize(node);
            this->object().ValidateSizes(this->object().GetLeftOrDefault(node));
            this->object().ValidateSizes(this->object().GetRightOrDefault(node));
        }

        /// <summary>
        /// <para>Throws an exception if the size of the node is not the sum of the sizes of its children plus one.</para>
        /// <para>Выбрасывает исключение, если размер узла не равен сумме размеров его потомков плюс один.</para>
        /// </summary>
        public: void ValidateSize(TElement node)
        {
            auto size = this->object().GetSize(node);
            auto expectedSize = this->object().GetLeftSize(node) + this->object().GetRightSize(node) + 1;
            if (size != expectedSize)
            {
                throw std::runtime_error(std::string("Size of ").append(std::to_string(node)).append(" is not valid. Expected size: ").append(std::to_string(expectedSize)).append(", actual size: ").append(std::to_string(size)).append("."));
            }
        }

        /// <summary>
        /// <para>Validates the whole tree: the size of every node and the order of the nodes. Trees with more rules (the size balanced tree, the AVL tree) also validate those rules.</para>
        /// <para>Проверяет всё дерево: размер каждого узла и порядок узлов. Деревья с дополнительными правилами (дерево, сбалансированное по размеру, АВЛ-дерево) проверяют и эти правила.</para>
        /// </summary>
        public: void ValidateTree(TElement root)
        {
            // Valid sizes also guarantee that the walk below ends: no node is reached twice.
            this->object().ValidateSizes(root);
            TElement previous = 0;
            this->ValidateOrder(root, previous);
        }

        private: void ValidateOrder(TElement node, TElement& previous)
        {
            if (node == 0)
            {
                return;
            }
            this->ValidateOrder(this->object().GetLeftOrDefault(node), previous);
            // Equal keys are allowed: a tree may keep several nodes with the same key.
            if (previous != 0 && this->object().FirstIsToTheRightOfSecond(previous, node))
            {
                throw std::runtime_error(std::string("Nodes ").append(std::to_string(previous)).append(" and ").append(std::to_string(node)).append(" are not in order."));
            }
            previous = node;
            this->ValidateOrder(this->object().GetRightOrDefault(node), previous);
        }

        /// <summary>
        /// <para>Validates the size balanced tree properties (Chen Qifeng, "Size Balanced Tree", 2006): each subtree is at least as large as both subtrees of its sibling.</para>
        /// <para>Проверяет свойства дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006): каждое поддерево не меньше обоих поддеревьев своего соседа.</para>
        /// </summary>
        protected: void ValidateSizeBalance(TElement node)
        {
            if (node == 0)
            {
                return;
            }
            auto left = this->object().GetLeftOrDefault(node);
            auto right = this->object().GetRightOrDefault(node);
            auto leftSize = this->object().GetSizeOrZero(left);
            auto rightSize = this->object().GetSizeOrZero(right);
            if (leftSize < this->GetLargestChildSize(right) || rightSize < this->GetLargestChildSize(left))
            {
                throw std::runtime_error(std::string("Node ").append(std::to_string(node)).append(" is not size balanced."));
            }
            this->ValidateSizeBalance(left);
            this->ValidateSizeBalance(right);
        }

        private: TElement GetLargestChildSize(TElement node)
        {
            if (node == 0)
            {
                return 0;
            }
            auto leftSize = this->object().GetLeftSize(node);
            auto rightSize = this->object().GetRightSize(node);
            return leftSize > rightSize ? leftSize : rightSize;
        }
    };
}
