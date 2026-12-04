namespace Platform::Collections::Methods::Trees
{
    template <typename ...> class SizeBalancedTreeMethods;

    /// <summary>
    /// <para>Represents the size balanced tree methods (Chen Qifeng, "Size Balanced Tree", 2006).</para>
    /// <para>Представляет методы дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006).</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on: Chen Qifeng (陈启峰), "Size Balanced Tree", Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006, https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf. The size balanced tree properties, the rotations that keep the sizes, Maintain and its faster variant with the side that may be too heavy are from sections 1.2, 2 and 3 of the paper. The height bound is the one of the AVL tree by Georgy Adelson-Velsky and Evgenii Landis (1962), see GetMaximumBalancedHeight.</para>
    /// <para>Основано на: статье Чэнь Цифэна (陈启峰) «Size Balanced Tree» (29 декабря 2006): свойства, повороты, сохраняющие размеры, Maintain и его быстрый вариант взяты из разделов 1.2, 2 и 3 статьи.</para>
    /// </remarks>
    template <typename TSelf, typename TElement> class SizeBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
    {

      public:
        using base = SizedBinaryTreeMethodsBase<TSelf, TElement>;
        friend base;

        /// <summary>
        /// <para>Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.</para>
        /// <para>Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.</para>
        /// </summary>
        public: void ValidateTree(TElement root)
        {
            base::ValidateTree(root);
            this->ValidateSizeBalance(root);
        }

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
                throw std::runtime_error(std::string("The node ").append(std::to_string(node)).append(" is not in the tree."));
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

        // Maintain(t, false) in the paper: the left side of the subtree may have become too heavy.
        // The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.
        private: void LeftMaintain(TElement* root)
        {
            auto rootLeftNode = this->object().GetLeft(*root);
            if (rootLeftNode != 0)
            {
                auto rootRightNodeSize = this->object().GetSizeOrZero(this->object().GetRight(*root));
                auto rootLeftNodeLeftNode = this->object().GetLeft(rootLeftNode);
                if (rootLeftNodeLeftNode != 0 && this->object().GetSize(rootLeftNodeLeftNode) > rootRightNodeSize)
                {
                    this->object().RightRotate(root);
                }
                else
                {
                    auto rootLeftNodeRightNode = this->object().GetRight(rootLeftNode);
                    if (rootLeftNodeRightNode != 0 && this->object().GetSize(rootLeftNodeRightNode) > rootRightNodeSize)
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

        // Maintain(t, true) in the paper: the right side of the subtree may have become too heavy.
        // The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.
        private: void RightMaintain(TElement* root)
        {
            auto rootRightNode = this->object().GetRight(*root);
            if (rootRightNode != 0)
            {
                auto rootLeftNodeSize = this->object().GetSizeOrZero(this->object().GetLeft(*root));
                auto rootRightNodeRightNode = this->object().GetRight(rootRightNode);
                if (rootRightNodeRightNode != 0 && this->object().GetSize(rootRightNodeRightNode) > rootLeftNodeSize)
                {
                    this->object().LeftRotate(root);
                }
                else
                {
                    auto rootRightNodeLeftNode = this->object().GetLeft(rootRightNode);
                    if (rootRightNodeLeftNode != 0 && this->object().GetSize(rootRightNodeLeftNode) > rootLeftNodeSize)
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
    };
}
