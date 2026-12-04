using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Provides the attach, detach and validation of the size balanced tree (Chen Qifeng, "Size Balanced Tree", 2006) for a structure that implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; the structure gets them through the static members that <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/> implements.</para>
    /// <para>Предоставляет присоединение, отсоединение и проверку дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006), для структуры, реализующей <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; структура получает их через статические члены, которые реализует <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/>.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="SizeBalancedTreeMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="SizeBalancedTreeMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class SizeBalancedTreeAlgorithms
    {
        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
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
            SizedBinaryTreeAlgorithms.ValidateTree<TSelf, TElement>(ref tree, root);
            SizedBinaryTreeAlgorithms.ValidateSizeBalance<TSelf, TElement>(ref tree, root);
        }

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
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
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        public static void AttachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var size = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
            if (AttachCounting<TSelf, TElement>(ref tree, ref root, node) > SizedBinaryTreeAlgorithms.GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                root = SizedBinaryTreeAlgorithms.RebuildComplete<TSelf, TElement>(ref tree, root);
            }
        }

        /// <summary>
        /// <para>
        /// Recursively attaches the node to the subtree: increases the sizes on the path, inserts the node as a leaf
        /// and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Рекурсивно присоединяет узел к поддереву: увеличивает размеры на пути, вставляет узел как лист
        /// и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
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
        /// <para>The reference to the root of the subtree, or to zero where the node is inserted; it changes when the root changes.</para>
        /// <para>Ссылка на корень поддерева или на ноль там, куда вставляется узел; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes of the tree that the path passed before the node was attached.</para>
        /// <para>Число узлов дерева, которые прошёл путь до присоединения узла.</para>
        /// </returns>
        private static int AttachCounting<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (root == TElement.Zero)
            {
                tree.SetSize(node, TElement.One);
                root = node;
                return 0;
            }
            SizedBinaryTreeAlgorithms.IncrementSize<TSelf, TElement>(ref tree, root);
            int passed;
            if (tree.FirstIsToTheLeftOfSecond(node, root))
            {
                passed = AttachCounting<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root), node);
                LeftMaintain<TSelf, TElement>(ref tree, ref root);
            }
            else
            {
                passed = AttachCounting<TSelf, TElement>(ref tree, ref tree.GetRightReference(root), node);
                RightMaintain<TSelf, TElement>(ref tree, ref root);
            }
            return passed + 1;
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Отсоединяет узел от поддерева с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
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
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="nodeToDetach">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        public static void DetachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement nodeToDetach)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var size = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
            if (DetachCounting<TSelf, TElement>(ref tree, ref root, nodeToDetach) > SizedBinaryTreeAlgorithms.GetMaximumBalancedHeight(size))
            {
                // The path was longer than in any size balanced tree, so the tree was built by other code.
                root = SizedBinaryTreeAlgorithms.RebuildComplete<TSelf, TElement>(ref tree, root);
            }
        }

        /// <summary>
        /// <para>
        /// Recursively detaches the node from the subtree: finds it by its key, replaces it with its child or, if it has two children,
        /// with its neighbour in key order from the larger subtree, decreases the sizes on the path,
        /// restores the size balanced tree properties on the way back up and clears the node.
        /// </para>
        /// <para>
        /// Рекурсивно отсоединяет узел от поддерева: находит его по ключу, заменяет его потомком или, если у него два потомка,
        /// соседним в порядке ключей узлом из большего поддерева, уменьшает размеры на пути,
        /// восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути и очищает узел.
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
        /// <para>The reference to the root of the subtree; it changes when the root changes.</para>
        /// <para>Ссылка на корень поддерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes that the paths to the node and to its replacement passed.</para>
        /// <para>Число узлов, которые прошли пути к узлу и к его замене.</para>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        private static int DetachCounting<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (root == TElement.Zero)
            {
                throw new InvalidOperationException($"The node {node} is not in the tree.");
            }
            if (tree.FirstIsToTheLeftOfSecond(node, root))
            {
                var passed = DetachCounting<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root), node);
                SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, root);
                // The left subtree became smaller, so the right one may become too heavy.
                RightMaintain<TSelf, TElement>(ref tree, ref root);
                return passed + 1;
            }
            if (tree.FirstIsToTheRightOfSecond(node, root))
            {
                var passed = DetachCounting<TSelf, TElement>(ref tree, ref tree.GetRightReference(root), node);
                SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, root);
                // The right subtree became smaller, so the left one may become too heavy.
                LeftMaintain<TSelf, TElement>(ref tree, ref root);
                return passed + 1;
            }
            if (root != node)
            {
                throw new InvalidOperationException("Duplicate link found in the tree.");
            }
            var left = tree.GetLeft(node);
            var right = tree.GetRight(node);
            if (left != TElement.Zero && right != TElement.Zero)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                TElement replacement;
                int passed;
                var fromLeft = tree.GetSize(left) > tree.GetSize(right);
                if (fromLeft)
                {
                    replacement = TSelf.GetRightest(ref tree, left);
                    passed = DetachCounting<TSelf, TElement>(ref tree, ref tree.GetLeftReference(node), replacement);
                }
                else
                {
                    replacement = TSelf.GetLeftest(ref tree, right);
                    passed = DetachCounting<TSelf, TElement>(ref tree, ref tree.GetRightReference(node), replacement);
                }
                tree.SetLeft(replacement, tree.GetLeft(node));
                tree.SetRight(replacement, tree.GetRight(node));
                tree.SetSize(replacement, tree.GetSize(node) - TElement.One);
                root = replacement;
                TSelf.ClearNode(ref tree, node);
                if (fromLeft)
                {
                    RightMaintain<TSelf, TElement>(ref tree, ref root);
                }
                else
                {
                    LeftMaintain<TSelf, TElement>(ref tree, ref root);
                }
                return passed + 1;
            }
            root = left != TElement.Zero ? left : right;
            TSelf.ClearNode(ref tree, node);
            return 1;
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties of the subtree when its left side may have become too heavy (<c>Maintain(t, false)</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, когда его левая сторона могла стать слишком тяжёлой (<c>Maintain(t, false)</c> в статье).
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
        /// <remarks>
        /// <para>The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.</para>
        /// <para>Поддерево никогда не пусто: оно лежит на пути операции или является потомком узла, который только что поднял поворот.</para>
        /// </remarks>
        private static void LeftMaintain<TSelf, TElement>(ref TSelf tree, ref TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var rootLeftNode = tree.GetLeft(root);
            if (rootLeftNode != TElement.Zero)
            {
                var rootRightNode = tree.GetRight(root);
                var rootRightNodeSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, rootRightNode);
                var rootLeftNodeLeftNode = tree.GetLeft(rootLeftNode);
                if (rootLeftNodeLeftNode != TElement.Zero && tree.GetSize(rootLeftNodeLeftNode) > rootRightNodeSize)
                {
                    SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                }
                else
                {
                    var rootLeftNodeRightNode = tree.GetRight(rootLeftNode);
                    if (rootLeftNodeRightNode != TElement.Zero && tree.GetSize(rootLeftNodeRightNode) > rootRightNodeSize)
                    {
                        SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root));
                        SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                    }
                    else
                    {
                        return;
                    }
                }
                LeftMaintain<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root));
                RightMaintain<TSelf, TElement>(ref tree, ref tree.GetRightReference(root));
                RightMaintain<TSelf, TElement>(ref tree, ref root);
                LeftMaintain<TSelf, TElement>(ref tree, ref root);
            }
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties of the subtree when its right side may have become too heavy (<c>Maintain(t, true)</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, когда его правая сторона могла стать слишком тяжёлой (<c>Maintain(t, true)</c> в статье).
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
        /// <remarks>
        /// <para>The subtree is never empty: it is on the path of the operation or is a child of the node that a rotation has just moved up.</para>
        /// <para>Поддерево никогда не пусто: оно лежит на пути операции или является потомком узла, который только что поднял поворот.</para>
        /// </remarks>
        private static void RightMaintain<TSelf, TElement>(ref TSelf tree, ref TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var rootRightNode = tree.GetRight(root);
            if (rootRightNode != TElement.Zero)
            {
                var rootLeftNode = tree.GetLeft(root);
                var rootLeftNodeSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, rootLeftNode);
                var rootRightNodeRightNode = tree.GetRight(rootRightNode);
                if (rootRightNodeRightNode != TElement.Zero && tree.GetSize(rootRightNodeRightNode) > rootLeftNodeSize)
                {
                    SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                }
                else
                {
                    var rootRightNodeLeftNode = tree.GetLeft(rootRightNode);
                    if (rootRightNodeLeftNode != TElement.Zero && tree.GetSize(rootRightNodeLeftNode) > rootLeftNodeSize)
                    {
                        SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref tree.GetRightReference(root));
                        SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                    }
                    else
                    {
                        return;
                    }
                }
                LeftMaintain<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root));
                RightMaintain<TSelf, TElement>(ref tree, ref tree.GetRightReference(root));
                RightMaintain<TSelf, TElement>(ref tree, ref root);
                LeftMaintain<TSelf, TElement>(ref tree, ref root);
            }
        }
    }
}
