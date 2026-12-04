using System;
using System.Collections.Generic;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that <see cref="SizedBinaryTreeMethodsBase{TElement}.ValidateTree"/> accepts valid trees and reports each broken rule, like g_tree_node_check of GLib.</para>
    /// <para>Проверяет, что <see cref="SizedBinaryTreeMethodsBase{TElement}.ValidateTree"/> принимает верные деревья и сообщает о каждом нарушенном правиле, подобно g_tree_node_check из GLib.</para>
    /// </summary>
    public static class TreeValidationTests
    {
        /// <summary>
        /// <para>Both size balanced trees that the theories check.</para>
        /// <para>Оба дерева, сбалансированных по размеру, которые проверяют теории.</para>
        /// </summary>
        /// <value>
        /// <para>A row with <see langword="false"/> for the recursive tree and a row with <see langword="true"/> for the recursionless one.</para>
        /// <para>Строка с <see langword="false"/> для рекурсивного дерева и строка с <see langword="true"/> для безрекурсивного.</para>
        /// </value>
        public static IEnumerable<object[]> SizeBalancedTrees => new[] { new object[] { false }, new object[] { true } };

        /// <summary>
        /// <para>The AVL tree passes the validation when it is empty and after each of 64 attaches and 64 detaches in a random order.</para>
        /// <para>АВЛ-дерево проходит проверку, когда оно пусто, и после каждого из 64 присоединений и 64 отсоединений в случайном порядке.</para>
        /// </summary>
        [Fact]
        public static void ValidAVLTreesPassTheValidation()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(65);
            tree.ValidateTree(0);
            var random = new System.Random(12);
            var nodes = new List<uint>();
            for (uint node = 1; node <= 64; node++)
            {
                nodes.Insert(random.Next(nodes.Count + 1), node);
            }
            foreach (var node in nodes)
            {
                tree.Attach(ref tree.Root, node);
                tree.ValidateTree(tree.Root);
            }
            foreach (var node in nodes)
            {
                tree.Detach(ref tree.Root, node);
                tree.ValidateTree(tree.Root);
            }
            Assert.Equal(0u, tree.Root);
        }

        /// <summary>
        /// <para>A size balanced tree passes the validation when it is empty and after each of 64 attaches and 64 detaches in a random order.</para>
        /// <para>Дерево, сбалансированное по размеру, проходит проверку, когда оно пусто, и после каждого из 64 присоединений и 64 отсоединений в случайном порядке.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void ValidSizeBalancedTreesPassTheValidation(bool recursionless)
        {
            var (tree, _) = CreateSizeBalancedTree(recursionless, 65);
            uint root = 0;
            tree.ValidateTree(root);
            var random = new System.Random(12);
            var nodes = new List<uint>();
            for (uint node = 1; node <= 64; node++)
            {
                nodes.Insert(random.Next(nodes.Count + 1), node);
            }
            foreach (var node in nodes)
            {
                tree.Attach(ref root, node);
                tree.ValidateTree(root);
            }
            foreach (var node in nodes)
            {
                tree.Detach(ref root, node);
                tree.ValidateTree(root);
            }
            Assert.Equal(0u, root);
        }

        /// <summary>
        /// <para>A size balanced tree may keep several nodes with the same key, so equal keys are in order.</para>
        /// <para>Дерево, сбалансированное по размеру, может хранить несколько узлов с одним ключом, поэтому равные ключи упорядочены.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void EqualKeysOfASizeBalancedTreeAreInOrder(bool recursionless)
        {
            var tree = recursionless ? (SizedBinaryTreeMethodsBase<uint>)new TreeEdgeCaseTests.HalfKeyRecursionlessSizeBalancedTree() : new TreeEdgeCaseTests.HalfKeySizeBalancedTree();
            uint root = 0;
            // The nodes 2 and 3 share the key 1, the nodes 4 and 5 share the key 2.
            foreach (var node in new uint[] { 2, 3, 4, 5 })
            {
                tree.Attach(ref root, node);
                tree.ValidateTree(root);
            }
        }

        /// <summary>
        /// <para>A size balanced tree reports nodes out of order, a wrong size before everything else, and a node that is not size balanced on either side.</para>
        /// <para>Дерево, сбалансированное по размеру, сообщает об узлах не по порядку, о неверном размере раньше всего остального и об узле, не сбалансированном по размеру с любой стороны.</para>
        /// </summary>
        /// <param name="recursionless">
        /// <para><see langword="true"/> to check the recursionless size balanced tree; <see langword="false"/> to check the recursive one.</para>
        /// <para><see langword="true"/>, чтобы проверить безрекурсивное дерево, сбалансированное по размеру; <see langword="false"/>, чтобы проверить рекурсивное.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(SizeBalancedTrees))]
        public static void SizeBalancedTreesReportBrokenRules(bool recursionless)
        {
            var (tree, setNode) = CreateSizeBalancedTree(recursionless, 4);
            // 3 <- 2 -> 1: the nodes are out of order.
            setNode(2, 3, 1, 3);
            setNode(3, 0, 0, 1);
            setNode(1, 0, 0, 1);
            Assert.Equal("Nodes 3 and 2 are not in order.", Message(() => tree.ValidateTree(2)));
            // A wrong size is reported before everything else.
            setNode(2, 3, 1, 2);
            Assert.Equal("Size of 2 is not valid. Expected size: 3, actual size: 2.", Message(() => tree.ValidateTree(2)));
            // 1 -> 2 -> 3: the left side of 1 is smaller than the right child of its right child.
            setNode(1, 0, 2, 3);
            setNode(2, 0, 3, 2);
            setNode(3, 0, 0, 1);
            Assert.Equal("Node 1 is not size balanced.", Message(() => tree.ValidateTree(1)));
            // 1 <- 2 <- 3: the right side of 3 is smaller than the left child of its left child.
            setNode(3, 2, 0, 3);
            setNode(2, 1, 0, 2);
            setNode(1, 0, 0, 1);
            Assert.Equal("Node 3 is not size balanced.", Message(() => tree.ValidateTree(3)));
            // 1 <- 2 -> 3 is valid.
            setNode(2, 1, 3, 3);
            setNode(3, 0, 0, 1);
            tree.ValidateTree(2);
        }

        /// <summary>
        /// <para>The checks of g_tree_node_check: the left thread of the next node and the right thread of the previous node point back to the node.</para>
        /// <para>Проверки g_tree_node_check: левая нить следующего узла и правая нить предыдущего узла указывают обратно на узел.</para>
        /// </summary>
        [Fact]
        public static void AVLTreeReportsBrokenThreads()
        {
            // 1..7 attached in order give the perfect tree 4 (2 (1, 3), 6 (5, 7)).
            var tree = CreatePerfectAVLTree();
            tree.ValidateTree(tree.Root);
            Assert.Equal("Right thread of 3 is not valid. Expected node: 4, actual node: 5.", BreakRightThread(tree, 3, 5));
            Assert.Equal("Left thread of 5 is not valid. Expected node: 4, actual node: 7.", BreakLeftThread(tree, 5, 7));
            Assert.Equal("Left thread of 3 is not valid. Expected node: 2, actual node: 1.", BreakLeftThread(tree, 3, 1));
            Assert.Equal("Right thread of 1 is not valid. Expected node: 2, actual node: 3.", BreakRightThread(tree, 1, 3));
            // The threads at both ends point to no node.
            Assert.Equal("Left thread of 1 is not valid. Expected node: 0, actual node: 5.", BreakLeftThread(tree, 1, 5));
            Assert.Equal("Right thread of 7 is not valid. Expected node: 0, actual node: 1.", BreakRightThread(tree, 7, 1));
            tree.ValidateTree(tree.Root);
        }

        /// <summary>
        /// <para>The AVL tree reports a balance that differs from the heights of the subtrees, a wrong size before the balances, and a balance out of -1..1.</para>
        /// <para>АВЛ-дерево сообщает о балансе, который не совпадает с высотами поддеревьев, о неверном размере раньше балансов и о балансе вне -1..1.</para>
        /// </summary>
        [Fact]
        public static void AVLTreeReportsBrokenBalances()
        {
            var tree = CreatePerfectAVLTree();
            tree.SetBalanceOf(2, 1);
            Assert.Equal("Balance of 2 is not valid. Expected balance: 0, actual balance: 1.", Message(() => tree.ValidateTree(tree.Root)));
            tree.SetBalanceOf(2, 0);
            tree.SetBalanceOf(4, -1);
            Assert.Equal("Balance of 4 is not valid. Expected balance: 0, actual balance: -1.", Message(() => tree.ValidateTree(tree.Root)));
            tree.SetBalanceOf(4, 0);
            tree.SetSizeOf(6, 4);
            Assert.Equal("Size of 4 is not valid. Expected size: 8, actual size: 7.", Message(() => tree.ValidateTree(tree.Root)));
            tree.SetSizeOf(6, 3);
            tree.ValidateTree(tree.Root);
            // 1 -> 2 -> 3 with the right balances, which break the AVL property.
            tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(4);
            tree.SetNode(1, 0, false, 2, true, 3, 2);
            tree.SetNode(2, 1, false, 3, true, 2, 1);
            tree.SetNode(3, 2, false, 0, false, 1, 0);
            Assert.Equal("Node 1 is not AVL balanced. Balance: 2.", Message(() => tree.ValidateTree(1)));
        }

        /// <summary>
        /// <para>The AVL tree keeps no two nodes with the same key, so the order is strict.</para>
        /// <para>АВЛ-дерево не хранит двух узлов с одним ключом, поэтому порядок строгий.</para>
        /// </summary>
        [Fact]
        public static void AVLTreeReportsNodesOutOfOrder()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(4);
            // 3 <- 2 -> 1 with the threads of the order 3, 2, 1.
            tree.SetNode(2, 3, true, 1, true, 3, 0);
            tree.SetNode(3, 0, false, 2, false, 1, 0);
            tree.SetNode(1, 2, false, 0, false, 1, 0);
            Assert.Equal("Nodes 3 and 2 are not in order.", Message(() => tree.ValidateTree(2)));
            // A single node is always valid.
            tree.SetNode(3, 0, false, 0, false, 1, 0);
            tree.ValidateTree(3);
            // Two nodes with the same key break the strict order too: the nodes 2 and 3 share the key 1.
            var halfKeyTree = new HalfKeyAVLTree();
            halfKeyTree.SetNode(2, 0, false, 3, true, 2, 1);
            halfKeyTree.SetNode(3, 2, false, 0, false, 1, 0);
            Assert.Equal("Nodes 2 and 3 are not in order.", Message(() => halfKeyTree.ValidateTree(2)));
        }

        private static InspectableSizedAndThreadedAVLBalancedTree<uint> CreatePerfectAVLTree()
        {
            var tree = new InspectableSizedAndThreadedAVLBalancedTree<uint>(8);
            for (uint node = 1; node <= 7; node++)
            {
                tree.Attach(ref tree.Root, node);
            }
            Assert.Equal(4u, tree.Root);
            return tree;
        }

        private static string BreakLeftThread(InspectableSizedAndThreadedAVLBalancedTree<uint> tree, uint node, uint target)
        {
            var thread = tree.LeftLinkOf(node);
            tree.SetLeftLinkOf(node, target);
            var message = Message(() => tree.ValidateTree(tree.Root));
            tree.SetLeftLinkOf(node, thread);
            return message;
        }

        private static string BreakRightThread(InspectableSizedAndThreadedAVLBalancedTree<uint> tree, uint node, uint target)
        {
            var thread = tree.RightLinkOf(node);
            tree.SetRightLinkOf(node, target);
            var message = Message(() => tree.ValidateTree(tree.Root));
            tree.SetRightLinkOf(node, thread);
            return message;
        }

        private static string Message(Action validate) => Assert.Throws<InvalidOperationException>(validate).Message;

        private static (SizedBinaryTreeMethodsBase<uint> Tree, Action<uint, uint, uint, uint> SetNode) CreateSizeBalancedTree(bool recursionless, int capacity)
        {
            if (recursionless)
            {
                var recursionlessTree = new InspectableRecursionlessSizeBalancedTree<uint>(capacity);
                return (recursionlessTree, recursionlessTree.SetNode);
            }
            var tree = new InspectableSizeBalancedTree<uint>(capacity);
            return (tree, tree.SetNode);
        }

        private sealed class HalfKeyAVLTree : InspectableSizedAndThreadedAVLBalancedTree<uint>
        {
            public HalfKeyAVLTree() : base(4) { }

            protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => first / 2 < second / 2;

            protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => first / 2 > second / 2;
        }
    }
}
