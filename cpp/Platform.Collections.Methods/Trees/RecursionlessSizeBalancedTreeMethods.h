namespace Platform::Collections::Methods::Trees
{
    template <typename TSelf, typename ...> class RecursionlessSizeBalancedTreeMethods;

    /// <summary>
    /// <para>Provides the methods of the size balanced tree (Chen's SBT) that attach and detach nodes without recursion, using explicit stacks.</para>
    /// <para>Предоставляет методы дерева, сбалансированного по размеру (SBT Чена), которые присоединяют и отсоединяют узлы без рекурсии, используя явные стеки.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on: Chen Qifeng (陈启峰), <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">"Size Balanced Tree"</a>, Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006. Remembering the side that may become too heavy refines Maintain(t, flag) from section 3.2 of the paper.</para>
    /// <para>Основано на: статье Чэнь Цифэна (陈启峰) <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">«Size Balanced Tree»</a> (29 декабря 2006); запоминание стороны, которая может стать слишком тяжёлой, уточняет Maintain(t, flag) из раздела 3.2 статьи.</para>
    /// <para>The rotations are the same as in SizeBalancedTreeMethods, so both build trees of identical shape, but the depth of the call stack does not depend on the height of the tree. The stacks are reused between operations, so they allocate memory only while they grow. The derived class <typeparamref name="TSelf"/> implements the accessors described in SizedBinaryTreeMethodsBase.</para>
    /// <para>Повороты те же, что и в SizeBalancedTreeMethods, поэтому оба строят деревья одинаковой формы, но глубина стека вызовов не зависит от высоты дерева. Стеки повторно используются между операциями, поэтому выделяют память, только пока растут. Производный класс <typeparamref name="TSelf"/> реализует методы доступа, описанные в SizedBinaryTreeMethodsBase.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the nodes and implements their accessors and key comparison.</para>
    /// <para>Самый производный класс, который хранит узлы и реализует методы доступа к ним и сравнение ключей.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and of the subtree sizes; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов и размеров поддеревьев; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TSelf, typename TElement> class RecursionlessSizeBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
    {
    public:
        /// <summary>
        /// <para>The base class of these methods, SizedBinaryTreeMethodsBase&lt;TSelf, TElement&gt;; derived classes can name it as base::base, for example to befriend it.</para>
        /// <para>Базовый класс этих методов, SizedBinaryTreeMethodsBase&lt;TSelf, TElement&gt;; производные классы могут обращаться к нему как к base::base, например чтобы объявить его другом.</para>
        /// </summary>
        using base = SizedBinaryTreeMethodsBase<TSelf, TElement>;
        /// <summary>
        /// <para>Lets the base class call the protected members of these methods, such as AttachCore and DetachCore, through this->object().</para>
        /// <para>Позволяет базовому классу вызывать защищённые члены этих методов, такие как AttachCore и DetachCore, через this->object().</para>
        /// </summary>
        friend base;

        /// <summary>
        /// <para>Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.</para>
        /// <para>Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Если дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public: void ValidateTree(TElement root)
        {
            base::ValidateTree(root);
            this->ValidateSizeBalance(root);
        }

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

        /// <summary>
        /// <para>Inserts the node into the non-empty tree without recursion: increases the sizes on the path, remembers the path in a stack, links the node as a leaf and restores the size balanced property along the path from the bottom up. A tree that is deeper than any size balanced tree is rebuilt once in linear time.</para>
        /// <para>Вставляет узел в непустое дерево без рекурсии: увеличивает размеры на пути, запоминает путь в стеке, присоединяет узел как лист и восстанавливает свойство баланса по размеру вдоль пути снизу вверх. Дерево, которое глубже любого дерева, сбалансированного по размеру, один раз перестраивается за линейное время.</para>
        /// </summary>
        /// <remarks>
        /// <para>The same algorithm as SizeBalancedTreeMethods, with explicit stacks instead of recursion, so both build trees of identical shape. The attach also remembers the direction it took at every node of the path, so on the way back up it compares only the size of the grandchild that grew, until a rotation changes the children (see MaintainAttachPath).</para>
        /// <para>Тот же алгоритм, что и в SizeBalancedTreeMethods, но с явными стеками вместо рекурсии, поэтому оба строят деревья одинаковой формы. Присоединение также запоминает направление, по которому шло в каждом узле пути, поэтому на обратном пути сравнивает только размер выросшего внука, пока поворот не изменит потомков (см. MaintainAttachPath).</para>
        /// </remarks>
        /// <param name="root">
        /// <para>The pointer to the root of the tree, which must not be empty; it receives the new root when the root changes.</para>
        /// <para>Указатель на корень дерева, которое не должно быть пустым; в него записывается новый корень, когда корень меняется.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен быть в дереве, а его ссылки и размер должны быть равны нулю.</para>
        /// </param>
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
            this->MaintainAttachPath(root);
            this->RebuildIfDeeperThanBalanced(root, passed, size);
        }

        /// <summary>
        /// <para>Detaches the node from the tree without recursion: finds the path to the node, decreases the sizes on it only after the node is found, replaces a node that has two children by its neighbour in key order from the larger subtree, clears the node and restores the size balanced property along the path from the bottom up. A tree that is deeper than any size balanced tree is rebuilt once in linear time.</para>
        /// <para>Отсоединяет узел от дерева без рекурсии: находит путь к узлу, уменьшает размеры на нём только после того, как узел найден, заменяет узел с двумя потомками его соседом по порядку ключей из большего поддерева, обнуляет узел и восстанавливает свойство баланса по размеру вдоль пути снизу вверх. Дерево, которое глубже любого дерева, сбалансированного по размеру, один раз перестраивается за линейное время.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree; it receives the new root when the root changes, and zero when the tree becomes empty.</para>
        /// <para>Указатель на корень дерева; в него записывается новый корень, когда корень меняется, и ноль, когда дерево становится пустым.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the node is not in the tree, or when the tree has another node with the same key; the tree is not changed in both cases.</para>
        /// <para>Если узла нет в дереве или если в дереве есть другой узел с тем же ключом; в обоих случаях дерево не изменяется.</para>
        /// </exception>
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
                    throw std::runtime_error(std::string("The node ").append(std::to_string(node)).append(" is not in the tree."));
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

        /// <summary>
        /// <para>Maintains the path of an attach from the deepest position up to the root, using the directions that the attach took.</para>
        /// <para>Поддерживает путь присоединения от самой глубокой позиции до корня, используя направления, по которым шло присоединение.</para>
        /// </summary>
        /// <remarks>
        /// <para>Before the attach the tree was size balanced, and the attach made only one grandchild of each position on the path larger: the one on the path. So while the child on the path has not been rotated, Maintain in the paper can rotate only because of that grandchild, and checking only it gives the same rotations with half of the size comparisons. After a rotation of the child its children are other nodes, so the position is checked fully. The parent of the attached node is skipped: the attached node has no children, so it cannot be too heavy there.</para>
        /// <para>До присоединения дерево было сбалансировано по размеру, а присоединение увеличило только одного внука каждой позиции пути: того, что на пути. Поэтому, пока потомок на пути не повёрнут, Maintain из статьи может сделать поворот только из-за этого внука, и проверка только его даёт те же повороты за половину сравнений размеров. После поворота потомка его потомками становятся другие узлы, поэтому позиция проверяется полностью. Родитель присоединённого узла пропускается: у присоединённого узла нет потомков, поэтому он не может быть там слишком тяжёлым.</para>
        /// </remarks>
        private: void MaintainAttachPath(TElement* root)
        {
            auto childRotated = false;
            for (auto i = static_cast<std::ptrdiff_t>(_path.size()) - 2; i >= 0; i--)
            {
                auto step = _path[i];
                auto* position = this->Position(root, step.Parent, step.IsLeft);
                auto rotated = childRotated ? this->Rotate(position, step.LeftMayBeHeavy) : this->RotateIfGrandchildIsHeavy(position, step.LeftMayBeHeavy, _path[i + 1].LeftMayBeHeavy);
                if (rotated)
                {
                    this->MaintainRotated(root, step);
                }
                childRotated = rotated;
            }
            _path.clear();
        }

        /// <summary>
        /// <para>Restores the size balanced tree properties at the position (Maintain in the paper).</para>
        /// <para>Восстанавливает свойства дерева, сбалансированного по размеру, в позиции (Maintain в статье).</para>
        /// </summary>
        private: void Maintain(TElement* root, Step step)
        {
            if (this->Rotate(this->Position(root, step.Parent, step.IsLeft), step.LeftMayBeHeavy))
            {
                this->MaintainRotated(root, step);
            }
        }

        /// <summary>
        /// <para>Finishes Maintain in the paper after the subtree at the position was rotated. The pending steps run in the same order as the recursive calls of SizeBalancedTreeMethods.</para>
        /// <para>Завершает Maintain из статьи после того, как поддерево в позиции было повёрнуто. Отложенные шаги выполняются в том же порядке, что и рекурсивные вызовы в SizeBalancedTreeMethods.</para>
        /// </summary>
        private: void MaintainRotated(TElement* root, Step step)
        {
            _maintenance.clear();
            while (true)
            {
                auto top = *this->Position(root, step.Parent, step.IsLeft);
                // Pushed in reverse order: maintain the left child, then the right child, then the position for each side.
                _maintenance.push_back(Step{step.Parent, step.IsLeft, true});
                _maintenance.push_back(Step{step.Parent, step.IsLeft, false});
                _maintenance.push_back(Step{top, false, false});
                _maintenance.push_back(Step{top, true, true});
                do
                {
                    if (_maintenance.empty())
                    {
                        return;
                    }
                    step = _maintenance.back();
                    _maintenance.pop_back();
                }
                while (!this->Rotate(this->Position(root, step.Parent, step.IsLeft), step.LeftMayBeHeavy));
            }
        }

        /// <summary>
        /// <para>Rotates the subtree at the position, which is not empty and whose child on the side of the attach is not empty, if the grandchild on the side of the attach is heavier than the other child.</para>
        /// <para>Поворачивает поддерево в позиции, которая не пуста и потомок которой на стороне присоединения не пуст, если внук на стороне присоединения тяжелее другого потомка.</para>
        /// </summary>
        private: bool RotateIfGrandchildIsHeavy(TElement* root, bool leftMayBeHeavy, bool grandchildIsLeft)
        {
            if (leftMayBeHeavy)
            {
                auto left = this->object().GetLeft(*root);
                auto rightSize = this->object().GetSizeOrZero(this->object().GetRight(*root));
                if (grandchildIsLeft)
                {
                    if (this->object().GetSize(this->object().GetLeft(left)) > rightSize)
                    {
                        this->object().RightRotate(root);
                        return true;
                    }
                }
                else if (this->object().GetSize(this->object().GetRight(left)) > rightSize)
                {
                    this->object().LeftRotate(this->object().GetLeftReference(*root));
                    this->object().RightRotate(root);
                    return true;
                }
                return false;
            }
            auto right = this->object().GetRight(*root);
            auto leftSize = this->object().GetSizeOrZero(this->object().GetLeft(*root));
            if (grandchildIsLeft)
            {
                if (this->object().GetSize(this->object().GetLeft(right)) > leftSize)
                {
                    this->object().RightRotate(this->object().GetRightReference(*root));
                    this->object().LeftRotate(root);
                    return true;
                }
            }
            else if (this->object().GetSize(this->object().GetRight(right)) > leftSize)
            {
                this->object().LeftRotate(root);
                return true;
            }
            return false;
        }

        /// <summary>
        /// <para>Rotates the subtree at the position, which is not empty (positions on a path and children of a rotated node always hold nodes), if the specified side is too heavy.</para>
        /// <para>Поворачивает поддерево в позиции, которая не пуста (позиции на пути и потомки повёрнутого узла всегда содержат узлы), если указанная сторона слишком тяжёлая.</para>
        /// </summary>
        private: bool Rotate(TElement* root, bool leftMayBeHeavy)
        {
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
