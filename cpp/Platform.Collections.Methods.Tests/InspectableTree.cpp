namespace Platform::Collections::Methods::Tests
{
    /// <summary>
    /// <para>A test tree that the tests can inspect: it inherits the plain tree TTree, counts rotations and size reads, compares nodes by node >> KeyShift and exposes the protected helpers. Only this inheritor pays for the inspection; the plain trees do not.</para>
    /// <para>Тестовое дерево, которое тесты могут исследовать: оно наследует простое дерево TTree, считает повороты и чтения размеров, сравнивает узлы по node >> KeyShift и открывает защищённые вспомогательные методы. За исследование платит только этот наследник; простые деревья не платят.</para>
    /// </summary>
    /// <remarks>
    /// <para>CRTP resolves the library calls at compile time, so shadowing GetSize, LeftRotate and RightRotate here counts every call the library makes without any virtual function.</para>
    /// <para>CRTP разрешает вызовы библиотеки во время компиляции, поэтому скрытие GetSize, LeftRotate и RightRotate здесь учитывает каждый вызов библиотеки без виртуальных функций.</para>
    /// </remarks>
    /// <typeparam name="TTree">
    /// <para>The plain tree template to inspect: SizeBalancedTreeBase, RecursionlessSizeBalancedTreeBase or SizedAndThreadedAVLBalancedTreeBase.</para>
    /// <para>Шаблон простого дерева для исследования: SizeBalancedTreeBase, RecursionlessSizeBalancedTreeBase или SizedAndThreadedAVLBalancedTreeBase.</para>
    /// </typeparam>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the null node 0.</para>
    /// <para>Число ячеек для узлов, включая нулевой узел 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
    /// </typeparam>
    template <template <typename, std::size_t, typename, typename...> typename TTree, std::size_t N, typename TElement> class InspectableTree : public TTree<InspectableTree<TTree, N, TElement>, N, TElement>
    {
        /// <summary>
        /// <para>The storage tree that this class extends with counters and inspection helpers.</para>
        /// <para>Дерево-хранилище, которое этот класс дополняет счётчиками и вспомогательными методами для проверки.</para>
        /// </summary>
        using base = TTree<InspectableTree<TTree, N, TElement>, N, TElement>;

        /// <summary>
        /// <para>The library tree methods that the storage tree derives from.</para>
        /// <para>Методы дерева из библиотеки, от которых наследуется дерево-хранилище.</para>
        /// </summary>
        using methods = typename base::base;

        /// <summary>
        /// <para>Lets the library tree methods call the overridden storage members of this class through this->object(), so that the counters see every access.</para>
        /// <para>Позволяет методам дерева из библиотеки вызывать переопределённые члены хранилища этого класса через this->object(), чтобы счётчики учитывали каждое обращение.</para>
        /// </summary>
        friend methods;

        // Lets SizedBinaryTreeMethodsBase, the base of the library tree methods, call the overridden storage members of this class through this->object().
        // Doxygen cannot tell which of the many members named base this declaration names and warns, so it skips the line.
        //! \cond
        friend typename methods::base;
        //! \endcond

        /// <summary>
        /// <para>The number of rotations made so far, both by the library and through RotateLeftWithBalance and RotateRightWithBalance.</para>
        /// <para>Число поворотов, выполненных до сих пор, как библиотекой, так и через RotateLeftWithBalance и RotateRightWithBalance.</para>
        /// </summary>
        public: std::int64_t Rotations = 0;

        /// <summary>
        /// <para>The number of times the library has read the size of a node through GetSize.</para>
        /// <para>Число раз, когда библиотека прочитала размер узла через GetSize.</para>
        /// </summary>
        public: std::int64_t SizeReads = 0;

        /// <summary>
        /// <para>Whether every rotation is also written to RotationLog.</para>
        /// <para>Записывается ли каждый поворот также в RotationLog.</para>
        /// </summary>
        public: bool LogRotations = false;

        /// <summary>
        /// <para>The log of the rotations made while LogRotations is set: "L" or "R" followed by the root of the rotated subtree, for example "L5".</para>
        /// <para>Журнал поворотов, выполненных, пока установлен LogRotations: "L" или "R", за которым следует корень повёрнутого поддерева, например "L5".</para>
        /// </summary>
        public: std::vector<std::string> RotationLog;

        /// <summary>
        /// <para>Nodes are compared by node >> KeyShift, so that tests can give several nodes the same key.</para>
        /// <para>Узлы сравниваются по node >> KeyShift, чтобы тесты могли дать нескольким узлам один ключ.</para>
        /// </summary>
        public: int KeyShift = 0;

        /// <summary>
        /// <para>Returns the left child of the node; for the AVL tree a thread is not a child.</para>
        /// <para>Возвращает левого потомка узла; для АВЛ-дерева нить не является потомком.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the left child, or 0 if there is none or the node is 0.</para>
        /// <para>Индекс левого потомка или 0, если его нет или узел равен 0.</para>
        /// </returns>
        public: TElement LeftOf(TElement node) { return node == 0 ? 0 : this->GetLeftOrDefault(node); }

        /// <summary>
        /// <para>Returns the right child of the node; for the AVL tree a thread is not a child.</para>
        /// <para>Возвращает правого потомка узла; для АВЛ-дерева нить не является потомком.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the right child, or 0 if there is none or the node is 0.</para>
        /// <para>Индекс правого потомка или 0, если его нет или узел равен 0.</para>
        /// </returns>
        public: TElement RightOf(TElement node) { return node == 0 ? 0 : this->GetRightOrDefault(node); }

        /// <summary>
        /// <para>Returns the size of the subtree rooted at the node, without counting a size read.</para>
        /// <para>Возвращает размер поддерева с корнем в узле, не учитывая чтение размера.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree, or 0 for the node 0.</para>
        /// <para>Число узлов в поддереве или 0 для узла 0.</para>
        /// </returns>
        public: TElement SizeOf(TElement node) { return this->GetSizeOrZero(node); }

        /// <summary>
        /// <para>Returns the next node in key order as the library finds it: the AVL tree follows its threads, the size balanced trees look only in the right subtree.</para>
        /// <para>Возвращает следующий по порядку ключей узел так, как его находит библиотека: АВЛ-дерево следует своим нитям, деревья, сбалансированные по размеру, ищут только в правом поддереве.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the next node, or 0 if there is none.</para>
        /// <para>Индекс следующего узла или 0, если его нет.</para>
        /// </returns>
        public: TElement NextOf(TElement node) { return this->GetNext(node); }

        /// <summary>
        /// <para>Returns the previous node in key order as the library finds it: the AVL tree follows its threads, the size balanced trees look only in the left subtree.</para>
        /// <para>Возвращает предыдущий по порядку ключей узел так, как его находит библиотека: АВЛ-дерево следует своим нитям, деревья, сбалансированные по размеру, ищут только в левом поддереве.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the previous node, or 0 if there is none.</para>
        /// <para>Индекс предыдущего узла или 0, если его нет.</para>
        /// </returns>
        public: TElement PreviousOf(TElement node) { return this->GetPrevious(node); }

        /// <summary>
        /// <para>Returns the leftmost node of the subtree rooted at the node.</para>
        /// <para>Возвращает самый левый узел поддерева с корнем в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the node with the smallest key in the subtree.</para>
        /// <para>Индекс узла с наименьшим ключом в поддереве.</para>
        /// </returns>
        public: TElement LeftestOf(TElement node) { return this->GetLeftest(node); }

        /// <summary>
        /// <para>Returns the rightmost node of the subtree rooted at the node.</para>
        /// <para>Возвращает самый правый узел поддерева с корнем в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the node with the largest key in the subtree.</para>
        /// <para>Индекс узла с наибольшим ключом в поддереве.</para>
        /// </returns>
        public: TElement RightestOf(TElement node) { return this->GetRightest(node); }

        /// <summary>
        /// <para>Returns the balance of an AVL node.</para>
        /// <para>Возвращает показатель баланса узла АВЛ-дерева.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the right subtree minus the height of the left subtree.</para>
        /// <para>Высота правого поддерева минус высота левого поддерева.</para>
        /// </returns>
        public: std::int8_t BalanceOf(TElement node) { return this->GetBalance(node); }

        /// <summary>
        /// <para>Determines whether the left link of an AVL node is a child rather than a thread.</para>
        /// <para>Определяет, является ли левая ссылка узла АВЛ-дерева потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the node has a left child; otherwise, false.</para>
        /// <para>true, если у узла есть левый потомок; иначе false.</para>
        /// </returns>
        public: bool LeftIsChildOf(TElement node) { return this->GetLeftIsChild(node); }

        /// <summary>
        /// <para>Determines whether the right link of an AVL node is a child rather than a thread.</para>
        /// <para>Определяет, является ли правая ссылка узла АВЛ-дерева потомком, а не нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the node has a right child; otherwise, false.</para>
        /// <para>true, если у узла есть правый потомок; иначе false.</para>
        /// </returns>
        public: bool RightIsChildOf(TElement node) { return this->GetRightIsChild(node); }

        /// <summary>
        /// <para>Returns the raw left link of an AVL node: the left child or, when there is no left child, the thread to the previous node.</para>
        /// <para>Возвращает необработанную левую ссылку узла АВЛ-дерева: левого потомка или, если левого потомка нет, нить к предыдущему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the left child or of the previous node, or 0.</para>
        /// <para>Индекс левого потомка или предыдущего узла, или 0.</para>
        /// </returns>
        public: TElement LeftLinkOf(TElement node) { return this->GetLeft(node); }

        /// <summary>
        /// <para>Returns the raw right link of an AVL node: the right child or, when there is no right child, the thread to the next node.</para>
        /// <para>Возвращает необработанную правую ссылку узла АВЛ-дерева: правого потомка или, если правого потомка нет, нить к следующему узлу.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the right child or of the next node, or 0.</para>
        /// <para>Индекс правого потомка или следующего узла, или 0.</para>
        /// </returns>
        public: TElement RightLinkOf(TElement node) { return this->GetRight(node); }

        /// <summary>
        /// <para>Counts and logs a left rotation, then rotates the AVL subtree to the left and updates the balances and threads.</para>
        /// <para>Учитывает и записывает в журнал левый поворот, затем поворачивает поддерево АВЛ-дерева влево и обновляет показатели баланса и нити.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree to rotate.</para>
        /// <para>Корень поворачиваемого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        public: TElement RotateLeftWithBalance(TElement node)
        {
            this->CountRotation("L", node);
            return this->LeftRotateWithBalance(node);
        }

        /// <summary>
        /// <para>Counts and logs a right rotation, then rotates the AVL subtree to the right and updates the balances and threads.</para>
        /// <para>Учитывает и записывает в журнал правый поворот, затем поворачивает поддерево АВЛ-дерева вправо и обновляет показатели баланса и нити.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree to rotate.</para>
        /// <para>Корень поворачиваемого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        public: TElement RotateRightWithBalance(TElement node)
        {
            this->CountRotation("R", node);
            return this->RightRotateWithBalance(node);
        }

        /// <summary>
        /// <para>Rebuilds the size balanced tree into a complete tree with the same nodes.</para>
        /// <para>Перестраивает дерево, сбалансированное по размеру, в полное дерево с теми же узлами.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree to rebuild.</para>
        /// <para>Корень перестраиваемого дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The root of the rebuilt tree.</para>
        /// <para>Корень перестроенного дерева.</para>
        /// </returns>
        public: TElement Rebuild(TElement root)
        {
            this->RebuildComplete(&root);
            return root;
        }

        /// <summary>
        /// <para>Brings the library's LeftRotate overloads into scope next to the counting overload below.</para>
        /// <para>Вводит перегрузки LeftRotate библиотеки в область видимости рядом с учитывающей перегрузкой ниже.</para>
        /// </summary>
        public: using base::LeftRotate;

        /// <summary>
        /// <para>Brings the library's RightRotate overloads into scope next to the counting overload below.</para>
        /// <para>Вводит перегрузки RightRotate библиотеки в область видимости рядом с учитывающей перегрузкой ниже.</para>
        /// </summary>
        public: using base::RightRotate;

        /// <summary>
        /// <para>Counts and logs a left rotation, then lets the library rotate the subtree to the left.</para>
        /// <para>Учитывает и записывает в журнал левый поворот, затем позволяет библиотеке повернуть поддерево влево.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree to rotate.</para>
        /// <para>Корень поворачиваемого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        public: TElement LeftRotate(TElement root)
        {
            this->CountRotation("L", root);
            return base::LeftRotate(root);
        }

        /// <summary>
        /// <para>Counts and logs a right rotation, then lets the library rotate the subtree to the right.</para>
        /// <para>Учитывает и записывает в журнал правый поворот, затем позволяет библиотеке повернуть поддерево вправо.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree to rotate.</para>
        /// <para>Корень поворачиваемого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        public: TElement RightRotate(TElement root)
        {
            this->CountRotation("R", root);
            return base::RightRotate(root);
        }

        /// <summary>
        /// <para>Writes a node directly, so that tests can build trees that other code could have built.</para>
        /// <para>Записывает узел напрямую, чтобы тесты могли строить деревья, которые мог построить другой код.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node to write.</para>
        /// <para>Индекс записываемого узла.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left link of the node.</para>
        /// <para>Новая левая ссылка узла.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right link of the node.</para>
        /// <para>Новая правая ссылка узла.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size of the node, which is not checked.</para>
        /// <para>Новый размер узла, который не проверяется.</para>
        /// </param>
        public: void SetNode(TElement node, TElement left, TElement right, TElement size)
        {
            this->SetLeft(node, left);
            this->SetRight(node, right);
            this->SetSize(node, size);
        }

        /// <summary>
        /// <para>Writes an AVL node directly, so that tests can build trees that break the rules of the AVL tree.</para>
        /// <para>Записывает узел АВЛ-дерева напрямую, чтобы тесты могли строить деревья, нарушающие правила АВЛ-дерева.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left link: the left child, or the previous node when leftIsChild is false.</para>
        /// <para>Новая левая ссылка: левый потомок или предыдущий узел, если leftIsChild равен false.</para>
        /// </param>
        /// <param name="leftIsChild">
        /// <para>Whether the left link points to a child rather than a thread.</para>
        /// <para>Указывает ли левая ссылка на потомка, а не на нить.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right link: the right child, or the next node when rightIsChild is false.</para>
        /// <para>Новая правая ссылка: правый потомок или следующий узел, если rightIsChild равен false.</para>
        /// </param>
        /// <param name="rightIsChild">
        /// <para>Whether the right link points to a child rather than a thread.</para>
        /// <para>Указывает ли правая ссылка на потомка, а не на нить.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size of the node, which is not checked.</para>
        /// <para>Новый размер узла, который не проверяется.</para>
        /// </param>
        /// <param name="balance">
        /// <para>The new balance of the node, which is not checked.</para>
        /// <para>Новый баланс узла, который не проверяется.</para>
        /// </param>
        public: void SetNode(TElement node, TElement left, bool leftIsChild, TElement right, bool rightIsChild, TElement size, std::int8_t balance)
        {
            this->SetLeft(node, left);
            this->SetLeftIsChild(node, leftIsChild);
            this->SetRight(node, right);
            this->SetRightIsChild(node, rightIsChild);
            this->SetSize(node, size);
            this->SetBalance(node, balance);
        }

        /// <summary>
        /// <para>Writes the left link of the node directly and keeps its flag, so that tests can break a thread.</para>
        /// <para>Записывает левую ссылку узла напрямую, сохраняя её флаг, чтобы тесты могли сломать нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left link, which is not checked.</para>
        /// <para>Новая левая ссылка, которая не проверяется.</para>
        /// </param>
        public: void SetLeftLinkOf(TElement node, TElement left) { this->SetLeft(node, left); }

        /// <summary>
        /// <para>Writes the right link of the node directly and keeps its flag, so that tests can break a thread.</para>
        /// <para>Записывает правую ссылку узла напрямую, сохраняя её флаг, чтобы тесты могли сломать нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right link, which is not checked.</para>
        /// <para>Новая правая ссылка, которая не проверяется.</para>
        /// </param>
        public: void SetRightLinkOf(TElement node, TElement right) { this->SetRight(node, right); }

        /// <summary>
        /// <para>Writes the balance of the node directly, so that tests can break it.</para>
        /// <para>Записывает баланс узла напрямую, чтобы тесты могли его сломать.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="balance">
        /// <para>The new balance, which is not checked.</para>
        /// <para>Новый баланс, который не проверяется.</para>
        /// </param>
        public: void SetBalanceOf(TElement node, std::int8_t balance) { this->SetBalance(node, balance); }

        /// <summary>
        /// <para>Writes the size of the node directly, so that tests can break it.</para>
        /// <para>Записывает размер узла напрямую, чтобы тесты могли его сломать.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node to change.</para>
        /// <para>Изменяемый узел.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new size, which is not checked.</para>
        /// <para>Новый размер, который не проверяется.</para>
        /// </param>
        public: void SetSizeOf(TElement node, TElement size) { this->SetSize(node, size); }

        /// <summary>
        /// <para>Determines whether the key of the first node, node >> KeyShift, is less than the key of the second node.</para>
        /// <para>Определяет, меньше ли ключ первого узла, node >> KeyShift, чем ключ второго узла.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the first node goes to the left of the second; otherwise, false.</para>
        /// <para>true, если первый узел располагается слева от второго; иначе false.</para>
        /// </returns>
        protected: bool FirstIsToTheLeftOfSecond(TElement first, TElement second) { return (first >> KeyShift) < (second >> KeyShift); }

        /// <summary>
        /// <para>Determines whether the key of the first node, node >> KeyShift, is greater than the key of the second node.</para>
        /// <para>Определяет, больше ли ключ первого узла, node >> KeyShift, чем ключ второго узла.</para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para>true if the first node goes to the right of the second; otherwise, false.</para>
        /// <para>true, если первый узел располагается справа от второго; иначе false.</para>
        /// </returns>
        protected: bool FirstIsToTheRightOfSecond(TElement first, TElement second) { return (first >> KeyShift) > (second >> KeyShift); }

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
        /// <para>Counts a size read in SizeReads and returns the size of the node.</para>
        /// <para>Учитывает чтение размера в SizeReads и возвращает размер узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree rooted at the node.</para>
        /// <para>Число узлов в поддереве с корнем в узле.</para>
        /// </returns>
        protected: TElement GetSize(TElement node)
        {
            SizeReads++;
            return base::GetSize(node);
        }

        private: void CountRotation(const char* direction, TElement root)
        {
            Rotations++;
            if (LogRotations)
            {
                RotationLog.push_back(direction + std::to_string(root));
            }
        }
    };

    /// <summary>
    /// <para>The inspectable recursive size balanced tree with N node slots (including the null node 0) and node indices of type TElement.</para>
    /// <para>Исследуемое рекурсивное дерево, сбалансированное по размеру, с N ячейками для узлов (включая нулевой узел 0) и индексами узлов типа TElement.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the null node 0.</para>
    /// <para>Число ячеек для узлов, включая нулевой узел 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> using InspectableSizeBalancedTree = InspectableTree<SizeBalancedTreeBase, N, TElement>;

    /// <summary>
    /// <para>The inspectable recursionless size balanced tree with N node slots (including the null node 0) and node indices of type TElement.</para>
    /// <para>Исследуемое нерекурсивное дерево, сбалансированное по размеру, с N ячейками для узлов (включая нулевой узел 0) и индексами узлов типа TElement.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the null node 0.</para>
    /// <para>Число ячеек для узлов, включая нулевой узел 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> using InspectableRecursionlessSizeBalancedTree = InspectableTree<RecursionlessSizeBalancedTreeBase, N, TElement>;

    /// <summary>
    /// <para>The inspectable sized and threaded AVL tree with N node slots (including the null node 0) and node indices of type TElement.</para>
    /// <para>Исследуемое АВЛ-дерево с размерами и нитями, с N ячейками для узлов (включая нулевой узел 0) и индексами узлов типа TElement.</para>
    /// </summary>
    /// <typeparam name="N">
    /// <para>The number of node slots, including the null node 0.</para>
    /// <para>Число ячеек для узлов, включая нулевой узел 0.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
    /// </typeparam>
    template <std::size_t N, typename TElement> using InspectableSizedAndThreadedAVLBalancedTree = InspectableTree<SizedAndThreadedAVLBalancedTreeBase, N, TElement>;
}
