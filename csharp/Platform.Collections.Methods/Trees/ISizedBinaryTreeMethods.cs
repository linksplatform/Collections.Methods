using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Marks a structure that stores a binary search tree whose nodes are identified by indices and keep the sizes of their subtrees: the structure gives access to the storage of the nodes, and the static members are the steps of the algorithms that a tree can replace.</para>
    /// <para>Отмечает структуру, которая хранит двоичное дерево поиска, узлы которого обозначаются индексами и хранят размеры своих поддеревьев: структура предоставляет доступ к хранилищу узлов, а статические члены — это шаги алгоритмов, которые дерево может заменить.</para>
    /// </summary>
    /// <typeparam name="TSelf">
    /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
    /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>This is static polymorphism, the counterpart of the C++ classes that take the derived class as a template parameter: the methods of <see cref="SizedBinaryTreeAlgorithms"/> and <see cref="SizedBinaryTreeExtensions"/> are compiled for the structure, so the calls of its accessors and static members are direct and can be inlined, without virtual calls. A structure overrides a static virtual member by declaring a public static method with the same signature.</para>
    /// <para>Это статический полиморфизм, аналог классов C++, которые принимают производный класс как параметр шаблона: методы <see cref="SizedBinaryTreeAlgorithms"/> и <see cref="SizedBinaryTreeExtensions"/> компилируются для структуры, поэтому вызовы её методов доступа и статических членов прямые и могут быть встроены, без виртуальных вызовов. Структура переопределяет статический виртуальный член, объявляя открытый статический метод с той же сигнатурой.</para>
    /// <para>The abstract class <see cref="SizedBinaryTreeMethodsBase{TElement}"/> is the same tree with dynamic polymorphism: it calls the same methods through a structure that forwards to its abstract and virtual members. The interfaces <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/>, <see cref="IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}"/> and <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/> choose the balancing algorithm.</para>
    /// <para>Абстрактный класс <see cref="SizedBinaryTreeMethodsBase{TElement}"/> — то же дерево с динамическим полиморфизмом: он вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам. Интерфейсы <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/>, <see cref="IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}"/> и <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/> выбирают алгоритм балансировки.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public interface ISizedBinaryTreeMethods<TSelf, TElement>
        where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
        where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the left link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения левой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link of the node.</para>
        /// <para>Ссылка на левую ссылку узла.</para>
        /// </returns>
        ref TElement GetLeftReference(TElement node);

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the right link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения правой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link of the node.</para>
        /// <para>Ссылка на правую ссылку узла.</para>
        /// </returns>
        ref TElement GetRightReference(TElement node);

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetLeftOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the left link of the node.</para>
        /// <para>Индекс, хранящийся в левой ссылке узла.</para>
        /// </returns>
        TElement GetLeft(TElement node);

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.GetRightOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the right link of the node.</para>
        /// <para>Индекс, хранящийся в правой ссылке узла.</para>
        /// </returns>
        TElement GetRight(TElement node);

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="SizedBinaryTreeAlgorithms.GetSizeOrZero{TSelf, TElement}"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        TElement GetSize(TElement node);

        /// <summary>
        /// <para>
        /// Stores the value of the left link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение левой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread in threaded trees, or zero for no left child.</para>
        /// <para>Новый левый потомок, нить в прошитых деревьях или ноль, если левого потомка нет.</para>
        /// </param>
        void SetLeft(TElement node, TElement left);

        /// <summary>
        /// <para>
        /// Stores the value of the right link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение правой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread in threaded trees, or zero for no right child.</para>
        /// <para>Новый правый потомок, нить в прошитых деревьях или ноль, если правого потомка нет.</para>
        /// </param>
        void SetRight(TElement node, TElement right);

        /// <summary>
        /// <para>
        /// Stores the size of the node.
        /// </para>
        /// <para>
        /// Сохраняет размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="size">
        /// <para>The number of nodes in the subtree that starts at the node, or zero for a node that is not in a tree.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла, или ноль для узла, который не находится в дереве.</para>
        /// </param>
        void SetSize(TElement node, TElement size);

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is less than the key of the second node, so that the first node belongs to the left of the second one.
        /// </para>
        /// <para>
        /// Определяет, меньше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться слева от второго.
        /// </para>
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
        /// <para><see langword="true"/> if the first node goes before the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт перед вторым в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        bool FirstIsToTheLeftOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is greater than the key of the second node, so that the first node belongs to the right of the second one.
        /// </para>
        /// <para>
        /// Определяет, больше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться справа от второго.
        /// </para>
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
        /// <para><see langword="true"/> if the first node goes after the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт после второго в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        bool FirstIsToTheRightOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Appends the value (for example, the key) of the node to the string builder; it is written right after the index of the node.
        /// </para>
        /// <para>
        /// Добавляет значение (например, ключ) узла в построитель строк; оно записывается сразу после индекса узла.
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
        void PrintNodeValue(TElement node, StringBuilder sb);

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the node is zero or has no left child.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если узел равен нулю или у него нет левого потомка.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetLeftOrDefault(ref TSelf tree, TElement node) => SizedBinaryTreeAlgorithms.GetLeftOrDefault<TSelf, TElement>(ref tree, node);

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the node is zero or has no right child.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если узел равен нулю или у него нет правого потомка.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetRightOrDefault(ref TSelf tree, TElement node) => SizedBinaryTreeAlgorithms.GetRightOrDefault<TSelf, TElement>(ref tree, node);

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetRightest(ref TSelf tree, TElement current) => SizedBinaryTreeAlgorithms.GetRightest<TSelf, TElement>(ref tree, current);

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetLeftest(ref TSelf tree, TElement current) => SizedBinaryTreeAlgorithms.GetLeftest<TSelf, TElement>(ref tree, current);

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
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must have a right child.</para>
        /// <para>Индекс узла; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of the node.</para>
        /// <para>Самый левый узел правого поддерева узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetNext(ref TSelf tree, TElement node) => SizedBinaryTreeAlgorithms.GetNext<TSelf, TElement>(ref tree, node);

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
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must have a left child.</para>
        /// <para>Индекс узла; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of the node.</para>
        /// <para>Самый правый узел левого поддерева узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual TElement GetPrevious(ref TSelf tree, TElement node) => SizedBinaryTreeAlgorithms.GetPrevious<TSelf, TElement>(ref tree, node);

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual bool Contains(ref TSelf tree, TElement node, TElement root) => SizedBinaryTreeAlgorithms.Contains<TSelf, TElement>(ref tree, node, root);

        /// <summary>
        /// <para>
        /// Resets the links and the size of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки и размер узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static virtual void ClearNode(ref TSelf tree, TElement node) => SizedBinaryTreeAlgorithms.ClearNode<TSelf, TElement>(ref tree, node);

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node and the order of the nodes.
        /// Trees with more rules (the size balanced tree, the AVL tree) also validate those rules.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла и порядок узлов.
        /// Деревья с дополнительными правилами (дерево, сбалансированное по размеру, АВЛ-дерево) проверяют и эти правила.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        static virtual void ValidateTree(ref TSelf tree, TElement root) => SizedBinaryTreeAlgorithms.ValidateTree<TSelf, TElement>(ref tree, root);

        /// <summary>
        /// <para>
        /// Appends one node to the string builder: the indentation, the index of the node, its value from <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.PrintNodeValue"/>,
        /// and then a space, the letter <c>s</c> and the size of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк: отступ, индекс узла, его значение из <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.PrintNodeValue"/>,
        /// а затем пробел, букву <c>s</c> и размер узла.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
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
        static virtual void PrintNode(ref TSelf tree, TElement node, StringBuilder sb, int level) => SizedBinaryTreeAlgorithms.PrintNode<TSelf, TElement>(ref tree, node, sb, level);

        /// <summary>
        /// <para>
        /// Is called at the start of every <see cref="SizedBinaryTreeExtensions.Attach{TSelf, TElement}"/>, before the tree changes, also when the tree is empty. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в начале каждого <see cref="SizedBinaryTreeExtensions.Attach{TSelf, TElement}"/>, до изменения дерева, в том числе когда дерево пусто. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        static virtual void BeforeAttach(ref TSelf tree)
        {
        }

        /// <summary>
        /// <para>
        /// Is called at the end of every <see cref="SizedBinaryTreeExtensions.Attach{TSelf, TElement}"/> that did not throw an exception, after the tree changed. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в конце каждого <see cref="SizedBinaryTreeExtensions.Attach{TSelf, TElement}"/>, который не выбросил исключение, после изменения дерева. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        static virtual void AfterAttach(ref TSelf tree)
        {
        }

        /// <summary>
        /// <para>
        /// Inserts the node into a non-empty tree, updates the sizes on the path and rebalances the tree.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево, обновляет размеры на пути и перебалансирует дерево.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        static abstract void AttachCore(ref TSelf tree, ref TElement root, TElement node);

        /// <summary>
        /// <para>
        /// Removes the node from the tree, updates the sizes on the path, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева, обновляет размеры на пути, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        static abstract void DetachCore(ref TSelf tree, ref TElement root, TElement node);
    }
}
