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
        public static IEnumerable<object[]> SizeBalancedTrees => new[] { new object[] { false }, new object[] { true } };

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
