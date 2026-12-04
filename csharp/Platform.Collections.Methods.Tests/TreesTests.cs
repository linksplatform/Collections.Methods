using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that every tree counts its nodes right while nodes are attached and detached in cycles of growing length, in order and at random.</para>
    /// <para>Проверяет, что каждое дерево правильно считает свои узлы, пока узлы присоединяются и отсоединяются циклами растущей длины по порядку и случайно.</para>
    /// </summary>
    public static class TreesTests
    {
        private const int _n = 500;

        /// <summary>
        /// <para>The recursionless size balanced tree keeps the right count while it attaches newly allocated nodes and detaches them in key order, in cycles of up to 499 nodes.</para>
        /// <para>Безрекурсивное дерево, сбалансированное по размеру, сохраняет правильное количество, пока присоединяет вновь выделенные узлы и отсоединяет их в порядке ключей, циклами до 499 узлов.</para>
        /// </summary>
        [Fact]
        public static void RecursionlessSizeBalancedTreeMultipleAttachAndDetachTest()
        {
            var recursionlessSizeBalancedTree = new RecursionlessSizeBalancedTree<uint>(10000);
            recursionlessSizeBalancedTree.TestMultipleCreationsAndDeletions(recursionlessSizeBalancedTree.Allocate, recursionlessSizeBalancedTree.Free, ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
        }

        /// <summary>
        /// <para>The recursive size balanced tree keeps the right count while it attaches newly allocated nodes and detaches them in key order, in cycles of up to 499 nodes.</para>
        /// <para>Рекурсивное дерево, сбалансированное по размеру, сохраняет правильное количество, пока присоединяет вновь выделенные узлы и отсоединяет их в порядке ключей, циклами до 499 узлов.</para>
        /// </summary>
        [Fact]
        public static void SizeBalancedTreeMultipleAttachAndDetachTest()
        {
            var sizeBalancedTree = new SizeBalancedTree<uint>(10000);
            sizeBalancedTree.TestMultipleCreationsAndDeletions(sizeBalancedTree.Allocate, sizeBalancedTree.Free, ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
        }

        /// <summary>
        /// <para>The sized and threaded AVL tree keeps the right count while it attaches newly allocated nodes and detaches them in key order, in cycles of up to 499 nodes.</para>
        /// <para>Прошитое АВЛ-дерево с размерами сохраняет правильное количество, пока присоединяет вновь выделенные узлы и отсоединяет их в порядке ключей, циклами до 499 узлов.</para>
        /// </summary>
        [Fact]
        public static void SizedAndThreadedAVLBalancedTreeMultipleAttachAndDetachTest()
        {
            var avlTree = new SizedAndThreadedAVLBalancedTree<uint>(10000);
            avlTree.TestMultipleCreationsAndDeletions(avlTree.Allocate, avlTree.Free, ref avlTree.Root, () => avlTree.Count, _n);
        }

        /// <summary>
        /// <para>The recursionless size balanced tree keeps the right count while it attaches and detaches random nodes in cycles of growing length.</para>
        /// <para>Безрекурсивное дерево, сбалансированное по размеру, сохраняет правильное количество, пока присоединяет и отсоединяет случайные узлы циклами растущей длины.</para>
        /// </summary>
        [Fact]
        public static void RecursionlessSizeBalancedTreeMultipleRandomAttachAndDetachTest()
        {
            var recursionlessSizeBalancedTree = new RecursionlessSizeBalancedTree<uint>(10000);
            recursionlessSizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref recursionlessSizeBalancedTree.Root, () => recursionlessSizeBalancedTree.Count, _n);
        }

        /// <summary>
        /// <para>The recursive size balanced tree keeps the right count while it attaches and detaches random nodes in cycles of growing length.</para>
        /// <para>Рекурсивное дерево, сбалансированное по размеру, сохраняет правильное количество, пока присоединяет и отсоединяет случайные узлы циклами растущей длины.</para>
        /// </summary>
        [Fact]
        public static void SizeBalancedTreeMultipleRandomAttachAndDetachTest()
        {
            var sizeBalancedTree = new SizeBalancedTree<uint>(10000);
            sizeBalancedTree.TestMultipleRandomCreationsAndDeletions(ref sizeBalancedTree.Root, () => sizeBalancedTree.Count, _n);
        }

        /// <summary>
        /// <para>The sized and threaded AVL tree keeps the right count while it attaches and detaches random nodes in cycles of growing length.</para>
        /// <para>Прошитое АВЛ-дерево с размерами сохраняет правильное количество, пока присоединяет и отсоединяет случайные узлы циклами растущей длины.</para>
        /// </summary>
        [Fact]
        public static void SizedAndThreadedAVLBalancedTreeMultipleRandomAttachAndDetachTest()
        {
            var avlTree = new SizedAndThreadedAVLBalancedTree<uint>(10000);
            avlTree.TestMultipleRandomCreationsAndDeletions(ref avlTree.Root, () => avlTree.Count, _n);
        }
    }
}
