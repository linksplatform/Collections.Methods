namespace Platform::Collections::Methods::Trees
{
    template <typename ...> class SizeBalancedTreeMethods;
    template <typename TSelf, typename TElement> class SizeBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
    {

      public:
        using base = SizedBinaryTreeMethodsBase<TSelf, TElement>;
        friend base;

        /// <remarks>
        /// <para>Chen's size balanced tree: every attach and detach restores the size balanced property with Maintain, so the height never exceeds GetMaximumBalancedHeight(size). If an operation passes more nodes than that bound, the tree was built by other code, so it is rebuilt once in linear time.</para>
        /// <para>Дерево Чена, сбалансированное по размеру: каждое присоединение и отсоединение восстанавливает свойство баланса через Maintain, поэтому высота никогда не превышает GetMaximumBalancedHeight(size). Если операция проходит больше узлов, чем эта граница, дерево было построено другим кодом и один раз перестраивается за линейное время.</para>
        /// </remarks>
        protected: void AttachCore(TElement* root, TElement node)
        {
            auto size = this->object().GetSizeOrZero(*root);
            if (this->AttachCounting(root, node) > base::GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                this->RebuildComplete(root);
            }
        }

        private: int AttachCounting(TElement* root, TElement node)
        {
            if (*root == 0)
            {
                this->object().SetSize(node, 1);
                *root = node;
                return 0;
            }
            this->object().IncrementSize(*root);
            int passed;
            if (this->object().FirstIsToTheLeftOfSecond(node, *root))
            {
                passed = this->AttachCounting(this->object().GetLeftReference(*root), node);
                this->LeftMaintain(root);
            }
            else
            {
                passed = this->AttachCounting(this->object().GetRightReference(*root), node);
                this->RightMaintain(root);
            }
            return passed + 1;
        }

        protected: void DetachCore(TElement* root, TElement node)
        {
            auto size = this->object().GetSizeOrZero(*root);
            if (this->DetachCounting(root, node) > base::GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                this->RebuildComplete(root);
            }
        }

        private: int DetachCounting(TElement* root, TElement node)
        {
            if (*root == 0)
            {
                throw std::runtime_error("The node is not in the tree.");
            }
            if (this->object().FirstIsToTheLeftOfSecond(node, *root))
            {
                auto passed = this->DetachCounting(this->object().GetLeftReference(*root), node);
                this->object().DecrementSize(*root);
                // The left subtree became smaller, so the right one may become too heavy.
                this->RightMaintain(root);
                return passed + 1;
            }
            if (this->object().FirstIsToTheRightOfSecond(node, *root))
            {
                auto passed = this->DetachCounting(this->object().GetRightReference(*root), node);
                this->object().DecrementSize(*root);
                // The right subtree became smaller, so the left one may become too heavy.
                this->LeftMaintain(root);
                return passed + 1;
            }
            if (*root != node)
            {
                throw std::runtime_error("Duplicate link found in the tree.");
            }
            auto left = this->object().GetLeft(node);
            auto right = this->object().GetRight(node);
            if (left != 0 && right != 0)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                TElement replacement;
                int passed;
                auto fromLeft = this->object().GetSize(left) > this->object().GetSize(right);
                if (fromLeft)
                {
                    replacement = this->object().GetRightest(left);
                    passed = this->DetachCounting(this->object().GetLeftReference(node), replacement);
                }
                else
                {
                    replacement = this->object().GetLeftest(right);
                    passed = this->DetachCounting(this->object().GetRightReference(node), replacement);
                }
                this->object().SetLeft(replacement, this->object().GetLeft(node));
                this->object().SetRight(replacement, this->object().GetRight(node));
                this->object().SetSize(replacement, this->object().GetSize(node) - 1);
                *root = replacement;
                this->object().ClearNode(node);
                if (fromLeft)
                {
                    this->RightMaintain(root);
                }
                else
                {
                    this->LeftMaintain(root);
                }
                return passed + 1;
            }
            *root = left != 0 ? left : right;
            this->object().ClearNode(node);
            return 1;
        }

        private: void LeftMaintain(TElement* root)
        {
            if (*root != 0)
            {
                auto rootLeftNode = this->object().GetLeft(*root);
                if (rootLeftNode != 0)
                {
                    auto rootRightNode = this->object().GetRight(*root);
                    auto rootRightNodeSize = this->object().GetSize(rootRightNode);
                    auto rootLeftNodeLeftNode = this->object().GetLeft(rootLeftNode);
                    if (rootLeftNodeLeftNode != 0 &&
                        (rootRightNode == 0 || this->object().GetSize(rootLeftNodeLeftNode) > rootRightNodeSize))
                    {
                        this->object().RightRotate(root);
                    }
                    else
                    {
                        auto rootLeftNodeRightNode = this->object().GetRight(rootLeftNode);
                        if (rootLeftNodeRightNode != 0 &&
                            (rootRightNode == 0 || this->object().GetSize(rootLeftNodeRightNode) > rootRightNodeSize))
                        {
                            this->object().LeftRotate(this->object().GetLeftReference(*root));
                            this->object().RightRotate(root);
                        }
                        else
                        {
                            return;
                        }
                    }
                    this->LeftMaintain(this->object().GetLeftReference(*root));
                    this->RightMaintain(this->object().GetRightReference(*root));
                    this->RightMaintain(root);
                    this->LeftMaintain(root);
                }
            }
        }

        private: void RightMaintain(TElement* root)
        {
            if (*root != 0)
            {
                auto rootRightNode = this->object().GetRight(*root);
                if (rootRightNode != 0)
                {
                    auto rootLeftNode = this->object().GetLeft(*root);
                    auto rootLeftNodeSize = this->object().GetSize(rootLeftNode);
                    auto rootRightNodeRightNode = this->object().GetRight(rootRightNode);
                    if (rootRightNodeRightNode != 0 &&
                        (rootLeftNode == 0 || this->object().GetSize(rootRightNodeRightNode) > rootLeftNodeSize))
                    {
                        this->object().LeftRotate(root);
                    }
                    else
                    {
                        auto rootRightNodeLeftNode = this->object().GetLeft(rootRightNode);
                        if (rootRightNodeLeftNode != 0 &&
                            (rootLeftNode == 0 || this->object().GetSize(rootRightNodeLeftNode) > rootLeftNodeSize))
                        {
                            this->object().RightRotate(this->object().GetRightReference(*root));
                            this->object().LeftRotate(root);
                        }
                        else
                        {
                            return;
                        }
                    }
                    this->LeftMaintain(this->object().GetLeftReference(*root));
                    this->RightMaintain(this->object().GetRightReference(*root));
                    this->RightMaintain(root);
                    this->LeftMaintain(root);
                }
            }
        }
    };
}
