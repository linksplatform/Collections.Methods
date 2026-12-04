using System.Collections.Generic;
using System.Text;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that the forwarders, through which the classes with dynamic polymorphism use the generic algorithms, reach every override of the class and every accessor, and that the protected balance helpers of the AVL tree work.</para>
    /// <para>Проверяет, что перенаправители, через которые классы с динамическим полиморфизмом используют обобщённые алгоритмы, доходят до каждого переопределения класса и каждого метода доступа, и что защищённые вспомогательные методы баланса AVL-дерева работают.</para>
    /// </summary>
    public static class ForwarderTests
    {
        private static readonly string[] Overridable =
        {
            "GetLeftOrDefault", "GetRightOrDefault", "GetRightest", "GetLeftest", "GetNext", "GetPrevious", "Contains",
            "ClearNode", "ValidateTree", "PrintNode", "BeforeAttach", "AfterAttach", "AttachCore", "DetachCore",
        };

        /// <summary>
        /// <para>Every static member of the forwarder of <see cref="SizedBinaryTreeMethodsBase{TElement}"/> calls the override of the size balanced tree, and every accessor reads and writes its nodes.</para>
        /// <para>Каждый статический член перенаправителя <see cref="SizedBinaryTreeMethodsBase{TElement}"/> вызывает переопределение дерева, сбалансированного по размеру, а каждый метод доступа читает и пишет его узлы.</para>
        /// </summary>
        [Fact]
        public static void SizedBinaryTreeForwarderCallsEveryOverride()
        {
            var tree = new RecordingSizeBalancedTree(8);
            var forwarder = new SizedBinaryTreeMethodsBase<uint>.Forwarder<ForwarderSites.Other>(tree);
            CallEveryMember(ref forwarder);
            AssertEveryOverrideWasCalled(tree.Calls);
        }

        /// <summary>
        /// <para>Every static member of the forwarder of <see cref="SizedBinaryTreeMethodsBase{TElement}"/> calls the override of the recursionless size balanced tree, whose attach and detach replace those of the size balanced tree, and every accessor reads and writes its nodes.</para>
        /// <para>Каждый статический член перенаправителя <see cref="SizedBinaryTreeMethodsBase{TElement}"/> вызывает переопределение дерева, сбалансированного по размеру, без рекурсии, присоединение и отсоединение которого заменяют присоединение и отсоединение дерева, сбалансированного по размеру, а каждый метод доступа читает и пишет его узлы.</para>
        /// </summary>
        [Fact]
        public static void RecursionlessForwarderCallsEveryOverride()
        {
            var tree = new RecordingRecursionlessSizeBalancedTree(8);
            var forwarder = new SizedBinaryTreeMethodsBase<uint>.Forwarder<ForwarderSites.Other>(tree);
            var root = CallEveryMember(ref forwarder);
            AssertEveryOverrideWasCalled(tree.Calls);
            tree.ValidateTree(root);
        }

        /// <summary>
        /// <para>Every static member of the forwarder of <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> calls the override of the AVL tree, and every accessor, including the balances and the threads, reads and writes its nodes.</para>
        /// <para>Каждый статический член перенаправителя <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> вызывает переопределение AVL-дерева, а каждый метод доступа, включая балансы и нити, читает и пишет его узлы.</para>
        /// </summary>
        [Fact]
        public static void AVLForwarderCallsEveryOverride()
        {
            var tree = new RecordingSizedAndThreadedAVLBalancedTree(8);
            var forwarder = new SizedAndThreadedAVLBalancedTreeMethods<uint>.Forwarder<ForwarderSites.Other>(tree);
            var root = CallEveryMember(ref forwarder);
            AssertEveryOverrideWasCalled(tree.Calls);
            Assert.True(forwarder.GetLeftIsChild(root));
            Assert.True(forwarder.GetRightIsChild(root));
            forwarder.SetLeftIsChild(root, forwarder.GetLeftIsChild(root));
            forwarder.SetRightIsChild(root, forwarder.GetRightIsChild(root));
            forwarder.SetBalance(root, forwarder.GetBalance(root));
            tree.ValidateTree(root);
        }

        /// <summary>
        /// <para>The public attach and detach of the classes reach the overrides of attaching, detaching and clearing through the generic algorithms.</para>
        /// <para>Открытые присоединение и отсоединение классов доходят через обобщённые алгоритмы до переопределений присоединения, отсоединения и очистки.</para>
        /// </summary>
        [Fact]
        public static void AttachAndDetachOfClassesCallTheirOverrides()
        {
            var sizeBalanced = new RecordingSizeBalancedTree(8);
            var recursionless = new RecordingRecursionlessSizeBalancedTree(8);
            var avl = new RecordingSizedAndThreadedAVLBalancedTree(8);
            for (uint node = 1; node < 8; node++)
            {
                sizeBalanced.Attach(ref sizeBalanced.Root, node);
                recursionless.Attach(ref recursionless.Root, node);
                avl.Attach(ref avl.Root, node);
            }
            sizeBalanced.Detach(ref sizeBalanced.Root, 4);
            recursionless.Detach(ref recursionless.Root, 4);
            avl.Detach(ref avl.Root, 4);
            foreach (var calls in new[] { sizeBalanced.Calls, recursionless.Calls, avl.Calls })
            {
                Assert.Contains("BeforeAttach", calls);
                Assert.Contains("AttachCore", calls);
                Assert.Contains("AfterAttach", calls);
                Assert.Contains("DetachCore", calls);
                Assert.Contains("ClearNode", calls);
            }
            Assert.Equal(6u, sizeBalanced.Count);
            Assert.Equal(6u, recursionless.Count);
            Assert.Equal(6u, avl.Count);
        }

        /// <summary>
        /// <para>The protected <c>IncrementBalance</c> and <c>DecrementBalance</c> of the AVL tree change the balance of the node by one.</para>
        /// <para>Защищённые методы <c>IncrementBalance</c> и <c>DecrementBalance</c> AVL-дерева изменяют баланс узла на единицу.</para>
        /// </summary>
        [Fact]
        public static void AVLBalanceHelpersChangeTheBalanceByOne()
        {
            var tree = new RecordingSizedAndThreadedAVLBalancedTree(2);
            tree.IncrementBalanceOf(1);
            tree.IncrementBalanceOf(1);
            Assert.Equal(2, tree.BalanceOf(1));
            tree.DecrementBalanceOf(1);
            tree.DecrementBalanceOf(1);
            tree.DecrementBalanceOf(1);
            Assert.Equal(-1, tree.BalanceOf(1));
        }

        // Builds the tree of the nodes 1..7 with the static members of the interface alone,
        // calls each of them and each accessor once and returns the root of the six remaining nodes.
        private static uint CallEveryMember<TTree>(ref TTree tree) where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            uint root = 0;
            for (uint node = 1; node <= 7; node++)
            {
                TTree.BeforeAttach(ref tree);
                TTree.AttachCore(ref tree, ref root, node);
                TTree.AfterAttach(ref tree);
            }
            TTree.ValidateTree(ref tree, root);
            Assert.True(TTree.Contains(ref tree, 4, root));
            Assert.Equal(1u, TTree.GetLeftest(ref tree, root));
            Assert.Equal(7u, TTree.GetRightest(ref tree, root));
            Assert.Equal(5u, TTree.GetNext(ref tree, 4));
            Assert.Equal(3u, TTree.GetPrevious(ref tree, 4));
            Assert.Equal(tree.GetLeft(root), TTree.GetLeftOrDefault(ref tree, root));
            Assert.Equal(tree.GetRight(root), TTree.GetRightOrDefault(ref tree, root));
            Assert.Equal(tree.GetLeft(root), tree.GetLeftReference(root));
            Assert.Equal(tree.GetRight(root), tree.GetRightReference(root));
            tree.SetLeft(root, tree.GetLeft(root));
            tree.SetRight(root, tree.GetRight(root));
            tree.SetSize(root, tree.GetSize(root));
            Assert.Equal(7u, tree.GetSize(root));
            Assert.True(tree.FirstIsToTheLeftOfSecond(1, 2));
            Assert.True(tree.FirstIsToTheRightOfSecond(2, 1));
            var sb = new StringBuilder();
            tree.PrintNodeValue(root, sb);
            Assert.Equal(root.ToString(), sb.ToString());
            sb.Clear();
            TTree.PrintNode(ref tree, root, sb, 1);
            Assert.StartsWith("\t" + root, sb.ToString());
            TTree.DetachCore(ref tree, ref root, 7);
            TTree.ClearNode(ref tree, 7);
            Assert.Equal(0u, tree.GetSize(7));
            Assert.False(TTree.Contains(ref tree, 7, root));
            TTree.ValidateTree(ref tree, root);
            return root;
        }

        private static void AssertEveryOverrideWasCalled(HashSet<string> calls) => Assert.True(calls.SetEquals(Overridable), "Called: " + string.Join(", ", calls));
    }
}
