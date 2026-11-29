namespace Platform::Collections::Methods::Trees
{
    template <typename TSelf, typename ...> class RecursionlessSizeBalancedTreeMethods;
    template <typename TSelf, typename TElement> class RecursionlessSizeBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
    {
    public:
        using base = SizedBinaryTreeMethodsBase<TSelf, TElement>;
        friend base;

        /// <summary>
        /// <para>A step of the path from the root: the parent (0 for the root position), the side of the child and the side that may become too heavy.</para>
        /// <para>Шаг пути от корня: родитель (0 для позиции корня), сторона потомка и сторона, которая может стать слишком тяжёлой.</para>
        /// </summary>
        private: struct Step
        {
            TElement Parent;
            bool IsLeft;
            bool LeftMayBeHeavy;
        };

        private: std::vector<Step> _path;
        private: std::vector<Step> _maintenance;

        /// <remarks>
        /// <para>The same algorithm as SizeBalancedTreeMethods, with explicit stacks instead of recursion, so both build trees of identical shape.</para>
        /// <para>Тот же алгоритм, что и в SizeBalancedTreeMethods, но с явными стеками вместо рекурсии, поэтому оба строят деревья одинаковой формы.</para>
        /// </remarks>
        protected: void AttachCore(TElement* root, TElement node)
        {
            auto size = this->object().GetSizeOrZero(*root);
            _path.clear();
            TElement parent = 0;
            auto isLeft = false;
            auto* current = root;
            while (*current != 0)
            {
                this->object().IncrementSize(*current);
                auto goLeft = this->object().FirstIsToTheLeftOfSecond(node, *current);
                // The subtree that grows may become too heavy.
                _path.push_back(Step{parent, isLeft, goLeft});
                parent = *current;
                isLeft = goLeft;
                current = goLeft ? this->object().GetLeftReference(*current) : this->object().GetRightReference(*current);
            }
            this->object().SetSize(node, 1);
            *current = node;
            auto passed = static_cast<int>(_path.size());
            this->MaintainPath(root, 0);
            this->RebuildIfDeeperThanBalanced(root, passed, size);
        }

        protected: void DetachCore(TElement* root, TElement node)
        {
            auto size = this->object().GetSizeOrZero(*root);
            _path.clear();
            TElement parent = 0;
            auto isLeft = false;
            while (true)
            {
                auto current = *this->Position(root, parent, isLeft);
                if (current == 0)
                {
                    throw std::runtime_error("The node is not in the tree.");
                }
                bool goLeft;
                if (this->object().FirstIsToTheLeftOfSecond(node, current))
                {
                    goLeft = true;
                }
                else if (this->object().FirstIsToTheRightOfSecond(node, current))
                {
                    goLeft = false;
                }
                else if (current != node)
                {
                    throw std::runtime_error("Duplicate link found in the tree.");
                }
                else
                {
                    break;
                }
                // The other subtree may become too heavy when this one shrinks.
                _path.push_back(Step{parent, isLeft, !goLeft});
                parent = current;
                isLeft = goLeft;
            }
            // Sizes are decremented only after the node is found, so a failed search leaves the tree intact.
            for (const auto& step : _path)
            {
                this->object().DecrementSize(*this->Position(root, step.Parent, step.IsLeft));
            }
            auto ancestors = _path.size();
            // The node itself and, if it has two children, its replacement.
            auto passed = static_cast<int>(ancestors) + 1;
            auto left = this->object().GetLeft(node);
            auto right = this->object().GetRight(node);
            if (left != 0 && right != 0)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                auto fromLeft = this->object().GetSize(left) > this->object().GetSize(right);
                auto replacementParent = node;
                auto replacementIsLeft = fromLeft;
                auto replacement = fromLeft ? left : right;
                while (true)
                {
                    auto next = fromLeft ? this->object().GetRight(replacement) : this->object().GetLeft(replacement);
                    if (next == 0)
                    {
                        break;
                    }
                    this->object().DecrementSize(replacement);
                    _path.push_back(Step{replacementParent, replacementIsLeft, fromLeft});
                    replacementParent = replacement;
                    replacementIsLeft = !fromLeft;
                    replacement = next;
                }
                passed = static_cast<int>(_path.size()) + 2;
                *this->Position(root, replacementParent, replacementIsLeft) = fromLeft ? this->object().GetLeft(replacement) : this->object().GetRight(replacement);
                this->MaintainPath(root, ancestors);
                this->object().SetLeft(replacement, this->object().GetLeft(node));
                this->object().SetRight(replacement, this->object().GetRight(node));
                this->object().SetSize(replacement, this->object().GetSize(node) - 1);
                *this->Position(root, parent, isLeft) = replacement;
                this->object().ClearNode(node);
                this->Maintain(root, Step{parent, isLeft, !fromLeft});
            }
            else
            {
                *this->Position(root, parent, isLeft) = left != 0 ? left : right;
                this->object().ClearNode(node);
            }
            this->MaintainPath(root, 0);
            this->RebuildIfDeeperThanBalanced(root, passed, size);
        }

        private: void RebuildIfDeeperThanBalanced(TElement* root, int passed, TElement size)
        {
            if (passed > base::GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                this->RebuildComplete(root);
            }
        }

        private: TElement* Position(TElement* root, TElement parent, bool isLeft)
        {
            if (parent == 0)
            {
                return root;
            }
            return isLeft ? this->object().GetLeftReference(parent) : this->object().GetRightReference(parent);
        }

        private: void MaintainPath(TElement* root, std::size_t length)
        {
            while (_path.size() > length)
            {
                auto step = _path.back();
                _path.pop_back();
                this->Maintain(root, step);
            }
        }

        private: void Maintain(TElement* root, Step step)
        {
            _maintenance.clear();
            _maintenance.push_back(step);
            while (!_maintenance.empty())
            {
                step = _maintenance.back();
                _maintenance.pop_back();
                auto* position = this->Position(root, step.Parent, step.IsLeft);
                if (!this->Rotate(position, step.LeftMayBeHeavy))
                {
                    continue;
                }
                auto top = *position;
                // Pushed in reverse order: maintain the left child, then the right child, then the position for each side.
                _maintenance.push_back(Step{step.Parent, step.IsLeft, true});
                _maintenance.push_back(Step{step.Parent, step.IsLeft, false});
                _maintenance.push_back(Step{top, false, false});
                _maintenance.push_back(Step{top, true, true});
            }
        }

        private: bool Rotate(TElement* root, bool leftMayBeHeavy)
        {
            if (*root == 0)
            {
                return false;
            }
            if (leftMayBeHeavy)
            {
                auto left = this->object().GetLeft(*root);
                if (left == 0)
                {
                    return false;
                }
                auto rightSize = this->object().GetSizeOrZero(this->object().GetRight(*root));
                auto leftLeft = this->object().GetLeft(left);
                if (leftLeft != 0 && this->object().GetSize(leftLeft) > rightSize)
                {
                    this->object().RightRotate(root);
                    return true;
                }
                auto leftRight = this->object().GetRight(left);
                if (leftRight != 0 && this->object().GetSize(leftRight) > rightSize)
                {
                    this->object().LeftRotate(this->object().GetLeftReference(*root));
                    this->object().RightRotate(root);
                    return true;
                }
                return false;
            }
            auto right = this->object().GetRight(*root);
            if (right == 0)
            {
                return false;
            }
            auto leftSize = this->object().GetSizeOrZero(this->object().GetLeft(*root));
            auto rightRight = this->object().GetRight(right);
            if (rightRight != 0 && this->object().GetSize(rightRight) > leftSize)
            {
                this->object().LeftRotate(root);
                return true;
            }
            auto rightLeft = this->object().GetLeft(right);
            if (rightLeft != 0 && this->object().GetSize(rightLeft) > leftSize)
            {
                this->object().RightRotate(this->object().GetRightReference(*root));
                this->object().LeftRotate(root);
                return true;
            }
            return false;
        }
    };
}
