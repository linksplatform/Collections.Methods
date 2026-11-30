using System;
using System.Collections.Generic;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that the trees allocate no managed memory while they attach and detach nodes.</para>
    /// <para>Проверяет, что деревья не выделяют управляемую память, пока присоединяют и отсоединяют узлы.</para>
    /// </summary>
    public static class TreeAllocationTests
    {
        private const int Nodes = 1000;

        public static IEnumerable<object[]> Trees => new[]
        {
            new object[] { "SizeBalancedTree" },
            new object[] { "RecursionlessSizeBalancedTree" },
            new object[] { "SizedAndThreadedAVLBalancedTree" },
        };

#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
        [Theory(Skip = "The validation prints and checks every tree, which allocates.")]
#else
        [Theory]
#endif
        [MemberData(nameof(Trees))]
        public static void AttachAndDetachAllocateNothing(string name)
        {
            var tree = Create(name);
            Assert.Equal(0u, AttachAndDetachAll(tree));
            var before = GC.GetAllocatedBytesForCurrentThread();
            var root = AttachAndDetachAll(tree);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.Equal(0u, root);
            Assert.Equal(0L, allocated);
        }

        private static SizedBinaryTreeMethodsBase<uint> Create(string name) => name switch
        {
            "SizeBalancedTree" => new SizeBalancedTree<uint>(Nodes + 1),
            "RecursionlessSizeBalancedTree" => new RecursionlessSizeBalancedTree<uint>(Nodes + 1),
            _ => new SizedAndThreadedAVLBalancedTree<uint>(Nodes + 1),
        };

        // Attaches the nodes 1..Nodes and detaches them again; returns the root, which is zero again.
        private static uint AttachAndDetachAll(SizedBinaryTreeMethodsBase<uint> tree)
        {
            var root = 0u;
            for (var node = 1u; node <= Nodes; node++)
            {
                tree.Attach(ref root, Scatter(node));
            }
            for (var node = 1u; node <= Nodes; node++)
            {
                tree.Detach(ref root, Scatter(node));
            }
            return root;
        }

        // 7 and 1000 are coprime, so the nodes come in a scattered but complete order.
        private static uint Scatter(uint node) => node * 7 % Nodes + 1;
    }
}
