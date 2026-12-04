//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Provides the algorithms of the binary search trees whose nodes keep the sizes of their subtrees for a structure that implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: the default implementations of its static virtual members and the steps that balancing algorithms share, such as the rotations.</para>
    /// <para>Предоставляет алгоритмы двоичных деревьев поиска, узлы которых хранят размеры своих поддеревьев, для структуры, реализующей <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: реализации её статических виртуальных членов по умолчанию и шаги, общие для алгоритмов балансировки, например повороты.</para>
    /// </summary>
    /// <remarks>
    /// <para>The methods are not extension methods, so that an override of a static virtual member cannot be bypassed by accident: an algorithm calls a step through <c>TSelf</c>, and only the default implementation is here.</para>
    /// <para>Методы не являются методами расширения, чтобы переопределение статического виртуального члена нельзя было случайно обойти: алгоритм вызывает шаг через <c>TSelf</c>, а здесь находится только реализация по умолчанию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class SizedBinaryTreeAlgorithms
    {
        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the node is zero or has no left child.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если узел равен нулю или у него нет левого потомка.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static TElement GetLeftOrDefault<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => node == TElement.Zero ? TElement.Zero : tree.GetLeft(node);

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the node is zero or has no right child.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если узел равен нулю или у него нет правого потомка.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static TElement GetRightOrDefault<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => node == TElement.Zero ? TElement.Zero : tree.GetRight(node);

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        /// <remarks>
        /// <para>Not marked to inline aggressively, as no algorithm with a loop is: inlined into the method of the abstract class, whose tier-0 code has no loop and so no profile, the loop would lose the dynamic PGO data, and the JIT would not inline the accessors of the tree into it.</para>
        /// <para>Не помечен для агрессивного встраивания, как и все алгоритмы с циклом: встроенный в метод абстрактного класса, код уровня 0 которого не содержит цикла и поэтому профиля, цикл потерял бы данные динамической PGO, и JIT не встраивал бы в него методы доступа дерева.</para>
        /// </remarks>
        public static TElement GetRightest<TSelf, TElement>(ref TSelf tree, TElement current)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var currentRight = tree.GetRight(current);
            while (currentRight != TElement.Zero)
            {
                current = currentRight;
                currentRight = tree.GetRight(current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        /// <remarks>
        /// <para>Not marked to inline aggressively, as no algorithm with a loop is: inlined into the method of the abstract class, whose tier-0 code has no loop and so no profile, the loop would lose the dynamic PGO data, and the JIT would not inline the accessors of the tree into it.</para>
        /// <para>Не помечен для агрессивного встраивания, как и все алгоритмы с циклом: встроенный в метод абстрактного класса, код уровня 0 которого не содержит цикла и поэтому профиля, цикл потерял бы данные динамической PGO, и JIT не встраивал бы в него методы доступа дерева.</para>
        /// </remarks>
        public static TElement GetLeftest<TSelf, TElement>(ref TSelf tree, TElement current)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var currentLeft = tree.GetLeft(current);
            while (currentLeft != TElement.Zero)
            {
                current = currentLeft;
                currentLeft = tree.GetLeft(current);
            }
            return current;
        }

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static TElement GetNext<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => TSelf.GetLeftest(ref tree, tree.GetRight(node));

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static TElement GetPrevious<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => TSelf.GetRightest(ref tree, tree.GetLeft(node));

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        /// <remarks>
        /// <para>Not marked to inline aggressively, as no algorithm with a loop is: inlined into the method of the abstract class, whose tier-0 code has no loop and so no profile, the loop would lose the dynamic PGO data, and the JIT would not inline the accessors of the tree into it.</para>
        /// <para>Не помечен для агрессивного встраивания, как и все алгоритмы с циклом: встроенный в метод абстрактного класса, код уровня 0 которого не содержит цикла и поэтому профиля, цикл потерял бы данные динамической PGO, и JIT не встраивал бы в него методы доступа дерева.</para>
        /// </remarks>
        public static bool Contains<TSelf, TElement>(ref TSelf tree, TElement node, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            while (root != TElement.Zero)
            {
                if (tree.FirstIsToTheLeftOfSecond(node, root)) // node.Key < root.Key
                {
                    root = tree.GetLeft(root);
                }
                else if (tree.FirstIsToTheRightOfSecond(node, root)) // node.Key > root.Key
                {
                    root = tree.GetRight(root);
                }
                else // node.Key == root.Key
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// <para>
        /// Resets the links and the size of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки и размер узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ClearNode<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            tree.SetLeft(node, TElement.Zero);
            tree.SetRight(node, TElement.Zero);
            tree.SetSize(node, TElement.Zero);
        }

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static void ValidateTree<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            // Valid sizes also guarantee that the walk below ends: no node is reached twice.
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, root);
            var previous = TElement.Zero;
            ValidateOrder<TSelf, TElement>(ref tree, root, ref previous);
        }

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        public static void PrintNode<TSelf, TElement>(ref TSelf tree, TElement node, StringBuilder sb, int level)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            sb.Append('\t', level);
            sb.Append(node);
            tree.PrintNodeValue(node, sb);
            sb.Append(' ');
            sb.Append('s');
            sb.Append(tree.GetSize(node));
        }

        /// <summary>
        /// <para>
        /// Increases the stored size of the node by one.
        /// </para>
        /// <para>
        /// Увеличивает сохранённый размер узла на единицу.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void IncrementSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.SetSize(node, (tree.GetSize(node)) + TElement.One);

        /// <summary>
        /// <para>
        /// Decreases the stored size of the node by one.
        /// </para>
        /// <para>
        /// Уменьшает сохранённый размер узла на единицу.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DecrementSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.SetSize(node, (tree.GetSize(node)) - TElement.One);

        /// <summary>
        /// <para>
        /// Returns the size of the left subtree of the node.
        /// </para>
        /// <para>
        /// Возвращает размер левого поддерева узла.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the left child, or zero if there is no left child.</para>
        /// <para>Размер левого потомка или ноль, если левого потомка нет.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetLeftSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => GetSizeOrZero<TSelf, TElement>(ref tree, TSelf.GetLeftOrDefault(ref tree, node));

        /// <summary>
        /// <para>
        /// Returns the size of the right subtree of the node.
        /// </para>
        /// <para>
        /// Возвращает размер правого поддерева узла.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the right child, or zero if there is no right child.</para>
        /// <para>Размер правого потомка или ноль, если правого потомка нет.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetRightSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => GetSizeOrZero<TSelf, TElement>(ref tree, TSelf.GetRightOrDefault(ref tree, node));

        /// <summary>
        /// <para>
        /// Returns the stored size of the node, or zero for an empty subtree.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла или ноль для пустого поддерева.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node, or zero for an empty subtree.</para>
        /// <para>Индекс узла или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node, or zero if the node is zero.</para>
        /// <para>Размер поддерева, которое начинается с узла, или ноль, если узел равен нулю.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetSizeOrZero<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => node == TElement.Zero ? TElement.Zero : tree.GetSize(node);

        /// <summary>
        /// <para>
        /// Recalculates the size of the node from the sizes of its children: the left size plus the right size plus one.
        /// </para>
        /// <para>
        /// Пересчитывает размер узла по размерам его потомков: левый размер плюс правый размер плюс один.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero, and the sizes of its children must be correct.</para>
        /// <para>Индекс узла; он не должен быть нулём, а размеры его потомков должны быть верными.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FixSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.SetSize(node, ((GetLeftSize<TSelf, TElement>(ref tree, node) + GetRightSize<TSelf, TElement>(ref tree, node))) + TElement.One);

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left: the right child becomes the root of the subtree and the old root becomes its left child.
        /// The sizes of both nodes are updated; the caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево: правый потомок становится корнем поддерева, а старый корень — его левым потомком.
        /// Размеры обоих узлов обновляются; вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a right child.</para>
        /// <para>Корень поддерева; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former right child.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement LeftRotate<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var right = tree.GetRight(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (right == TElement.Zero)
            {
                throw new InvalidOperationException("Right is null.");
            }
