namespace Platform::Collections::Methods::Trees
{
    /// <summary>
    /// <para>Dynamic polymorphism for a size balanced tree: TMethods (SizeBalancedTreeMethods or RecursionlessSizeBalancedTreeMethods) is instantiated with this class as TSelf, so every call of the algorithm to the storage of the nodes is a virtual call of one of the pure virtual accessors below.</para>
    /// <para>Динамический полиморфизм для дерева, сбалансированного по размеру: TMethods (SizeBalancedTreeMethods или RecursionlessSizeBalancedTreeMethods) инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища узлов — виртуальный вызов одного из чисто виртуальных методов доступа ниже.</para>
    /// </summary>
    /// <remarks>
    /// <para>The algorithm is the same code as with static polymorphism (CRTP), where TSelf is the most derived class and every accessor call is resolved and usually inlined at compile time. Choose this class when the storage is chosen at run time or has to be used through a pointer to a base class; it costs an indirect call for every access of a node and a virtual table pointer per tree.</para>
    /// <para>Алгоритм — тот же код, что и при статическом полиморфизме (CRTP), где TSelf — самый производный класс, и каждый вызов метода доступа разрешается и обычно встраивается во время компиляции. Выбирайте этот класс, если хранилище выбирается во время выполнения или должно использоваться через указатель на базовый класс; он стоит косвенного вызова при каждом обращении к узлу и указателя на таблицу виртуальных методов в каждом дереве.</para>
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
