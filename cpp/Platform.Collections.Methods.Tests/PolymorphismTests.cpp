namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>Checks that every tree and list has a static (CRTP) and a dynamic (virtual) version, that only the dynamic one has a virtual table, and that both versions run the same algorithm with the same result.</para>
    /// <para>Проверяет, что у каждого дерева и списка есть статическая (CRTP) и динамическая (виртуальная) версии, что таблица виртуальных функций есть только у динамической, и что обе версии выполняют один алгоритм с одним результатом.</para>
    /// </summary>
    namespace Polymorphism
    {
        using namespace Platform::Collections::Methods::Trees;
        using namespace Platform::Collections::Methods::Lists;

        /// <summary>
        /// <para>The number of node slots of the compared trees, including the null node 0.</para>
        /// <para>Число ячеек для узлов сравниваемых деревьев, включая нулевой узел 0.</para>
        /// </summary>
        inline constexpr std::size_t TreeCapacity = 256;

        // The static versions have no virtual table: every call of the algorithms is resolved at compile time.
        static_assert(!std::is_polymorphic_v<SizeBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<RecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<SizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(!std::is_polymorphic_v<AbsoluteCircularDoublyLinkedList<DoublyLinkedList::Capacity>>);
        static_assert(!std::is_polymorphic_v<AbsoluteOpenDoublyLinkedList<DoublyLinkedList::Capacity>>);
        static_assert(!std::is_polymorphic_v<RelativeCircularDoublyLinkedList<DoublyLinkedList::Capacity, DoublyLinkedList::Heads>>);
        static_assert(!std::is_polymorphic_v<RelativeOpenDoublyLinkedList<DoublyLinkedList::Capacity, DoublyLinkedList::Heads>>);

        // The dynamic methods are abstract classes with a virtual destructor, so a storage can be owned and used through them.
        static_assert(std::is_abstract_v<DynamicSizeBalancedTreeMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicRecursionlessSizeBalancedTreeMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicSizedAndThreadedAVLBalancedTreeMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicAbsoluteCircularDoublyLinkedListMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicAbsoluteOpenDoublyLinkedListMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicRelativeCircularDoublyLinkedListMethods<std::uint32_t>>);
        static_assert(std::is_abstract_v<DynamicRelativeOpenDoublyLinkedListMethods<std::uint32_t>>);
        static_assert(std::has_virtual_destructor_v<DynamicSizeBalancedTreeMethods<std::uint32_t>>);
        static_assert(std::has_virtual_destructor_v<DynamicSizedAndThreadedAVLBalancedTreeMethods<std::uint32_t>>);
        static_assert(std::has_virtual_destructor_v<DynamicAbsoluteCircularDoublyLinkedListMethods<std::uint32_t>>);
        static_assert(std::has_virtual_destructor_v<DynamicRelativeCircularDoublyLinkedListMethods<std::uint32_t>>);

        // The same storages on the dynamic methods are polymorphic and carry a virtual table pointer, which the static versions do not.
        static_assert(std::is_polymorphic_v<DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(std::is_polymorphic_v<DynamicRecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(std::is_polymorphic_v<DynamicSizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>>);
        static_assert(std::is_polymorphic_v<DynamicAbsoluteCircularDoublyLinkedList<DoublyLinkedList::Capacity>>);
        static_assert(std::is_polymorphic_v<DynamicAbsoluteOpenDoublyLinkedList<DoublyLinkedList::Capacity>>);
        static_assert(std::is_polymorphic_v<DynamicRelativeCircularDoublyLinkedList<DoublyLinkedList::Capacity, DoublyLinkedList::Heads>>);
        static_assert(std::is_polymorphic_v<DynamicRelativeOpenDoublyLinkedList<DoublyLinkedList::Capacity, DoublyLinkedList::Heads>>);
        static_assert(sizeof(SizeBalancedTree<TreeCapacity, std::uint32_t>) < sizeof(DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>));
        static_assert(sizeof(AbsoluteCircularDoublyLinkedList<DoublyLinkedList::Capacity>) < sizeof(DynamicAbsoluteCircularDoublyLinkedList<DoublyLinkedList::Capacity>));

        /// <summary>
        /// <para>A tree whose links the test can read.</para>
        /// <para>Дерево, связи которого тест может прочитать.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree storage whose protected link accessors become public.</para>
        /// <para>Хранилище дерева, защищённые методы доступа к связям которого становятся открытыми.</para>
        /// </typeparam>
        template <typename TTree> class ReadableTree : public TTree
        {
            public: using TTree::GetLeft;
            public: using TTree::GetRight;
            public: using TTree::GetSize;
            public: using TTree::SetSize;
        };

        /// <summary>
        /// <para>Attaches the nodes 1..7, which gives the perfect tree 4 (2 (1, 3), 6 (5, 7)) in every tree, then breaks the size of the node 6 and expects ValidateTree to report it through the dynamic methods.</para>
        /// <para>Присоединяет узлы 1..7, что даёт идеальное дерево 4 (2 (1, 3), 6 (5, 7)) в каждом дереве, затем портит размер узла 6 и ожидает, что ValidateTree сообщит об этом через динамические методы.</para>
        /// </summary>
        /// <typeparam name="TDynamicTree">
        /// <para>The tree storage on the dynamic (virtual) methods.</para>
        /// <para>Хранилище дерева на динамических (виртуальных) методах.</para>
        /// </typeparam>
        /// <typeparam name="TMethods">
        /// <para>The dynamic methods of the tree, through which the validation runs.</para>
        /// <para>Динамические методы дерева, через которые выполняется проверка.</para>
        /// </typeparam>
        template <typename TDynamicTree, typename TMethods> void DynamicTreeReportsABrokenSize()
        {
            auto storage = std::make_unique<ReadableTree<TDynamicTree>>();
            TMethods& tree = *storage;
            for (std::uint32_t node = 1; node <= 7; node++)
            {
                tree.Attach(&storage->Root, node);
            }
            ASSERT_EQ(4u, storage->Root);
            ASSERT_NO_THROW(tree.ValidateTree(storage->Root));
            storage->SetSize(6, 4);
            ASSERT_EQ("Size of 4 is not valid. Expected size: 8, actual size: 7.", TreeEdgeCase::MessageOf([&] { tree.ValidateTree(storage->Root); }));
            storage->SetSize(6, 3);
            ASSERT_NO_THROW(tree.ValidateTree(storage->Root));
        }

        /// <summary>
        /// <para>Attaches and detaches the same pseudo random nodes in a static and a dynamic tree and expects every link to be the same.</para>
        /// <para>Присоединяет и отсоединяет одни и те же псевдослучайные узлы в статическом и динамическом деревьях и ожидает, что все связи совпадут.</para>
        /// </summary>
        /// <typeparam name="TStaticTree">
        /// <para>The tree storage on the static (CRTP) methods.</para>
        /// <para>Хранилище дерева на статических (CRTP) методах.</para>
        /// </typeparam>
        /// <typeparam name="TDynamicTree">
        /// <para>The same tree storage on the dynamic (virtual) methods.</para>
        /// <para>То же хранилище дерева на динамических (виртуальных) методах.</para>
        /// </typeparam>
        template <typename TStaticTree, typename TDynamicTree> void BothVersionsBuildTheSameTree()
        {
            auto staticTree = std::make_unique<ReadableTree<TStaticTree>>();
            auto dynamicTree = std::make_unique<ReadableTree<TDynamicTree>>();
            std::vector<bool> attached(TreeCapacity, false);
            std::mt19937 random(79);
            for (auto step = 0; step < 5000; step++)
            {
                auto node = static_cast<std::uint32_t>(random() % (TreeCapacity - 1) + 1);
                if (attached[node])
                {
                    staticTree->Detach(&staticTree->Root, node);
                    dynamicTree->Detach(&dynamicTree->Root, node);
                }
                else
                {
                    staticTree->Attach(&staticTree->Root, node);
                    dynamicTree->Attach(&dynamicTree->Root, node);
                }
                attached[node] = !attached[node];
                ASSERT_EQ(staticTree->Root, dynamicTree->Root) << "step " << step;
                ASSERT_EQ(staticTree->Count(), dynamicTree->Count()) << "step " << step;
            }
            for (std::uint32_t node = 1; node < TreeCapacity; node++)
            {
                ASSERT_EQ(staticTree->GetLeft(node), dynamicTree->GetLeft(node)) << "node " << node;
                ASSERT_EQ(staticTree->GetRight(node), dynamicTree->GetRight(node)) << "node " << node;
                ASSERT_EQ(staticTree->GetSize(node), dynamicTree->GetSize(node)) << "node " << node;
                ASSERT_EQ(static_cast<bool>(attached[node]), staticTree->Contains(node, staticTree->Root)) << "node " << node;
            }
        }

        /// <summary>
        /// <para>Runs the same deterministic operations on a static and a dynamic list storage and expects the same links.</para>
        /// <para>Выполняет одни и те же детерминированные операции над статическим и динамическим хранилищами списков и ожидает одинаковые связи.</para>
        /// </summary>
        /// <typeparam name="TStaticList">
        /// <para>The list storage on the static (CRTP) methods.</para>
        /// <para>Хранилище списка на статических (CRTP) методах.</para>
        /// </typeparam>
        /// <typeparam name="TDynamicList">
        /// <para>The same list storage on the dynamic (virtual) methods.</para>
        /// <para>То же хранилище списка на динамических (виртуальных) методах.</para>
        /// </typeparam>
        /// <param name="views">
        /// <para>Makes the views of the lists of a storage, DoublyLinkedList::Absolute or DoublyLinkedList::Relative.</para>
        /// <para>Создаёт представления списков хранилища, DoublyLinkedList::Absolute или DoublyLinkedList::Relative.</para>
        /// </param>
        template <typename TStaticList, typename TDynamicList> void BothVersionsBuildTheSameList(auto views)
        {
            auto staticList = std::make_unique<TStaticList>();
            auto dynamicList = std::make_unique<TDynamicList>();
            DoublyLinkedList::EveryOperationKeepsTheListConsistent(views(*staticList));
            DoublyLinkedList::EveryOperationKeepsTheListConsistent(views(*dynamicList));
            for (std::size_t element = 0; element < DoublyLinkedList::Capacity; element++)
            {
                ASSERT_EQ(staticList->Links.Previous[element], dynamicList->Links.Previous[element]) << "element " << element;
                ASSERT_EQ(staticList->Links.Next[element], dynamicList->Links.Next[element]) << "element " << element;
            }
        }

        /// <summary>
        /// <para>A size balanced tree in a growing std::deque: a second storage of DynamicSizeBalancedTreeMethods, which the same compiled algorithm uses through virtual calls.</para>
        /// <para>Дерево, сбалансированное по размеру, в растущем std::deque: второе хранилище DynamicSizeBalancedTreeMethods, которое тот же скомпилированный алгоритм использует через виртуальные вызовы.</para>
        /// </summary>
        class DequeSizeBalancedTree : public DynamicSizeBalancedTreeMethods<std::uint32_t>
        {
            struct Node
            {
                public: std::uint32_t Size = 0;
                public: std::uint32_t Left = 0;
                public: std::uint32_t Right = 0;
            };

            // Growing a std::deque at its end keeps the references to its elements valid.
            private: std::deque<Node> _nodes;

            public: std::size_t Capacity() const { return _nodes.size(); }

            protected: bool FirstIsToTheLeftOfSecond(std::uint32_t first, std::uint32_t second) override { return first < second; }

            protected: bool FirstIsToTheRightOfSecond(std::uint32_t first, std::uint32_t second) override { return first > second; }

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
            protected: void PrintNodeValue(std::uint32_t node, std::string& sb) override { sb.append(std::to_string(node)); }

            protected: std::uint32_t* GetLeftReference(std::uint32_t node) override { return &At(node).Left; }

            protected: std::uint32_t GetLeft(std::uint32_t node) override { return At(node).Left; }

            protected: std::uint32_t* GetRightReference(std::uint32_t node) override { return &At(node).Right; }

            protected: std::uint32_t GetRight(std::uint32_t node) override { return At(node).Right; }

            protected: std::uint32_t GetSize(std::uint32_t node) override { return At(node).Size; }

            protected: void SetLeft(std::uint32_t node, std::uint32_t left) override { At(node).Left = left; }

            protected: void SetRight(std::uint32_t node, std::uint32_t right) override { At(node).Right = right; }

            protected: void SetSize(std::uint32_t node, std::uint32_t size) override { At(node).Size = size; }

            private: Node& At(std::uint32_t node)
            {
                if (node >= _nodes.size())
                {
                    _nodes.resize(node + 1);
                }
                return _nodes[node];
            }
        };

        /// <summary>
        /// <para>Chooses the storage of a tree at run time; the caller sees only the dynamic methods.</para>
        /// <para>Выбирает хранилище дерева во время выполнения; вызывающий видит только динамические методы.</para>
        /// </summary>
        /// <param name="inArray">
        /// <para>true for the tree in a fixed array, false for the tree in a growing std::deque.</para>
        /// <para>true для дерева в массиве фиксированного размера, false для дерева в растущем std::deque.</para>
        /// </param>
        /// <returns>
        /// <para>The new empty tree, owned through its dynamic methods.</para>
        /// <para>Новое пустое дерево, которым владеют через его динамические методы.</para>
        /// </returns>
        inline std::unique_ptr<DynamicSizeBalancedTreeMethods<std::uint32_t>> MakeTree(bool inArray)
        {
            if (inArray)
            {
                return std::make_unique<DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>>();
            }
            return std::make_unique<DequeSizeBalancedTree>();
        }

        /// <summary>
        /// <para>A tree on the dynamic methods that overrides every virtual member that a derived class of the C# trees can also override, records the name of each call and then calls the library version.</para>
        /// <para>Дерево на динамических методах, которое переопределяет каждый виртуальный член, который может переопределить и наследник деревьев C#, записывает имя каждого вызова и затем вызывает версию библиотеки.</para>
        /// </summary>
        /// <typeparam name="TTree">
        /// <para>The tree storage on the dynamic (virtual) methods.</para>
        /// <para>Хранилище дерева на динамических (виртуальных) методах.</para>
        /// </typeparam>
        template <typename TTree> class RecordingTree : public TTree
        {
            /// <summary>
            /// <para>The names of the overridden members in the order of their calls.</para>
            /// <para>Имена переопределённых членов в порядке их вызовов.</para>
            /// </summary>
            public: std::vector<std::string> Calls;

            /// <summary>
            /// <para>Whether the overridden member was called since Calls was last cleared.</para>
            /// <para>Вызывался ли переопределённый член с момента последней очистки Calls.</para>
            /// </summary>
            /// <param name="name">
            /// <para>The name of the member.</para>
            /// <para>Имя члена.</para>
            /// </param>
            /// <returns>
            /// <para>true if the member was called; otherwise, false.</para>
            /// <para>true, если член вызывался; иначе false.</para>
            /// </returns>
            public: bool Called(const std::string& name) const { return std::find(Calls.begin(), Calls.end(), name) != Calls.end(); }

            /// <summary>
            /// <para>Returns the next node in key order through the virtual GetNext.</para>
            /// <para>Возвращает следующий по ключу узел через виртуальный GetNext.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The next node.</para>
            /// <para>Следующий узел.</para>
            /// </returns>
            public: std::uint32_t NextOf(std::uint32_t node) { return this->GetNext(node); }

            /// <summary>
            /// <para>Returns the previous node in key order through the virtual GetPrevious.</para>
            /// <para>Возвращает предыдущий по ключу узел через виртуальный GetPrevious.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The previous node.</para>
            /// <para>Предыдущий узел.</para>
            /// </returns>
            public: std::uint32_t PreviousOf(std::uint32_t node) { return this->GetPrevious(node); }

            /// <summary>
            /// <para>Records the call and returns the left child of the node or zero.</para>
            /// <para>Записывает вызов и возвращает левого потомка узла или ноль.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The left child or zero.</para>
            /// <para>Левый потомок или ноль.</para>
            /// </returns>
            protected: std::uint32_t GetLeftOrDefault(std::uint32_t node) override { Calls.push_back("GetLeftOrDefault"); return TTree::GetLeftOrDefault(node); }

            /// <summary>
            /// <para>Records the call and returns the right child of the node or zero.</para>
            /// <para>Записывает вызов и возвращает правого потомка узла или ноль.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The right child or zero.</para>
            /// <para>Правый потомок или ноль.</para>
            /// </returns>
            protected: std::uint32_t GetRightOrDefault(std::uint32_t node) override { Calls.push_back("GetRightOrDefault"); return TTree::GetRightOrDefault(node); }

            /// <summary>
            /// <para>Records the call and returns the rightest node of the subtree.</para>
            /// <para>Записывает вызов и возвращает самый правый узел поддерева.</para>
            /// </summary>
            /// <param name="current">
            /// <para>The root of the subtree.</para>
            /// <para>Корень поддерева.</para>
            /// </param>
            /// <returns>
            /// <para>The rightest node.</para>
            /// <para>Самый правый узел.</para>
            /// </returns>
            protected: std::uint32_t GetRightest(std::uint32_t current) override { Calls.push_back("GetRightest"); return TTree::GetRightest(current); }

            /// <summary>
            /// <para>Records the call and returns the leftest node of the subtree.</para>
            /// <para>Записывает вызов и возвращает самый левый узел поддерева.</para>
            /// </summary>
            /// <param name="current">
            /// <para>The root of the subtree.</para>
            /// <para>Корень поддерева.</para>
            /// </param>
            /// <returns>
            /// <para>The leftest node.</para>
            /// <para>Самый левый узел.</para>
            /// </returns>
            protected: std::uint32_t GetLeftest(std::uint32_t current) override { Calls.push_back("GetLeftest"); return TTree::GetLeftest(current); }

            /// <summary>
            /// <para>Records the call and returns the next node in key order.</para>
            /// <para>Записывает вызов и возвращает следующий по ключу узел.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The next node.</para>
            /// <para>Следующий узел.</para>
            /// </returns>
            protected: std::uint32_t GetNext(std::uint32_t node) override { Calls.push_back("GetNext"); return TTree::GetNext(node); }

            /// <summary>
            /// <para>Records the call and returns the previous node in key order.</para>
            /// <para>Записывает вызов и возвращает предыдущий по ключу узел.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <returns>
            /// <para>The previous node.</para>
            /// <para>Предыдущий узел.</para>
            /// </returns>
            protected: std::uint32_t GetPrevious(std::uint32_t node) override { Calls.push_back("GetPrevious"); return TTree::GetPrevious(node); }

            /// <summary>
            /// <para>Records the call and checks whether the tree contains the node.</para>
            /// <para>Записывает вызов и проверяет, содержит ли дерево узел.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <param name="root">
            /// <para>The root of the tree.</para>
            /// <para>Корень дерева.</para>
            /// </param>
            /// <returns>
            /// <para>true if the tree contains the node; otherwise, false.</para>
            /// <para>true, если дерево содержит узел; иначе false.</para>
            /// </returns>
            public: bool Contains(std::uint32_t node, std::uint32_t root) override { Calls.push_back("Contains"); return TTree::Contains(node, root); }

            /// <summary>
            /// <para>Records the call and clears the links and the size of the detached node.</para>
            /// <para>Записывает вызов и очищает связи и размер отсоединённого узла.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            protected: void ClearNode(std::uint32_t node) override { Calls.push_back("ClearNode"); TTree::ClearNode(node); }

            /// <summary>
            /// <para>Records the call that starts an attach.</para>
            /// <para>Записывает вызов, с которого начинается присоединение.</para>
            /// </summary>
            protected: void BeforeAttach() override { Calls.push_back("BeforeAttach"); TTree::BeforeAttach(); }

            /// <summary>
            /// <para>Records the call and attaches the node to the non-empty tree.</para>
            /// <para>Записывает вызов и присоединяет узел к непустому дереву.</para>
            /// </summary>
            /// <param name="root">
            /// <para>The reference to the root of the tree.</para>
            /// <para>Ссылка на корень дерева.</para>
            /// </param>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            protected: void AttachCore(std::uint32_t* root, std::uint32_t node) override { Calls.push_back("AttachCore"); TTree::AttachCore(root, node); }

            /// <summary>
            /// <para>Records the call that ends an attach.</para>
            /// <para>Записывает вызов, которым заканчивается присоединение.</para>
            /// </summary>
            protected: void AfterAttach() override { Calls.push_back("AfterAttach"); TTree::AfterAttach(); }

            /// <summary>
            /// <para>Records the call and detaches the node from the tree.</para>
            /// <para>Записывает вызов и отсоединяет узел от дерева.</para>
            /// </summary>
            /// <param name="root">
            /// <para>The reference to the root of the tree.</para>
            /// <para>Ссылка на корень дерева.</para>
            /// </param>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            protected: void DetachCore(std::uint32_t* root, std::uint32_t node) override { Calls.push_back("DetachCore"); TTree::DetachCore(root, node); }

            /// <summary>
            /// <para>Records the call and validates the tree.</para>
            /// <para>Записывает вызов и проверяет дерево.</para>
            /// </summary>
            /// <param name="root">
            /// <para>The root of the tree.</para>
            /// <para>Корень дерева.</para>
            /// </param>
            public: void ValidateTree(std::uint32_t root) override { Calls.push_back("ValidateTree"); TTree::ValidateTree(root); }

            /// <summary>
            /// <para>Keeps the overloads of PrintNode that this class does not override visible.</para>
            /// <para>Оставляет видимыми перегрузки PrintNode, которые этот класс не переопределяет.</para>
            /// </summary>
            public: using TTree::PrintNode;

            /// <summary>
            /// <para>Records the call and appends the text of the node to the string.</para>
            /// <para>Записывает вызов и добавляет текст узла к строке.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <param name="sb">
            /// <para>The string to append the text to.</para>
            /// <para>Строка, к которой добавляется текст.</para>
            /// </param>
            /// <param name="level">
            /// <para>The depth of the node, the number of tabs before it.</para>
            /// <para>Глубина узла, число табуляций перед ним.</para>
            /// </param>
            protected: void PrintNode(std::uint32_t node, std::string& sb, int level) override { Calls.push_back("PrintNode"); TTree::PrintNode(node, sb, level); }

            /// <summary>
            /// <para>Records the call and appends the value of the node, here in brackets, to the string.</para>
            /// <para>Записывает вызов и добавляет значение узла, здесь в квадратных скобках, к строке.</para>
            /// </summary>
            /// <param name="node">
            /// <para>The node.</para>
            /// <para>Узел.</para>
            /// </param>
            /// <param name="sb">
            /// <para>The string to append the value to.</para>
            /// <para>Строка, к которой добавляется значение.</para>
            /// </param>
            protected: void PrintNodeValue(std::uint32_t node, std::string& sb) override { Calls.push_back("PrintNodeValue"); sb.append("[" + std::to_string(node) + "]"); }
        };

        /// <summary>
        /// <para>Calls every public operation of a dynamic tree through its dynamic methods and expects each of them to reach the members that a derived class overrides, as the virtual members of the C# trees do.</para>
        /// <para>Вызывает каждую открытую операцию динамического дерева через его динамические методы и ожидает, что каждая из них дойдёт до членов, которые переопределяет наследник, как и виртуальные члены деревьев C#.</para>
        /// </summary>
        /// <typeparam name="TDynamicTree">
        /// <para>The tree storage on the dynamic (virtual) methods.</para>
        /// <para>Хранилище дерева на динамических (виртуальных) методах.</para>
        /// </typeparam>
        /// <typeparam name="TMethods">
        /// <para>The dynamic methods of the tree, through which the operations run.</para>
        /// <para>Динамические методы дерева, через которые выполняются операции.</para>
        /// </typeparam>
        template <typename TDynamicTree, typename TMethods> void DerivedTreeOverridesTheVirtualMembers()
        {
            auto storage = std::make_unique<RecordingTree<TDynamicTree>>();
            TMethods& tree = *storage;
            for (std::uint32_t node = 1; node <= 7; node++)
            {
                tree.Attach(&storage->Root, node);
            }
            ASSERT_EQ(4u, storage->Root);
            for (auto name : { "BeforeAttach", "AttachCore", "AfterAttach" })
            {
                ASSERT_TRUE(storage->Called(name)) << name;
            }
            storage->Calls.clear();
            ASSERT_TRUE(tree.Contains(5, storage->Root));
            ASSERT_TRUE(storage->Called("Contains"));
            ASSERT_NO_THROW(tree.ValidateTree(storage->Root));
            ASSERT_TRUE(storage->Called("ValidateTree"));
            storage->Calls.clear();
            auto text = tree.PrintNodes(storage->Root);
            ASSERT_EQ(0u, text.find("\t\t1[1] s1"));
            ASSERT_NE(std::string::npos, text.find("\n4[4] s7"));
            ASSERT_EQ("4[4] s7", tree.PrintNode(4).substr(0, 7));
            for (auto name : { "PrintNode", "PrintNodeValue", "GetLeftOrDefault", "GetRightOrDefault" })
            {
                ASSERT_TRUE(storage->Called(name)) << name;
            }
            storage->Calls.clear();
            ASSERT_EQ(5u, storage->NextOf(4));
            ASSERT_EQ(3u, storage->PreviousOf(4));
            for (auto name : { "GetNext", "GetPrevious", "GetLeftest", "GetRightest" })
            {
                ASSERT_TRUE(storage->Called(name)) << name;
            }
            storage->Calls.clear();
            tree.Detach(&storage->Root, 4);
            ASSERT_TRUE(storage->Called("DetachCore"));
            ASSERT_TRUE(storage->Called("ClearNode"));
            ASSERT_FALSE(tree.Contains(4, storage->Root));
            ASSERT_EQ(6u, storage->Count());
        }
    }

    TEST(PolymorphismTests, DynamicTreesKeepTheirSizesThroughAttachAndDetach)
    {
        using namespace Polymorphism;
        auto sizeBalancedTree = std::make_unique<DynamicSizeBalancedTree<10000, std::uint32_t>>();
        TestExtensions::TestMultipleCreationsAndDeletions<DynamicSizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(*sizeBalancedTree, [&]() -> auto { return sizeBalancedTree->Allocate(); }, [&](std::uint32_t link) -> auto { sizeBalancedTree->Free(link); }, &sizeBalancedTree->Root, [&]() -> auto { return sizeBalancedTree->Count(); }, 200);
        auto recursionlessTree = std::make_unique<DynamicRecursionlessSizeBalancedTree<10000, std::uint32_t>>();
        TestExtensions::TestMultipleCreationsAndDeletions<DynamicRecursionlessSizeBalancedTree<10000, std::uint32_t>, std::uint32_t>(*recursionlessTree, [&]() -> auto { return recursionlessTree->Allocate(); }, [&](std::uint32_t link) -> auto { recursionlessTree->Free(link); }, &recursionlessTree->Root, [&]() -> auto { return recursionlessTree->Count(); }, 200);
        auto avlTree = std::make_unique<DynamicSizedAndThreadedAVLBalancedTree<10000, std::uint32_t>>();
        TestExtensions::TestMultipleCreationsAndDeletions<DynamicSizedAndThreadedAVLBalancedTree<10000, std::uint32_t>, std::uint32_t>(*avlTree, [&]() -> auto { return avlTree->Allocate(); }, [&](std::uint32_t link) -> auto { avlTree->Free(link); }, &avlTree->Root, [&]() -> auto { return avlTree->Count(); }, 200);
    }

    TEST(PolymorphismTests, StaticAndDynamicSizeBalancedTreesAreTheSame)
    {
        using namespace Polymorphism;
        BothVersionsBuildTheSameTree<SizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>>();
    }

    TEST(PolymorphismTests, StaticAndDynamicRecursionlessSizeBalancedTreesAreTheSame)
    {
        using namespace Polymorphism;
        BothVersionsBuildTheSameTree<RecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicRecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>>();
    }

    TEST(PolymorphismTests, StaticAndDynamicSizedAndThreadedAVLBalancedTreesAreTheSame)
    {
        using namespace Polymorphism;
        BothVersionsBuildTheSameTree<SizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>>();
    }

    TEST(PolymorphismTests, DynamicTreesReportBrokenSizes)
    {
        using namespace Polymorphism;
        DynamicTreeReportsABrokenSize<DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizeBalancedTreeMethods<std::uint32_t>>();
        DynamicTreeReportsABrokenSize<DynamicRecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicRecursionlessSizeBalancedTreeMethods<std::uint32_t>>();
        DynamicTreeReportsABrokenSize<DynamicSizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizedAndThreadedAVLBalancedTreeMethods<std::uint32_t>>();
    }

    TEST(PolymorphismTests, StaticAndDynamicListsAreTheSame)
    {
        using namespace Polymorphism;
        using namespace DoublyLinkedList;
        auto absolute = [](auto& list) { return Absolute(list); };
        auto relative = [](auto& list) { return Relative(list); };
        BothVersionsBuildTheSameList<AbsoluteCircularDoublyLinkedList<Capacity>, DynamicAbsoluteCircularDoublyLinkedList<Capacity>>(absolute);
        BothVersionsBuildTheSameList<AbsoluteOpenDoublyLinkedList<Capacity>, DynamicAbsoluteOpenDoublyLinkedList<Capacity>>(absolute);
        BothVersionsBuildTheSameList<RelativeCircularDoublyLinkedList<Capacity, Heads>, DynamicRelativeCircularDoublyLinkedList<Capacity, Heads>>(relative);
        BothVersionsBuildTheSameList<RelativeOpenDoublyLinkedList<Capacity, Heads>, DynamicRelativeOpenDoublyLinkedList<Capacity, Heads>>(relative);
    }

    TEST(PolymorphismTests, DynamicListsAreUsableThroughTheirMethods)
    {
        using namespace Polymorphism;
        using namespace DoublyLinkedList;
        std::unique_ptr<DynamicAbsoluteOpenDoublyLinkedListMethods<std::uint32_t>> absolute = std::make_unique<DynamicAbsoluteOpenDoublyLinkedList<Capacity>>();
        auto& absoluteStorage = static_cast<DynamicAbsoluteOpenDoublyLinkedList<Capacity>&>(*absolute);
        absolute->AttachAsFirst(2);
        absolute->AttachBefore(2, 1);
        absolute->AttachAsLast(3);
        AssertEqual({ 1, 2, 3 }, ListView<DynamicAbsoluteOpenDoublyLinkedList<Capacity>, false>{ &absoluteStorage, 0 });
        absolute->Detach(2);
        AssertEqual({ 1, 3 }, ListView<DynamicAbsoluteOpenDoublyLinkedList<Capacity>, false>{ &absoluteStorage, 0 });
        std::unique_ptr<DynamicRelativeCircularDoublyLinkedListMethods<std::uint32_t>> relative = std::make_unique<DynamicRelativeCircularDoublyLinkedList<Capacity, Heads>>();
        auto& relativeStorage = static_cast<DynamicRelativeCircularDoublyLinkedList<Capacity, Heads>&>(*relative);
        relative->AttachAsFirst(1, 5);
        relative->AttachAfter(1, 5, 6);
        AssertEqual({ 5, 6 }, ListView<DynamicRelativeCircularDoublyLinkedList<Capacity, Heads>, true>{ &relativeStorage, 1 });
        AssertEqual({}, ListView<DynamicRelativeCircularDoublyLinkedList<Capacity, Heads>, true>{ &relativeStorage, 0 });
    }

    TEST(PolymorphismTests, OneCompiledAlgorithmWorksOnStoragesChosenAtRunTime)
    {
        using namespace Polymorphism;
        for (auto inArray : { true, false })
        {
            std::unique_ptr<DynamicSizeBalancedTreeMethods<std::uint32_t>> tree = MakeTree(inArray);
            std::uint32_t root = 0;
            for (std::uint32_t node = 1; node < 200; node++)
            {
                tree->Attach(&root, node);
            }
            tree->ValidateSizes(root);
            for (std::uint32_t node = 1; node < 200; node += 2)
            {
                tree->Detach(&root, node);
            }
            tree->ValidateSizes(root);
            for (std::uint32_t node = 1; node < 200; node++)
            {
                ASSERT_EQ(node % 2 == 0, tree->Contains(node, root)) << "node " << node << (inArray ? " in the array" : " in the deque");
            }
        }
        DequeSizeBalancedTree deque;
        std::uint32_t root = 0;
        deque.Attach(&root, 7);
        ASSERT_EQ(8u, deque.Capacity());
    }

    /// <summary>
    /// <para>A class derived from a dynamic tree overrides the same members as a class derived from a C# tree, and every operation called through the dynamic methods reaches the overrides.</para>
    /// <para>Наследник динамического дерева переопределяет те же члены, что и наследник дерева C#, и каждая операция, вызванная через динамические методы, доходит до переопределений.</para>
    /// </summary>
    TEST(PolymorphismTests, DerivedDynamicTreesOverrideTheVirtualMembers)
    {
        using namespace Polymorphism;
        DerivedTreeOverridesTheVirtualMembers<DynamicSizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizeBalancedTreeMethods<std::uint32_t>>();
        DerivedTreeOverridesTheVirtualMembers<DynamicRecursionlessSizeBalancedTree<TreeCapacity, std::uint32_t>, DynamicRecursionlessSizeBalancedTreeMethods<std::uint32_t>>();
        DerivedTreeOverridesTheVirtualMembers<DynamicSizedAndThreadedAVLBalancedTree<TreeCapacity, std::uint32_t>, DynamicSizedAndThreadedAVLBalancedTreeMethods<std::uint32_t>>();
    }
}
