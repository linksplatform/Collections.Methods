namespace Platform::Collections::Methods::Trees
{
    template <typename TSelf, typename ...> class SizedBinaryTreeMethodsBase;

    /// <summary>
    /// <para>Provides the base for the methods of binary search trees whose nodes are identified by unsigned integer indices and keep the size of their subtrees, while the left child, the right child and the size of every node are stored by the derived class.</para>
    /// <para>Предоставляет основу для методов двоичных деревьев поиска, узлы которых обозначаются беззнаковыми целочисленными индексами и хранят размер своих поддеревьев, а левый потомок, правый потомок и размер каждого узла хранит производный класс.</para>
    /// </summary>
    /// <remarks>
    /// <para>The derived class <typeparamref name="TSelf"/> implements GetLeft(node), GetRight(node), SetLeft(node, left), SetRight(node, right), GetLeftReference(node), GetRightReference(node), GetSize(node), SetSize(node, size), FirstIsToTheLeftOfSecond(first, second) and FirstIsToTheRightOfSecond(first, second), and the derived tree methods implement AttachCore(root, node) and DetachCore(root, node); the methods call all of them through this->object(), so a derived class can replace any step. BeforeAttach() and AfterAttach(), which do nothing unless a derived class replaces them, are called at the start and at the end of every Attach; PrintNodeValue(node, sb), which only a class that prints its nodes implements, appends the value of a node to the text of PrintNodes and PrintNode. The size of a node is the number of nodes in its subtree, including the node itself. The index zero means no node, so an empty tree has the root zero. The methods do not allocate memory, except PrintNodes and PrintNode, which build strings.</para>
    /// <para>Производный класс <typeparamref name="TSelf"/> реализует GetLeft(node), GetRight(node), SetLeft(node, left), SetRight(node, right), GetLeftReference(node), GetRightReference(node), GetSize(node), SetSize(node, size), FirstIsToTheLeftOfSecond(first, second) и FirstIsToTheRightOfSecond(first, second), а производные методы дерева реализуют AttachCore(root, node) и DetachCore(root, node); методы вызывают их все через this->object(), поэтому производный класс может заменить любой шаг. BeforeAttach() и AfterAttach(), которые ничего не делают, если производный класс их не заменяет, вызываются в начале и в конце каждого Attach; PrintNodeValue(node, sb), который реализует только класс, печатающий свои узлы, добавляет значение узла к тексту PrintNodes и PrintNode. Размер узла — это число узлов в его поддереве, включая сам узел. Индекс ноль означает отсутствие узла, поэтому у пустого дерева корень равен нулю. Методы не выделяют память, кроме PrintNodes и PrintNode, которые строят строки.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the nodes and implements their accessors and key comparison.</para>
    /// <para>Самый производный класс, который хранит узлы и реализует методы доступа к ним и сравнение ключей.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and of the subtree sizes; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов и размеров поддеревьев; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TSelf, typename TElement> class SizedBinaryTreeMethodsBase<TSelf, TElement> : public GenericCollectionMethodsBase<TSelf, TElement>
    {
        /// <summary>
        /// <para>Returns the left child of the node, or zero if the node itself is zero.</para>
        /// <para>Возвращает левого потомка узла или ноль, если сам узел равен нулю.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node; zero if the node is zero or has no left child.</para>
        /// <para>Левый потомок узла; ноль, если узел равен нулю или не имеет левого потомка.</para>
        /// </returns>
        protected: TElement GetLeftOrDefault(TElement node) { return node == 0 ? 0 : this->object().GetLeft(node); }

        /// <summary>
        /// <para>Returns the right child of the node, or zero if the node itself is zero.</para>
        /// <para>Возвращает правого потомка узла или ноль, если сам узел равен нулю.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node; zero if the node is zero or has no right child.</para>
        /// <para>Правый потомок узла; ноль, если узел равен нулю или не имеет правого потомка.</para>
        /// </returns>
        protected: TElement GetRightOrDefault(TElement node) { return node == 0 ? 0 : this->object().GetRight(node); }

        /// <summary>
        /// <para>Increases the size of the node by one.</para>
        /// <para>Увеличивает размер узла на единицу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void IncrementSize(TElement node) { this->object().SetSize(node, this->object().GetSize(node) + 1); }

        /// <summary>
        /// <para>Decreases the size of the node by one.</para>
        /// <para>Уменьшает размер узла на единицу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void DecrementSize(TElement node) { this->object().SetSize(node, this->object().GetSize(node) - 1); }

        /// <summary>
        /// <para>Returns the size of the left subtree of the node.</para>
        /// <para>Возвращает размер левого поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the left child; zero if there is no left child.</para>
        /// <para>Размер левого потомка; ноль, если левого потомка нет.</para>
        /// </returns>
        protected: TElement GetLeftSize(TElement node) { return this->object().GetSizeOrZero(this->object().GetLeftOrDefault(node)); }

        /// <summary>
        /// <para>Returns the size of the right subtree of the node.</para>
        /// <para>Возвращает размер правого поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the right child; zero if there is no right child.</para>
        /// <para>Размер правого потомка; ноль, если правого потомка нет.</para>
        /// </returns>
        protected: TElement GetRightSize(TElement node) { return this->object().GetSizeOrZero(this->object().GetRightOrDefault(node)); }

        /// <summary>
        /// <para>Returns the size of the node, or zero if the node is zero.</para>
        /// <para>Возвращает размер узла или ноль, если узел равен нулю.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree of the node; zero for an empty subtree.</para>
        /// <para>Число узлов в поддереве узла; ноль для пустого поддерева.</para>
        /// </returns>
        protected: TElement GetSizeOrZero(TElement node) { return node == 0 ? 0 : this->object().GetSize(node); }

        /// <summary>
        /// <para>Sets the size of the node to the sum of the sizes of its children plus one.</para>
        /// <para>Устанавливает размер узла равным сумме размеров его потомков плюс один.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void FixSize(TElement node) { this->object().SetSize(node, (this->object().GetLeftSize(node) + this->object().GetRightSize(node)) + 1); }

        /// <summary>
        /// <para>Rotates the subtree at the specified position to the left and stores the new root of the subtree at that position.</para>
        /// <para>Поворачивает поддерево в указанной позиции влево и сохраняет новый корень поддерева в этой позиции.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the position (the root of the tree or a child link of the parent) that holds the root of the subtree; the root must have a right child. It receives the former right child.</para>
        /// <para>Указатель на позицию (корень дерева или ссылку родителя на потомка), в которой находится корень поддерева; у корня должен быть правый потомок. В неё записывается бывший правый потомок.</para>
        /// </param>
        protected: void LeftRotate(TElement* root) { *root = this->object().LeftRotate(*root); }

        /// <summary>
        /// <para>Rotates the subtree to the left: the right child becomes the root of the subtree and the former root becomes its left child, taking the left subtree of the right child as its right subtree. The sizes of both nodes are updated.</para>
        /// <para>Поворачивает поддерево влево: правый потомок становится корнем поддерева, а бывший корень — его левым потомком и получает левое поддерево правого потомка в качестве своего правого поддерева. Размеры обоих узлов обновляются.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a right child.</para>
        /// <para>Корень поддерева; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, that is the former right child.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок.</para>
        /// </returns>
        /// <exception cref="std::runtime_error">
        /// <para>When ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION is enabled and the root has no right child.</para>
        /// <para>Если включён ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION и у корня нет правого потомка.</para>
        /// </exception>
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

        /// <summary>
        /// <para>Rotates the subtree at the specified position to the right and stores the new root of the subtree at that position.</para>
        /// <para>Поворачивает поддерево в указанной позиции вправо и сохраняет новый корень поддерева в этой позиции.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the position (the root of the tree or a child link of the parent) that holds the root of the subtree; the root must have a left child. It receives the former left child.</para>
        /// <para>Указатель на позицию (корень дерева или ссылку родителя на потомка), в которой находится корень поддерева; у корня должен быть левый потомок. В неё записывается бывший левый потомок.</para>
        /// </param>
        protected: void RightRotate(TElement* root) { *root = this->object().RightRotate(*root); }

        /// <summary>
        /// <para>Rotates the subtree to the right: the left child becomes the root of the subtree and the former root becomes its right child, taking the right subtree of the left child as its left subtree. The sizes of both nodes are updated.</para>
        /// <para>Поворачивает поддерево вправо: левый потомок становится корнем поддерева, а бывший корень — его правым потомком и получает правое поддерево левого потомка в качестве своего левого поддерева. Размеры обоих узлов обновляются.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a left child.</para>
        /// <para>Корень поддерева; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, that is the former left child.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок.</para>
        /// </returns>
        /// <exception cref="std::runtime_error">
        /// <para>When ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION is enabled and the root has no left child.</para>
        /// <para>Если включён ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION и у корня нет левого потомка.</para>
        /// </exception>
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
        /// <param name="size">
        /// <para>The number of nodes in the tree.</para>
        /// <para>Число узлов в дереве.</para>
        /// </param>
        /// <returns>
        /// <para>The largest number of nodes on a path from the root to a leaf, including both; zero for an empty tree.</para>
        /// <para>Наибольшее число узлов на пути от корня до листа, включая оба; ноль для пустого дерева.</para>
        /// </returns>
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
        /// <param name="root">
        /// <para>The pointer to the root of the tree; it receives the new root. Nothing changes for an empty tree.</para>
        /// <para>Указатель на корень дерева; в него записывается новый корень. Пустое дерево не изменяется.</para>
        /// </param>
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

        /// <summary>
        /// <para>Returns the rightmost node of the subtree, that is the node with the largest key.</para>
        /// <para>Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом.</para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree; the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; сам корень, если у него нет правого потомка.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Returns the leftmost node of the subtree, that is the node with the smallest key.</para>
        /// <para>Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом.</para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree; the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; сам корень, если у него нет левого потомка.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Returns the next node in key order that lies in the right subtree of the node, that is the leftmost node of its right subtree.</para>
        /// <para>Возвращает следующий по порядку ключей узел, лежащий в правом поддереве узла, то есть самый левый узел его правого поддерева.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must have a right child, because a successor among the ancestors is not searched for.</para>
        /// <para>Узел; у него должен быть правый потомок, так как преемник среди предков не ищется.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of the node.</para>
        /// <para>Самый левый узел правого поддерева узла.</para>
        /// </returns>
        protected: TElement GetNext(TElement node) { return this->object().GetLeftest(this->object().GetRight(node)); }

        /// <summary>
        /// <para>Returns the previous node in key order that lies in the left subtree of the node, that is the rightmost node of its left subtree.</para>
        /// <para>Возвращает предыдущий по порядку ключей узел, лежащий в левом поддереве узла, то есть самый правый узел его левого поддерева.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must have a left child, because a predecessor among the ancestors is not searched for.</para>
        /// <para>Узел; у него должен быть левый потомок, так как предшественник среди предков не ищется.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of the node.</para>
        /// <para>Самый правый узел левого поддерева узла.</para>
        /// </returns>
        protected: TElement GetPrevious(TElement node) { return this->object().GetRightest(this->object().GetLeft(node)); }

        /// <summary>
        /// <para>Determines whether the tree contains a node with the same key as the specified node, searching down from the root with FirstIsToTheLeftOfSecond and FirstIsToTheRightOfSecond.</para>
        /// <para>Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, выполняя поиск вниз от корня с помощью FirstIsToTheLeftOfSecond и FirstIsToTheRightOfSecond.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose key is searched for.</para>
        /// <para>Узел, ключ которого ищется.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para>true if the tree has a node that is neither to the left nor to the right of the specified node; otherwise false.</para>
        /// <para>true, если в дереве есть узел, который не находится ни левее, ни правее указанного узла; иначе false.</para>
        /// </returns>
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

        /// <summary>
        /// <para>Resets the left child, the right child and the size of the node to zero, so that the node is not linked to any tree.</para>
        /// <para>Обнуляет левого потомка, правого потомка и размер узла, чтобы узел не был связан ни с каким деревом.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void ClearNode(TElement node)
        {
            this->object().SetLeft(node, 0);
            this->object().SetRight(node, 0);
            this->object().SetSize(node, 0);
        }

        /// <summary>
        /// <para>Attaches the node to the tree that starts at the root and rebalances the tree: into an empty tree the node becomes the root with the size one, otherwise AttachCore of the derived tree methods inserts it.</para>
        /// <para>Присоединяет узел к дереву, которое начинается с корня, и перебалансирует дерево: в пустом дереве узел становится корнем с размером один, иначе его вставляет AttachCore производных методов дерева.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree, which is zero for an empty tree; it receives the new root when the root changes.</para>
        /// <para>Указатель на корень дерева, который равен нулю для пустого дерева; в него записывается новый корень, когда корень меняется.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero (see ClearNode).</para>
        /// <para>Присоединяемый узел; он не должен быть в дереве, а его ссылки и размер должны быть равны нулю (см. ClearNode).</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION is enabled and the sizes of the tree are wrong before or after the attach; AttachCore may also throw it (for example, for a node with a key that is already in the tree).</para>
        /// <para>Если включён ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION и размеры дерева неверны до или после присоединения; AttachCore также может выбросить его (например, для узла с ключом, который уже есть в дереве).</para>
        /// </exception>
        public: void Attach(TElement* root, TElement node)
        {
            this->object().BeforeAttach();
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
            this->object().AfterAttach();
        }

        /// <summary>
        /// <para>Is called at the start of every Attach, before the tree changes, also when the tree is empty. The base implementation does nothing.</para>
        /// <para>Вызывается в начале каждого Attach, до изменения дерева, в том числе когда дерево пусто. Базовая реализация ничего не делает.</para>
        /// </summary>
        protected: void BeforeAttach() { }

        /// <summary>
        /// <para>Is called at the end of every Attach that succeeds, after the tree is rebalanced (and validated when ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION is enabled). The base implementation does nothing.</para>
        /// <para>Вызывается в конце каждого успешного Attach, после перебалансировки дерева (и его проверки, когда включён ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION). Базовая реализация ничего не делает.</para>
        /// </summary>
        protected: void AfterAttach() { }

        /// <summary>
        /// <para>Detaches the node from the tree that starts at the root with DetachCore of the derived tree methods, rebalances the tree and clears the links and the size of the node.</para>
        /// <para>Отсоединяет узел от дерева, которое начинается с корня, с помощью DetachCore производных методов дерева, перебалансирует дерево и обнуляет ссылки и размер узла.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree; it receives the new root when the root changes, and zero when the tree becomes empty.</para>
        /// <para>Указатель на корень дерева; в него записывается новый корень, когда корень меняется, и ноль, когда дерево становится пустым.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен быть в дереве.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When DetachCore does not find the node in the tree, or when ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION is enabled and the sizes of the tree are wrong before or after the detach.</para>
        /// <para>Если DetachCore не находит узел в дереве или если включён ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION и размеры дерева неверны до или после отсоединения.</para>
        /// </exception>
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
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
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
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the size of a node of the subtree is wrong.</para>
        /// <para>Если размер узла поддерева неверен.</para>
        /// </exception>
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
        /// <param name="node">
        /// <para>The node to check; it must not be zero.</para>
        /// <para>Проверяемый узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the size of the node is wrong.</para>
        /// <para>Если размер узла неверен.</para>
        /// </exception>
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
        /// <param name="node">
        /// <para>The root of the subtree to check, or zero for an empty subtree.</para>
        /// <para>Корень проверяемого поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When a node of the subtree is not size balanced.</para>
        /// <para>Если узел поддерева не сбалансирован по размеру.</para>
        /// </exception>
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

        /// <summary>
        /// <para>Returns the text of the subtree: one line per node in the key order, indented by one tab per level, as PrintNode prints the node.</para>
        /// <para>Возвращает текст поддерева: по одной строке на узел в порядке ключей с отступом в одну табуляцию на уровень, как узел печатает PrintNode.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The text of the subtree, or an empty string for an empty subtree.</para>
        /// <para>Текст поддерева или пустая строка для пустого поддерева.</para>
        /// </returns>
        public: std::string PrintNodes(TElement node)
        {
            std::string sb;
            this->object().PrintNodes(node, sb);
            return sb;
        }

        /// <summary>
        /// <para>Appends the text of the subtree to the string, starting at the level zero.</para>
        /// <para>Добавляет текст поддерева к строке, начиная с уровня ноль.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string that receives the text.</para>
        /// <para>Строка, которая получает текст.</para>
        /// </param>
        public: void PrintNodes(TElement node, std::string& sb) { this->object().PrintNodes(node, sb, 0); }

        /// <summary>
        /// <para>Appends the text of the subtree to the string: the left subtree, the node and a line break, then the right subtree, so the nodes come in the key order.</para>
        /// <para>Добавляет текст поддерева к строке: левое поддерево, узел и перевод строки, затем правое поддерево, так что узлы идут в порядке ключей.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string that receives the text.</para>
        /// <para>Строка, которая получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The depth of the node, which is the number of tabs before it.</para>
        /// <para>Глубина узла, равная числу табуляций перед ним.</para>
        /// </param>
        public: void PrintNodes(TElement node, std::string& sb, int level)
        {
            if (node == 0)
            {
                return;
            }
            this->object().PrintNodes(this->object().GetLeftOrDefault(node), sb, level + 1);
            this->object().PrintNode(node, sb, level);
            sb.push_back('\n');
            this->object().PrintNodes(this->object().GetRightOrDefault(node), sb, level + 1);
        }

        /// <summary>
        /// <para>Returns the text of one node without indentation, as PrintNode(node, sb, level) prints it.</para>
        /// <para>Возвращает текст одного узла без отступа, как его печатает PrintNode(node, sb, level).</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to print; it must not be zero.</para>
        /// <para>Печатаемый узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The text of the node.</para>
        /// <para>Текст узла.</para>
        /// </returns>
        public: std::string PrintNode(TElement node)
        {
            std::string sb;
            this->object().PrintNode(node, sb);
            return sb;
        }

        /// <summary>
        /// <para>Appends the text of one node to the string without indentation.</para>
        /// <para>Добавляет текст одного узла к строке без отступа.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to print; it must not be zero.</para>
        /// <para>Печатаемый узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string that receives the text.</para>
        /// <para>Строка, которая получает текст.</para>
        /// </param>
        protected: void PrintNode(TElement node, std::string& sb) { this->object().PrintNode(node, sb, 0); }

        /// <summary>
        /// <para>Appends the text of one node to the string: the tabs of the level, the index of the node, its value from PrintNodeValue of the derived class, and " s" with the size of the node.</para>
        /// <para>Добавляет текст одного узла к строке: табуляции уровня, индекс узла, его значение из PrintNodeValue производного класса и " s" с размером узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to print; it must not be zero.</para>
        /// <para>Печатаемый узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string that receives the text.</para>
        /// <para>Строка, которая получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The depth of the node, which is the number of tabs before it.</para>
        /// <para>Глубина узла, равная числу табуляций перед ним.</para>
        /// </param>
        protected: void PrintNode(TElement node, std::string& sb, int level)
        {
            sb.append(static_cast<std::size_t>(level), '\t');
            sb.append(std::to_string(node));
            this->object().PrintNodeValue(node, sb);
            sb.append(" s");
            sb.append(std::to_string(this->object().GetSize(node)));
        }
    };
}
