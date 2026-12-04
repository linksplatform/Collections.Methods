namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A plain sized and threaded AVL tree that stores its N nodes in an array and does nothing but what the tree needs. TSelf is the most derived tree, which the library calls back: SizedAndThreadedAVLBalancedTree for the benchmarks, InspectableTree for the tests.</para>
    /// <para>Простое АВЛ-дерево с размерами и нитями, которое хранит свои N узлов в массиве и делает только то, что нужно дереву. TSelf — самое производное дерево, которое вызывает библиотека: SizedAndThreadedAVLBalancedTree для бенчмарков, InspectableTree для тестов.</para>
    /// </summary>
    /// <typeparam name="TSelf">
    /// <para>The most derived tree class, through which the library calls the storage methods (CRTP).</para>
    /// <para>Самый производный класс дерева, через который библиотека вызывает методы хранилища (CRTP).</para>
    /// </typeparam>
    /// <typeparam name="N">
    /// <para>The number of node slots in the array, including the slot of the null node 0, so the tree holds at most N - 1 nodes.</para>
    /// <para>Число ячеек узлов в массиве, включая ячейку нулевого узла 0, поэтому дерево вмещает не более N - 1 узлов.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and sizes.</para>
    /// <para>Беззнаковый целочисленный тип индексов и размеров узлов.</para>
    /// </typeparam>
    /// <typeparam name="TMethods">
    /// <para>The library tree methods class that this storage serves: the static SizedAndThreadedAVLBalancedTreeMethods&lt;TSelf, TElement&gt; by default, or DynamicSizedAndThreadedAVLBalancedTreeMethods&lt;TElement&gt;, whose pure virtual storage methods the members below override, so that the same storage is reached through virtual calls.</para>
    /// <para>Класс методов дерева из библиотеки, которому служит это хранилище: по умолчанию статический SizedAndThreadedAVLBalancedTreeMethods&lt;TSelf, TElement&gt; или DynamicSizedAndThreadedAVLBalancedTreeMethods&lt;TElement&gt;, чисто виртуальные методы хранилища которого переопределяются членами ниже, так что к тому же хранилищу обращаются виртуальные вызовы.</para>
    /// </typeparam>
    template <typename TSelf, std::size_t N, typename TElement, typename TMethods = Platform::Collections::Methods::Trees::SizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>> class SizedAndThreadedAVLBalancedTreeBase : public TMethods
    {
        /// <summary>
        /// <para>The library class with the sized and threaded AVL tree algorithms that this storage serves.</para>
        /// <para>Класс библиотеки с алгоритмами АВЛ-дерева с размерами и нитями, которому служит это хранилище.</para>
        /// </summary>
        protected: using base = TMethods;
        /// <summary>
        /// <para>Lets the library tree methods call the storage members of this class, such as GetLeftReference and GetSize, through this->object().</para>
        /// <para>Позволяет методам дерева из библиотеки вызывать члены хранилища этого класса, такие как GetLeftReference и GetSize, через this->object().</para>
        /// </summary>
        friend base;

        /// <summary>
        /// <para>Lets SizedBinaryTreeMethodsBase, the base of the library tree methods, call the storage members of this class through this->object().</para>
        /// <para>Позволяет SizedBinaryTreeMethodsBase, базовому классу методов дерева из библиотеки, вызывать члены хранилища этого класса через this->object().</para>
        /// </summary>
        friend Platform::Collections::Methods::Trees::SizedBinaryTreeMethodsBase<TSelf, TElement>;

        /// <summary>
        /// <para>One node of the tree: its size, its two links, its balance and the flags that tell whether each link is a child or a thread.</para>
        /// <para>Один узел дерева: его размер, две его ссылки, показатель баланса и флаги, которые говорят, является ли каждая ссылка потомком или нитью.</para>
        /// </summary>
        struct TreeElement
        {
            /// <summary>
            /// <para>The number of nodes in the subtree of this node, 0 while the node is not in a tree.</para>
            /// <para>Число узлов в поддереве этого узла; 0, пока узел не находится в дереве.</para>
            /// </summary>
            public: TElement Size = 0;

            /// <summary>
            /// <para>The left child when LeftIsChild is set; otherwise the thread to the previous node in key order, or 0 for the first node.</para>
            /// <para>Левый потомок, если установлен LeftIsChild; иначе нить к предыдущему по порядку ключей узлу или 0 для первого узла.</para>
            /// </summary>
            public: TElement Left = 0;

            /// <summary>
            /// <para>The right child when RightIsChild is set; otherwise the thread to the next node in key order, or 0 for the last node.</para>
            /// <para>Правый потомок, если установлен RightIsChild; иначе нить к следующему по порядку ключей узлу или 0 для последнего узла.</para>
            /// </summary>
            public: TElement Right = 0;

            /// <summary>
            /// <para>The height of the right subtree minus the height of the left subtree: -1, 0 or 1 in a balanced tree.</para>
            /// <para>Высота правого поддерева минус высота левого поддерева: -1, 0 или 1 в сбалансированном дереве.</para>
            /// </summary>
            public: std::int8_t Balance = 0;

            /// <summary>
            /// <para>Whether Left is the left child rather than a thread.</para>
            /// <para>Является ли Left левым потомком, а не нитью.</para>
            /// </summary>
            public: bool LeftIsChild = 0;

            /// <summary>
            /// <para>Whether Right is the right child rather than a thread.</para>
            /// <para>Является ли Right правым потомком, а не нитью.</para>
            /// </summary>
            public: bool RightIsChild = 0;
        };

        private: TreeElement _elements[N] = { {0} };
        private: TElement _allocated = 1;

        /// <summary>
        /// <para>The index of the root node, 0 while the tree is empty; the tests and benchmarks pass its address to Attach and Detach.</para>
        /// <para>Индекс корневого узла; 0, пока дерево пусто. Тесты и бенчмарки передают его адрес в Attach и Detach.</para>
        /// </summary>
        public: TElement Root = 0;

        /// <summary>
        /// <para>Returns the number of nodes in the tree.</para>
        /// <para>Возвращает число узлов в дереве.</para>
        /// </summary>
        /// <returns>
        /// <para>The size of the root, or 0 when the tree is empty.</para>
        /// <para>Размер корня или 0, если дерево пусто.</para>
        /// </returns>
        public: TElement Count() { return this->GetSizeOrZero(Root); }

        /// <summary>
        /// <para>Allocates the next unused node slot; the slots are handed out in ascending order starting from 1.</para>
        /// <para>Выделяет следующую неиспользованную ячейку узла; ячейки выдаются по возрастанию, начиная с 1.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the allocated node.</para>
        /// <para>Индекс выделенного узла.</para>
        /// </returns>
        /// <exception cref="std::runtime_error">
        /// <para>The slot to allocate is not empty, for example because a node was freed while it was still in the tree.</para>
        /// <para>Выделяемая ячейка не пуста, например потому, что узел был освобождён, пока ещё находился в дереве.</para>
        /// </exception>
        /// <remarks>
        /// <para>The capacity is not checked: the caller must not allocate more than N - 1 nodes.</para>
        /// <para>Ёмкость не проверяется: вызывающий код не должен выделять более N - 1 узлов.</para>
        /// </remarks>
        public: TElement Allocate()
        {
            auto newNode = _allocated;
            if (!this->IsEmpty(newNode))
            {
                throw std::runtime_error("Allocated tree element is not empty.");
            }
            _allocated = _allocated + 1;
            return newNode;
        }

        /// <summary>
        /// <para>Frees the node if it is the last allocated one and is empty, and then frees every empty node directly before it; any other node stays allocated.</para>
        /// <para>Освобождает узел, если он выделен последним и пуст, а затем освобождает каждый пустой узел непосредственно перед ним; любой другой узел остаётся выделенным.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node to free; it must already be detached from the tree.</para>
        /// <para>Индекс освобождаемого узла; он уже должен быть отсоединён от дерева.</para>
        /// </param>
        public: void Free(TElement node)
        {
            while (_allocated != 1 && this->IsEmpty(node) && _allocated - 1 == node)
            {
                _allocated = node;
                node = node - 1;
            }
        }

        /// <summary>
        /// <para>Determines whether every field of the node (size, links, balance and child flags) is zero.</para>
        /// <para>Определяет, равны ли нулю все поля узла (размер, ссылки, показатель баланса и флаги потомков).</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node to check.</para>
        /// <para>Индекс проверяемого узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if all bytes of the node are zero; otherwise, false.</para>
        /// <para>true, если все байты узла равны нулю; иначе false.</para>
        /// </returns>
        public: bool IsEmpty(TElement node) { return iszero(this->GetElement(node), sizeof(TreeElement)); }

        /// <summary>
        /// <para>Orders the nodes by their indices: the index of a node is its key.</para>
        /// <para>Упорядочивает узлы по их индексам: индекс узла является его ключом.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The first node.</para>
        /// <para>Первый узел.</para>
        /// </param>
        /// <param name="second">
        /// <para>The second node.</para>
        /// <para>Второй узел.</para>
        /// </param>
        /// <returns>
        /// <para>true if the index of the first node is less than the index of the second one; otherwise, false.</para>
        /// <para>true, если индекс первого узла меньше индекса второго; иначе false.</para>
        /// </returns>
        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return first < second; }

        /// <summary>
        /// <para>Orders the nodes by their indices: the index of a node is its key.</para>
        /// <para>Упорядочивает узлы по их индексам: индекс узла является его ключом.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The first node.</para>
        /// <para>Первый узел.</para>
        /// </param>
        /// <param name="second">
        /// <para>The second node.</para>
        /// <para>Второй узел.</para>
        /// </param>
        /// <returns>
        /// <para>true if the index of the first node is greater than the index of the second one; otherwise, false.</para>
        /// <para>true, если индекс первого узла больше индекса второго; иначе false.</para>
        /// </returns>
        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return first > second; }

        /// <summary>
        /// <para>Appends the value of the node to the text that PrintNode builds; the value of a node of this storage is its index, as in the C# tests.</para>
        /// <para>Добавляет значение узла к тексту, который строит PrintNode; значение узла этого хранилища — его индекс, как в тестах C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The text to append the value to.</para>
        /// <para>Текст, к которому добавляется значение.</para>
        /// </param>
        protected: void PrintNodeValue(TElement node, std::string& sb) { sb.append(std::to_string(node)); }

        /// <summary>
        /// <para>Returns a pointer to the field that holds the left link (child or thread) of the node, so that the library can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит левую ссылку (потомка или нить) узла, чтобы библиотека могла перепривязать её на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the left link field of the node.</para>
        /// <para>Указатель на поле левой ссылки узла.</para>
        /// </returns>
        protected: TElement* GetLeftReference(TElement node) { return &GetElement(node)->Left; }

        /// <summary>
        /// <para>Returns the raw left link of the node: the left child when GetLeftIsChild is true, otherwise the thread to the previous node.</para>
        /// <para>Возвращает необработанную левую ссылку узла: левого потомка, если GetLeftIsChild возвращает true, иначе нить к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the left child or of the previous node, or 0.</para>
        /// <para>Индекс левого потомка или предыдущего узла, или 0.</para>
        /// </returns>
        protected: TElement GetLeft(TElement node) { return this->GetElement(node)->Left; }

        /// <summary>
        /// <para>Returns a pointer to the field that holds the right link (child or thread) of the node, so that the library can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит правую ссылку (потомка или нить) узла, чтобы библиотека могла перепривязать её на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the right link field of the node.</para>
        /// <para>Указатель на поле правой ссылки узла.</para>
        /// </returns>
        protected: TElement* GetRightReference(TElement node) { return &GetElement(node)->Right; }

        /// <summary>
        /// <para>Returns the raw right link of the node: the right child when GetRightIsChild is true, otherwise the thread to the next node.</para>
        /// <para>Возвращает необработанную правую ссылку узла: правого потомка, если GetRightIsChild возвращает true, иначе нить к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the right child or of the next node, or 0.</para>
        /// <para>Индекс правого потомка или следующего узла, или 0.</para>
        /// </returns>
        protected: TElement GetRight(TElement node) { return this->GetElement(node)->Right; }

        /// <summary>
        /// <para>Returns the stored size of the subtree of the node.</para>
        /// <para>Возвращает сохранённый размер поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree of the node.</para>
        /// <para>Число узлов в поддереве узла.</para>
        /// </returns>
        protected: TElement GetSize(TElement node) { return this->GetElement(node)->Size; }

        /// <summary>
        /// <para>Sets the raw left link of the node; whether it is a child or a thread is set separately with SetLeftIsChild.</para>
        /// <para>Устанавливает необработанную левую ссылку узла; является ли она потомком или нитью, задаётся отдельно через SetLeftIsChild.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="left">
        /// <para>The index of the new left child or previous node, or 0.</para>
        /// <para>Индекс нового левого потомка или предыдущего узла, или 0.</para>
        /// </param>
        protected: void SetLeft(TElement node, TElement left) { this->GetElement(node)->Left = left; }

        /// <summary>
        /// <para>Sets the raw right link of the node; whether it is a child or a thread is set separately with SetRightIsChild.</para>
        /// <para>Устанавливает необработанную правую ссылку узла; является ли она потомком или нитью, задаётся отдельно через SetRightIsChild.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="right">
        /// <para>The index of the new right child or next node, or 0.</para>
        /// <para>Индекс нового правого потомка или следующего узла, или 0.</para>
        /// </param>
        protected: void SetRight(TElement node, TElement right) { this->GetElement(node)->Right = right; }

        /// <summary>
        /// <para>Sets the stored size of the subtree of the node.</para>
        /// <para>Устанавливает сохранённый размер поддерева узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of nodes in the subtree of the node.</para>
        /// <para>Новое число узлов в поддереве узла.</para>
        /// </param>
        protected: void SetSize(TElement node, TElement size) { this->GetElement(node)->Size = size; }

        /// <summary>
        /// <para>Returns the balance of the node.</para>
        /// <para>Возвращает показатель баланса узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the right subtree minus the height of the left subtree.</para>
        /// <para>Высота правого поддерева минус высота левого поддерева.</para>
        /// </returns>
        protected: std::int8_t GetBalance(TElement node) { return this->GetElement(node)->Balance; }

        /// <summary>
        /// <para>Determines whether the left link of the node is its left child rather than a thread.</para>
        /// <para>Определяет, является ли левая ссылка узла его левым потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the node has a left child; otherwise, false.</para>
        /// <para>true, если у узла есть левый потомок; иначе false.</para>
        /// </returns>
        protected: bool GetLeftIsChild(TElement node) { return this->GetElement(node)->LeftIsChild; }

        /// <summary>
        /// <para>Determines whether the right link of the node is its right child rather than a thread.</para>
        /// <para>Определяет, является ли правая ссылка узла его правым потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the node has a right child; otherwise, false.</para>
        /// <para>true, если у узла есть правый потомок; иначе false.</para>
        /// </returns>
        protected: bool GetRightIsChild(TElement node) { return this->GetElement(node)->RightIsChild; }

        /// <summary>
        /// <para>Sets the balance of the node.</para>
        /// <para>Устанавливает показатель баланса узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new height of the right subtree minus the height of the left subtree.</para>
        /// <para>Новая высота правого поддерева минус высота левого поддерева.</para>
        /// </param>
        protected: void SetBalance(TElement node, std::int8_t value) { this->GetElement(node)->Balance = value; }

        /// <summary>
        /// <para>Sets whether the left link of the node is its left child rather than a thread.</para>
        /// <para>Устанавливает, является ли левая ссылка узла его левым потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="value">
        /// <para>true if the left link is a child; false if it is a thread.</para>
        /// <para>true, если левая ссылка является потомком; false, если она является нитью.</para>
        /// </param>
        protected: void SetLeftIsChild(TElement node, bool value) { this->GetElement(node)->LeftIsChild = value; }

        /// <summary>
        /// <para>Sets whether the right link of the node is its right child rather than a thread.</para>
        /// <para>Устанавливает, является ли правая ссылка узла его правым потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="value">
        /// <para>true if the right link is a child; false if it is a thread.</para>
        /// <para>true, если правая ссылка является потомком; false, если она является нитью.</para>
        /// </param>
        protected: void SetRightIsChild(TElement node, bool value) { this->GetElement(node)->RightIsChild = value; }

        private: TreeElement* GetElement(TElement node) { return &_elements[node]; }
    };

    /// <summary>
    /// <para>The plain sized and threaded AVL tree of N nodes, which the benchmarks measure.</para>
    /// <para>Простое АВЛ-дерево с размерами и нитями из N узлов, которое измеряют бенчмарки.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the slot of the null node 0.</para>
    /// <para>Число ячеек узлов, включая ячейку нулевого узла 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and sizes.</para>
    /// <para>Беззнаковый целочисленный тип индексов и размеров узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> class SizedAndThreadedAVLBalancedTree : public SizedAndThreadedAVLBalancedTreeBase<SizedAndThreadedAVLBalancedTree<N, TElement>, N, TElement>
    {
    };

    /// <summary>
    /// <para>The same plain sized and threaded AVL tree of N nodes with dynamic polymorphism: the algorithm of DynamicSizedAndThreadedAVLBalancedTreeMethods reaches the same storage through virtual calls.</para>
    /// <para>То же АВЛ-дерево с размерами и нитями из N узлов с динамическим полиморфизмом: алгоритм DynamicSizedAndThreadedAVLBalancedTreeMethods обращается к тому же хранилищу через виртуальные вызовы.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the slot of the null node 0.</para>
    /// <para>Число ячеек узлов, включая ячейку нулевого узла 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and sizes.</para>
    /// <para>Беззнаковый целочисленный тип индексов и размеров узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> class DynamicSizedAndThreadedAVLBalancedTree : public SizedAndThreadedAVLBalancedTreeBase<DynamicSizedAndThreadedAVLBalancedTree<N, TElement>, N, TElement, Platform::Collections::Methods::Trees::DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>>
    {
    };
}