#endif
            tree.SetRight(root, tree.GetLeft(right));
            tree.SetLeft(right, root);
            tree.SetSize(right, tree.GetSize(root));
            FixSize<TSelf, TElement>(ref tree, root);
            return right;
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right: the left child becomes the root of the subtree and the old root becomes its right child.
        /// The sizes of both nodes are updated; the caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо: левый потомок становится корнем поддерева, а старый корень — его правым потомком.
        /// Размеры обоих узлов обновляются; вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a left child.</para>
        /// <para>Корень поддерева; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former left child.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement RightRotate<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var left = tree.GetLeft(root);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            if (left == TElement.Zero)
            {
                throw new InvalidOperationException("Left is null.");
            }
#endif
            tree.SetLeft(root, tree.GetRight(left));
            tree.SetRight(left, root);
            tree.SetSize(left, tree.GetSize(root));
            FixSize<TSelf, TElement>(ref tree, root);
            return left;
        }

        /// <summary>
        /// <para>
        /// Rebuilds the subtree into a complete binary tree with rotations only (Day–Stout–Warren), in linear time and without extra memory.
        /// </para>
        /// <para>
        /// Перестраивает поддерево в полное двоичное дерево только поворотами (Дэй–Стаут–Уоррен) за линейное время и без дополнительной памяти.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the subtree.</para>
        /// <para>Корень поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The algorithm was published by Quentin F. Stout and Bette L. Warren, <a href="https://doi.org/10.1145/6592.6599">"Tree rebalancing in optimal time and space"</a>, Communications of the ACM 29(9), 902–908 (1986),
        /// based on the work of A. Colin Day, <a href="https://doi.org/10.1093/comjnl/19.4.360">"Balancing a binary tree"</a>, The Computer Journal 19(4), 360–361 (1976).
        /// </para>
        /// <para>
        /// The last level is filled from the left, so the result is also a size balanced tree.
        /// Only for trees whose nodes keep just the left child, the right child and the size (not for threaded trees).
        /// </para>
        /// <para>
        /// Последний уровень заполняется слева, поэтому результат также является деревом, сбалансированным по размеру.
        /// Только для деревьев, узлы которых хранят лишь левого потомка, правого потомка и размер (не для прошитых деревьев).
        /// </para>
        /// </remarks>
        public static TElement RebuildComplete<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (root == TElement.Zero)
            {
                return root;
            }
            // Turn the tree into a vine: a path of right children in key order.
            ref TElement position = ref root;
            while (position != TElement.Zero)
            {
                if (tree.GetLeft(position) != TElement.Zero)
                {
                    RightRotate<TSelf, TElement>(ref tree, ref position);
                }
                else
                {
                    position = ref tree.GetRightReference(position);
                }
            }
            // Fold the vine: first the nodes of the incomplete last level, then halve the rest until one node is left.
            var size = ulong.CreateTruncating(tree.GetSize(root));
            var lastLevel = size + 1 - (1UL << BitOperations.Log2(size + 1));
            Fold<TSelf, TElement>(ref tree, ref root, lastLevel);
            var vine = size - lastLevel;
            while (vine > 1)
            {
                vine /= 2;
                Fold<TSelf, TElement>(ref tree, ref root, vine);
            }
            return root;
        }

        /// <summary>
        /// <para>
        /// Validates the size balanced tree properties (Chen Qifeng, "Size Balanced Tree", 2006): each subtree is at least as large as both subtrees of its sibling.
        /// </para>
        /// <para>
        /// Проверяет свойства дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006): каждое поддерево не меньше обоих поддеревьев своего соседа.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="node">
        /// <para>The root of the subtree with valid sizes.</para>
        /// <para>Корень поддерева с верными размерами.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Node {node} is not size balanced.</para>
        /// <para>Узел {node} не сбалансирован по размеру.</para>
        /// </exception>
        public static void ValidateSizeBalance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == TElement.Zero)
            {
                return;
            }
            var left = TSelf.GetLeftOrDefault(ref tree, node);
            var right = TSelf.GetRightOrDefault(ref tree, node);
            var leftSize = GetSizeOrZero<TSelf, TElement>(ref tree, left);
            var rightSize = GetSizeOrZero<TSelf, TElement>(ref tree, right);
            if (leftSize < GetLargestChildSize<TSelf, TElement>(ref tree, right) || rightSize < GetLargestChildSize<TSelf, TElement>(ref tree, left))
            {
                throw new InvalidOperationException($"Node {node} is not size balanced.");
            }
            ValidateSizeBalance<TSelf, TElement>(ref tree, left);
            ValidateSizeBalance<TSelf, TElement>(ref tree, right);
        }

        /// <summary>
        /// <para>
        /// Appends one node without indentation to the string builder: its index, its value and its size.
        /// </para>
        /// <para>
        /// Добавляет один узел без отступа в построитель строк: его индекс, значение и размер.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PrintNode<TSelf, TElement>(ref TSelf tree, TElement node, StringBuilder sb)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => TSelf.PrintNode(ref tree, node, sb, 0);

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left: the right child becomes the root of the subtree, and the reference is updated to it.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево: правый потомок становится корнем поддерева, и ссылка обновляется на него.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; the root must have a right child.</para>
        /// <para>Ссылка на корень поддерева; у корня должен быть правый потомок.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void LeftRotate<TSelf, TElement>(ref TSelf tree, ref TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => root = LeftRotate<TSelf, TElement>(ref tree, root);

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right: the left child becomes the root of the subtree, and the reference is updated to it.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо: левый потомок становится корнем поддерева, и ссылка обновляется на него.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; the root must have a left child.</para>
        /// <para>Ссылка на корень поддерева; у корня должен быть левый потомок.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RightRotate<TSelf, TElement>(ref TSelf tree, ref TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => root = RightRotate<TSelf, TElement>(ref tree, root);

        /// <summary>
        /// <para>
        /// Returns the largest number of levels that a size balanced tree or an AVL tree with the specified number of nodes can have.
        /// </para>
        /// <para>
        /// Возвращает наибольшее число уровней, которое может иметь дерево, сбалансированное по размеру, или АВЛ-дерево с указанным числом узлов.
        /// </para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="size">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The largest height, about <c>1.44 · log2(size)</c>.</para>
        /// <para>Наибольшая высота, примерно <c>1.44 · log2(size)</c>.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The bound was proved for the AVL tree by Georgy Adelson-Velsky and Evgenii Landis, <a href="https://en.wikipedia.org/wiki/AVL_tree">"An algorithm for the organization of information"</a> (1962),
        /// and for the size balanced tree by Chen Qifeng in section 6.1 of "Size Balanced Tree" (2006).
        /// </para>
        /// <para>
        /// The sparsest tree of either kind with <c>h</c> levels has <c>m(h) = m(h - 1) + m(h - 2) + 1</c> nodes, where <c>m(0) = 0</c> and <c>m(1) = 1</c>.
        /// </para>
        /// <para>
        /// Самое разреженное дерево любого из этих видов с <c>h</c> уровнями имеет <c>m(h) = m(h - 1) + m(h - 2) + 1</c> узлов, где <c>m(0) = 0</c> и <c>m(1) = 1</c>.
        /// </para>
        /// </remarks>
        public static int GetMaximumBalancedHeight<TElement>(TElement size)
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var count = ulong.CreateSaturating(size);
            var height = 0;
            ulong previous = 0, current = 1;
            while (current <= count)
            {
                height++;
                if (current > ulong.MaxValue - previous - 1)
                {
                    break;
                }
                (previous, current) = (current, current + previous + 1);
            }
            return height;
        }

        private static void Fold<TSelf, TElement>(ref TSelf tree, ref TElement root, ulong rotations)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            ref TElement position = ref root;
            for (ulong i = 0; i < rotations; i++)
            {
                LeftRotate<TSelf, TElement>(ref tree, ref position);
                position = ref tree.GetRightReference(position);
            }
        }

        private static void ValidateOrder<TSelf, TElement>(ref TSelf tree, TElement node, ref TElement previous)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == TElement.Zero)
            {
                return;
            }
            ValidateOrder<TSelf, TElement>(ref tree, TSelf.GetLeftOrDefault(ref tree, node), ref previous);
            // Equal keys are allowed: a tree may keep several nodes with the same key.
            if (previous != TElement.Zero && tree.FirstIsToTheRightOfSecond(previous, node))
            {
                throw new InvalidOperationException($"Nodes {previous} and {node} are not in order.");
            }
            previous = node;
            ValidateOrder<TSelf, TElement>(ref tree, TSelf.GetRightOrDefault(ref tree, node), ref previous);
        }

        private static TElement GetLargestChildSize<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == TElement.Zero)
            {
                return TElement.Zero;
            }
            var leftSize = GetLeftSize<TSelf, TElement>(ref tree, node);
            var rightSize = GetRightSize<TSelf, TElement>(ref tree, node);
            return leftSize > rightSize ? leftSize : rightSize;
        }
    }
}
