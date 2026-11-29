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
            Debug.WriteLine("--BeforeAttach--");
            Debug.WriteLine(this->object().PrintNodes(*root));
            Debug.WriteLine("----------------");
            auto sizeBefore = this->object().GetSize(*root);
#endif
            if (*root == 0)
            {
                this->object().SetSize(node, 1);
                *root = node;
                return;
            }
            this->object().AttachCore(root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterAttach--");
            Debug.WriteLine(this->object().PrintNodes(*root));
            Debug.WriteLine("----------------");
            this->object().ValidateSizes(*root);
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
            Debug.WriteLine("--BeforeDetach--");
            Debug.WriteLine(this->object().PrintNodes(*root));
            Debug.WriteLine("----------------");
            auto sizeBefore = this->object().GetSize(*root);
            if (*root == 0)
            {
                throw std::runtime_error(std::string("Элемент с ").append(Platform::Converters::To<std::string>(node)).append(" не содержится в дереве."));
            }
#endif
            this->object().DetachCore(root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterDetach--");
            Debug.WriteLine(this->object().PrintNodes(*root));
            Debug.WriteLine("----------------");
            this->object().ValidateSizes(*root);
            auto sizeAfter = this->object().GetSize(*root);
            if ((sizeBefore - 1) != sizeAfter)
            {
                throw std::runtime_error("Tree was broken after detach.");
            }
#endif
        }
    };
}
