//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Provides the operations of a binary search tree stored by a structure that implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: attach, detach, validation and printing. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors and static members are direct and can be inlined, without virtual calls.</para>
    /// <para>Предоставляет операции двоичного дерева поиска, которое хранит структура, реализующая <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: присоединение, отсоединение, проверку и печать. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа и статических членов прямые и могут быть встроены, без виртуальных вызовов.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="SizedBinaryTreeMethodsBase{TElement}"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="SizedBinaryTreeMethodsBase{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class SizedBinaryTreeExtensions
    {
        /// <summary>
        /// <para>
        /// Attaches the node to the tree and rebalances the tree. An empty tree gets the node as its root with size one;
        /// otherwise <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.AttachCore"/> inserts the node. <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.BeforeAttach"/> is called first and <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.AfterAttach"/> after a successful attach.
        /// </para>
        /// <para>
        /// Присоединяет узел к дереву и перебалансирует дерево. Пустое дерево получает узел в качестве корня с размером один;
        /// иначе узел вставляет <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.AttachCore"/>. Сначала вызывается <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.BeforeAttach"/>, а после успешного присоединения — <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.AfterAttach"/>.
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
        /// <para>The reference to the root of the tree, or to zero for an empty tree; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева или на ноль для пустого дерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Attach<TSelf, TElement>(ref this TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            TSelf.BeforeAttach(ref tree);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, root);
            Debug.WriteLine("--BeforeAttach--");
            Debug.WriteLine(SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, root));
            Debug.WriteLine("----------------");
            var sizeBefore = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
#endif
            if (root == TElement.Zero)
            {
                tree.SetSize(node, TElement.One);
                root = node;
            }
            else
            {
                TSelf.AttachCore(ref tree, ref root, node);
            }
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterAttach--");
            Debug.WriteLine(SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, root));
            Debug.WriteLine("----------------");
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            TSelf.ValidateTree(ref tree, root);
            var sizeAfter = tree.GetSize(root);
            if (sizeBefore + TElement.One != sizeAfter)
            {
                throw new InvalidOperationException("Tree was broken after attach.");
            }
#endif
            TSelf.AfterAttach(ref tree);
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the tree with <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.DetachCore"/>, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Отсоединяет узел от дерева с помощью <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.DetachCore"/>, перебалансирует дерево и очищает узел.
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
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Detach<TSelf, TElement>(ref this TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, root);
            Debug.WriteLine("--BeforeDetach--");
            Debug.WriteLine(SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, root));
            Debug.WriteLine("----------------");
            // DetachCore reports a missing node (also in an empty tree) with the
            // same exception as without validation.
            var sizeBefore = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
#endif
            TSelf.DetachCore(ref tree, ref root, node);
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
            Debug.WriteLine("--AfterDetach--");
            Debug.WriteLine(SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, root));
            Debug.WriteLine("----------------");
            // Before the operation only the sizes are validated: a tree built by other code may break the
            // other rules and is rebuilt by the operation. After the operation every rule must hold.
            TSelf.ValidateTree(ref tree, root);
            var sizeAfter = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
            if (sizeBefore - TElement.One != sizeAfter)
            {
                throw new InvalidOperationException("Tree was broken after detach.");
            }
