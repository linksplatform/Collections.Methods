using System;
using System.Collections.Generic;
using System.Text;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks a tree written directly on <see cref="SizedBinaryTreeMethodsBase{TElement}"/> and its structure written directly on <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: the protected helpers of the base class, the default validation and printing, and that both forms build the same trees.</para>
    /// <para>Проверяет дерево, написанное прямо на <see cref="SizedBinaryTreeMethodsBase{TElement}"/>, и его структуру, написанную прямо на <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>: защищённые вспомогательные методы базового класса, проверку и печать по умолчанию и то, что обе формы строят одинаковые деревья.</para>
    /// </summary>
    public static class UnbalancedTreeTests
    {
        private const int Nodes = 100;

        /// <summary>
        /// <para>After every one of 2000 random attaches and detaches the class and the structure have the same root, links, sizes and printed tree, both pass the default validation, and a missing node cannot be detached.</para>
        /// <para>После каждого из 2000 случайных присоединений и отсоединений класс и структура имеют одинаковые корень, ссылки, размеры и напечатанное дерево, оба проходят проверку по умолчанию, а отсутствующий узел нельзя отсоединить.</para>
        /// </summary>
        [Fact]
        public static void ClassAndStructureBuildTheSameTrees()
        {
            var tree = new UnbalancedTree(Nodes + 1);
            var structure = new StructUnbalancedTree(Nodes + 1);
            uint root = 0, structureRoot = 0;
            var attached = new HashSet<uint>();
            var random = new System.Random(79);
            for (var i = 0; i < 2000; i++)
            {
                var node = (uint)random.Next(1, Nodes + 1);
                if (attached.Add(node))
                {
                    tree.Attach(ref root, node);
                    structure.Attach(ref structureRoot, node);
                }
                else
                {
                    attached.Remove(node);
                    tree.Detach(ref root, node);
                    structure.Detach(ref structureRoot, node);
                }
                Assert.Equal(root, structureRoot);
                Assert.Equal(tree.PrintNodes(root), structure.PrintNodes(structureRoot));
                tree.ValidateTree(root);
                structure.ValidateTree(structureRoot);
                for (uint other = 1; other <= Nodes; other++)
                {
                    Assert.Equal(tree.SizeOf(other), structure.GetSize(other));
                    Assert.Equal(attached.Contains(other), tree.Contains(other, root));
                }
            }
            var missing = (uint)Nodes + 1;
            for (uint node = 1; node <= Nodes; node++)
            {
                if (!attached.Contains(node))
                {
                    missing = node;
                    break;
                }
            }
            var copy = structure;
            var copyRoot = structureRoot;
            Assert.Throws<InvalidOperationException>(() => tree.Detach(ref root, missing));
            Assert.Throws<InvalidOperationException>(() => copy.Detach(ref copyRoot, missing));
        }

        /// <summary>
        /// <para>The protected size helpers and both forms of both rotations of the base class keep the sizes and the order: a rotation and the opposite rotation restore the tree, and <c>FixSize</c> repairs a corrupted size.</para>
        /// <para>Защищённые вспомогательные методы размеров и обе формы обоих поворотов базового класса сохраняют размеры и порядок: поворот и обратный поворот восстанавливают дерево, а <c>FixSize</c> исправляет испорченный размер.</para>
        /// </summary>
        [Fact]
        public static void ProtectedHelpersKeepSizesAndOrder()
        {
            var tree = new UnbalancedTree(8);
            uint root = 0;
            foreach (var node in new uint[] { 4, 2, 6, 1, 3, 5, 7 })
            {
                tree.Attach(ref root, node);
            }
            var printed = tree.PrintNodes(root);
            Assert.Equal(3u, tree.LeftSizeOf(root));
            Assert.Equal(3u, tree.RightSizeOf(root));
            Assert.Equal(0u, tree.LeftSizeOf(1));
            Assert.Equal(0u, tree.RightSizeOf(1));
            root = tree.RotateLeft(root);
            Assert.Equal(6u, root);
            Assert.Equal(5u, tree.LeftSizeOf(root));
            Assert.Equal(1u, tree.RightSizeOf(root));
            tree.ValidateTree(root);
            root = tree.RotateRight(root);
            Assert.Equal(4u, root);
            Assert.Equal(printed, tree.PrintNodes(root));
            tree.RotateRight(ref root);
            Assert.Equal(2u, root);
            Assert.Equal(1u, tree.LeftSizeOf(root));
            Assert.Equal(5u, tree.RightSizeOf(root));
            tree.ValidateTree(root);
            tree.RotateLeft(ref root);
            Assert.Equal(printed, tree.PrintNodes(root));
            tree.SetSizeOf(root, 1);
            Assert.Throws<InvalidOperationException>(() => tree.ValidateTree(root));
            tree.FixSizeOf(root);
            Assert.Equal(7u, tree.SizeOf(root));
            tree.ValidateTree(root);
            tree.ValidateSizeBalanceOf(root);
        }

        /// <summary>
        /// <para>A chain of nodes is a valid binary search tree, so the default validation accepts it, but it is not size balanced, so <c>ValidateSizeBalance</c> rejects it.</para>
        /// <para>Цепочка узлов — корректное двоичное дерево поиска, поэтому проверка по умолчанию её принимает, но она не сбалансирована по размеру, поэтому <c>ValidateSizeBalance</c> её отвергает.</para>
        /// </summary>
        [Fact]
        public static void ValidateSizeBalanceRejectsAChain()
        {
            var tree = new UnbalancedTree(4);
            uint root = 0;
            for (uint node = 1; node <= 3; node++)
            {
                tree.Attach(ref root, node);
            }
            tree.ValidateTree(root);
            var exception = Assert.Throws<InvalidOperationException>(() => tree.ValidateSizeBalanceOf(root));
            Assert.Equal("Node 1 is not size balanced.", exception.Message);
        }

        /// <summary>
        /// <para>Printing into a given <see cref="StringBuilder"/> appends the same text as printing into a new string, for the class and for the structure.</para>
        /// <para>Печать в заданный <see cref="StringBuilder"/> добавляет тот же текст, что и печать в новую строку, для класса и для структуры.</para>
        /// </summary>
        [Fact]
        public static void PrintingIntoABuilderAppendsTheSameText()
        {
            var tree = new UnbalancedTree(4);
            var structure = new StructUnbalancedTree(4);
            uint root = 0, structureRoot = 0;
            foreach (var node in new uint[] { 2, 1, 3 })
            {
                tree.Attach(ref root, node);
                structure.Attach(ref structureRoot, node);
            }
            var sb = new StringBuilder("tree:");
            tree.PrintNodes(root, sb);
            Assert.Equal("tree:" + tree.PrintNodes(root), sb.ToString());
            sb.Clear().Append("tree:");
            structure.PrintNodes(structureRoot, sb);
            Assert.Equal("tree:" + structure.PrintNodes(structureRoot), sb.ToString());
            Assert.Contains("\t1:1 s1", tree.PrintNodes(root));
        }
    }
}
