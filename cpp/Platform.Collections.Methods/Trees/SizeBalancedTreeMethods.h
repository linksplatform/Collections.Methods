namespace Platform::Collections::Methods::Trees
{
    template <typename ...> class SizeBalancedTreeMethods;

    /// <summary>
    /// <para>Provides the methods of the size balanced tree (Chen's SBT) that attach and detach nodes recursively.</para>
    /// <para>Предоставляет методы дерева, сбалансированного по размеру (SBT Чена), которые присоединяют и отсоединяют узлы рекурсивно.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on: Chen Qifeng (陈启峰), <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">"Size Balanced Tree"</a>, Zhongshan Memorial Middle School, Guangdong, China, December 29, 2006. The size balanced tree properties, the rotations that keep the sizes, Maintain and its faster variant with the side that may be too heavy are from sections 1.2, 2 and 3 of the paper. The height bound is the one of the AVL tree by Georgy Adelson-Velsky and Evgenii Landis (1962), see GetMaximumBalancedHeight.</para>
    /// <para>Основано на: статье Чэнь Цифэна (陈启峰) <a href="https://jcf94.com/download/2015-06-19-sbt-Qifeng-Chen%E3%80%8ASize%20Balanced%20Tree%E3%80%8B.pdf">«Size Balanced Tree»</a> (29 декабря 2006): свойства, повороты, сохраняющие размеры, Maintain и его быстрый вариант взяты из разделов 1.2, 2 и 3 статьи. Оценка высоты та же, что у AVL-дерева Георгия Адельсон-Вельского и Евгения Ландиса (1962), см. GetMaximumBalancedHeight.</para>
    /// <para>In a size balanced tree the size of every child is not smaller than the size of each child of its sibling. The derived class <typeparamref name="TSelf"/> implements the accessors described in SizedBinaryTreeMethodsBase.</para>
    /// <para>В дереве, сбалансированном по размеру, размер каждого потомка не меньше размера каждого потомка его соседа. Производный класс <typeparamref name="TSelf"/> реализует методы доступа, описанные в SizedBinaryTreeMethodsBase.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the nodes and implements their accessors and key comparison.</para>
    /// <para>Самый производный класс, который хранит узлы и реализует методы доступа к ним и сравнение ключей.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and of the subtree sizes; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов и размеров поддеревьев; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TSelf, typename TElement> class SizeBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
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
        /// <para>Inserts the node into the non-empty tree recursively: increases the sizes on the path, links the node as a leaf and restores the size balanced property with Maintain on the way back up.</para>
        /// <para>Вставляет узел в непустое дерево рекурсивно: увеличивает размеры на пути, присоединяет узел как лист и восстанавливает свойство баланса по размеру через Maintain на обратном пути.</para>
        /// </summary>
        /// <remarks>
        /// <para>Chen's size balanced tree: every attach and detach restores the size balanced property with Maintain, so the height never exceeds GetMaximumBalancedHeight(size). If an operation passes more nodes than that bound, the tree was built by other code, so it is rebuilt once in linear time.</para>
        /// <para>Дерево Чена, сбалансированное по размеру: каждое присоединение и отсоединение восстанавливает свойство баланса через Maintain, поэтому высота никогда не превышает GetMaximumBalancedHeight(size). Если операция проходит больше узлов, чем эта граница, дерево было построено другим кодом и один раз перестраивается за линейное время.</para>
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

        /// <summary>
        /// <para>Detaches the node from the tree recursively: decreases the sizes on the path, replaces a node that has two children by its neighbour in key order from the larger subtree, clears the node and restores the size balanced property with Maintain on the way back up. A tree that is deeper than any size balanced tree is rebuilt once in linear time.</para>
        /// <para>Отсоединяет узел от дерева рекурсивно: уменьшает размеры на пути, заменяет узел с двумя потомками его соседом по порядку ключей из большего поддерева, обнуляет узел и восстанавливает свойство баланса по размеру через Maintain на обратном пути. Дерево, которое глубже любого дерева, сбалансированного по размеру, один раз перестраивается за линейное время.</para>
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
        /// <para>When the node is not in the tree, or when the tree has another node with the same key.</para>
        /// <para>Если узла нет в дереве или если в дереве есть другой узел с тем же ключом.</para>
        /// </exception>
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
