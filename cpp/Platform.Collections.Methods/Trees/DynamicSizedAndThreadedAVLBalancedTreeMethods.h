namespace Platform::Collections::Methods::Trees
{
    /// <summary>
    /// <para>The sized and threaded AVL tree with dynamic polymorphism: SizedAndThreadedAVLBalancedTreeMethods is instantiated with this class as TSelf, so every call of the algorithm to the storage of the nodes is a virtual call of one of the pure virtual accessors below. Inherit it and override the accessors.</para>
    /// <para>АВЛ-дерево с размерами и нитями с динамическим полиморфизмом: SizedAndThreadedAVLBalancedTreeMethods инстанцируется с этим классом в качестве TSelf, поэтому каждый вызов алгоритмом хранилища узлов — виртуальный вызов одного из чисто виртуальных методов доступа ниже. Унаследуйте его и переопределите методы доступа.</para>
    /// </summary>
    /// <remarks>
    /// <para>See DynamicSizedBinaryTreeMethods for the trade-off between static and dynamic polymorphism. The threaded tree never takes the address of a link, so it needs no GetLeftReference and GetRightReference.</para>
    /// <para>Компромисс между статическим и динамическим полиморфизмом описан в DynamicSizedBinaryTreeMethods. Прошитое дерево никогда не берёт адрес ссылки, поэтому ему не нужны GetLeftReference и GetRightReference.</para>
    /// <para>As in DynamicSizedBinaryTreeMethods, the members that are virtual in C# (GetLeftOrDefault, GetRightOrDefault, GetRightest, GetLeftest, GetNext, GetPrevious, Contains, ClearNode, BeforeAttach, AttachCore, AfterAttach, DetachCore, ValidateTree and PrintNode) are virtual here, and PrintNodeValue is pure virtual.</para>
    /// <para>Как в DynamicSizedBinaryTreeMethods, члены, виртуальные в C# (GetLeftOrDefault, GetRightOrDefault, GetRightest, GetLeftest, GetNext, GetPrevious, Contains, ClearNode, BeforeAttach, AttachCore, AfterAttach, DetachCore, ValidateTree и PrintNode), здесь виртуальные, а PrintNodeValue — чисто виртуальный.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TElement> class DynamicSizedAndThreadedAVLBalancedTreeMethods : public SizedAndThreadedAVLBalancedTreeMethods<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>
    {
        /// <summary>
        /// <para>The static methods class that this class instantiates with itself as TSelf.</para>
        /// <para>Класс статических методов, который этот класс инстанцирует с собой в качестве TSelf.</para>
        /// </summary>
        public: using base = SizedAndThreadedAVLBalancedTreeMethods<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>;
        /// <summary>
        /// <para>Lets the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет статическим методам вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend base;
        /// <summary>
        /// <para>Lets the common base of the static methods call the protected accessors of this class through this->object().</para>
        /// <para>Позволяет общей основе статических методов вызывать защищённые методы доступа этого класса через this->object().</para>
        /// </summary>
        friend SizedBinaryTreeMethodsBase<DynamicSizedAndThreadedAVLBalancedTreeMethods<TElement>, TElement>;

        /// <summary>
        /// <para>Destroys the storage through a pointer to these methods.</para>
        /// <para>Уничтожает хранилище через указатель на эти методы.</para>
        /// </summary>
        public: virtual ~DynamicSizedAndThreadedAVLBalancedTreeMethods() = default;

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
        protected: virtual std::int8_t GetBalance(TElement node) = 0;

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
        protected: virtual bool GetLeftIsChild(TElement node) = 0;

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
        protected: virtual bool GetRightIsChild(TElement node) = 0;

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
        /// <para>Sets the balance of the node.</para>
        /// <para>Устанавливает показатель баланса узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <param name="value">
        /// <para>The height of the right subtree minus the height of the left subtree, from -2 to 2.</para>
        /// <para>Высота правого поддерева минус высота левого поддерева, от -2 до 2.</para>
        /// </param>
        protected: virtual void SetBalance(TElement node, std::int8_t value) = 0;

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
        /// <para>true, если левая ссылка — потомок; false, если это нить.</para>
        /// </param>
        protected: virtual void SetLeftIsChild(TElement node, bool value) = 0;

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
        /// <para>true, если правая ссылка — потомок; false, если это нить.</para>
        /// </param>
        protected: virtual void SetRightIsChild(TElement node, bool value) = 0;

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
}
