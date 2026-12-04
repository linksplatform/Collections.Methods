using System;
using System.Collections.Generic;
using System.Text;
using Platform.Collections.Methods.Trees;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A size balanced tree that records the name of every overridable member that is called, so the tests can prove that the generic algorithms reach the overrides of a class with dynamic polymorphism.</para>
    /// <para>Дерево, сбалансированное по размеру, которое записывает название каждого вызванного переопределяемого члена, чтобы тесты могли доказать, что обобщённые алгоритмы доходят до переопределений класса с динамическим полиморфизмом.</para>
    /// </summary>
    public class RecordingSizeBalancedTree : SizeBalancedTree<uint>
    {
        /// <summary>
        /// <para>The names of the overridable members called since the tree was created or the set was cleared.</para>
        /// <para>Названия переопределяемых членов, вызванных с момента создания дерева или очистки множества.</para>
        /// </summary>
        /// <value>
        /// <para>The set of the names of the called members.</para>
        /// <para>Множество названий вызванных членов.</para>
        /// </value>
        public HashSet<string> Calls { get; } = new();

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public RecordingSizeBalancedTree(int capacity) : base(capacity) { }

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the node is zero or has no left child.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если узел равен нулю или у него нет левого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetLeftOrDefault(uint node) { Calls.Add(nameof(GetLeftOrDefault)); return base.GetLeftOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the node is zero or has no right child.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если узел равен нулю или у него нет правого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetRightOrDefault(uint node) { Calls.Add(nameof(GetRightOrDefault)); return base.GetRightOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        protected override uint GetRightest(uint current) { Calls.Add(nameof(GetRightest)); return base.GetRightest(current); }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        protected override uint GetLeftest(uint current) { Calls.Add(nameof(GetLeftest)); return base.GetLeftest(current); }

        /// <summary>
        /// <para>
        /// Returns the next node in key order from the right subtree of the node: its leftmost node.
        /// Nodes do not know their parents, so this method does not look for the next node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел из правого поддерева узла: его самый левый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет следующий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a right child.</para>
        /// <para>Индекс узла; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of the node.</para>
        /// <para>Самый левый узел правого поддерева узла.</para>
        /// </returns>
        protected override uint GetNext(uint node) { Calls.Add(nameof(GetNext)); return base.GetNext(node); }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order from the left subtree of the node: its rightmost node.
        /// Nodes do not know their parents, so this method does not look for the previous node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел из левого поддерева узла: его самый правый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет предыдущий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a left child.</para>
        /// <para>Индекс узла; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of the node.</para>
        /// <para>Самый правый узел левого поддерева узла.</para>
        /// </returns>
        protected override uint GetPrevious(uint node) { Calls.Add(nameof(GetPrevious)); return base.GetPrevious(node); }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node whose key is searched for; the node itself does not have to be in the tree.</para>
        /// <para>Индекс узла, ключ которого ищется; сам узел не обязан находиться в дереве.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if a node with an equal key is in the tree; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если в дереве есть узел с равным ключом; иначе <see langword="false"/>.</para>
        /// </returns>
        public override bool Contains(uint node, uint root) { Calls.Add(nameof(Contains)); return base.Contains(node, root); }

        /// <summary>
        /// <para>
        /// Resets the links and the size of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки и размер узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        protected override void ClearNode(uint node) { Calls.Add(nameof(ClearNode)); base.ClearNode(node); }

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public override void ValidateTree(uint root) { Calls.Add(nameof(ValidateTree)); base.ValidateTree(root); }

        /// <summary>
        /// <para>
        /// Appends one node to the string builder: the indentation, the index of the node, its value from <see cref="SizedBinaryTreeMethodsBase{TElement}.PrintNodeValue"/>,
        /// and then a space, the letter <c>s</c> and the size of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк: отступ, индекс узла, его значение из <see cref="SizedBinaryTreeMethodsBase{TElement}.PrintNodeValue"/>,
        /// а затем пробел, букву <c>s</c> и размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The number of tabs to write before the node.</para>
        /// <para>Число табуляций, записываемых перед узлом.</para>
        /// </param>
        protected override void PrintNode(uint node, StringBuilder sb, int level) { Calls.Add(nameof(PrintNode)); base.PrintNode(node, sb, level); }

        /// <summary>
        /// <para>
        /// Increases <see cref="SizeBalancedTreeMethods{TElement}.attachCount"/> by one at the start of every attach.
        /// </para>
        /// <para>
        /// Увеличивает <see cref="SizeBalancedTreeMethods{TElement}.attachCount"/> на единицу в начале каждого присоединения.
        /// </para>
        /// </summary>
        protected override void BeforeAttach() { Calls.Add(nameof(BeforeAttach)); base.BeforeAttach(); }

        /// <summary>
        /// <para>
        /// Resets <see cref="SizeBalancedTreeMethods{TElement}.attachCount"/> to zero at the end of an attach when it is greater than one, that is, after every second attach.
        /// </para>
        /// <para>
        /// Сбрасывает <see cref="SizeBalancedTreeMethods{TElement}.attachCount"/> в ноль в конце присоединения, когда он больше единицы, то есть после каждого второго присоединения.
        /// </para>
        /// </summary>
        protected override void AfterAttach() { Calls.Add(nameof(AfterAttach)); base.AfterAttach(); }

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        protected override void AttachCore(ref uint root, uint node) { Calls.Add(nameof(AttachCore)); base.AttachCore(ref root, node); }

        /// <summary>
        /// <para>
        /// Removes the node from the tree, updates the sizes on the path, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева, обновляет размеры на пути, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        protected override void DetachCore(ref uint root, uint node) { Calls.Add(nameof(DetachCore)); base.DetachCore(ref root, node); }
    }

    /// <summary>
    /// <para>A recursionless size balanced tree that records the name of every overridable member that is called, so the tests can prove that the generic algorithms reach the overrides of a class with dynamic polymorphism.</para>
    /// <para>Дерево, сбалансированное по размеру, без рекурсии, которое записывает название каждого вызванного переопределяемого члена, чтобы тесты могли доказать, что обобщённые алгоритмы доходят до переопределений класса с динамическим полиморфизмом.</para>
    /// </summary>
    public class RecordingRecursionlessSizeBalancedTree : RecursionlessSizeBalancedTree<uint>
    {
        /// <summary>
        /// <para>The names of the overridable members called since the tree was created or the set was cleared.</para>
        /// <para>Названия переопределяемых членов, вызванных с момента создания дерева или очистки множества.</para>
        /// </summary>
        /// <value>
        /// <para>The set of the names of the called members.</para>
        /// <para>Множество названий вызванных членов.</para>
        /// </value>
        public HashSet<string> Calls { get; } = new();

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public RecordingRecursionlessSizeBalancedTree(int capacity) : base(capacity) { }

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the node is zero or has no left child.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если узел равен нулю или у него нет левого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetLeftOrDefault(uint node) { Calls.Add(nameof(GetLeftOrDefault)); return base.GetLeftOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the node is zero or has no right child.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если узел равен нулю или у него нет правого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetRightOrDefault(uint node) { Calls.Add(nameof(GetRightOrDefault)); return base.GetRightOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        protected override uint GetRightest(uint current) { Calls.Add(nameof(GetRightest)); return base.GetRightest(current); }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        protected override uint GetLeftest(uint current) { Calls.Add(nameof(GetLeftest)); return base.GetLeftest(current); }

        /// <summary>
        /// <para>
        /// Returns the next node in key order from the right subtree of the node: its leftmost node.
        /// Nodes do not know their parents, so this method does not look for the next node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел из правого поддерева узла: его самый левый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет следующий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a right child.</para>
        /// <para>Индекс узла; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of the node.</para>
        /// <para>Самый левый узел правого поддерева узла.</para>
        /// </returns>
        protected override uint GetNext(uint node) { Calls.Add(nameof(GetNext)); return base.GetNext(node); }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order from the left subtree of the node: its rightmost node.
        /// Nodes do not know their parents, so this method does not look for the previous node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел из левого поддерева узла: его самый правый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет предыдущий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a left child.</para>
        /// <para>Индекс узла; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of the node.</para>
        /// <para>Самый правый узел левого поддерева узла.</para>
        /// </returns>
        protected override uint GetPrevious(uint node) { Calls.Add(nameof(GetPrevious)); return base.GetPrevious(node); }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node whose key is searched for; the node itself does not have to be in the tree.</para>
        /// <para>Индекс узла, ключ которого ищется; сам узел не обязан находиться в дереве.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if a node with an equal key is in the tree; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если в дереве есть узел с равным ключом; иначе <see langword="false"/>.</para>
        /// </returns>
        public override bool Contains(uint node, uint root) { Calls.Add(nameof(Contains)); return base.Contains(node, root); }

        /// <summary>
        /// <para>
        /// Resets the links and the size of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки и размер узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        protected override void ClearNode(uint node) { Calls.Add(nameof(ClearNode)); base.ClearNode(node); }

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public override void ValidateTree(uint root) { Calls.Add(nameof(ValidateTree)); base.ValidateTree(root); }

        /// <summary>
        /// <para>
        /// Appends one node to the string builder: the indentation, the index of the node, its value from <see cref="SizedBinaryTreeMethodsBase{TElement}.PrintNodeValue"/>,
        /// and then a space, the letter <c>s</c> and the size of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк: отступ, индекс узла, его значение из <see cref="SizedBinaryTreeMethodsBase{TElement}.PrintNodeValue"/>,
        /// а затем пробел, букву <c>s</c> и размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The number of tabs to write before the node.</para>
        /// <para>Число табуляций, записываемых перед узлом.</para>
        /// </param>
        protected override void PrintNode(uint node, StringBuilder sb, int level) { Calls.Add(nameof(PrintNode)); base.PrintNode(node, sb, level); }

        /// <summary>
        /// <para>
        /// Is called at the start of every <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, before the tree changes, also when the tree is empty. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в начале каждого <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, до изменения дерева, в том числе когда дерево пусто. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected override void BeforeAttach() { Calls.Add(nameof(BeforeAttach)); base.BeforeAttach(); }

        /// <summary>
        /// <para>
        /// Is called at the end of every <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/> that did not throw an exception, after the tree changed. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в конце каждого <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, который не выбросил исключение, после изменения дерева. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected override void AfterAttach() { Calls.Add(nameof(AfterAttach)); base.AfterAttach(); }

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        protected override void AttachCore(ref uint root, uint node) { Calls.Add(nameof(AttachCore)); base.AttachCore(ref root, node); }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Отсоединяет узел от поддерева с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        protected override void DetachCore(ref uint root, uint node) { Calls.Add(nameof(DetachCore)); base.DetachCore(ref root, node); }
    }

    /// <summary>
    /// <para>An AVL tree that records the name of every overridable member that is called, so the tests can prove that the generic algorithms reach the overrides of a class with dynamic polymorphism; it also opens the protected balance helpers to the tests.</para>
    /// <para>AVL-дерево, которое записывает название каждого вызванного переопределяемого члена, чтобы тесты могли доказать, что обобщённые алгоритмы доходят до переопределений класса с динамическим полиморфизмом; оно также открывает тестам защищённые вспомогательные методы баланса.</para>
    /// </summary>
    public class RecordingSizedAndThreadedAVLBalancedTree : SizedAndThreadedAVLBalancedTree<uint>
    {
        /// <summary>
        /// <para>The names of the overridable members called since the tree was created or the set was cleared.</para>
        /// <para>Названия переопределяемых членов, вызванных с момента создания дерева или очистки множества.</para>
        /// </summary>
        /// <value>
        /// <para>The set of the names of the called members.</para>
        /// <para>Множество названий вызванных членов.</para>
        /// </value>
        public HashSet<string> Calls { get; } = new();

        /// <summary>
        /// <para>Creates a tree that can hold the nodes 1..capacity - 1.</para>
        /// <para>Создаёт дерево, которое может хранить узлы 1..capacity - 1.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the node array, including the unused node 0.</para>
        /// <para>Длина массива узлов, включая неиспользуемый узел 0.</para>
        /// </param>
        public RecordingSizedAndThreadedAVLBalancedTree(int capacity) : base(capacity) { }

        /// <summary>
        /// <para>Calls the protected <c>IncrementBalance</c>.</para>
        /// <para>Вызывает защищённый метод <c>IncrementBalance</c>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose balance grows by one.</para>
        /// <para>Узел, баланс которого увеличивается на единицу.</para>
        /// </param>
        public void IncrementBalanceOf(uint node) => IncrementBalance(node);

        /// <summary>
        /// <para>Calls the protected <c>DecrementBalance</c>.</para>
        /// <para>Вызывает защищённый метод <c>DecrementBalance</c>.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose balance drops by one.</para>
        /// <para>Узел, баланс которого уменьшается на единицу.</para>
        /// </param>
        public void DecrementBalanceOf(uint node) => DecrementBalance(node);

        /// <summary>
        /// <para>Returns the balance of the node.</para>
        /// <para>Возвращает баланс узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node.</para>
        /// <para>Узел.</para>
        /// </param>
        /// <returns>
        /// <para>The height of the right subtree minus the height of the left subtree.</para>
        /// <para>Высота правого поддерева минус высота левого поддерева.</para>
        /// </returns>
        public sbyte BalanceOf(uint node) => GetBalance(node);

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the left link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если левая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetLeftOrDefault(uint node) { Calls.Add(nameof(GetLeftOrDefault)); return base.GetLeftOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the right link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если правая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        protected override uint GetRightOrDefault(uint node) { Calls.Add(nameof(GetRightOrDefault)); return base.GetRightOrDefault(node); }

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        protected override uint GetRightest(uint current) { Calls.Add(nameof(GetRightest)); return base.GetRightest(current); }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        protected override uint GetLeftest(uint current) { Calls.Add(nameof(GetLeftest)); return base.GetLeftest(current); }

        /// <summary>
        /// <para>
        /// Returns the next node in key order: the leftmost node of the right subtree if the node has a right child, otherwise the node that its right thread points to.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел: самый левый узел правого поддерева, если у узла есть правый потомок, иначе узел, на который указывает его правая нить.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The next node, or zero if the node is the last one in the tree.</para>
        /// <para>Следующий узел или ноль, если узел — последний в дереве.</para>
        /// </returns>
        protected override uint GetNext(uint node) { Calls.Add(nameof(GetNext)); return base.GetNext(node); }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order: the rightmost node of the left subtree if the node has a left child, otherwise the node that its left thread points to.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел: самый правый узел левого поддерева, если у узла есть левый потомок, иначе узел, на который указывает его левая нить.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The previous node, or zero if the node is the first one in the tree.</para>
        /// <para>Предыдущий узел или ноль, если узел — первый в дереве.</para>
        /// </returns>
        protected override uint GetPrevious(uint node) { Calls.Add(nameof(GetPrevious)); return base.GetPrevious(node); }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root that follows only the links to children.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня, который переходит только по ссылкам на потомков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node whose key is searched for; the node itself does not have to be in the tree.</para>
        /// <para>Индекс узла, ключ которого ищется; сам узел не обязан находиться в дереве.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if a node with an equal key is in the tree; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если в дереве есть узел с равным ключом; иначе <see langword="false"/>.</para>
        /// </returns>
        public override bool Contains(uint node, uint root) { Calls.Add(nameof(Contains)); return base.Contains(node, root); }

        /// <summary>
        /// <para>
        /// Resets the links, the size, the child flags and the balance of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки, размер, флаги потомков и баланс узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        protected override void ClearNode(uint node) { Calls.Add(nameof(ClearNode)); base.ClearNode(node); }

        /// <summary>
        /// <para>
        /// Validates the whole tree like g_tree_node_check of GLib: the size and the balance of every node, the AVL property, the threads and the strict order of the nodes.
        /// </para>
        /// <para>
        /// Проверяет всё дерево подобно g_tree_node_check из GLib: размер и баланс каждого узла, свойство АВЛ-дерева, нити и строгий порядок узлов.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        /// <remarks>
        /// <para>
        /// Based on <a href="https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388">g_tree_node_check</a> of GLib.
        /// A node without a left child keeps its previous node in the left link, and a node without a right child keeps its next node in the right link (zero at both ends).
        /// </para>
        /// <para>
        /// Основано на <a href="https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388">g_tree_node_check</a> из GLib.
        /// Узел без левого потомка хранит в левой ссылке предыдущий узел, а узел без правого потомка хранит в правой ссылке следующий узел (ноль на обоих концах).
        /// </para>
        /// </remarks>
        public override void ValidateTree(uint root) { Calls.Add(nameof(ValidateTree)); base.ValidateTree(root); }

        /// <summary>
        /// <para>
        /// Appends one node to the string builder as the base method does, and then a space, <c>l</c> if the left link is a child or <c>L</c> if it is a thread,
        /// <c>r</c> or <c>R</c> for the right link in the same way, another space and the balance of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк так же, как базовый метод, а затем пробел, <c>l</c>, если левая ссылка — потомок, или <c>L</c>, если она — нить,
        /// <c>r</c> или <c>R</c> для правой ссылки таким же образом, ещё один пробел и баланс узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The number of tabs to write before the node.</para>
        /// <para>Число табуляций, записываемых перед узлом.</para>
        /// </param>
        protected override void PrintNode(uint node, StringBuilder sb, int level) { Calls.Add(nameof(PrintNode)); base.PrintNode(node, sb, level); }

        /// <summary>
        /// <para>
        /// Is called at the start of every <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, before the tree changes, also when the tree is empty. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в начале каждого <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, до изменения дерева, в том числе когда дерево пусто. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected override void BeforeAttach() { Calls.Add(nameof(BeforeAttach)); base.BeforeAttach(); }

        /// <summary>
        /// <para>
        /// Is called at the end of every <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/> that did not throw an exception, after the tree changed. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в конце каждого <see cref="SizedBinaryTreeMethodsBase{TElement}.Attach"/>, который не выбросил исключение, после изменения дерева. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected override void AfterAttach() { Calls.Add(nameof(AfterAttach)); base.AfterAttach(); }

        /// <summary>
        /// <para>
        /// Inserts the node into the non-empty tree as a leaf: walks down from the root by the keys, increases the sizes on the path,
        /// puts the node in place of the thread where it belongs and gives it threads to its previous and next nodes.
        /// Then updates the balances back up the path until a subtree keeps its height, rotating the subtree that became unbalanced.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево как лист: спускается от корня по ключам, увеличивает размеры на пути,
        /// ставит узел на место нити, где он должен находиться, и даёт ему нити к предыдущему и следующему узлам.
        /// Затем обновляет балансы обратно вверх по пути, пока поддерево не сохранит свою высоту, поворачивая поддерево, которое стало несбалансированным.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; its links, size, flags and balance must be zero, as <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}.ClearNode"/> leaves them.</para>
        /// <para>Присоединяемый узел; его ссылки, размер, флаги и баланс должны быть нулевыми, как их оставляет <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}.ClearNode"/>.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>A node with the same key is already in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>Узел с таким же ключом уже находится в дереве; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        protected override void AttachCore(ref uint root, uint node) { Calls.Add(nameof(AttachCore)); base.AttachCore(ref root, node); }

        /// <summary>
        /// <para>
        /// Removes the node from the tree: walks down from the root by the keys, decreases the sizes on the path, unlinks the node and fixes the threads of its neighbours;
        /// a node with two children is replaced with the next node in key order.
        /// Then updates the balances back up the path until a subtree keeps its height, rotating the subtrees that became unbalanced, and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева: спускается от корня по ключам, уменьшает размеры на пути, отцепляет узел и исправляет нити его соседей;
        /// узел с двумя потомками заменяется следующим в порядке ключей узлом.
        /// Затем обновляет балансы обратно вверх по пути, пока поддерево не сохранит свою высоту, поворачивая поддеревья, которые стали несбалансированными, и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>No node with the key of the node is in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>В дереве нет узла с ключом этого узла; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        protected override void DetachCore(ref uint root, uint node) { Calls.Add(nameof(DetachCore)); base.DetachCore(ref root, node); }
    }
}
