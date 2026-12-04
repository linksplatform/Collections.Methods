using System;
using System.Collections.Generic;
using System.Numerics;
using Xunit;
using Platform.Collections.Methods.Trees;
using Platform.Converters;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Stress tests that attach and detach many nodes of a tree and check its count after every change.</para>
    /// <para>Нагрузочные тесты, которые присоединяют и отсоединяют множество узлов дерева и проверяют его количество после каждого изменения.</para>
    /// </summary>
    public static class TestExtensions
    {
        /// <summary>
        /// <para>For every cycle length N from 1 to <paramref name="maximumOperationsPerCycle"/> - 1, allocates and attaches N nodes, then detaches and frees the nodes 1 to N that are in the tree, and asserts the count of the tree after every attach and detach.</para>
        /// <para>Для каждой длины цикла N от 1 до <paramref name="maximumOperationsPerCycle"/> - 1 выделяет и присоединяет N узлов, затем отсоединяет и освобождает узлы с 1 по N, которые есть в дереве, и проверяет количество узлов дерева после каждого присоединения и отсоединения.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The methods of the tree under test.</para>
        /// <para>Методы проверяемого дерева.</para>
        /// </param>
        /// <param name="allocate">
        /// <para>Allocates a new node in the storage of the tree and returns it.</para>
        /// <para>Выделяет новый узел в хранилище дерева и возвращает его.</para>
        /// </param>
        /// <param name="free">
        /// <para>Frees a detached node in the storage of the tree.</para>
        /// <para>Освобождает отсоединённый узел в хранилище дерева.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="treeCount">
        /// <para>Returns the number of nodes that the tree holds.</para>
        /// <para>Возвращает количество узлов, которые содержит дерево.</para>
        /// </param>
        /// <param name="maximumOperationsPerCycle">
        /// <para>The limit of the cycle length; the longest cycle attaches one node less than this number.</para>
        /// <para>Предел длины цикла; самый длинный цикл присоединяет на один узел меньше этого числа.</para>
        /// </param>
        public static void TestMultipleCreationsAndDeletions<TElement>(this SizedBinaryTreeMethodsBase<TElement> tree, Func<TElement> allocate, Action<TElement> free, ref TElement root, Func<TElement> treeCount, int maximumOperationsPerCycle) where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            for (var N = 1; N < maximumOperationsPerCycle; N++)
            {
                var currentCount = 0;
                for (var i = 0; i < N; i++)
                {
                    var node = allocate();
                    tree.Attach(ref root, node);
                    currentCount++;
                    Assert.Equal(currentCount, UncheckedConverter<TElement, int>.Default.Convert(treeCount()));
                }
                for (var i = 1; i <= N; i++)
                {
                    TElement node = UncheckedConverter<int, TElement>.Default.Convert(i);
                    if (tree.Contains(node, root))
                    {
                        tree.Detach(ref root, node);
                        free(node);
                        currentCount--;
                        Assert.Equal(currentCount, UncheckedConverter<TElement, int>.Default.Convert(treeCount()));
                    }
                }
            }
        }

        /// <summary>
        /// <para>For every cycle length N from 1 to <paramref name="maximumOperationsPerCycle"/> - 1, makes N attempts to attach a random node that is not in the tree yet and N attempts to detach a random node that is in the tree, and asserts the count of the tree after every attach and detach; the random numbers start from seed 0, so the run is repeatable.</para>
        /// <para>Для каждой длины цикла N от 1 до <paramref name="maximumOperationsPerCycle"/> - 1 делает N попыток присоединить случайный узел, которого ещё нет в дереве, и N попыток отсоединить случайный узел, который есть в дереве, и проверяет количество узлов дерева после каждого присоединения и отсоединения; случайные числа начинаются с начального значения 0, поэтому прогон повторяем.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The methods of the tree under test; its storage must hold nodes up to <paramref name="maximumOperationsPerCycle"/>.</para>
        /// <para>Методы проверяемого дерева; его хранилище должно вмещать узлы до <paramref name="maximumOperationsPerCycle"/>.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="treeCount">
        /// <para>Returns the number of nodes that the tree holds.</para>
        /// <para>Возвращает количество узлов, которые содержит дерево.</para>
        /// </param>
        /// <param name="maximumOperationsPerCycle">
        /// <para>The limit of the cycle length and of the random nodes.</para>
        /// <para>Предел длины цикла и случайных узлов.</para>
        /// </param>
        public static void TestMultipleRandomCreationsAndDeletions<TElement>(this SizedBinaryTreeMethodsBase<TElement> tree, ref TElement root, Func<TElement> treeCount, int maximumOperationsPerCycle) where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var random = new System.Random(0);
            var added = new HashSet<TElement>();
            var currentCount = 0;
            for (var N = 1; N < maximumOperationsPerCycle; N++)
            {
                for (var i = 0; i < N; i++)
                {
                    var node = UncheckedConverter<int, TElement>.Default.Convert(random.Next(1, N));
                    if (added.Add(node))
                    {
                        tree.Attach(ref root, node);
                        currentCount++;
                        Assert.Equal(currentCount, UncheckedConverter<TElement, int>.Default.Convert(treeCount()));
                    }
                }
                for (var i = 1; i <= N; i++)
                {
                    TElement node = UncheckedConverter<int, TElement>.Default.Convert(random.Next(1, N));
                    if (tree.Contains(node, root))
                    {
                        tree.Detach(ref root, node);
                        currentCount--;
                        Assert.Equal(currentCount, UncheckedConverter<TElement, int>.Default.Convert(treeCount()));
                        added.Remove(node);
                    }
                }
            }
        }
    }
}
