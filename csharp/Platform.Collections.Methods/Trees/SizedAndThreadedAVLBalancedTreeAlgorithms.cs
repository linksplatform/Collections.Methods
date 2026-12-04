using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Platform.Reflection;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Provides the algorithms of the threaded AVL tree that keeps the sizes of its subtrees for a structure that implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; the structure gets them through the static members that <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/> implements.</para>
    /// <para>Предоставляет алгоритмы прошитого АВЛ-дерева, хранящего размеры своих поддеревьев, для структуры, реализующей <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; структура получает их через статические члены, которые реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// <para>The path buffer of the operations of the structures belongs to the current thread and is reused, so the operations allocate nothing.</para>
    /// <para>Буфер пути операций структур принадлежит текущему потоку и используется повторно, поэтому операции ничего не выделяют.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class SizedAndThreadedAVLBalancedTreeAlgorithms
    {
        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var currentRight = TSelf.GetRightOrDefault(ref tree, current);
            while (currentRight != TElement.Zero)
            {
                current = currentRight;
                currentRight = TSelf.GetRightOrDefault(ref tree, current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it, following only the links that point to children and not the threads.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём, переходя только по ссылкам на потомков, а не по нитям.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var currentLeft = TSelf.GetLeftOrDefault(ref tree, current);
            while (currentLeft != TElement.Zero)
            {
                current = currentLeft;
                currentLeft = TSelf.GetLeftOrDefault(ref tree, current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root that follows only the links to children.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня, который переходит только по ссылкам на потомков.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        public static bool Contains<TSelf, TElement>(ref TSelf tree, TElement node, TElement root)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            while (root != TElement.Zero)
            {
                if (tree.FirstIsToTheLeftOfSecond(node, root)) // node.Key < root.Key
                {
                    root = TSelf.GetLeftOrDefault(ref tree, root);
                }
                else if (tree.FirstIsToTheRightOfSecond(node, root)) // node.Key > root.Key
                {
                    root = TSelf.GetRightOrDefault(ref tree, root);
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
        /// Appends one node to the string builder as the base method does, and then a space, <c>l</c> if the left link is a child or <c>L</c> if it is a thread,
        /// <c>r</c> or <c>R</c> for the right link in the same way, another space and the balance of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк так же, как базовый метод, а затем пробел, <c>l</c>, если левая ссылка — потомок, или <c>L</c>, если она — нить,
        /// <c>r</c> или <c>R</c> для правой ссылки таким же образом, ещё один пробел и баланс узла.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            SizedBinaryTreeAlgorithms.PrintNode<TSelf, TElement>(ref tree, node, sb, level);
            sb.Append(' ');
            sb.Append(tree.GetLeftIsChild(node) ? 'l' : 'L');
            sb.Append(tree.GetRightIsChild(node) ? 'r' : 'R');
            sb.Append(' ');
            sb.Append(tree.GetBalance(node));
            // Like g_tree_node_dump of GLib: a thread is printed as "<" or ">" followed by the node it points to.
            if (!tree.GetLeftIsChild(node) && tree.GetLeft(node) != TElement.Zero)
            {
                sb.Append(" <");
                sb.Append(tree.GetLeft(node));
            }
            if (!tree.GetRightIsChild(node) && tree.GetRight(node) != TElement.Zero)
            {
                sb.Append(" >");
                sb.Append(tree.GetRight(node));
            }
        }

        /// <summary>
        /// <para>
        /// Validates the whole tree like g_tree_node_check of GLib: the size and the balance of every node, the AVL property, the threads and the strict order of the nodes.
        /// </para>
        /// <para>
        /// Проверяет всё дерево подобно g_tree_node_check из GLib: размер и баланс каждого узла, свойство АВЛ-дерева, нити и строгий порядок узлов.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        public static void ValidateTree<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            // Valid sizes also guarantee that the walk below ends: no node is reached twice.
            SizedBinaryTreeExtensions.ValidateSizes<TSelf, TElement>(ref tree, root);
            if (root == TElement.Zero)
            {
                return;
            }
            var previous = TElement.Zero;
            ValidateNodes<TSelf, TElement>(ref tree, root, ref previous, out _);
            ValidateRightThread<TSelf, TElement>(ref tree, previous, TElement.Zero);
        }

        /// <summary>
        /// <para>Validates the subtree in key order and gives its height. The previous node is the last node visited before.</para>
        /// <para>Проверяет поддерево в порядке ключей и выдаёт его высоту. Предыдущий узел — последний посещённый перед ним узел.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void ValidateNodes<TSelf, TElement>(ref TSelf tree, TElement node, ref TElement previous, out int height)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var leftHeight = 0;
            if (tree.GetLeftIsChild(node))
            {
                ValidateNodes<TSelf, TElement>(ref tree, tree.GetLeft(node), ref previous, out leftHeight);
            }
            else if (tree.GetLeft(node) != previous)
            {
                throw new InvalidOperationException($"Left thread of {node} is not valid. Expected node: {previous}, actual node: {tree.GetLeft(node)}.");
            }
            if (previous != TElement.Zero)
            {
                if (!tree.FirstIsToTheLeftOfSecond(previous, node))
                {
                    throw new InvalidOperationException($"Nodes {previous} and {node} are not in order.");
                }
                ValidateRightThread<TSelf, TElement>(ref tree, previous, node);
            }
            previous = node;
            var rightHeight = 0;
            if (tree.GetRightIsChild(node))
            {
                ValidateNodes<TSelf, TElement>(ref tree, tree.GetRight(node), ref previous, out rightHeight);
            }
            var expectedBalance = rightHeight - leftHeight;
            var balance = tree.GetBalance(node);
            if (balance != expectedBalance)
            {
                throw new InvalidOperationException($"Balance of {node} is not valid. Expected balance: {expectedBalance}, actual balance: {balance}.");
            }
            if (balance < -1 || balance > 1)
            {
                throw new InvalidOperationException($"Node {node} is not AVL balanced. Balance: {balance}.");
            }
            height = Math.Max(leftHeight, rightHeight) + 1;
        }

        private static void ValidateRightThread<TSelf, TElement>(ref TSelf tree, TElement node, TElement next)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (!tree.GetRightIsChild(node) && tree.GetRight(node) != next)
            {
                throw new InvalidOperationException($"Right thread of {node} is not valid. Expected node: {next}, actual node: {tree.GetRight(node)}.");
            }
        }

        /// <summary>
        /// <para>
        /// Increases the balance of the node by one, because its right subtree became higher or its left subtree became lower.
        /// </para>
        /// <para>
        /// Увеличивает баланс узла на единицу, потому что его правое поддерево стало выше или его левое поддерево стало ниже.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        public static void IncrementBalance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.SetBalance(node, (sbyte)(tree.GetBalance(node) + 1));

        /// <summary>
        /// <para>
        /// Decreases the balance of the node by one, because its left subtree became higher or its right subtree became lower.
        /// </para>
        /// <para>
        /// Уменьшает баланс узла на единицу, потому что его левое поддерево стало выше или его правое поддерево стало ниже.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        public static void DecrementBalance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.SetBalance(node, (sbyte)(tree.GetBalance(node) - 1));

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the left link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если левая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetLeftOrDefault<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.GetLeftIsChild(node) ? tree.GetLeft(node) : TElement.Zero;

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the right link of the node is a thread or zero.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если правая ссылка узла является нитью или равна нулю.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The index of the node.</para>
        /// <para>Индекс узла.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetRightOrDefault<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => tree.GetRightIsChild(node) ? tree.GetRight(node) : TElement.Zero;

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; its links, size, flags and balance must be zero, as <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.ClearNode"/> leaves them.</para>
        /// <para>Присоединяемый узел; его ссылки, размер, флаги и баланс должны быть нулевыми, как их оставляет <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.ClearNode"/>.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>A node with the same key is already in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>Узел с таким же ключом уже находится в дереве; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        public static void AttachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var path = PathCache<TElement>.Value ?? CreatePath<TElement>();
            // A nested call, for example from an accessor, gets its own buffer; after an exception the buffer is simply dropped.
            PathCache<TElement>.Value = null;
            AttachCore(ref tree, path, ref root, node);
            PathCache<TElement>.Value = path;
        }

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
        /// <param name="path">
        /// <para>The buffer of the path from the root, created by <see cref="CreatePath{TElement}"/>; its first element is zero.</para>
        /// <para>Буфер пути от корня, созданный <see cref="CreatePath{TElement}"/>; его первый элемент равен нулю.</para>
        /// </param>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; its links, size, flags and balance must be zero, as <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.ClearNode"/> leaves them.</para>
        /// <para>Присоединяемый узел; его ссылки, размер, флаги и баланс должны быть нулевыми, как их оставляет <see cref="ISizedBinaryTreeMethods{TSelf, TElement}.ClearNode"/>.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>A node with the same key is already in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>Узел с таким же ключом уже находится в дереве; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        internal static void AttachCore<TSelf, TElement>(ref TSelf tree, TElement[] path, ref TElement root, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            unchecked
            {
                var pathPosition = 1;
                var currentNode = root;
                while (true)
                {
                    if (tree.FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (tree.GetLeftIsChild(currentNode))
                        {
                            SizedBinaryTreeAlgorithms.IncrementSize<TSelf, TElement>(ref tree, currentNode);
                            path[pathPosition++] = currentNode;
                            currentNode = tree.GetLeft(currentNode);
                        }
                        else
                        {
                            // Threads
                            tree.SetLeft(node, tree.GetLeft(currentNode));
                            tree.SetRight(node, currentNode);
                            tree.SetLeft(currentNode, node);
                            tree.SetLeftIsChild(currentNode, true);
                            DecrementBalance<TSelf, TElement>(ref tree, currentNode);
                            tree.SetSize(node, TElement.One);
                            SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, currentNode); // Should be incremented already
                            break;
                        }
                    }
                    else if (tree.FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (tree.GetRightIsChild(currentNode))
                        {
                            SizedBinaryTreeAlgorithms.IncrementSize<TSelf, TElement>(ref tree, currentNode);
                            path[pathPosition++] = currentNode;
                            currentNode = tree.GetRight(currentNode);
                        }
                        else
                        {
                            // Threads
                            tree.SetRight(node, tree.GetRight(currentNode));
                            tree.SetLeft(node, currentNode);
                            tree.SetRight(currentNode, node);
                            tree.SetRightIsChild(currentNode, true);
                            IncrementBalance<TSelf, TElement>(ref tree, currentNode);
                            tree.SetSize(node, TElement.One);
                            SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, currentNode); // Should be incremented already
                            break;
                        }
                    }
                    else
                    {
                        UndoSizeChanges<TSelf, TElement>(ref tree, path, pathPosition, true);
                        throw new InvalidOperationException("Node with the same key already attached to a tree.");
                    }
                }
                // Restore balance. This is the goodness of a non-recursive
                // implementation, when we are done with balancing we 'break'
                // the loop and we are done.
                while (true)
                {
                    var parent = path[--pathPosition];
                    var isLeftNode = parent != default && (currentNode == tree.GetLeft(parent));
                    var currentNodeBalance = tree.GetBalance(currentNode);
                    if (currentNodeBalance < -1 || currentNodeBalance > 1)
                    {
                        currentNode = Balance<TSelf, TElement>(ref tree, currentNode);
                        if (parent == default)
                        {
                            root = currentNode;
                        }
                        else if (isLeftNode)
                        {
                            tree.SetLeft(parent, currentNode);
                            SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, parent);
                        }
                        else
                        {
                            tree.SetRight(parent, currentNode);
                            SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, parent);
                        }
                    }
                    currentNodeBalance = tree.GetBalance(currentNode);
                    if (currentNodeBalance == 0 || parent == default)
                    {
                        break;
                    }
                    if (isLeftNode)
                    {
                        DecrementBalance<TSelf, TElement>(ref tree, parent);
                    }
                    else
                    {
                        IncrementBalance<TSelf, TElement>(ref tree, parent);
                    }
                    currentNode = parent;
                }
            }
        }

        private static TElement Balance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            unchecked
            {
                var rootBalance = tree.GetBalance(node);
                if (rootBalance < -1)
                {
                    var left = tree.GetLeft(node);
                    if (tree.GetBalance(left) > 0)
                    {
                        tree.SetLeft(node, LeftRotateWithBalance<TSelf, TElement>(ref tree, left));
                        SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, node);
                    }
                    node = RightRotateWithBalance<TSelf, TElement>(ref tree, node);
                }
                else if (rootBalance > 1)
                {
                    var right = tree.GetRight(node);
                    if (tree.GetBalance(right) < 0)
                    {
                        tree.SetRight(node, RightRotateWithBalance<TSelf, TElement>(ref tree, right));
                        SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, node);
                    }
                    node = LeftRotateWithBalance<TSelf, TElement>(ref tree, node);
                }
                return node;
            }
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left and updates the sizes, the balances and the child flags: the right child becomes the root of the subtree.
        /// If the right child had no left child, the right link of the old root becomes a thread to the new root.
        /// The caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево и обновляет размеры, балансы и флаги потомков: правый потомок становится корнем поддерева.
        /// Если у правого потомка не было левого потомка, правая ссылка старого корня становится нитью к новому корню.
        /// Вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The root of the subtree; its right link must point to a child.</para>
        /// <para>Корень поддерева; его правая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former right child.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок.</para>
        /// </returns>
        public static TElement LeftRotateWithBalance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            unchecked
            {
                var right = tree.GetRight(node);
                if (tree.GetLeftIsChild(right))
                {
                    tree.SetRight(node, tree.GetLeft(right));
                }
                else
                {
                    tree.SetRightIsChild(node, false);
                    tree.SetLeftIsChild(right, true);
                }
                tree.SetLeft(right, node);
                // Fix size
                tree.SetSize(right, tree.GetSize(node));
                SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, node);
                // Fix balance
                var rootBalance = tree.GetBalance(node);
                var rightBalance = tree.GetBalance(right);
                if (rightBalance <= 0)
                {
                    if (rootBalance >= 1)
                    {
                        tree.SetBalance(right, (sbyte)(rightBalance - 1));
                    }
                    else
                    {
                        tree.SetBalance(right, (sbyte)(rootBalance + rightBalance - 2));
                    }
                    tree.SetBalance(node, (sbyte)(rootBalance - 1));
                }
                else
                {
                    if (rootBalance <= rightBalance)
                    {
                        tree.SetBalance(right, (sbyte)(rootBalance - 2));
                    }
                    else
                    {
                        tree.SetBalance(right, (sbyte)(rightBalance - 1));
                    }
                    tree.SetBalance(node, (sbyte)(rootBalance - rightBalance - 1));
                }
                return right;
            }
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right and updates the sizes, the balances and the child flags: the left child becomes the root of the subtree.
        /// If the left child had no right child, the left link of the old root becomes a thread to the new root.
        /// The caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо и обновляет размеры, балансы и флаги потомков: левый потомок становится корнем поддерева.
        /// Если у левого потомка не было правого потомка, левая ссылка старого корня становится нитью к новому корню.
        /// Вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The root of the subtree; its left link must point to a child.</para>
        /// <para>Корень поддерева; его левая ссылка должна указывать на потомка.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former left child.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок.</para>
        /// </returns>
        public static TElement RightRotateWithBalance<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            unchecked
            {
                var left = tree.GetLeft(node);
                if (tree.GetRightIsChild(left))
                {
                    tree.SetLeft(node, tree.GetRight(left));
                }
                else
                {
                    tree.SetLeftIsChild(node, false);
                    tree.SetRightIsChild(left, true);
                }
                tree.SetRight(left, node);
                // Fix size
                tree.SetSize(left, tree.GetSize(node));
                SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, node);
                // Fix balance
                var rootBalance = tree.GetBalance(node);
                var leftBalance = tree.GetBalance(left);
                if (leftBalance <= 0)
                {
                    if (leftBalance > rootBalance)
                    {
                        tree.SetBalance(left, (sbyte)(leftBalance + 1));
                    }
                    else
                    {
                        tree.SetBalance(left, (sbyte)(rootBalance + 2));
                    }
                    tree.SetBalance(node, (sbyte)(rootBalance - leftBalance + 1));
                }
                else
                {
                    if (rootBalance <= -1)
                    {
                        tree.SetBalance(left, (sbyte)(leftBalance + 1));
                    }
                    else
                    {
                        tree.SetBalance(left, (sbyte)(rootBalance + leftBalance + 2));
                    }
                    tree.SetBalance(node, (sbyte)(rootBalance + 1));
                }
                return left;
            }
        }

        /// <summary>
        /// <para>
        /// Returns the next node in key order: the leftmost node of the right subtree if the node has a right child, otherwise the node that its right thread points to.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел: самый левый узел правого поддерева, если у узла есть правый потомок, иначе узел, на который указывает его правая нить.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The next node, or zero if the node is the last one in the tree.</para>
        /// <para>Следующий узел или ноль, если узел — последний в дереве.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetNext<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var current = tree.GetRight(node);
            if (tree.GetRightIsChild(node))
            {
                return TSelf.GetLeftest(ref tree, current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order: the rightmost node of the left subtree if the node has a left child, otherwise the node that its left thread points to.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел: самый правый узел левого поддерева, если у узла есть левый потомок, иначе узел, на который указывает его левая нить.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <para>The previous node, or zero if the node is the first one in the tree.</para>
        /// <para>Предыдущий узел или ноль, если узел — первый в дереве.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement GetPrevious<TSelf, TElement>(ref TSelf tree, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var current = tree.GetLeft(node);
            if (tree.GetLeftIsChild(node))
            {
                return TSelf.GetRightest(ref tree, current);
            }
            return current;
        }

        /// <summary>
        /// <para>
        /// Undoes the size changes that the search made on the path, so that a failed attach or detach leaves the tree intact.
        /// </para>
        /// <para>
        /// Отменяет изменения размеров, сделанные поиском на пути, чтобы неудачное присоединение или отсоединение оставляло дерево нетронутым.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void UndoSizeChanges<TSelf, TElement>(ref TSelf tree, TElement[] path, int pathPosition, bool sizesWereIncremented)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            while (--pathPosition > 0)
            {
                if (sizesWereIncremented)
                {
                    SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, path[pathPosition]);
                }
                else
                {
                    SizedBinaryTreeAlgorithms.IncrementSize<TSelf, TElement>(ref tree, path[pathPosition]);
                }
            }
        }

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
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <exception cref="InvalidOperationException">
        /// <para>No node with the key of the node is in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>В дереве нет узла с ключом этого узла; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        public static void DetachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var path = PathCache<TElement>.Value ?? CreatePath<TElement>();
            // A nested call, for example from an accessor, gets its own buffer; after an exception the buffer is simply dropped.
            PathCache<TElement>.Value = null;
            DetachCore(ref tree, path, ref root, node);
            PathCache<TElement>.Value = path;
        }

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
        /// <param name="path">
        /// <para>The buffer of the path from the root, created by <see cref="CreatePath{TElement}"/>; its first element is zero.</para>
        /// <para>Буфер пути от корня, созданный <see cref="CreatePath{TElement}"/>; его первый элемент равен нулю.</para>
        /// </param>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
        /// <exception cref="InvalidOperationException">
        /// <para>No node with the key of the node is in the tree; the sizes changed by the search are restored before the exception is thrown.</para>
        /// <para>В дереве нет узла с ключом этого узла; размеры, изменённые поиском, восстанавливаются до выбрасывания исключения.</para>
        /// </exception>
        internal static void DetachCore<TSelf, TElement>(ref TSelf tree, TElement[] path, ref TElement root, TElement node)
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            unchecked
            {
                var pathPosition = 1;
                var currentNode = root;
                while (true)
                {
                    if (tree.FirstIsToTheLeftOfSecond(node, currentNode))
                    {
                        if (!tree.GetLeftIsChild(currentNode))
                        {
                            UndoSizeChanges<TSelf, TElement>(ref tree, path, pathPosition, false);
                            throw new InvalidOperationException("Cannot find a node.");
                        }
                        SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, currentNode);
                        path[pathPosition++] = currentNode;
                        currentNode = tree.GetLeft(currentNode);
                    }
                    else if (tree.FirstIsToTheRightOfSecond(node, currentNode))
                    {
                        if (!tree.GetRightIsChild(currentNode))
                        {
                            UndoSizeChanges<TSelf, TElement>(ref tree, path, pathPosition, false);
                            throw new InvalidOperationException("Cannot find a node.");
                        }
                        SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, currentNode);
                        path[pathPosition++] = currentNode;
                        currentNode = tree.GetRight(currentNode);
                    }
                    else
                    {
                        break;
                    }
                }
                var parent = path[--pathPosition];
                var balanceNode = parent;
                var isLeftNode = parent != default && (currentNode == tree.GetLeft(parent));
                if (!tree.GetLeftIsChild(currentNode))
                {
                    if (!tree.GetRightIsChild(currentNode)) // node has no children
                    {
                        if (parent == default)
                        {
                            root = TElement.Zero;
                        }
                        else if (isLeftNode)
                        {
                            tree.SetLeftIsChild(parent, false);
                            tree.SetLeft(parent, tree.GetLeft(currentNode));
                            IncrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                        else
                        {
                            tree.SetRightIsChild(parent, false);
                            tree.SetRight(parent, tree.GetRight(currentNode));
                            DecrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                    }
                    else // node has a right child
                    {
                        var successor = TSelf.GetNext(ref tree, currentNode);
                        tree.SetLeft(successor, tree.GetLeft(currentNode));
                        var right = tree.GetRight(currentNode);
                        if (parent == default)
                        {
                            root = right;
                        }
                        else if (isLeftNode)
                        {
                            tree.SetLeft(parent, right);
                            IncrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                        else
                        {
                            tree.SetRight(parent, right);
                            DecrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                    }
                }
                else // node has a left child
                {
                    if (!tree.GetRightIsChild(currentNode))
                    {
                        var predecessor = TSelf.GetPrevious(ref tree, currentNode);
                        tree.SetRight(predecessor, tree.GetRight(currentNode));
                        var leftValue = tree.GetLeft(currentNode);
                        if (parent == default)
                        {
                            root = leftValue;
                        }
                        else if (isLeftNode)
                        {
                            tree.SetLeft(parent, leftValue);
                            IncrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                        else
                        {
                            tree.SetRight(parent, leftValue);
                            DecrementBalance<TSelf, TElement>(ref tree, parent);
                        }
                    }
                    else // node has a both children (left and right)
                    {
                        var predecessor = tree.GetLeft(currentNode);
                        var successor = tree.GetRight(currentNode);
                        var successorParent = currentNode;
                        int previousPathPosition = ++pathPosition;
                        // find the immediately next node (and its parent)
                        while (tree.GetLeftIsChild(successor))
                        {
                            path[++pathPosition] = successorParent = successor;
                            successor = tree.GetLeft(successor);
                            if (successorParent != currentNode)
                            {
                                SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, successorParent);
                            }
                        }
                        path[previousPathPosition] = successor;
                        balanceNode = path[pathPosition];
                        // remove 'successor' from the tree
                        if (successorParent != currentNode)
                        {
                            if (!tree.GetRightIsChild(successor))
                            {
                                tree.SetLeftIsChild(successorParent, false);
                            }
                            else
                            {
                                tree.SetLeft(successorParent, tree.GetRight(successor));
                            }
                            IncrementBalance<TSelf, TElement>(ref tree, successorParent);
                            tree.SetRightIsChild(successor, true);
                            tree.SetRight(successor, tree.GetRight(currentNode));
                        }
                        else
                        {
                            DecrementBalance<TSelf, TElement>(ref tree, currentNode);
                        }
                        // set the predecessor's successor link to point to the right place
                        while (tree.GetRightIsChild(predecessor))
                        {
                            predecessor = tree.GetRight(predecessor);
                        }
                        tree.SetRight(predecessor, successor);
                        // prepare 'successor' to replace 'node'
                        var left = tree.GetLeft(currentNode);
                        tree.SetLeftIsChild(successor, true);
                        tree.SetLeft(successor, left);
                        tree.SetBalance(successor, tree.GetBalance(currentNode));
                        SizedBinaryTreeAlgorithms.FixSize<TSelf, TElement>(ref tree, successor);
                        if (parent == default)
                        {
                            root = successor;
                        }
                        else if (isLeftNode)
                        {
                            tree.SetLeft(parent, successor);
                        }
                        else
                        {
                            tree.SetRight(parent, successor);
                        }
                    }
                }
                // restore balance
                if (balanceNode != default)
                {
                    while (true)
                    {
                        var balanceParent = path[--pathPosition];
                        isLeftNode = balanceParent != default && (balanceNode == tree.GetLeft(balanceParent));
                        var currentNodeBalance = tree.GetBalance(balanceNode);
                        if (currentNodeBalance < -1 || currentNodeBalance > 1)
                        {
                            balanceNode = Balance<TSelf, TElement>(ref tree, balanceNode);
                            if (balanceParent == default)
                            {
                                root = balanceNode;
                            }
                            else if (isLeftNode)
                            {
                                tree.SetLeft(balanceParent, balanceNode);
                            }
                            else
                            {
                                tree.SetRight(balanceParent, balanceNode);
                            }
                        }
                        currentNodeBalance = tree.GetBalance(balanceNode);
                        if (currentNodeBalance != 0 || balanceParent == default)
                        {
                            break;
                        }
                        if (isLeftNode)
                        {
                            IncrementBalance<TSelf, TElement>(ref tree, balanceParent);
                        }
                        else
                        {
                            DecrementBalance<TSelf, TElement>(ref tree, balanceParent);
                        }
                        balanceNode = balanceParent;
                    }
                }
                TSelf.ClearNode(ref tree, node);
            }
        }

        /// <summary>
        /// <para>
        /// Resets the links, the size, the child flags and the balance of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки, размер, флаги потомков и баланс узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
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
            where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            tree.SetLeft(node, TElement.Zero);
            tree.SetRight(node, TElement.Zero);
            tree.SetSize(node, TElement.Zero);
            tree.SetLeftIsChild(node, false);
            tree.SetRightIsChild(node, false);
            tree.SetBalance(node, 0);
        }

        /// <summary>
        /// <para>Creates the buffer of the path from the root that an attach or a detach walks; it is long enough for the highest AVL tree with as many nodes as <typeparamref name="TElement"/> can count. Its first element always stays zero.</para>
        /// <para>Создаёт буфер пути от корня, который проходит присоединение или отсоединение; он достаточно длинный для самого высокого АВЛ-дерева с таким числом узлов, которое может сосчитать <typeparamref name="TElement"/>. Его первый элемент всегда остаётся нулём.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <returns>
        /// <para>The new buffer of the path.</para>
        /// <para>Новый буфер пути.</para>
        /// </returns>
        internal static TElement[] CreatePath<TElement>() => new TElement[11 * NumericType<TElement>.BytesSize + 4];

        /// <summary>
        /// <para>Keeps the path buffer of the current thread between the operations of the structures.</para>
        /// <para>Хранит буфер пути текущего потока между операциями структур.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static class PathCache<TElement>
        {
            /// <summary>
            /// <para>The path buffer that no operation of the current thread uses now, or <see langword="null"/>.</para>
            /// <para>Буфер пути, который сейчас не использует ни одна операция текущего потока, или <see langword="null"/>.</para>
            /// </summary>
            [ThreadStatic]
            internal static TElement[]? Value;
        }
    }
}
