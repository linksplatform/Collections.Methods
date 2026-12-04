namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A plain recursionless size balanced tree that stores its N nodes in an array and does nothing but what the tree needs. TSelf is the most derived tree, which the library calls back: RecursionlessSizeBalancedTree for the benchmarks, InspectableTree for the tests.</para>
    /// <para>Простое нерекурсивное дерево, сбалансированное по размеру, которое хранит свои N узлов в массиве и делает только то, что нужно дереву. TSelf — самое производное дерево, которое вызывает библиотека: RecursionlessSizeBalancedTree для бенчмарков, InspectableTree для тестов.</para>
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
    /// <para>The library tree methods class that this storage serves: the static RecursionlessSizeBalancedTreeMethods&lt;TSelf, TElement&gt; by default, or DynamicRecursionlessSizeBalancedTreeMethods&lt;TElement&gt;, whose pure virtual storage methods the members below override, so that the same storage is reached through virtual calls.</para>
    /// <para>Класс методов дерева из библиотеки, которому служит это хранилище: по умолчанию статический RecursionlessSizeBalancedTreeMethods&lt;TSelf, TElement&gt; или DynamicRecursionlessSizeBalancedTreeMethods&lt;TElement&gt;, чисто виртуальные методы хранилища которого переопределяются членами ниже, так что к тому же хранилищу обращаются виртуальные вызовы.</para>
    /// </typeparam>
    template <typename TSelf, std::size_t N, typename TElement, typename TMethods = Platform::Collections::Methods::Trees::RecursionlessSizeBalancedTreeMethods<TSelf, TElement>> class RecursionlessSizeBalancedTreeBase : public TMethods
    {
        /// <summary>
        /// <para>The library class with the recursionless size balanced tree algorithms that this storage serves.</para>
        /// <para>Класс библиотеки с алгоритмами нерекурсивного дерева, сбалансированного по размеру, которому служит это хранилище.</para>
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
        /// <para>One node of the tree: its size and the indices of its children, 0 meaning no child.</para>
        /// <para>Один узел дерева: его размер и индексы его потомков, где 0 означает отсутствие потомка.</para>
        /// </summary>
        struct TreeElement
        {
            /// <summary>
            /// <para>The number of nodes in the subtree of this node, 0 while the node is not in a tree.</para>
            /// <para>Число узлов в поддереве этого узла; 0, пока узел не находится в дереве.</para>
            /// </summary>
            public: TElement Size = 0;

            /// <summary>
            /// <para>The index of the left child, or 0.</para>
            /// <para>Индекс левого потомка или 0.</para>
            /// </summary>
            public: TElement Left = 0;

            /// <summary>
            /// <para>The index of the right child, or 0.</para>
            /// <para>Индекс правого потомка или 0.</para>
            /// </summary>
            public: TElement Right = 0;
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
        /// <para>Determines whether every field of the node (size and both children) is zero.</para>
        /// <para>Определяет, равны ли нулю все поля узла (размер и оба потомка).</para>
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
        /// <para>Returns a pointer to the field that holds the left child of the node, so that the library can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит левого потомка узла, чтобы библиотека могла перепривязать его на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the left child field of the node.</para>
        /// <para>Указатель на поле левого потомка узла.</para>
        /// </returns>
        protected: TElement* GetLeftReference(TElement node) { return &GetElement(node)->Left; }

        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the left child, or 0 if there is none.</para>
        /// <para>Индекс левого потомка или 0, если его нет.</para>
        /// </returns>
        protected: TElement GetLeft(TElement node) { return this->GetElement(node)->Left; }

        /// <summary>
        /// <para>Returns a pointer to the field that holds the right child of the node, so that the library can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит правого потомка узла, чтобы библиотека могла перепривязать его на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the right child field of the node.</para>
        /// <para>Указатель на поле правого потомка узла.</para>
        /// </returns>
        protected: TElement* GetRightReference(TElement node) { return &GetElement(node)->Right; }

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the right child, or 0 if there is none.</para>
        /// <para>Индекс правого потомка или 0, если его нет.</para>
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
        /// <para>Sets the left child of the node.</para>
        /// <para>Устанавливает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="left">
        /// <para>The index of the new left child, or 0 for none.</para>
        /// <para>Индекс нового левого потомка или 0, если потомка нет.</para>
        /// </param>
        protected: void SetLeft(TElement node, TElement left) { this->GetElement(node)->Left = left; }

        /// <summary>
        /// <para>Sets the right child of the node.</para>
        /// <para>Устанавливает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="right">
        /// <para>The index of the new right child, or 0 for none.</para>
        /// <para>Индекс нового правого потомка или 0, если потомка нет.</para>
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

        private: TreeElement* GetElement(TElement node) { return &_elements[node]; }
    };

    /// <summary>
    /// <para>The plain recursionless size balanced tree of N nodes, which the benchmarks measure.</para>
    /// <para>Простое нерекурсивное дерево, сбалансированное по размеру из N узлов, которое измеряют бенчмарки.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the slot of the null node 0.</para>
    /// <para>Число ячеек узлов, включая ячейку нулевого узла 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and sizes.</para>
    /// <para>Беззнаковый целочисленный тип индексов и размеров узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> class RecursionlessSizeBalancedTree : public RecursionlessSizeBalancedTreeBase<RecursionlessSizeBalancedTree<N, TElement>, N, TElement>
    {
    };

    /// <summary>
    /// <para>The same plain recursionless size balanced tree of N nodes with dynamic polymorphism: the algorithm of DynamicRecursionlessSizeBalancedTreeMethods reaches the same storage through virtual calls.</para>
    /// <para>То же нерекурсивное дерево, сбалансированное по размеру из N узлов с динамическим полиморфизмом: алгоритм DynamicRecursionlessSizeBalancedTreeMethods обращается к тому же хранилищу через виртуальные вызовы.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the slot of the null node 0.</para>
    /// <para>Число ячеек узлов, включая ячейку нулевого узла 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and sizes.</para>
    /// <para>Беззнаковый целочисленный тип индексов и размеров узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> class DynamicRecursionlessSizeBalancedTree : public RecursionlessSizeBalancedTreeBase<DynamicRecursionlessSizeBalancedTree<N, TElement>, N, TElement, Platform::Collections::Methods::Trees::DynamicRecursionlessSizeBalancedTreeMethods<TElement>>
    {
    };
}