#endif
        }

        /// <summary>
        /// <para>
        /// Recalculates the sizes of all nodes of the subtree from the bottom up, for example after the links were changed by other code.
        /// </para>
        /// <para>
        /// Пересчитывает размеры всех узлов поддерева снизу вверх, например после того, как ссылки были изменены другим кодом.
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
        /// <para>The root of the subtree, or zero for an empty subtree. The recursion is as deep as the subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева. Глубина рекурсии равна высоте поддерева.</para>
        /// </param>
        public static void FixSizes<TSelf, TElement>(ref this TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == default)
            {
                return;
            }
            SizedBinaryTreeExtensions.FixSizes<TSelf, TElement>(ref tree, TSelf.GetLeftOrDefault(ref tree, node));
            SizedBinaryTreeExtensions.FixSizes<TSelf, TElement>(ref tree, TSelf.GetRightOrDefault(ref tree, node));
            SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, node);
        }

        /// <summary>
        /// <para>
        /// Checks that the stored size of every node of the subtree equals the left size plus the right size plus one.
        /// </para>
        /// <para>
        /// Проверяет, что сохранённый размер каждого узла поддерева равен левому размеру плюс правый размер плюс один.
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
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The size of a node is wrong; the message names the node, the expected size and the actual size.</para>
        /// <para>Размер узла неверен; сообщение называет узел, ожидаемый размер и фактический размер.</para>
        /// </exception>
        public static void ValidateSizes<TSelf, TElement>(ref this TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == default)
            {
                return;
            }
            var size = tree.GetSize(node);
            var leftSize = SizedBinaryTreeAlgorithms.GetLeftSize<TSelf, TElement>(ref tree, node);
            var rightSize = SizedBinaryTreeAlgorithms.GetRightSize<TSelf, TElement>(ref tree, node);
            var expectedSize = (leftSize+ rightSize)+TElement.One;
            if (size != expectedSize)
            {
                throw new InvalidOperationException($"Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.");
            }
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, TSelf.GetLeftOrDefault(ref tree, node));
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, TSelf.GetRightOrDefault(ref tree, node));
        }

        /// <summary>
        /// <para>
        /// Checks that the stored size of the node equals the sizes of its children plus one; the children themselves are not checked.
        /// </para>
        /// <para>
        /// Проверяет, что сохранённый размер узла равен размерам его потомков плюс один; сами потомки не проверяются.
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
        /// <exception cref="InvalidOperationException">
        /// <para>The size of the node is wrong; the message names the node, the expected size and the actual size.</para>
        /// <para>Размер узла неверен; сообщение называет узел, ожидаемый размер и фактический размер.</para>
        /// </exception>
        public static void ValidateSize<TSelf, TElement>(ref this TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var size = tree.GetSize(node);
            var leftSize = SizedBinaryTreeAlgorithms.GetLeftSize<TSelf, TElement>(ref tree, node);
            var rightSize = SizedBinaryTreeAlgorithms.GetRightSize<TSelf, TElement>(ref tree, node);
            var expectedSize = (leftSize + rightSize)+TElement.One;
            if (size != expectedSize)
            {
                throw new InvalidOperationException($"Size of {node} is not valid. Expected size: {expectedSize}, actual size: {size}.");
            }
        }

        /// <summary>
        /// <para>
        /// Prints the nodes of the subtree in key order, one node per line, each indented with one tab per level of depth.
        /// </para>
        /// <para>
        /// Печатает узлы поддерева в порядке ключей, по одному узлу на строку, каждый с отступом в одну табуляцию на каждый уровень глубины.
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
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The text of the subtree, or an empty string for an empty subtree.</para>
        /// <para>Текст поддерева или пустая строка для пустого поддерева.</para>
        /// </returns>
        public static string PrintNodes<TSelf, TElement>(ref this TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var stringBuilder = new StringBuilder();
            SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, node, stringBuilder);
            return stringBuilder.ToString();
        }

        /// <summary>
        /// <para>
        /// Appends the nodes of the subtree in key order to the string builder, one node per line, with the root at the zero level of indentation.
        /// </para>
        /// <para>
        /// Добавляет узлы поддерева в порядке ключей в построитель строк, по одному узлу на строку, с корнем на нулевом уровне отступа.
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
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PrintNodes<TSelf, TElement>(ref this TSelf tree, TElement node, StringBuilder sb)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, node, sb, 0);

        /// <summary>
        /// <para>
        /// Appends the nodes of the subtree in key order to the string builder, one node per line, each indented with one tab per level.
        /// </para>
        /// <para>
        /// Добавляет узлы поддерева в порядке ключей в построитель строк, по одному узлу на строку, каждый с отступом в одну табуляцию на уровень.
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
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The level of the root of the subtree: the number of tabs before it; its children get one tab more.</para>
        /// <para>Уровень корня поддерева: число табуляций перед ним; его потомки получают на одну табуляцию больше.</para>
        /// </param>
        public static void PrintNodes<TSelf, TElement>(ref this TSelf tree, TElement node, StringBuilder sb, int level)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (node == default)
            {
                return;
            }
            SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, TSelf.GetLeftOrDefault(ref tree, node), sb, level + 1);
            TSelf.PrintNode(ref tree, node, sb, level);
            sb.AppendLine();
            SizedBinaryTreeExtensions.PrintNodes<TSelf, TElement>(ref tree, TSelf.GetRightOrDefault(ref tree, node), sb, level + 1);
        }

        /// <summary>
        /// <para>
        /// Prints one node without indentation: its index, its value and its size.
        /// </para>
        /// <para>
        /// Печатает один узел без отступа: его индекс, значение и размер.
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
        /// <returns>
        /// <para>The text of the node.</para>
        /// <para>Текст узла.</para>
        /// </returns>
        public static string PrintNode<TSelf, TElement>(ref this TSelf tree, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var stringBuilder = new StringBuilder();
            SizedBinaryTreeAlgorithms.PrintNode<TSelf, TElement>(ref tree, node, stringBuilder);
            return stringBuilder.ToString();
        }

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Contains<TSelf, TElement>(ref this TSelf tree, TElement node, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => TSelf.Contains(ref tree, node, root);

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
        public static void ValidateTree<TSelf, TElement>(ref this TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => TSelf.ValidateTree(ref tree, root);
    }
}
