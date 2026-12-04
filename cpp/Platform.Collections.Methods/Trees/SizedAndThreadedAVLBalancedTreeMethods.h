namespace Platform::Collections::Methods::Trees
{
    template <typename ...> class SizedAndThreadedAVLBalancedTreeMethods;

    /// <summary>
    /// <para>Provides the methods of a threaded AVL tree whose nodes also keep the size of their subtrees, so the tree combines size, height balance (AVL) and threads.</para>
    /// <para>Предоставляет методы прошитого AVL-дерева, узлы которого также хранят размер своих поддеревьев, поэтому дерево сочетает размер, балансировку по высоте (AVL) и прошивку.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on: <a href="https://github.com/programmatom/TreeLib/blob/master/TreeLib/TreeLib/Generated/AVLTreeList.cs">TreeLib.AVLTreeList</a> by Thomas R. Lawrence (2016), which itself is based on: <a href="https://github.com/GNOME/glib/blob/master/glib/gtree.c">GNOME/glib/gtree</a> by Peter Mattis, Spencer Kimball, Josh MacDonald and the GLib Team; TreeLib attributes its threaded AVL tree to Maurizio Monge.</para>
    /// <para>Основано на: <a href="https://github.com/programmatom/TreeLib/blob/master/TreeLib/TreeLib/Generated/AVLTreeList.cs">TreeLib.AVLTreeList</a> Томаса Р. Лоуренса (2016), который, в свою очередь, основан на: <a href="https://github.com/GNOME/glib/blob/master/glib/gtree.c">GNOME/glib/gtree</a> Питера Маттиса, Спенсера Кимбалла, Джоша Макдональда и команды GLib; TreeLib называет автором своего прошитого АВЛ-дерева Маурицио Монге.</para>
    /// <para>The AVL tree was invented by Georgy Adelson-Velsky and Evgenii Landis: <a href="https://en.wikipedia.org/wiki/AVL_tree">"An algorithm for the organization of information"</a>, Doklady Akademii Nauk SSSR 146, 263–266 (1962). Threads in place of empty child links were introduced by Alan J. Perlis and Charles Thornton: <a href="https://doi.org/10.1145/367177.367202">"Symbol manipulation by threaded lists"</a>, Communications of the ACM 3(4), 195–204 (1960).</para>
    /// <para>АВЛ-дерево придумали Георгий Адельсон-Вельский и Евгений Ландис: <a href="https://en.wikipedia.org/wiki/AVL_tree">«Один алгоритм организации информации»</a>, Доклады Академии наук СССР 146, 263–266 (1962). Прошивку вместо пустых ссылок на потомков предложили Алан Перлис и Чарльз Торнтон: <a href="https://doi.org/10.1145/367177.367202">«Symbol manipulation by threaded lists»</a>, Communications of the ACM 3(4), 195–204 (1960).</para>
    /// <para>Every node keeps a balance, the height of its right subtree minus the height of its left subtree, and two flags that tell whether its left and right links point to children. A link that does not point to a child is a thread: the left one points to the previous node in key order and the right one to the next node (zero at the ends), so GetNext and GetPrevious need no stack. Besides the accessors described in SizedBinaryTreeMethodsBase, the derived class <typeparamref name="TSelf"/> implements GetBalance(node), SetBalance(node, value), GetLeftIsChild(node), SetLeftIsChild(node, value), GetRightIsChild(node) and SetRightIsChild(node, value). The path of an operation is kept in a fixed array on the stack, so the methods allocate nothing.</para>
    /// <para>Каждый узел хранит баланс, то есть высоту своего правого поддерева минус высоту левого поддерева, и два флага, которые показывают, указывают ли его левая и правая ссылки на потомков. Ссылка, которая не указывает на потомка, является нитью: левая указывает на предыдущий узел по порядку ключей, а правая — на следующий узел (ноль на концах), поэтому GetNext и GetPrevious не нуждаются в стеке. Помимо методов доступа, описанных в SizedBinaryTreeMethodsBase, производный класс <typeparamref name="TSelf"/> реализует GetBalance(node), SetBalance(node, value), GetLeftIsChild(node), SetLeftIsChild(node, value), GetRightIsChild(node) и SetRightIsChild(node, value). Путь операции хранится в массиве фиксированного размера на стеке, поэтому методы ничего не выделяют.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the nodes and implements their accessors and key comparison.</para>
    /// <para>Самый производный класс, который хранит узлы и реализует методы доступа к ним и сравнение ключей.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices and of the subtree sizes; zero means that there is no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов и размеров поддеревьев; ноль означает, что узла нет.</para>
    /// </typeparam>
    template <typename TSelf, typename TElement> class SizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement> : public SizedBinaryTreeMethodsBase<TSelf, TElement>
    {
        /// <summary>
        /// <para>The base class of these methods, SizedBinaryTreeMethodsBase&lt;TSelf, TElement&gt;; derived classes can name it as base::base, for example to befriend it.</para>
        /// <para>Базовый класс этих методов, SizedBinaryTreeMethodsBase&lt;TSelf, TElement&gt;; производные классы могут обращаться к нему как к base::base, например чтобы объявить его другом.</para>
        /// </summary>
        public: using base = SizedBinaryTreeMethodsBase<TSelf, TElement>;
        /// <summary>
        /// <para>Lets the base class call the protected members of these methods, such as AttachCore, DetachCore and the thread-aware GetLeftOrDefault and GetRightOrDefault, through this->object().</para>
        /// <para>Позволяет базовому классу вызывать защищённые члены этих методов, такие как AttachCore, DetachCore и учитывающие нити GetLeftOrDefault и GetRightOrDefault, через this->object().</para>
        /// </summary>
        friend base;

        private: inline static const std::int32_t _maxPath = 11 * sizeof(TElement) + 4;

        /// <summary>
        /// <para>Returns the rightmost node of the subtree, that is the node with the largest key, following only child links and not threads.</para>
        /// <para>Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом, проходя только по ссылкам на потомков, а не по нитям.</para>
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
            auto currentRight = this->object().GetRightOrDefault(current);
            while (currentRight != 0)
            {
                current = currentRight;
                currentRight = this->object().GetRightOrDefault(current);
            }
            return current;
        }

        /// <summary>
        /// <para>Returns the leftmost node of the subtree, that is the node with the smallest key, following only child links and not threads.</para>
        /// <para>Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом, проходя только по ссылкам на потомков, а не по нитям.</para>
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
            auto currentLeft = this->object().GetLeftOrDefault(current);
            while (currentLeft != 0)
            {
                current = currentLeft;
                currentLeft = this->object().GetLeftOrDefault(current);
            }
            return current;
        }

        /// <summary>
        /// <para>Determines whether the tree contains a node with the same key as the specified node, searching down from the root along child links only.</para>
        /// <para>Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, выполняя поиск вниз от корня только по ссылкам на потомков.</para>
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
                    root = this->object().GetLeftOrDefault(root);
                }
                else if (this->object().FirstIsToTheRightOfSecond(node, root))
                {
                    root = this->object().GetRightOrDefault(root);
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// <para>Increases the balance of the node by one, which means that its right subtree became one level higher relative to the left one.</para>
        /// <para>Увеличивает баланс узла на единицу, что означает, что его правое поддерево стало на один уровень выше относительно левого.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void IncrementBalance(TElement node) { this->object().SetBalance(node, (std::int8_t)(this->object().GetBalance(node) + 1)); }

        /// <summary>
        /// <para>Decreases the balance of the node by one, which means that its left subtree became one level higher relative to the right one.</para>
        /// <para>Уменьшает баланс узла на единицу, что означает, что его левое поддерево стало на один уровень выше относительно правого.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        protected: void DecrementBalance(TElement node) { this->object().SetBalance(node, (std::int8_t)(this->object().GetBalance(node) - 1)); }

        /// <summary>
        /// <para>Returns the left child of the node, or zero if the left link of the node is a thread.</para>
        /// <para>Возвращает левого потомка узла или ноль, если левая ссылка узла является нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node; zero if the node has no left child.</para>
        /// <para>Левый потомок узла; ноль, если у узла нет левого потомка.</para>
        /// </returns>
        protected: TElement GetLeftOrDefault(TElement node) { return this->object().GetLeftIsChild(node) ? this->object().GetLeft(node) : 0; }

        /// <summary>
        /// <para>Returns the right child of the node, or zero if the right link of the node is a thread.</para>
        /// <para>Возвращает правого потомка узла или ноль, если правая ссылка узла является нитью.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node; it must not be zero.</para>
        /// <para>Узел; он не должен быть равен нулю.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node; zero if the node has no right child.</para>
        /// <para>Правый потомок узла; ноль, если у узла нет правого потомка.</para>
        /// </returns>
        protected: TElement GetRightOrDefault(TElement node) { return this->object().GetRightIsChild(node) ? this->object().GetRight(node) : 0; }

        /// <summary>
        /// <para>Validates the whole tree like g_tree_node_check of GLib (https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388): the size and the balance of every node, the AVL property, the threads and the strict order of the nodes. A node without a left child keeps its previous node in the left link, and a node without a right child keeps its next node in the right link (zero at both ends).</para>
        /// <para>Проверяет всё дерево подобно g_tree_node_check из GLib: размер и баланс каждого узла, свойство АВЛ-дерева, нити и строгий порядок узлов. Узел без левого потомка хранит в левой ссылке предыдущий узел, а узел без правого потомка хранит в правой ссылке следующий узел (ноль на обоих концах).</para>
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
            if (root != 0)
            {
                this->ValidateNodes(root, previous);
                this->ValidateRightThread(previous, 0);
            }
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
        /// <para>Appends one node to the string as the base method does, and then a space, l if the left link is a child or L if it is a thread, r or R for the right link in the same way, another space and the balance of the node; like g_tree_node_dump of GLib, a thread that points to a node is printed as " &lt;" or " &gt;" followed by that node.</para>
        /// <para>Добавляет один узел к строке так же, как базовый метод, а затем пробел, l, если левая ссылка — потомок, или L, если она — нить, r или R для правой ссылки таким же образом, ещё один пробел и баланс узла; как в g_tree_node_dump из GLib, нить, указывающая на узел, печатается как " &lt;" или " &gt;" и этот узел.</para>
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
            base::PrintNode(node, sb, level);
            sb.push_back(' ');
            sb.push_back(this->object().GetLeftIsChild(node) ? 'l' : 'L');
            sb.push_back(this->object().GetRightIsChild(node) ? 'r' : 'R');
            sb.push_back(' ');
            sb.append(std::to_string(this->object().GetBalance(node)));
            // Like g_tree_node_dump of GLib: a thread is printed as "<" or ">" followed by the node it points to.
            if (!this->object().GetLeftIsChild(node) && this->object().GetLeft(node) != 0)
            {
                sb.append(" <");
                sb.append(std::to_string(this->object().GetLeft(node)));
            }
            if (!this->object().GetRightIsChild(node) && this->object().GetRight(node) != 0)
            {
                sb.append(" >");
                sb.append(std::to_string(this->object().GetRight(node)));
            }
        }

        /// <summary>
        /// <para>Validates the subtree in key order and returns its height. The previous node is the last node visited before.</para>
        /// <para>Проверяет поддерево в порядке ключей и возвращает его высоту. Предыдущий узел — последний посещённый перед ним узел.</para>
        /// </summary>
        private: int ValidateNodes(TElement node, TElement& previous)
        {
            auto leftHeight = 0;
            if (this->object().GetLeftIsChild(node))
            {
                leftHeight = this->ValidateNodes(this->object().GetLeft(node), previous);
            }
            else if (this->object().GetLeft(node) != previous)
            {
                throw std::runtime_error(std::string("Left thread of ").append(std::to_string(node)).append(" is not valid. Expected node: ").append(std::to_string(previous)).append(", actual node: ").append(std::to_string(this->object().GetLeft(node))).append("."));
            }
            if (previous != 0)
            {
                if (!this->object().FirstIsToTheLeftOfSecond(previous, node))
                {
                    throw std::runtime_error(std::string("Nodes ").append(std::to_string(previous)).append(" and ").append(std::to_string(node)).append(" are not in order."));
                }
                this->ValidateRightThread(previous, node);
            }
            previous = node;
            auto rightHeight = this->object().GetRightIsChild(node) ? this->ValidateNodes(this->object().GetRight(node), previous) : 0;
            auto expectedBalance = rightHeight - leftHeight;
            int balance = this->object().GetBalance(node);
            if (balance != expectedBalance)
            {
                throw std::runtime_error(std::string("Balance of ").append(std::to_string(node)).append(" is not valid. Expected balance: ").append(std::to_string(expectedBalance)).append(", actual balance: ").append(std::to_string(balance)).append("."));
            }
            if (balance < -1 || balance > 1)
            {
                throw std::runtime_error(std::string("Node ").append(std::to_string(node)).append(" is not AVL balanced. Balance: ").append(std::to_string(balance)).append("."));
            }
            return (leftHeight > rightHeight ? leftHeight : rightHeight) + 1;
        }

        private: void ValidateRightThread(TElement node, TElement next)
        {
            if (!this->object().GetRightIsChild(node) && this->object().GetRight(node) != next)
            {
                throw std::runtime_error(std::string("Right thread of ").append(std::to_string(node)).append(" is not valid. Expected node: ").append(std::to_string(next)).append(", actual node: ").append(std::to_string(this->object().GetRight(node))).append("."));
            }
        }

        /// <summary>
        /// <para>Inserts the node into the non-empty tree as a leaf: increases the sizes on the path, links the node with threads to its neighbours in key order, and then updates the balances from the bottom up, rotating where a balance reaches -2 or 2, until the height of a subtree stops changing.</para>
        /// <para>Вставляет узел в непустое дерево как лист: увеличивает размеры на пути, связывает узел нитями с его соседями по порядку ключей, а затем обновляет балансы снизу вверх, выполняя повороты там, где баланс достигает -2 или 2, пока высота поддерева не перестанет меняться.</para>
        /// </summary>
        /// <param name="root">
        /// <para>The pointer to the root of the tree, which must not be empty; it receives the new root when the root changes.</para>
        /// <para>Указатель на корень дерева, которое не должно быть пустым; в него записывается новый корень, когда корень меняется.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links, size, balance and flags must be zero (see ClearNode).</para>
        /// <para>Присоединяемый узел; он не должен быть в дереве, а его ссылки, размер, баланс и флаги должны быть нулевыми (см. ClearNode).</para>
        /// </param>
        /// <exception cref="std::runtime_error">
        /// <para>When the tree already has a node with the same key; the sizes changed by the search are restored first.</para>
        /// <para>Если в дереве уже есть узел с тем же ключом; сначала восстанавливаются размеры, изменённые поиском.</para>
        /// </exception>
        /// <exception cref="std::out_of_range">
        /// <para>When the tree is deeper than any AVL tree with nodes of this index type, which only other code can build.</para>
        /// <para>Если дерево глубже любого AVL-дерева с узлами этого типа индексов, что может построить только другой код.</para>
        /// </exception>
        protected: void AttachCore(TElement* root, TElement node)
        {
            {
                // at() throws std::out_of_range for a tree deeper than any AVL tree, which only
                // other code can build, instead of writing past the end of the stack array.
                std::array<TElement, _maxPath> path{};
                auto pathPosition = 1;
                auto currentNode = *root;
                while (true)
                {
                    if (this->object().FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (this->object().GetLeftIsChild(currentNode))
                        {
                            this->object().IncrementSize(currentNode);
                            path.at(pathPosition++) = currentNode;
                            currentNode = this->object().GetLeft(currentNode);
                        }
                        else
                        {
                            this->object().SetLeft(node, this->object().GetLeft(currentNode));
                            this->object().SetRight(node, currentNode);
                            this->object().SetLeft(currentNode, node);
                            this->object().SetLeftIsChild(currentNode, true);
                            this->object().DecrementBalance(currentNode);
                            this->object().SetSize(node, 1);
                            this->object().FixSize(currentNode);
                            break;
                        }
                    }
                    else if (this->object().FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (this->object().GetRightIsChild(currentNode))
                        {
                            this->object().IncrementSize(currentNode);
                            path.at(pathPosition++) = currentNode;
                            currentNode = this->object().GetRight(currentNode);
                        }
                        else
                        {
                            this->object().SetRight(node, this->object().GetRight(currentNode));
                            this->object().SetLeft(node, currentNode);
                            this->object().SetRight(currentNode, node);
                            this->object().SetRightIsChild(currentNode, true);
                            this->object().IncrementBalance(currentNode);
                            this->object().SetSize(node, 1);
                            this->object().FixSize(currentNode);
                            break;
                        }
                    }
                    else
                    {
                        this->UndoSizeChanges(path.data(), pathPosition, true);
                        throw std::runtime_error("Node with the same key already attached to a tree.");
                    }
                }
                while (true)
                {
                    auto parent = path[--pathPosition];
                    auto isLeftNode = parent != 0 && currentNode == this->object().GetLeft(parent);
                    auto currentNodeBalance = this->object().GetBalance(currentNode);
                    if (currentNodeBalance < -1 || currentNodeBalance > 1)
                    {
                        currentNode = this->object().Balance(currentNode);
                        if (parent == 0)
                        {
                            *root = currentNode;
                        }
                        else if (isLeftNode)
                        {
                            this->object().SetLeft(parent, currentNode);
                            this->object().FixSize(parent);
                        }
                        else
                        {
                            this->object().SetRight(parent, currentNode);
                            this->object().FixSize(parent);
                        }
                    }
                    currentNodeBalance = this->object().GetBalance(currentNode);
                    if (currentNodeBalance == 0 || parent == 0)
                    {
                        break;
                    }
                    if (isLeftNode)
                    {
                        this->object().DecrementBalance(parent);
                    }
                    else
                    {
                        this->object().IncrementBalance(parent);
                    }
                    currentNode = parent;
                }
            }
        }

        private: TElement Balance(TElement node)
        {
            {
                auto rootBalance = this->object().GetBalance(node);
                if (rootBalance < -1)
                {
                    auto left = this->object().GetLeft(node);
                    if (this->object().GetBalance(left) > 0)
                    {
                        this->object().SetLeft(node, this->object().LeftRotateWithBalance(left));
                        this->object().FixSize(node);
                    }
                    node = this->object().RightRotateWithBalance(node);
                }
                else if (rootBalance > 1)
                {
                    auto right = this->object().GetRight(node);
                    if (this->object().GetBalance(right) < 0)
                    {
                        this->object().SetRight(node, this->object().RightRotateWithBalance(right));
                        this->object().FixSize(node);
                    }
                    node = this->object().LeftRotateWithBalance(node);
                }
                return node;
            }
        }

        /// <summary>
        /// <para>Rotates the subtree to the left, keeping the threads: the right child becomes the root of the subtree and the former root becomes its left child. The sizes and the balances of both nodes are updated.</para>
        /// <para>Поворачивает поддерево влево, сохраняя нити: правый потомок становится корнем поддерева, а бывший корень — его левым потомком. Размеры и балансы обоих узлов обновляются.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; it must have a right child.</para>
        /// <para>Корень поддерева; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, that is the former right child; the caller stores it in the parent or the root.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок; вызывающий код сохраняет его в родителе или корне.</para>
        /// </returns>
        protected: TElement LeftRotateWithBalance(TElement node)
        {
            {
                auto right = this->object().GetRight(node);
                if (this->object().GetLeftIsChild(right))
                {
                    this->object().SetRight(node, this->object().GetLeft(right));
                }
                else
                {
                    this->object().SetRightIsChild(node, false);
                    this->object().SetLeftIsChild(right, true);
                }
                this->object().SetLeft(right, node);
                this->object().SetSize(right, this->object().GetSize(node));
                this->object().FixSize(node);
                auto rootBalance = this->object().GetBalance(node);
                auto rightBalance = this->object().GetBalance(right);
                if (rightBalance <= 0)
                {
                    if (rootBalance >= 1)
                    {
                        this->object().SetBalance(right, (std::int8_t)(rightBalance - 1));
                    }
                    else
                    {
                        this->object().SetBalance(right, (std::int8_t)(rootBalance + rightBalance - 2));
                    }
                    this->object().SetBalance(node, (std::int8_t)(rootBalance - 1));
                }
                else
                {
                    if (rootBalance <= rightBalance)
                    {
                        this->object().SetBalance(right, (std::int8_t)(rootBalance - 2));
                    }
                    else
                    {
                        this->object().SetBalance(right, (std::int8_t)(rightBalance - 1));
                    }
                    this->object().SetBalance(node, (std::int8_t)(rootBalance - rightBalance - 1));
                }
                return right;
            }
        }

        /// <summary>
        /// <para>Rotates the subtree to the right, keeping the threads: the left child becomes the root of the subtree and the former root becomes its right child. The sizes and the balances of both nodes are updated.</para>
        /// <para>Поворачивает поддерево вправо, сохраняя нити: левый потомок становится корнем поддерева, а бывший корень — его правым потомком. Размеры и балансы обоих узлов обновляются.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree; it must have a left child.</para>
        /// <para>Корень поддерева; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, that is the former left child; the caller stores it in the parent or the root.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок; вызывающий код сохраняет его в родителе или корне.</para>
        /// </returns>
        protected: TElement RightRotateWithBalance(TElement node)
        {
            {
                auto left = this->object().GetLeft(node);
                if (this->object().GetRightIsChild(left))
                {
                    this->object().SetLeft(node, this->object().GetRight(left));
                }
                else
                {
                    this->object().SetLeftIsChild(node, false);
                    this->object().SetRightIsChild(left, true);
                }
                this->object().SetRight(left, node);
                this->object().SetSize(left, this->object().GetSize(node));
                this->object().FixSize(node);
                auto rootBalance = this->object().GetBalance(node);
                auto leftBalance = this->object().GetBalance(left);
                if (leftBalance <= 0)
                {
                    if (leftBalance > rootBalance)
                    {
                        this->object().SetBalance(left, (std::int8_t)(leftBalance + 1));
                    }
                    else
                    {
                        this->object().SetBalance(left, (std::int8_t)(rootBalance + 2));
                    }
                    this->object().SetBalance(node, (std::int8_t)(rootBalance - leftBalance + 1));
                }
                else
                {
                    if (rootBalance <= -1)
                    {
                        this->object().SetBalance(left, (std::int8_t)(leftBalance + 1));
                    }
                    else
                    {
                        this->object().SetBalance(left, (std::int8_t)(rootBalance + leftBalance + 2));
                    }
                    this->object().SetBalance(node, (std::int8_t)(rootBalance + 1));
                }
                return left;
            }
        }

        /// <summary>
        /// <para>Returns the next node in key order: the leftmost node of the right subtree, or the node that the right thread points to.</para>
        /// <para>Возвращает следующий узел по порядку ключей: самый левый узел правого поддерева или узел, на который указывает правая нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node of the tree.</para>
        /// <para>Узел дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The next node in key order; zero if the node has the largest key.</para>
        /// <para>Следующий узел по порядку ключей; ноль, если у узла наибольший ключ.</para>
        /// </returns>
        protected: TElement GetNext(TElement node)
        {
            auto current = this->object().GetRight(node);
            if (this->object().GetRightIsChild(node))
            {
                return this->object().GetLeftest(current);
            }
            return current;
        }

        /// <summary>
        /// <para>Returns the previous node in key order: the rightmost node of the left subtree, or the node that the left thread points to.</para>
        /// <para>Возвращает предыдущий узел по порядку ключей: самый правый узел левого поддерева или узел, на который указывает левая нить.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node of the tree.</para>
        /// <para>Узел дерева.</para>
        /// </param>
        /// <returns>
        /// <para>The previous node in key order; zero if the node has the smallest key.</para>
        /// <para>Предыдущий узел по порядку ключей; ноль, если у узла наименьший ключ.</para>
        /// </returns>
        protected: TElement GetPrevious(TElement node)
        {
            auto current = this->object().GetLeft(node);
            if (this->object().GetLeftIsChild(node))
            {
                return this->object().GetRightest(current);
            }
            return current;
        }

        // Undoes the size changes that the search made on the path, so that a failed attach or detach leaves the tree intact.
        private: void UndoSizeChanges(const TElement* path, std::int32_t pathPosition, bool sizesWereIncremented)
        {
            while (--pathPosition > 0)
            {
                if (sizesWereIncremented)
                {
                    this->object().DecrementSize(path[pathPosition]);
                }
                else
                {
                    this->object().IncrementSize(path[pathPosition]);
                }
            }
        }

        /// <summary>
        /// <para>Detaches the node from the tree: decreases the sizes on the path, replaces a node that has two children by its next node in key order, repairs the threads of the neighbours, updates the balances from the bottom up with rotations where needed, and clears the node.</para>
        /// <para>Отсоединяет узел от дерева: уменьшает размеры на пути, заменяет узел с двумя потомками следующим за ним по порядку ключей узлом, исправляет нити соседей, обновляет балансы снизу вверх с поворотами там, где это нужно, и обнуляет узел.</para>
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
        /// <para>When the tree has no node with the key of the node; the sizes changed by the search are restored first.</para>
        /// <para>Если в дереве нет узла с ключом этого узла; сначала восстанавливаются размеры, изменённые поиском.</para>
        /// </exception>
        /// <exception cref="std::out_of_range">
        /// <para>When the tree is deeper than any AVL tree with nodes of this index type, which only other code can build.</para>
        /// <para>Если дерево глубже любого AVL-дерева с узлами этого типа индексов, что может построить только другой код.</para>
        /// </exception>
        protected: void DetachCore(TElement* root, TElement node)
        {
            {
                // at() throws std::out_of_range for a tree deeper than any AVL tree, which only
                // other code can build, instead of writing past the end of the stack array.
                std::array<TElement, _maxPath> path{};
                auto pathPosition = 1;
                auto currentNode = *root;
                // Track ancestors whose subtree sizes shrink if the search succeeds.
                while (true)
                {
                    if (this->object().FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (!this->object().GetLeftIsChild(currentNode))
                        {
                            this->UndoSizeChanges(path.data(), pathPosition, false);
                            throw std::runtime_error("Cannot find a node.");
                        }
                        this->object().DecrementSize(currentNode);
                        path.at(pathPosition++) = currentNode;
                        currentNode = this->object().GetLeft(currentNode);
                    }
                    else if (this->object().FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (!this->object().GetRightIsChild(currentNode))
                        {
                            this->UndoSizeChanges(path.data(), pathPosition, false);
                            throw std::runtime_error("Cannot find a node.");
                        }
                        this->object().DecrementSize(currentNode);
                        path.at(pathPosition++) = currentNode;
                        currentNode = this->object().GetRight(currentNode);
                    }
                    else
                    {
                        break;
                    }
                }
                auto parent = path[--pathPosition];
                auto balanceNode = parent;
                auto isLeftNode = parent != 0 && currentNode == this->object().GetLeft(parent);
                // With at most one child, reconnect the parent and repair the adjacent thread.
                if (!this->object().GetLeftIsChild(currentNode))
                {
                    if (!this->object().GetRightIsChild(currentNode))
                    {
                        if (parent == 0)
                        {
                            *root = 0;
                        }
                        else if (isLeftNode)
                        {
                            this->object().SetLeftIsChild(parent, false);
                            this->object().SetLeft(parent, this->object().GetLeft(currentNode));
                            this->object().IncrementBalance(parent);
                        }
                        else
                        {
                            this->object().SetRightIsChild(parent, false);
                            this->object().SetRight(parent, this->object().GetRight(currentNode));
                            this->object().DecrementBalance(parent);
                        }
                    }
                    else
                    {
                        auto successor = this->object().GetNext(currentNode);
                        this->object().SetLeft(successor, this->object().GetLeft(currentNode));
                        auto right = this->object().GetRight(currentNode);
                        if (parent == 0)
                        {
                            *root = right;
                        }
                        else if (isLeftNode)
                        {
                            this->object().SetLeft(parent, right);
                            this->object().IncrementBalance(parent);
                        }
                        else
                        {
                            this->object().SetRight(parent, right);
                            this->object().DecrementBalance(parent);
                        }
                    }
                }
                else
                {
                    if (!this->object().GetRightIsChild(currentNode))
                    {
                        auto predecessor = this->object().GetPrevious(currentNode);
                        this->object().SetRight(predecessor, this->object().GetRight(currentNode));
                        auto leftValue = this->object().GetLeft(currentNode);
                        if (parent == 0)
                        {
                            *root = leftValue;
                        }
                        else if (isLeftNode)
                        {
                            this->object().SetLeft(parent, leftValue);
                            this->object().IncrementBalance(parent);
                        }
                        else
                        {
                            this->object().SetRight(parent, leftValue);
                            this->object().DecrementBalance(parent);
                        }
                    }
                    else
                    {
                        auto predecessor = this->object().GetLeft(currentNode);
                        auto successor = this->object().GetRight(currentNode);
                        auto successorParent = currentNode;
                        std::int32_t previousPathPosition = ++pathPosition;
                        // Find the in-order successor and record the path that will need rebalancing.
                        while (this->object().GetLeftIsChild(successor))
                        {
                            path.at(++pathPosition) = successorParent = successor;
                            successor = this->object().GetLeft(successor);
                            if (successorParent != currentNode)
                            {
                                this->object().DecrementSize(successorParent);
                            }
                        }
                        path.at(previousPathPosition) = successor;
                        balanceNode = path[pathPosition];
                        if (successorParent != currentNode)
                        {
                            if (!this->object().GetRightIsChild(successor))
                            {
                                this->object().SetLeftIsChild(successorParent, false);
                            }
                            else
                            {
                                this->object().SetLeft(successorParent, this->object().GetRight(successor));
                            }
                            this->object().IncrementBalance(successorParent);
                            this->object().SetRightIsChild(successor, true);
                            this->object().SetRight(successor, this->object().GetRight(currentNode));
                        }
                        else
                        {
                            this->object().DecrementBalance(currentNode);
                        }
                        while (this->object().GetRightIsChild(predecessor))
                        {
                            predecessor = this->object().GetRight(predecessor);
                        }
                        this->object().SetRight(predecessor, successor);
                        // Move the successor into the removed node's position, keeping the left subtree.
                        auto left = this->object().GetLeft(currentNode);
                        this->object().SetLeftIsChild(successor, true);
                        this->object().SetLeft(successor, left);
                        this->object().SetBalance(successor, this->object().GetBalance(currentNode));
                        this->object().FixSize(successor);
                        if (parent == 0)
                        {
                            *root = successor;
                        }
                        else if (isLeftNode)
                        {
                            this->object().SetLeft(parent, successor);
                        }
                        else
                        {
                            this->object().SetRight(parent, successor);
                        }
                    }
                }
                if (balanceNode != 0)
                {
                    // Propagate a height decrease only while the rebalanced subtree has balance zero.
                    while (true)
                    {
                        auto balanceParent = path[--pathPosition];
                        isLeftNode = balanceParent != 0 && balanceNode == this->object().GetLeft(balanceParent);
                        auto currentNodeBalance = this->object().GetBalance(balanceNode);
                        if (currentNodeBalance < -1 || currentNodeBalance > 1)
                        {
                            balanceNode = this->object().Balance(balanceNode);
                            if (balanceParent == 0)
                            {
                                *root = balanceNode;
                            }
                            else if (isLeftNode)
                            {
                                this->object().SetLeft(balanceParent, balanceNode);
                            }
                            else
                            {
                                this->object().SetRight(balanceParent, balanceNode);
                            }
                        }
                        currentNodeBalance = this->object().GetBalance(balanceNode);
                        if (currentNodeBalance != 0 || balanceParent == 0)
                        {
                            break;
                        }
                        if (isLeftNode)
                        {
                            this->object().IncrementBalance(balanceParent);
                        }
                        else
                        {
                            this->object().DecrementBalance(balanceParent);
                        }
                        balanceNode = balanceParent;
                    }
                }
                this->object().ClearNode(node);
            }
        }

        /// <summary>
        /// <para>Resets the left and right links, the size, the balance and both child flags of the node to zero, so that the node is not linked to any tree.</para>
        /// <para>Обнуляет левую и правую ссылки, размер, баланс и оба флага потомков узла, чтобы узел не был связан ни с каким деревом.</para>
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
            this->object().SetLeftIsChild(node, false);
            this->object().SetRightIsChild(node, false);
            this->object().SetBalance(node, 0);
        }
    };
}
