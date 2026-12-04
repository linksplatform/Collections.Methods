using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks failed operations, the helper methods of the trees and the rotations of the AVL tree.</para>
    /// <para>Проверяет неудачные операции, вспомогательные методы деревьев и повороты АВЛ-дерева.</para>
    /// </summary>
    public static class TreeEdgeCaseTests
    {
        /// <summary>
        /// <para>The two kinds of size balanced trees that the theories check: the recursive one and the recursionless one.</para>
        /// <para>Два вида деревьев, сбалансированных по размеру, которые проверяют теории: рекурсивное и безрекурсивное.</para>
        /// </summary>
        /// <value>
        /// <para>One row with <see langword="false"/> for the recursive tree and one row with <see langword="true"/> for the recursionless tree.</para>
        /// <para>Одна строка со значением <see langword="false"/> для рекурсивного дерева и одна строка со значением <see langword="true"/> для безрекурсивного дерева.</para>
        /// </value>
        public static IEnumerable<object[]> SizeBalancedTrees => new[] { new object[] { false }, new object[] { true } };

        /// <summary>
        /// <para>Detaching a node that is not in the tree, from an empty or a filled tree, throws <see cref="InvalidOperationException"/> with the message "The node N is not in the tree." and does not change the tree.</para>
        /// <para>Отсоединение узла, которого нет в дереве, от пустого или заполненного дерева выбрасывает <see cref="InvalidOperationException"/> с сообщением "The node N is not in the tree." и не меняет дерево.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void DetachOfAMissingNodeLeavesTheTreeIntact(bool recursionless)
        {
            var tree = CreateSizeBalancedTree(recursionless, 16);
            ref var root = ref tree.Root;
            var exception = Assert.Throws<InvalidOperationException>(() => tree.Detach(ref tree.Root, 1));
            Assert.Equal("The node 1 is not in the tree.", exception.Message);
            for (uint node = 2; node <= 12; node += 2)
            {
                tree.Attach(ref root, node);
            }
            var shape = SizeBalancedTreeRotationTests.Shape(tree, root, 14);
            foreach (var missing in new uint[] { 1, 5, 13 })
            {
                exception = Assert.Throws<InvalidOperationException>(() => tree.Detach(ref tree.Root, missing));
                Assert.Equal($"The node {missing} is not in the tree.", exception.Message);
                Assert.Equal(shape, SizeBalancedTreeRotationTests.Shape(tree, root, 14));
            }
        }

        /// <summary>
        /// <para>When two nodes share one key, detaching the node that the search does not reach first throws <see cref="InvalidOperationException"/> with the message "Duplicate link found in the tree." and does not change the tree; both nodes can still be detached in the other order.</para>
        /// <para>Когда два узла имеют один ключ, отсоединение узла, до которого поиск доходит не первым, выбрасывает <see cref="InvalidOperationException"/> с сообщением "Duplicate link found in the tree." и не меняет дерево; оба узла всё ещё можно отсоединить в другом порядке.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void DetachOfANodeWhoseKeyIsSharedFailsAndLeavesTheTreeIntact(bool recursionless)
        {
            var tree = recursionless ? (SizedBinaryTreeMethodsBase<uint>)new HalfKeyRecursionlessSizeBalancedTree() : new HalfKeySizeBalancedTree();
            var inspectable = (IInspectableTree<uint>)tree;
            uint root = 0;
            // Nodes 2 and 3 have the same key 1, so the second one goes to the right of the first one.
            tree.Attach(ref root, 2);
            tree.Attach(ref root, 3);
            Assert.Equal(2u, root);
            var shape = SizeBalancedTreeRotationTests.Shape(inspectable, root, 5);
            var exception = Assert.Throws<InvalidOperationException>(() => tree.Detach(ref root, 3));
            Assert.Equal("Duplicate link found in the tree.", exception.Message);
            Assert.Equal(shape, SizeBalancedTreeRotationTests.Shape(inspectable, root, 5));
            Assert.True(tree.Contains(3, root));
            tree.Detach(ref root, 2);
            tree.Detach(ref root, 3);
            Assert.Equal(0u, root);
        }

        /// <summary>
        /// <para>In the AVL tree, attaching a node that is already attached throws "Node with the same key already attached to a tree." and detaching a missing node throws "Cannot find a node."; in both cases the links, threads, sizes and balances of the tree stay the same.</para>
        /// <para>В АВЛ-дереве присоединение уже присоединённого узла выбрасывает "Node with the same key already attached to a tree.", а отсоединение отсутствующего узла выбрасывает "Cannot find a node."; в обоих случаях ссылки, нити, размеры и показатели баланса дерева остаются прежними.</para>
        /// </summary>
        [Fact]
        public static void FailedAttachAndDetachOfTheAVLTreeLeaveTheTreeIntact()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(34);
            Assert.Equal("Cannot find a node.", Assert.Throws<InvalidOperationException>(() => tree.Detach(ref tree.Root, 1)).Message);
            for (uint node = 2; node <= 32; node += 2)
            {
                tree.Attach(ref tree.Root, node);
            }
            var shape = AvlShape(tree, 33);
            foreach (var node in new uint[] { 2, 16, 32, 10 })
            {
                Assert.Equal("Node with the same key already attached to a tree.", Assert.Throws<InvalidOperationException>(() => tree.Attach(ref tree.Root, node)).Message);
                Assert.Equal(shape, AvlShape(tree, 33));
            }
            foreach (var node in new uint[] { 1, 15, 17, 33 })
            {
                Assert.Equal("Cannot find a node.", Assert.Throws<InvalidOperationException>(() => tree.Detach(ref tree.Root, node)).Message);
                Assert.Equal(shape, AvlShape(tree, 33));
            }
            tree.ValidateSizes(tree.Root);
        }

        /// <summary>
        /// <para><see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight(TElement)"/> returns the height of the sparsest AVL tree with the given number of nodes, for small counts and for the largest counts of <see cref="byte"/>, <see cref="uint"/> and <see cref="ulong"/>, without overflowing.</para>
        /// <para><see cref="SizedBinaryTreeMethodsBase{TElement}.GetMaximumBalancedHeight(TElement)"/> возвращает высоту самого разреженного АВЛ-дерева с заданным числом узлов как для малых количеств, так и для наибольших количеств типов <see cref="byte"/>, <see cref="uint"/> и <see cref="ulong"/>, не переполняясь.</para>
        /// </summary>
        [Fact]
        public static void MaximumBalancedHeightMatchesTheSparsestTrees()
        {
            Assert.Equal(0, SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(0));
            Assert.Equal(1, SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(1));
            Assert.Equal(2, SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(2));
            Assert.Equal(2, SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(3));
            Assert.Equal(3, SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(4));
            for (var count = 0; count <= 5000; count++)
            {
                Assert.Equal(TreeBalanceTests.MaximumHeight(count), SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight((uint)count));
            }
            // The largest sizes stop the sequence before it overflows.
            Assert.Equal(Reference(byte.MaxValue), SizedBinaryTreeMethodsBase<byte>.GetMaximumBalancedHeight(byte.MaxValue));
            Assert.Equal(Reference(uint.MaxValue), SizedBinaryTreeMethodsBase<uint>.GetMaximumBalancedHeight(uint.MaxValue));
            Assert.Equal(Reference(ulong.MaxValue), SizedBinaryTreeMethodsBase<ulong>.GetMaximumBalancedHeight(ulong.MaxValue));
            Assert.Equal(91, SizedBinaryTreeMethodsBase<ulong>.GetMaximumBalancedHeight(ulong.MaxValue));

            static int Reference(BigInteger count)
            {
                var height = 0;
                BigInteger previous = 0, current = 1;
                while (current <= count)
                {
                    height++;
                    (previous, current) = (current, current + previous + 1);
                }
                return height;
            }
        }

        /// <summary>
        /// <para>Every tree with <see cref="byte"/> nodes can hold all 255 nodes, so that the size of its root is <see cref="byte.MaxValue"/>, stays balanced and becomes empty again after all the nodes are detached.</para>
        /// <para>Каждое дерево с узлами типа <see cref="byte"/> может вместить все 255 узлов, так что размер его корня равен <see cref="byte.MaxValue"/>, остаётся сбалансированным и снова становится пустым после отсоединения всех узлов.</para>
        /// </summary>
        [Fact]
        public static void TreesHoldAsManyNodesAsTheirElementTypeCanCount()
        {
            // Node 0 is the null node, so byte trees hold the nodes 1..255 and the size of their root reaches byte.MaxValue.
            FillAndEmpty(new InspectableSizeBalancedTree<byte>(byte.MaxValue + 1), tree => ref tree.Root);
            FillAndEmpty(new InspectableRecursionlessSizeBalancedTree<byte>(byte.MaxValue + 1), tree => ref tree.Root);
            FillAndEmpty(new InspectableSizedAndThreadedAVLBalancedTree<byte>(byte.MaxValue + 1), tree => ref tree.Root);

            static void FillAndEmpty<TTree>(TTree tree, RootOf<TTree> rootOf) where TTree : SizedBinaryTreeMethodsBase<byte>, IInspectableTree<byte>
            {
                var random = new System.Random(115);
                var nodes = Enumerable.Range(1, byte.MaxValue).Select(node => (byte)node).OrderBy(_ => random.Next()).ToArray();
                foreach (var node in nodes)
                {
                    tree.Attach(ref rootOf(tree), node);
                }
                Assert.Equal(byte.MaxValue, tree.SizeOf(rootOf(tree)));
                Assert.InRange(HeightOf(tree, rootOf(tree)), 8, SizedBinaryTreeMethodsBase<byte>.GetMaximumBalancedHeight(byte.MaxValue));
                Assert.All(nodes, node => Assert.True(tree.Contains(node, rootOf(tree))));
                foreach (var node in nodes.AsEnumerable().Reverse())
                {
                    tree.Detach(ref rootOf(tree), node);
                }
                Assert.Equal(0, rootOf(tree));
            }

            static int HeightOf(IInspectableTree<byte> tree, byte node) => node == 0 ? 0 : 1 + Math.Max(HeightOf(tree, tree.LeftOf(node)), HeightOf(tree, tree.RightOf(node)));
        }

        private delegate ref byte RootOf<TTree>(TTree tree);

        /// <summary>
        /// <para>When other code links the nodes of the AVL tree into a chain deeper than any AVL tree of <see cref="byte"/> nodes can be, attach and detach throw <see cref="IndexOutOfRangeException"/> instead of writing past the end of their path buffer.</para>
        /// <para>Когда другой код связывает узлы АВЛ-дерева в цепочку глубже, чем может быть любое АВЛ-дерево из узлов типа <see cref="byte"/>, присоединение и отсоединение выбрасывают <see cref="IndexOutOfRangeException"/> вместо записи за конец своего буфера пути.</para>
        /// </summary>
        [Fact]
        public static void AVLTreeDeeperThanAnyAVLTreeThrowsInsteadOfOverflowingItsPath()
        {
            // No AVL tree of byte nodes is deeper than 15 levels, so the path buffer
            // holds 15 nodes. A chain of 20 nodes is only possible when other code
            // links the nodes, and then attach and detach throw instead of writing
            // past the end of the path.
            var tree = new ChainedAVLTree();
            tree.LinkRightChain(20);
            Assert.Throws<IndexOutOfRangeException>(() => tree.Attach(ref tree.Root, 21));
            tree.LinkRightChain(20);
            Assert.Throws<IndexOutOfRangeException>(() => tree.Detach(ref tree.Root, 20));
        }

        private sealed class ChainedAVLTree : InspectableSizedAndThreadedAVLBalancedTree<byte>
        {
            public ChainedAVLTree() : base(byte.MaxValue + 1) { }

            /// <summary>
            /// <para>Links the nodes 1..count into a path of right children that no AVL tree has.</para>
            /// <para>Связывает узлы 1..count в путь из правых потомков, которого нет ни в одном АВЛ-дереве.</para>
            /// </summary>
            public void LinkRightChain(byte count)
            {
                for (byte node = 1; node <= count; node++)
                {
                    SetLeft(node, (byte)(node - 1));
                    SetLeftIsChild(node, false);
                    SetRight(node, node < count ? (byte)(node + 1) : (byte)0);
                    SetRightIsChild(node, node < count);
                    SetSize(node, (byte)(count - node + 1));
                    SetBalance(node, node < count ? (sbyte)1 : (sbyte)0);
                }
                Root = 1;
            }
        }

        /// <summary>
        /// <para>Rebuilding a path of 1 to 128 left children makes a valid size balanced tree whose height is the smallest possible one, the binary logarithm of the count plus one; rebuilding an empty tree returns 0.</para>
        /// <para>Перестроение пути из 1–128 левых потомков создаёт правильное дерево, сбалансированное по размеру, высота которого наименьшая возможная — двоичный логарифм количества плюс один; перестроение пустого дерева возвращает 0.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void RebuildMakesACompleteTree(bool recursionless)
        {
            var tree = CreateSizeBalancedTree(recursionless, 130);
            Assert.Equal(0u, tree.Rebuild(0));
            for (uint count = 1; count <= 128; count++)
            {
                // A path of left children: the largest key is the root.
                for (uint node = 1; node <= count; node++)
                {
                    tree.SetNode(node, node > 1 ? node - 1 : 0, 0, node);
                }
                var root = tree.Rebuild(count);
                SizeBalancedTreeRotationTests.AssertValid(tree, root, (int)count);
                Assert.Equal(BitOperations.Log2(count) + 1, SizeBalancedTreeRotationTests.Height(tree, root));
            }
        }

        /// <summary>
        /// <para>The validation of sizes accepts right sizes and an empty tree, reports a wrong size with the node, the expected size and the actual size, and fixing the sizes makes them right again; validating one node finds only its own wrong size, while validating the subtree finds wrong sizes below too.</para>
        /// <para>Проверка размеров принимает правильные размеры и пустое дерево, сообщает о неправильном размере с указанием узла, ожидаемого и фактического размера, а исправление размеров снова делает их правильными; проверка одного узла находит только его собственный неправильный размер, а проверка поддерева находит и неправильные размеры ниже.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void SizesAreValidatedAndFixed(bool recursionless)
        {
            var tree = CreateSizeBalancedTree(recursionless, 8);
            tree.FixSizes(0);
            tree.ValidateSizes(0);
            for (uint node = 1; node <= 7; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            tree.ValidateSizes(tree.Root);
            tree.ValidateSize(tree.Root);
            var root = tree.Root;
            Assert.Equal(4u, root);
            tree.SetNode(root, tree.LeftOf(root), tree.RightOf(root), 1);
            Assert.Equal("Size of 4 is not valid. Expected size: 7, actual size: 1.", Assert.Throws<InvalidOperationException>(() => tree.ValidateSizes(root)).Message);
            Assert.Equal("Size of 4 is not valid. Expected size: 7, actual size: 1.", Assert.Throws<InvalidOperationException>(() => tree.ValidateSize(root)).Message);
            tree.FixSizes(root);
            tree.ValidateSizes(root);
            // A wrong size below is found by the validation of the whole subtree, but not by the validation of the node alone.
            tree.SetNode(1, 0, 0, 2);
            tree.ValidateSize(root);
            Assert.Equal("Size of 2 is not valid. Expected size: 4, actual size: 3.", Assert.Throws<InvalidOperationException>(() => tree.ValidateSizes(root)).Message);
            tree.FixSizes(root);
            tree.ValidateSizes(root);
            Assert.Equal(7u, tree.SizeOf(root));
        }

        /// <summary>
        /// <para>Fixing the sizes of a valid AVL tree keeps them valid and keeps the size of the root equal to the number of nodes.</para>
        /// <para>Исправление размеров правильного АВЛ-дерева сохраняет их правильными, а размер корня — равным числу узлов.</para>
        /// </summary>
        [Fact]
        public static void SizesOfTheAVLTreeAreValidatedAndFixed()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(8);
            for (uint node = 1; node <= 7; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            tree.FixSizes(tree.Root);
            tree.ValidateSizes(tree.Root);
            Assert.Equal(7u, tree.SizeOf(tree.Root));
        }

        /// <summary>
        /// <para>A node of a size balanced tree is printed as its index, its key and its size, such as "22 s3", and a tree is printed with one line for each node in key order, indented by its depth; an empty tree is printed as an empty string.</para>
        /// <para>Узел дерева, сбалансированного по размеру, выводится как его индекс, ключ и размер, например "22 s3", а дерево выводится по одной строке на узел в порядке ключей с отступом по его глубине; пустое дерево выводится как пустая строка.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void NodesArePrinted(bool recursionless)
        {
            var tree = CreateSizeBalancedTree(recursionless, 4);
            for (uint node = 1; node <= 3; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Equal("22 s3", tree.PrintNode(2));
            Assert.Equal($"\t11 s1{Environment.NewLine}22 s3{Environment.NewLine}\t33 s1{Environment.NewLine}", tree.PrintNodes(tree.Root));
            var stringBuilder = new StringBuilder();
            tree.PrintNodeTo(3, stringBuilder);
            Assert.Equal("33 s1", stringBuilder.ToString());
            Assert.Equal(string.Empty, tree.PrintNodes(0));
        }

        /// <summary>
        /// <para>A node of the AVL tree is printed with its size, whether its left and right links are children (l, r) or threads (L, R), and its balance, such as "22 s3 lr 0".</para>
        /// <para>Узел АВЛ-дерева выводится с его размером, признаками того, являются ли его левая и правая ссылки потомками (l, r) или нитями (L, R), и показателем баланса, например "22 s3 lr 0".</para>
        /// </summary>
        [Fact]
        public static void NodesOfTheAVLTreeArePrinted()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(4);
            for (uint node = 1; node <= 3; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Equal("22 s3 lr 0", tree.PrintNode(2));
            // Like g_tree_node_dump of GLib, a thread is printed as "<" or ">" followed by the node it points to; the threads at both ends point to no node.
            Assert.Equal("11 s1 LR 0 >2", tree.PrintNode(1));
            Assert.Equal("33 s1 LR 0 <2", tree.PrintNode(3));
            Assert.Equal($"\t11 s1 LR 0 >2{Environment.NewLine}22 s3 lr 0{Environment.NewLine}\t33 s1 LR 0 <2{Environment.NewLine}", tree.PrintNodes(tree.Root));
        }

        /// <summary>
        /// <para>In a size balanced tree the leftest and the rightest nodes are the smallest and the largest keys, and the next and the previous nodes are found for every node that has a right or a left subtree respectively.</para>
        /// <para>В дереве, сбалансированном по размеру, самый левый и самый правый узлы — это наименьший и наибольший ключи, а следующий и предыдущий узлы находятся для каждого узла, у которого есть соответственно правое или левое поддерево.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void NeighboursAreFound(bool recursionless)
        {
            const uint count = 100;
            var tree = CreateSizeBalancedTree(recursionless, (int)count + 1);
            var random = new System.Random(605);
            foreach (var node in Enumerable.Range(1, (int)count).OrderBy(_ => random.Next()))
            {
                tree.Attach(ref tree.Root, (uint)node);
            }
            Assert.Equal(1u, tree.LeftestOf(tree.Root));
            Assert.Equal(count, tree.RightestOf(tree.Root));
            for (uint node = 1; node <= count; node++)
            {
                // Without threads only the neighbours inside the subtree of the node can be found.
                if (tree.RightOf(node) != 0)
                {
                    Assert.Equal(node + 1, tree.NextOf(node));
                }
                if (tree.LeftOf(node) != 0)
                {
                    Assert.Equal(node - 1, tree.PreviousOf(node));
                }
            }
        }

        /// <summary>
        /// <para>In the AVL tree the threads lead from every node to its next and previous nodes in key order, and to 0 after the last node and before the first one.</para>
        /// <para>В АВЛ-дереве нити ведут от каждого узла к следующему и предыдущему узлам в порядке ключей и к 0 после последнего узла и перед первым.</para>
        /// </summary>
        [Fact]
        public static void NeighboursAreFoundInTheAVLTree()
        {
            const uint count = 100;
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>((int)count + 1);
            var random = new System.Random(605);
            foreach (var node in Enumerable.Range(1, (int)count).OrderBy(_ => random.Next()))
            {
                tree.Attach(ref tree.Root, (uint)node);
            }
            Assert.Equal(1u, tree.LeftestOf(tree.Root));
            Assert.Equal(count, tree.RightestOf(tree.Root));
            for (uint node = 1; node <= count; node++)
            {
                // Threads lead to the neighbours of every node.
                Assert.Equal(node < count ? node + 1 : 0, tree.NextOf(node));
                Assert.Equal(node - 1, tree.PreviousOf(node));
            }
        }

        /// <summary>
        /// <para>Rotations of the AVL tree keep the sizes, the threads and the balances right whatever the balances before the rotation are.</para>
        /// <para>Повороты АВЛ-дерева сохраняют правильными размеры, нити и показатели баланса, какими бы ни были показатели баланса до поворота.</para>
        /// </summary>
        [Fact]
        public static void AVLRotationsKeepBalancesSizesAndThreads()
        {
            var random = new System.Random(476);
            var branches = new HashSet<string>();
            for (var trial = 0; trial < 300; trial++)
            {
                var count = random.Next(2, 40);
                var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(count + 1);
                foreach (var node in Enumerable.Range(1, count).OrderBy(_ => random.Next()))
                {
                    tree.Attach(ref tree.Root, (uint)node);
                }
                for (var rotation = 0; rotation < 8; rotation++)
                {
                    var root = tree.Root;
                    var left = random.Next(2) == 0;
                    var child = left ? tree.RightOf(root) : tree.LeftOf(root);
                    if (child == 0)
                    {
                        left = !left;
                        child = left ? tree.RightOf(root) : tree.LeftOf(root);
                    }
                    int rootBalance = tree.BalanceOf(root), childBalance = tree.BalanceOf(child);
                    branches.Add($"{(left ? "L" : "R")}{Math.Sign(childBalance)}{Math.Sign(rootBalance)}");
                    tree.Root = left ? tree.RotateLeftWithBalance(root) : tree.RotateRightWithBalance(root);
                    Assert.Equal(child, tree.Root);
                    AssertAvlLinks(tree, count);
                }
            }
            // Every sign of the balance of the child was met with every sign of the balance of the root, in both directions.
            Assert.True(branches.Count == 2 * 3 * 3, string.Join(",", branches));
        }

        private static void AssertAvlLinks(InspectableSizedAndThreadedAVLBalancedTree<uint> tree, int count)
        {
            var keys = new List<uint>();
            Height(tree.Root);
            Assert.Equal(Enumerable.Range(1, count).Select(i => (uint)i), keys);
            for (uint node = 1; node <= count; node++)
            {
                if (!tree.LeftIsChildOf(node))
                {
                    Assert.Equal(node - 1, tree.LeftLinkOf(node));
                }
                if (!tree.RightIsChildOf(node))
                {
                    Assert.Equal(node < count ? node + 1 : 0, tree.RightLinkOf(node));
                }
            }

            int Height(uint node)
            {
                if (node == 0)
                {
                    return 0;
                }
                var left = Height(tree.LeftOf(node));
                keys.Add(node);
                var right = Height(tree.RightOf(node));
                Assert.Equal(right - left, tree.BalanceOf(node));
                Assert.Equal(tree.SizeOf(tree.LeftOf(node)) + tree.SizeOf(tree.RightOf(node)) + 1, tree.SizeOf(node));
                return 1 + Math.Max(left, right);
            }
        }

        private static string AvlShape(InspectableSizedAndThreadedAVLBalancedTree<uint> tree, int count)
        {
            var shape = new StringBuilder().Append(tree.Root).Append(';');
            for (uint node = 1; node <= count; node++)
            {
                shape.Append(tree.LeftLinkOf(node)).Append(tree.LeftIsChildOf(node) ? 'l' : 'L').Append(',')
                     .Append(tree.RightLinkOf(node)).Append(tree.RightIsChildOf(node) ? 'r' : 'R').Append(',')
                     .Append(tree.SizeOf(node)).Append(',').Append(tree.BalanceOf(node)).Append(';');
            }
            return shape.ToString();
        }

        private static ISizeBalancedTestTree CreateSizeBalancedTree(bool recursionless, int capacity) => recursionless
            ? new RecursionlessTestTree(capacity)
            : new RecursiveTestTree(capacity);

        /// <summary>
        /// <para>The members that the tests of this class use from both kinds of size balanced test trees.</para>
        /// <para>Члены обоих видов тестовых деревьев, сбалансированных по размеру, используемые тестами этого класса.</para>
        /// </summary>
        private interface ISizeBalancedTestTree : IInspectableTree<uint>
        {
            ref uint Root { get; }

            void Attach(ref uint root, uint node);

            void Detach(ref uint root, uint node);

            uint Rebuild(uint root);

            void SetNode(uint node, uint left, uint right, uint size);

            uint NextOf(uint node);

            uint PreviousOf(uint node);

            uint LeftestOf(uint node);

            uint RightestOf(uint node);

            void FixSizes(uint node);

            void ValidateSizes(uint node);

            void ValidateSize(uint node);

            string PrintNodes(uint node);

            string PrintNode(uint node);

            void PrintNodeTo(uint node, StringBuilder stringBuilder);
        }

        private sealed class RecursiveTestTree : InspectableSizeBalancedTree<uint>, ISizeBalancedTestTree
        {
            public RecursiveTestTree(int capacity) : base(capacity) { }

            ref uint ISizeBalancedTestTree.Root => ref Root;
        }

        private sealed class RecursionlessTestTree : InspectableRecursionlessSizeBalancedTree<uint>, ISizeBalancedTestTree
        {
            public RecursionlessTestTree(int capacity) : base(capacity) { }

            ref uint ISizeBalancedTestTree.Root => ref Root;
        }

        /// <summary>
        /// <para>A tree whose key of a node is half of the node, so that two nodes can share one key.</para>
        /// <para>Дерево, в котором ключ узла равен половине узла, поэтому два узла могут иметь один ключ.</para>
        /// </summary>
        internal sealed class HalfKeySizeBalancedTree : InspectableSizeBalancedTree<uint>
        {
            public HalfKeySizeBalancedTree() : base(8) { }

            protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first / 2 < second / 2;

            protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first / 2 > second / 2;
        }

        internal sealed class HalfKeyRecursionlessSizeBalancedTree : InspectableRecursionlessSizeBalancedTree<uint>
        {
            public HalfKeyRecursionlessSizeBalancedTree() : base(8) { }

            protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first / 2 < second / 2;

            protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first / 2 > second / 2;
        }
    }
}
