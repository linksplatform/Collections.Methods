using System;
using System.Collections.Generic;
using System.Text;
using Platform.Collections.Methods.Trees;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks that the trees with static polymorphism, stored by structures, build exactly the same trees as the trees with dynamic polymorphism, keep their own state by reference, can be nested and allocate nothing.</para>
    /// <para>Проверяет, что деревья со статическим полиморфизмом, хранимые структурами, строят точно такие же деревья, что и деревья с динамическим полиморфизмом, хранят собственное состояние по ссылке, допускают вложенные вызовы и ничего не выделяют.</para>
    /// </summary>
    public static class StructTreeTests
    {
        private const int Nodes = 200;

        // The nested tests make about 170 thousand comparisons; sixty times more means a loop.
        // With the tree validation every operation also compares the whole tree, and every comparison
        // of the outer AVL tree starts nested operations, so that test makes about 12 million comparisons.
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
        private const int ComparisonBudget = 100_000_000;
#else
        private const int ComparisonBudget = 10_000_000;
#endif

        /// <summary>
        /// <para>The names of the three tree implementations that the theories check.</para>
        /// <para>Названия трёх реализаций деревьев, которые проверяют теории.</para>
        /// </summary>
        /// <value>
        /// <para>One row with one tree name for each tree.</para>
        /// <para>По одной строке с одним названием дерева на каждое дерево.</para>
        /// </value>
        public static IEnumerable<object[]> Trees => new[]
        {
            new object[] { "SizeBalancedTree" },
            new object[] { "RecursionlessSizeBalancedTree" },
            new object[] { "SizedAndThreadedAVLBalancedTree" },
        };

        /// <summary>
        /// <para>After every one of 3000 random attaches and detaches the structure and its dynamic counterpart have the same root, the same links, sizes and printed trees, the same order of the nodes and the same answers of <c>Contains</c>, and both trees stay valid.</para>
        /// <para>После каждого из 3000 случайных присоединений и отсоединений структура и её динамический аналог имеют одинаковый корень, одинаковые ссылки, размеры и напечатанные деревья, одинаковый порядок узлов и одинаковые ответы <c>Contains</c>, и оба дерева остаются корректными.</para>
        /// </summary>
        /// <param name="name">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Trees))]
        public static void StructuresBuildTheSameTreesAsClasses(string name)
        {
            switch (name)
            {
                case "SizeBalancedTree":
                    var sizeBalanced = new StructSizeBalancedTree(Nodes + 1);
                    var sizeBalancedClass = new InspectableSizeBalancedTree<uint>(Nodes + 1);
                    CompareRandomOperations(ref sizeBalanced, sizeBalancedClass, ref sizeBalancedClass.Root, Describe(sizeBalancedClass));
                    break;
                case "RecursionlessSizeBalancedTree":
                    var recursionless = new StructRecursionlessSizeBalancedTree(Nodes + 1);
                    var recursionlessClass = new InspectableRecursionlessSizeBalancedTree<uint>(Nodes + 1);
                    CompareRandomOperations(ref recursionless, recursionlessClass, ref recursionlessClass.Root, Describe(recursionlessClass));
                    break;
                default:
                    var avl = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
                    var avlClass = new InspectableSizedAndThreadedAVLBalancedTree<uint>(Nodes + 1);
                    CompareRandomOperations(ref avl, avlClass, ref avlClass.Root, Describe(avlClass));
                    break;
            }
        }

        /// <summary>
        /// <para>The structures pass the same stress tests as the classes: they attach and detach growing numbers of nodes, in order and at random, and keep the right count.</para>
        /// <para>Структуры проходят те же нагрузочные тесты, что и классы: они присоединяют и отсоединяют растущее число узлов по порядку и случайно и сохраняют правильное количество.</para>
        /// </summary>
        /// <param name="name">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Trees))]
        public static void StructuresKeepTheCountInCycles(string name)
        {
            switch (name)
            {
                case "SizeBalancedTree":
                    var sizeBalanced = new StructSizeBalancedTree(Nodes + 1);
                    AttachAndDetachInCycles(ref sizeBalanced);
                    break;
                case "RecursionlessSizeBalancedTree":
                    var recursionless = new StructRecursionlessSizeBalancedTree(Nodes + 1);
                    AttachAndDetachInCycles(ref recursionless);
                    break;
                default:
                    var avl = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
                    AttachAndDetachInCycles(ref avl);
                    break;
            }
        }

        /// <summary>
        /// <para>A structure overrides the static virtual <c>BeforeAttach</c> and <c>AfterAttach</c> members with its own static methods and changes its own field through the reference: the count is 0, 1, 0 and 1 after zero, one, two and three attaches, as the protected attachCount field of the class.</para>
        /// <para>Структура переопределяет статические виртуальные члены <c>BeforeAttach</c> и <c>AfterAttach</c> собственными статическими методами и изменяет своё поле через ссылку: после нуля, одного, двух и трёх присоединений счётчик равен 0, 1, 0 и 1, как защищённое поле attachCount класса.</para>
        /// </summary>
        [Fact]
        public static void StructureCountsItsAttachesByReference()
        {
            var tree = new StructSizeBalancedTree(4);
            var root = 0u;
            Assert.Equal(0, tree.AttachCount);

            tree.Attach(ref root, 1u);
            Assert.Equal(1, tree.AttachCount);

            tree.Attach(ref root, 2u);
            Assert.Equal(0, tree.AttachCount);

            tree.Attach(ref root, 3u);
            Assert.Equal(1, tree.AttachCount);

            // A detach does not call the attach hooks.
            tree.Detach(ref root, 2u);
            Assert.Equal(1, tree.AttachCount);
        }

        /// <summary>
        /// <para>An attach or a detach of a structure that runs inside a comparison of another attach or detach of the same structure type on the same thread gets its own buffer, so both trees end up exactly as if the operations ran one after another.</para>
        /// <para>Присоединение или отсоединение структуры, выполняемое внутри сравнения другого присоединения или отсоединения структуры того же типа в том же потоке, получает собственный буфер, поэтому оба дерева в итоге получаются точно такими же, как если бы операции выполнялись одна за другой.</para>
        /// </summary>
        [Fact]
        public static void NestedOperationsOfTheRecursionlessTreeGetTheirOwnState()
        {
            var outer = new StructRecursionlessSizeBalancedTree(Nodes + 1);
            var inner = new StructRecursionlessSizeBalancedTree(Nodes + 1);
            var expectedOuter = new StructRecursionlessSizeBalancedTree(Nodes + 1);
            var expectedInner = new StructRecursionlessSizeBalancedTree(Nodes + 1);
            var (outerRoot, innerRoot, expectedOuterRoot, expectedInnerRoot) = (0u, 0u, 0u, 0u);
            var nested = 0;
            var comparisons = 0;
            // A shared buffer would corrupt the trees, and a corrupted tree can make a search loop forever: the budget turns that into a failure.
            Action countComparison = () => Assert.True(++comparisons < ComparisonBudget, "The trees loop; the nested operations probably share their buffer.");
            inner.OnCompare = countComparison;
            outer.OnCompare = () =>
            {
                countComparison();
                // Every comparison of the outer tree attaches or detaches a node of the inner tree.
                var node = (uint)(nested++ % Nodes) + 1;
                AttachOrDetach(ref inner, ref innerRoot, node);
                AttachOrDetach(ref expectedInner, ref expectedInnerRoot, node);
            };
            // The expected tree has no comparison callback, so running the same operations on it afterwards gives the order of the operations that the outer tree ran.
            RunRandomOperations(ref outer, ref outerRoot);
            RunRandomOperations(ref expectedOuter, ref expectedOuterRoot);
            AssertSameStructures(ref outer, outerRoot, ref expectedOuter, expectedOuterRoot);
            Assert.True(nested > Nodes);
            AssertSameStructures(ref inner, innerRoot, ref expectedInner, expectedInnerRoot);
        }

        /// <summary>
        /// <para>An attach or a detach of a structure that runs inside a comparison of another attach or detach of the same structure type on the same thread gets its own path buffer, so both trees end up exactly as if the operations ran one after another.</para>
        /// <para>Присоединение или отсоединение структуры, выполняемое внутри сравнения другого присоединения или отсоединения структуры того же типа в том же потоке, получает собственный буфер пути, поэтому оба дерева в итоге получаются точно такими же, как если бы операции выполнялись одна за другой.</para>
        /// </summary>
        [Fact]
        public static void NestedOperationsOfTheAVLTreeGetTheirOwnPath()
        {
            var outer = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
            var inner = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
            var expectedOuter = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
            var expectedInner = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
            var (outerRoot, innerRoot, expectedOuterRoot, expectedInnerRoot) = (0u, 0u, 0u, 0u);
            var nested = 0;
            var comparisons = 0;
            // A shared buffer would corrupt the trees, and a corrupted tree can make a search loop forever: the budget turns that into a failure.
            Action countComparison = () => Assert.True(++comparisons < ComparisonBudget, "The trees loop; the nested operations probably share their buffer.");
            inner.OnCompare = countComparison;
            outer.OnCompare = () =>
            {
                countComparison();
                // Every comparison of the outer tree attaches or detaches a node of the inner tree.
                var node = (uint)(nested++ % Nodes) + 1;
                AttachOrDetach(ref inner, ref innerRoot, node);
                AttachOrDetach(ref expectedInner, ref expectedInnerRoot, node);
            };
            // The expected tree has no comparison callback, so running the same operations on it afterwards gives the order of the operations that the outer tree ran.
            RunRandomOperations(ref outer, ref outerRoot);
            RunRandomOperations(ref expectedOuter, ref expectedOuterRoot);
            AssertSameStructures(ref outer, outerRoot, ref expectedOuter, expectedOuterRoot);
            Assert.True(nested > Nodes);
            AssertSameStructures(ref inner, innerRoot, ref expectedInner, expectedInnerRoot);
        }

        /// <summary>
        /// <para>A failed detach of a node that is not in the tree, and in the AVL tree, which keeps no equal keys, also a failed attach of a node that is already in it, leave a valid tree, and the next operations of the structure, which then use a new buffer, still work.</para>
        /// <para>Неудачное отсоединение узла, которого нет в дереве, а в АВЛ-дереве, которое не хранит равных ключей, также неудачное присоединение узла, который уже в нём находится, оставляют корректное дерево, и следующие операции структуры, которые затем используют новый буфер, продолжают работать.</para>
        /// </summary>
        /// <param name="name">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Trees))]
        public static void StructuresWorkAfterAFailedOperation(string name)
        {
            switch (name)
            {
                case "SizeBalancedTree":
                    var sizeBalanced = new StructSizeBalancedTree(Nodes + 1);
                    FailAndContinue(ref sizeBalanced, false);
                    break;
                case "RecursionlessSizeBalancedTree":
                    var recursionless = new StructRecursionlessSizeBalancedTree(Nodes + 1);
                    FailAndContinue(ref recursionless, false);
                    break;
                default:
                    var avl = new StructSizedAndThreadedAVLBalancedTree(Nodes + 1);
                    FailAndContinue(ref avl, true);
                    break;
            }
        }

        /// <summary>
        /// <para>The size helpers and the printing of the structures give the same results as those of the classes: <c>FixSizes</c> repairs broken sizes, <c>ValidateSizes</c> and <c>ValidateSize</c> report them, and <c>PrintNodes</c> and <c>PrintNode</c> print the same text.</para>
        /// <para>Вспомогательные методы размеров и печать структур дают те же результаты, что и у классов: <c>FixSizes</c> исправляет испорченные размеры, <c>ValidateSizes</c> и <c>ValidateSize</c> сообщают о них, а <c>PrintNodes</c> и <c>PrintNode</c> печатают тот же текст.</para>
        /// </summary>
        [Fact]
        public static void StructuresFixValidateAndPrintLikeClasses()
        {
            var tree = new StructSizeBalancedTree(Nodes + 1);
            var classTree = new InspectableSizeBalancedTree<uint>(Nodes + 1);
            var root = 0u;
            for (var node = 1u; node <= 20; node++)
            {
                tree.Attach(ref root, node);
                classTree.Attach(ref classTree.Root, node);
            }
            Assert.Equal(classTree.PrintNodes(classTree.Root), tree.PrintNodes(root));
            Assert.Equal(classTree.PrintNode(root), tree.PrintNode(root));
            var withLevel = new StringBuilder();
            var classWithLevel = new StringBuilder();
            tree.PrintNodes(root, withLevel, 2);
            classTree.PrintNodes(classTree.Root, classWithLevel, 2);
            Assert.Equal(classWithLevel.ToString(), withLevel.ToString());
            tree.ValidateSizes(root);
            tree.ValidateSize(root);
            tree.ValidateTree(root);
            Assert.True(tree.Contains(7u, root));

            tree.SetSize(root, 1);
            Assert.Throws<InvalidOperationException>(() => tree.ValidateSize(root));
            Assert.Throws<InvalidOperationException>(() => tree.ValidateSizes(root));
            tree.FixSizes(root);
            tree.ValidateSizes(root);
            Assert.Equal(20u, tree.GetSize(root));
            AssertSameTrees(ref tree, root, classTree, classTree.Root, Describe(classTree));
        }

        /// <summary>
        /// <para>Once the code has run once, attaching 1000 nodes of a structure in a scattered order and detaching them all again allocates no managed memory on the current thread.</para>
        /// <para>После первого прогона кода присоединение 1000 узлов структуры в разбросанном порядке и повторное отсоединение их всех не выделяет управляемую память в текущем потоке.</para>
        /// </summary>
        /// <param name="name">
        /// <para>The name of the tree from <see cref="Trees"/>.</para>
        /// <para>Название дерева из <see cref="Trees"/>.</para>
        /// </param>
#if ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION
        [Theory(Skip = "The validation prints and checks every tree, which allocates.")]
#else
        [Theory]
#endif
        [MemberData(nameof(Trees))]
        public static void StructuresAllocateNothing(string name)
        {
            switch (name)
            {
                case "SizeBalancedTree":
                    var sizeBalanced = new StructSizeBalancedTree(1001);
                    Assert.Equal(0L, MeasureAttachAndDetach(ref sizeBalanced));
                    break;
                case "RecursionlessSizeBalancedTree":
                    var recursionless = new StructRecursionlessSizeBalancedTree(1001);
                    Assert.Equal(0L, MeasureAttachAndDetach(ref recursionless));
                    break;
                default:
                    var avl = new StructSizedAndThreadedAVLBalancedTree(1001);
                    Assert.Equal(0L, MeasureAttachAndDetach(ref avl));
                    break;
            }
        }

        private static IReadOnlyList<Func<uint, uint>> Describe(InspectableSizeBalancedTree<uint> tree) => new Func<uint, uint>[] { tree.NextOf, tree.PreviousOf, tree.LeftestOf, tree.RightestOf };

        private static IReadOnlyList<Func<uint, uint>> Describe(InspectableRecursionlessSizeBalancedTree<uint> tree) => new Func<uint, uint>[] { tree.NextOf, tree.PreviousOf, tree.LeftestOf, tree.RightestOf };

        private static IReadOnlyList<Func<uint, uint>> Describe(InspectableSizedAndThreadedAVLBalancedTree<uint> tree) => new Func<uint, uint>[] { tree.NextOf, tree.PreviousOf, tree.LeftestOf, tree.RightestOf };

        private static void CompareRandomOperations<TTree, TClass>(ref TTree tree, TClass classTree, ref uint classRoot, IReadOnlyList<Func<uint, uint>> navigation)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>, IInspectableTree<uint>
            where TClass : SizedBinaryTreeMethodsBase<uint>, IInspectableTree<uint>
        {
            var random = new System.Random(79);
            var root = 0u;
            for (var i = 0; i < 3000; i++)
            {
                var node = (uint)random.Next(1, Nodes + 1);
                if (tree.Contains(node, root))
                {
                    Assert.True(classTree.Contains(node, classRoot));
                    tree.Detach(ref root, node);
                    classTree.Detach(ref classRoot, node);
                }
                else
                {
                    Assert.False(classTree.Contains(node, classRoot));
                    tree.Attach(ref root, node);
                    classTree.Attach(ref classRoot, node);
                }
                AssertSameTrees(ref tree, root, classTree, classRoot, navigation);
            }
        }

        private static void AssertSameTrees<TTree, TClass>(ref TTree tree, uint root, TClass classTree, uint classRoot, IReadOnlyList<Func<uint, uint>> navigation)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>, IInspectableTree<uint>
            where TClass : SizedBinaryTreeMethodsBase<uint>, IInspectableTree<uint>
        {
            Assert.Equal(classRoot, root);
            Assert.Equal(classTree.PrintNodes(classRoot), tree.PrintNodes(root));
            tree.ValidateTree(root);
            classTree.ValidateTree(classRoot);
            for (var node = 1u; node <= Nodes; node++)
            {
                Assert.Equal(classTree.LeftOf(node), tree.LeftOf(node));
                Assert.Equal(classTree.RightOf(node), tree.RightOf(node));
                Assert.Equal(classTree.SizeOf(node), tree.SizeOf(node));
                Assert.Equal(classTree.Contains(node, classRoot), tree.Contains(node, root));
            }
            if (root == 0)
            {
                return;
            }
            Assert.Equal(navigation[2](classRoot), StructTreeInspection.LeftestOf(ref tree, root));
            Assert.Equal(navigation[3](classRoot), StructTreeInspection.RightestOf(ref tree, root));
            for (var node = StructTreeInspection.LeftestOf(ref tree, root); node != 0; node = StructTreeInspection.NextOf(ref tree, node))
            {
                Assert.Equal(navigation[0](node), StructTreeInspection.NextOf(ref tree, node));
                Assert.Equal(navigation[1](node), StructTreeInspection.PreviousOf(ref tree, node));
            }
        }

        private static void AssertSameStructures<TTree>(ref TTree tree, uint root, ref TTree expected, uint expectedRoot)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>, IInspectableTree<uint>
        {
            Assert.Equal(expectedRoot, root);
            Assert.Equal(expected.PrintNodes(expectedRoot), tree.PrintNodes(root));
            tree.ValidateTree(root);
            for (var node = 1u; node <= Nodes; node++)
            {
                Assert.Equal(expected.LeftOf(node), tree.LeftOf(node));
                Assert.Equal(expected.RightOf(node), tree.RightOf(node));
                Assert.Equal(expected.SizeOf(node), tree.SizeOf(node));
            }
        }

        private static void RunRandomOperations<TTree>(ref TTree tree, ref uint root)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            // The fixed seed gives every tree the same sequence of operations.
            var random = new System.Random(108);
            for (var i = 0; i < 1000; i++)
            {
                AttachOrDetach(ref tree, ref root, (uint)random.Next(1, Nodes + 1));
            }
        }

        private static void AttachOrDetach<TTree>(ref TTree tree, ref uint root, uint node)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            if (tree.Contains(node, root))
            {
                tree.Detach(ref root, node);
            }
            else
            {
                tree.Attach(ref root, node);
            }
        }

        private static void AttachAndDetachInCycles<TTree>(ref TTree tree)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            var root = 0u;
            for (var n = 1u; n < Nodes; n++)
            {
                for (var node = 1u; node <= n; node++)
                {
                    tree.Attach(ref root, node);
                    Assert.Equal(node, tree.GetSize(root));
                }
                for (var node = 1u; node <= n; node++)
                {
                    tree.Detach(ref root, node);
                    Assert.Equal(n - node, SizedBinaryTreeAlgorithms.GetSizeOrZero(ref tree, root));
                }
            }
            var random = new System.Random(12);
            var count = 0u;
            for (var i = 0; i < 20 * Nodes; i++)
            {
                var node = (uint)random.Next(1, Nodes + 1);
                if (tree.Contains(node, root))
                {
                    tree.Detach(ref root, node);
                    count--;
                }
                else
                {
                    tree.Attach(ref root, node);
                    count++;
                }
                Assert.Equal(count, SizedBinaryTreeAlgorithms.GetSizeOrZero(ref tree, root));
            }
        }

        private static void FailAndContinue<TTree>(ref TTree tree, bool attachOfAnAttachedNodeThrows)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            var root = 0u;
            for (var node = 1u; node <= 10; node++)
            {
                tree.Attach(ref root, node);
            }
            // The copy shares the node arrays with the tree; a lambda cannot capture the reference.
            var copy = tree;
            Assert.Throws<InvalidOperationException>(() => copy.Detach(ref root, 20u));
            tree.ValidateTree(root);
            Assert.Equal(10u, tree.GetSize(root));
            if (attachOfAnAttachedNodeThrows)
            {
                Assert.Throws<InvalidOperationException>(() => copy.Attach(ref root, 5u));
                tree.ValidateTree(root);
                Assert.Equal(10u, tree.GetSize(root));
            }
            for (var node = 11u; node <= 30; node++)
            {
                tree.Attach(ref root, node);
            }
            for (var node = 1u; node <= 30; node += 2)
            {
                tree.Detach(ref root, node);
            }
            tree.ValidateTree(root);
            Assert.Equal(15u, tree.GetSize(root));
        }

        private static long MeasureAttachAndDetach<TTree>(ref TTree tree)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            AttachAndDetachAll(ref tree);
            var before = GC.GetAllocatedBytesForCurrentThread();
            var root = AttachAndDetachAll(ref tree);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.Equal(0u, root);
            return allocated;
        }

        private static uint AttachAndDetachAll<TTree>(ref TTree tree)
            where TTree : struct, ISizedBinaryTreeMethods<TTree, uint>
        {
            var root = 0u;
            // 617 and 1000 are coprime, so the keys come in a scattered order and each comes once.
            for (var i = 0u; i < 1000; i++)
            {
                tree.Attach(ref root, (i * 617 % 1000) + 1);
            }
            for (var i = 0u; i < 1000; i++)
            {
                tree.Detach(ref root, (i * 383 % 1000) + 1);
            }
            return root;
        }
    }
}
