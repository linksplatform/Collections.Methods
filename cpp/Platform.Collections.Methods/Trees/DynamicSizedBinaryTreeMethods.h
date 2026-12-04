namespace Platform::Collections::Methods::Trees
{
    /// <summary>
    /// <para>Dynamic polymorphism for a size balanced tree: TMethods (SizeBalancedTreeMethods or RecursionlessSizeBalancedTreeMethods) is instantiated with this class as TSelf, so every call of the algorithm to the storage of the nodes is a virtual call of one of the pure virtual accessors below.</para>
    /// <para>Динамический полиморфизм для дерева, сбалансированного по размеру: TMethods (SizeBalancedTreeMethods или RecursionlessSizeBalancedTreeMethods) инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища узлов — виртуальный вызов одного из чисто виртуальных методов доступа ниже.</para>
    /// </summary>
    /// <remarks>
    /// <para>The algorithm is the same code as with static polymorphism (CRTP), where TSelf is the most derived class and every accessor call is resolved and usually inlined at compile time. Choose this class when the storage is chosen at run time or has to be used through a pointer to a base class; it costs an indirect call for every access of a node and a virtual table pointer per tree.</para>
    /// <para>Алгоритм — тот же код, что и при статическом полиморфизме (CRTP), где TSelf — самый производный класс, и каждый вызов метода доступа разрешается и обычно встраивается во время компиляции. Выбирайте этот класс, если хранилище выбирается во время выполнения или должно использоваться через указатель на базовый класс; он стоит косвенного вызова при каждом обращении к узлу и указателя на таблицу виртуальных методов в каждом дереве.</para>
    /// <para>Like the virtual members of the C# SizedBinaryTreeMethodsBase, GetLeftOrDefault, GetRightOrDefault, GetRightest, GetLeftest, GetNext, GetPrevious, Contains, ClearNode, BeforeAttach, AttachCore, AfterAttach, DetachCore, ValidateTree and PrintNode are virtual here and call the static methods, so an inheritor can override them as in C#; PrintNodeValue is pure virtual, as it is abstract in C#.</para>
    /// <para>Как виртуальные члены SizedBinaryTreeMethodsBase в C#, GetLeftOrDefault, GetRightOrDefault, GetRightest, GetLeftest, GetNext, GetPrevious, Contains, ClearNode, BeforeAttach, AttachCore, AfterAttach, DetachCore, ValidateTree и PrintNode здесь виртуальные и вызывают статические методы, поэтому наследник может переопределить их, как в C#; PrintNodeValue — чисто виртуальный, как абстрактный в C#.</para>
    /// </remarks>
    /// <typeparam name="TMethods">
    /// <para>The class template of the static tree methods, SizeBalancedTreeMethods or RecursionlessSizeBalancedTreeMethods, which is instantiated with this class as TSelf.</para>
    /// <para>Шаблон класса статических методов дерева, SizeBalancedTreeMethods или RecursionlessSizeBalancedTreeMethods, который инстанцируется с этим классом в качестве TSelf.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <template <typename ...> class TMethods, typename TElement> class DynamicSizedBinaryTreeMethods : public TMethods<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>
    {
        /// <summary>
        /// <para>The static methods class that this class instantiates with itself as TSelf.</para>
        /// <para>Класс статических методов, который этот класс инстанцирует с собой в качестве TSelf.</para>
        /// </summary>
        public: using base = TMethods<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>;
        /// <summary>
        /// <para>Lets the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет статическим методам вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend base;
        /// <summary>
        /// <para>Lets the common base of the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет общей основе статических методов вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend SizedBinaryTreeMethodsBase<DynamicSizedBinaryTreeMethods<TMethods, TElement>, TElement>;

        /// <summary>
        /// <para>Destroys the storage through a pointer to these methods.</para>
        /// <para>Уничтожает хранилище через указатель на эти методы.</para>
        /// </summary>
        public: virtual ~DynamicSizedBinaryTreeMethods() = default;

        /// <summary>
        /// <para>Returns a pointer to the field that holds the left child of the node, so that the algorithm can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит левого потомка узла, чтобы алгоритм мог перепривязать его на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the left child field of the node.</para>
        /// <para>Указатель на поле левого потомка узла.</para>
        /// </returns>
        protected: virtual TElement* GetLeftReference(TElement node) = 0;

        /// <summary>
        /// <para>Returns a pointer to the field that holds the right child of the node, so that the algorithm can relink it in place.</para>
        /// <para>Возвращает указатель на поле, которое хранит правого потомка узла, чтобы алгоритм мог перепривязать его на месте.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The pointer to the right child field of the node.</para>
        /// <para>Указатель на поле правого потомка узла.</para>
        /// </returns>
        protected: virtual TElement* GetRightReference(TElement node) = 0;

        /// <summary>
        /// <para>Returns the left link of the node.</para>
        /// <para>Возвращает левую ссылку узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero if it has none; for a threaded tree without a left child, the thread to the previous node.</para>
        /// <para>Левый потомок узла или ноль, если его нет; для прошитого дерева без левого потомка — нить к предыдущему узлу.</para>
        /// </returns>
        protected: virtual TElement GetLeft(TElement node) = 0;

        /// <summary>
        /// <para>Returns the right link of the node.</para>
        /// <para>Возвращает правую ссылку узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero if it has none; for a threaded tree without a right child, the thread to the next node.</para>
        /// <para>Правый потомок узла или ноль, если его нет; для прошитого дерева без правого потомка — нить к следующему узлу.</para>
        /// </returns>
        protected: virtual TElement GetRight(TElement node) = 0;

        /// <summary>
        /// <para>Returns the size of the node: the number of nodes in its subtree, including the node itself.</para>
        /// <para>Возвращает размер узла: число узлов в его поддереве, включая сам узел.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree of the node.</para>
        /// <para>Размер поддерева узла.</para>
        /// </returns>
        protected: virtual TElement GetSize(TElement node) = 0;

        /// <summary>
        /// <para>Sets the left link of the node.</para>
        /// <para>Устанавливает левую ссылку узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread for a threaded tree, or zero.</para>
        /// <para>Новый левый потомок, нить для прошитого дерева или ноль.</para>
        /// </param>
        protected: virtual void SetLeft(TElement node, TElement left) = 0;

        /// <summary>
        /// <para>Sets the right link of the node.</para>
        /// <para>Устанавливает правую ссылку узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread for a threaded tree, or zero.</para>
        /// <para>Новый правый потомок, нить для прошитого дерева или ноль.</para>
        /// </param>
        protected: virtual void SetRight(TElement node, TElement right) = 0;

        /// <summary>
        /// <para>Sets the size of the node.</para>
        /// <para>Устанавливает размер узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of nodes in the subtree of the node, including the node itself.</para>
        /// <para>Новое число узлов в поддереве узла, включая сам узел.</para>
        /// </param>
        protected: virtual void SetSize(TElement node, TElement size) = 0;

        /// <summary>
        /// <para>Determines whether the key of the first node is less than the key of the second node.</para>
        /// <para>Определяет, меньше ли ключ первого узла, чем ключ второго узла.</para>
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
        /// <para>true if the first node belongs to the left of the second one; otherwise, false.</para>
        /// <para>true, если первый узел должен находиться слева от второго; иначе false.</para>
        /// </returns>
        protected: virtual bool FirstIsToTheLeftOfSecond(TElement first, TElement second) = 0;

        /// <summary>
        /// <para>Determines whether the key of the first node is greater than the key of the second node.</para>
        /// <para>Определяет, больше ли ключ первого узла, чем ключ второго узла.</para>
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
        /// <para>true if the first node belongs to the right of the second one; otherwise, false.</para>
        /// <para>true, если первый узел должен находиться справа от второго; иначе false.</para>
        /// </returns>
        protected: virtual bool FirstIsToTheRightOfSecond(TElement first, TElement second) = 0;

        /// <summary>
        /// <para>Returns the left child of the node, or zero if the node is zero or has no left child. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает левого потомка узла или ноль, если узел равен нулю или не имеет левого потомка. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        protected: virtual TElement GetLeftOrDefault(TElement node) { return base::GetLeftOrDefault(node); }

        /// <summary>
        /// <para>Returns the right child of the node, or zero if the node is zero or has no right child. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает правого потомка узла или ноль, если узел равен нулю или не имеет правого потомка. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node, or zero for no node.</para>
        /// <para>Узел или ноль, если узла нет.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        protected: virtual TElement GetRightOrDefault(TElement node) { return base::GetRightOrDefault(node); }

        /// <summary>
        /// <para>Returns the rightmost node of the subtree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает самый правый узел поддерева. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The node with the largest key in the subtree.</para>
        /// <para>Узел с наибольшим ключом в поддереве.</para>
        /// </returns>
        protected: virtual TElement GetRightest(TElement current) { return base::GetRightest(current); }

        /// <summary>
        /// <para>Returns the leftmost node of the subtree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает самый левый узел поддерева. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The node with the smallest key in the subtree.</para>
        /// <para>Узел с наименьшим ключом в поддереве.</para>
        /// </returns>
        protected: virtual TElement GetLeftest(TElement current) { return base::GetLeftest(current); }

        /// <summary>
        /// <para>Returns the node that follows the node in the key order within its subtree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает узел, следующий за узлом в порядке ключей в пределах его поддерева. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The next node.</para>
        /// <para>Следующий узел.</para>
        /// </returns>
        protected: virtual TElement GetNext(TElement node) { return base::GetNext(node); }

        /// <summary>
        /// <para>Returns the node that precedes the node in the key order within its subtree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Возвращает узел, предшествующий узлу в порядке ключей в пределах его поддерева. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The previous node.</para>
        /// <para>Предыдущий узел.</para>
        /// </returns>
        protected: virtual TElement GetPrevious(TElement node) { return base::GetPrevious(node); }

        /// <summary>
        /// <para>Checks whether the tree contains a node with the key of the node. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Проверяет, содержит ли дерево узел с ключом узла. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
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
        /// <para>True if the tree contains a node with the same key; otherwise, false.</para>
        /// <para>True, если дерево содержит узел с тем же ключом; иначе false.</para>
        /// </returns>
        public: virtual bool Contains(TElement node, TElement root) { return base::Contains(node, root); }

        /// <summary>
        /// <para>Clears the links and the size of the node. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Обнуляет ссылки и размер узла. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        protected: virtual void ClearNode(TElement node) { base::ClearNode(node); }

        /// <summary>
        /// <para>Is called at the start of every Attach, before the tree changes. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Вызывается в начале каждого Attach, до изменения дерева. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        protected: virtual void BeforeAttach() { base::BeforeAttach(); }

        /// <summary>
        /// <para>Inserts the node into a non-empty tree and rebalances the tree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Вставляет узел в непустое дерево и перебалансирует дерево. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree; it receives the new root when the root changes.</para>
        /// <para>Указатель на корень дерева; в него записывается новый корень, когда корень меняется.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        protected: virtual void AttachCore(TElement* root, TElement node) { base::AttachCore(root, node); }

        /// <summary>
        /// <para>Is called at the end of every Attach that succeeds. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Вызывается в конце каждого успешного Attach. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        protected: virtual void AfterAttach() { base::AfterAttach(); }

        /// <summary>
        /// <para>Removes the node from the tree and rebalances the tree. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Удаляет узел из дерева и перебалансирует дерево. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree; it receives the new root when the root changes.</para>
        /// <para>Указатель на корень дерева; в него записывается новый корень, когда корень меняется.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        protected: virtual void DetachCore(TElement* root, TElement node) { base::DetachCore(root, node); }

        /// <summary>
        /// <para>Throws an exception if the tree breaks one of its rules. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Выбрасывает исключение, если дерево нарушает одно из своих правил. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the tree breaks one of its rules.</para>
        /// <para>Если дерево нарушает одно из своих правил.</para>
        /// </exception>
        public: virtual void ValidateTree(TElement root) { base::ValidateTree(root); }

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
        public: std::string PrintNode(TElement node) { return base::PrintNode(node); }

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
        protected: void PrintNode(TElement node, std::string& sb) { base::PrintNode(node, sb); }

        /// <summary>
        /// <para>Appends the text of one node to the string. The base implementation calls the same method of the static methods; a derived class can override it, as in C#.</para>
        /// <para>Добавляет текст одного узла к строке. Базовая реализация вызывает тот же метод статических методов; производный класс может его переопределить, как в C#.</para>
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
        protected: virtual void PrintNode(TElement node, std::string& sb, int level) { base::PrintNode(node, sb, level); }

        /// <summary>
        /// <para>Appends the value of the node to its text in PrintNodes and PrintNode.</para>
        /// <para>Добавляет значение узла к его тексту в PrintNodes и PrintNode.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string that receives the text.</para>
        /// <para>Строка, которая получает текст.</para>
        /// </param>
        protected: virtual void PrintNodeValue(TElement node, std::string& sb) = 0;
    };

    /// <summary>
    /// <para>The recursive size balanced tree with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Рекурсивное дерево, сбалансированное по размеру, с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TElement> using DynamicSizeBalancedTreeMethods = DynamicSizedBinaryTreeMethods<SizeBalancedTreeMethods, TElement>;

    /// <summary>
    /// <para>The recursionless size balanced tree with dynamic polymorphism: inherit it and override the accessors.</para>
    /// <para>Нерекурсивное дерево, сбалансированное по размеру, с динамическим полиморфизмом: унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TElement> using DynamicRecursionlessSizeBalancedTreeMethods = DynamicSizedBinaryTreeMethods<RecursionlessSizeBalancedTreeMethods, TElement>;
}
