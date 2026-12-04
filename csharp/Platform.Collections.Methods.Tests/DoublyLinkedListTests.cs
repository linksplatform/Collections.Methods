using System;
using System.Collections.Generic;
using System.Linq;
using Platform.Collections.Methods.Lists;
using Xunit;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Checks every doubly linked list against a reference list after each operation.</para>
    /// <para>Проверяет каждый двусвязный список по эталонному списку после каждой операции.</para>
    /// </summary>
    public static class DoublyLinkedListTests
    {
        private const int Capacity = 64;
        private const int Heads = 3;

        /// <summary>
        /// <para>The names of the eight doubly linked list implementations that the theories check: each of the four kinds as a class with dynamic polymorphism and as a structure with static polymorphism.</para>
        /// <para>Названия восьми реализаций двусвязных списков, которые проверяют теории: каждый из четырёх видов как класс с динамическим полиморфизмом и как структура со статическим полиморфизмом.</para>
        /// </summary>
        /// <value>
        /// <para>One row with one list name for each list: absolute circular, absolute open, relative circular and relative open, each without and with the <c>Struct</c> prefix.</para>
        /// <para>По одной строке с одним названием списка на каждый список: абсолютный кольцевой, абсолютный открытый, относительный кольцевой и относительный открытый, каждый без префикса <c>Struct</c> и с ним.</para>
        /// </value>
        public static IEnumerable<object[]> Lists => new[]
        {
            new object[] { "AbsoluteCircular" },
            new object[] { "AbsoluteOpen" },
            new object[] { "RelativeCircular" },
            new object[] { "RelativeOpen" },
            new object[] { "StructAbsoluteCircular" },
            new object[] { "StructAbsoluteOpen" },
            new object[] { "StructRelativeCircular" },
            new object[] { "StructRelativeOpen" },
        };

        /// <summary>
        /// <para>20000 random attaches as first, as last, before, after and detaches keep the size, the first and the last elements and the links of every element equal to those of a reference list; a detached element of an open list has no links, and every operation is used more than 1000 times.</para>
        /// <para>20000 случайных присоединений в начало, в конец, перед элементом, после элемента и отсоединений сохраняют размер, первый и последний элементы и ссылки каждого элемента равными таковым эталонного списка; у отсоединённого элемента открытого списка нет ссылок, а каждая операция используется более 1000 раз.</para>
        /// </summary>
        /// <param name="listName">
        /// <para>The name of the list from <see cref="Lists"/>; the relative lists are checked with three heads that share the elements.</para>
        /// <para>Название списка из <see cref="Lists"/>; относительные списки проверяются с тремя головами, которые делят между собой элементы.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Lists))]
        public static void EveryOperationKeepsTheListConsistent(string listName)
        {
            var lists = Create(listName);
            var models = lists.Select(_ => new List<uint>()).ToArray();
            var free = Enumerable.Range(1, Capacity - 1).Select(i => (uint)i).ToList();
            var random = new System.Random(115);
            var operations = new int[5];
            for (var step = 0; step < 20000; step++)
            {
                var index = random.Next(lists.Length);
                var list = lists[index];
                var model = models[index];
                if (model.Count == 0 && free.Count == 0)
                {
                    // The other lists hold every element, so this list can neither grow nor shrink.
                    continue;
                }
                var operation = model.Count == 0 ? random.Next(2) : free.Count == 0 ? 4 : random.Next(5);
                operations[operation]++;
                switch (operation)
                {
                    case 0:
                        {
                            var element = Take(free, random);
                            list.AttachAsFirst(element);
                            model.Insert(0, element);
                            break;
                        }
                    case 1:
                        {
                            var element = Take(free, random);
                            list.AttachAsLast(element);
                            model.Add(element);
                            break;
                        }
                    case 2:
                        {
                            var position = random.Next(model.Count);
                            var element = Take(free, random);
                            list.AttachBefore(model[position], element);
                            model.Insert(position, element);
                            break;
                        }
                    case 3:
                        {
                            var position = random.Next(model.Count);
                            var element = Take(free, random);
                            list.AttachAfter(model[position], element);
                            model.Insert(position + 1, element);
                            break;
                        }
                    default:
                        {
                            var position = random.Next(model.Count);
                            var element = model[position];
                            list.Detach(element);
                            model.RemoveAt(position);
                            Assert.Equal(0u, list.PreviousOf(element));
                            Assert.Equal(0u, list.NextOf(element));
                            free.Add(element);
                            break;
                        }
                }
                AssertEqual(model, list);
            }
            Assert.All(operations, count => Assert.True(count > 1000));
        }

        /// <summary>
        /// <para>The only element of a circular list is its own previous and next element, the only element of an open list has no previous and next elements, and a list that becomes empty can be filled again.</para>
        /// <para>Единственный элемент кольцевого списка является своим собственным предыдущим и следующим элементом, у единственного элемента открытого списка нет предыдущего и следующего элементов, а опустевший список можно заполнить снова.</para>
        /// </summary>
        /// <param name="listName">
        /// <para>The name of the list from <see cref="Lists"/>.</para>
        /// <para>Название списка из <see cref="Lists"/>.</para>
        /// </param>
        [Theory]
        [MemberData(nameof(Lists))]
        public static void SingleElementListsAreLinkedToThemselvesOrToNothing(string listName)
        {
            var list = Create(listName)[0];
            list.AttachAsLast(7);
            AssertEqual(new List<uint> { 7 }, list);
            var expectedLink = list.IsCircular ? 7u : 0u;
            Assert.Equal(expectedLink, list.PreviousOf(7));
            Assert.Equal(expectedLink, list.NextOf(7));
            list.Detach(7);
            AssertEqual(new List<uint>(), list);
            list.AttachAsFirst(9);
            AssertEqual(new List<uint> { 9 }, list);
        }

        /// <summary>
        /// <para>Once the code has run once, attaching 63 elements in every way and detaching them all again allocates no managed memory on the current thread, both through a class list, whose methods wrap it in a forwarding structure, and through a structure list, whose extension methods change the structure by reference.</para>
        /// <para>После первого прогона кода присоединение 63 элементов всеми способами и повторное отсоединение их всех не выделяет управляемую память в текущем потоке как через список-класс, методы которого оборачивают его в перенаправляющую структуру, так и через список-структуру, методы расширения которой изменяют структуру по ссылке.</para>
        /// </summary>
        [Fact]
        public static void AttachAndDetachAllocateNothing()
        {
            var dynamicList = new AbsoluteOpenDoublyLinkedList(Capacity);
            var staticList = new StructAbsoluteCircularDoublyLinkedList(Capacity);
            var relativeList = new StructRelativeOpenDoublyLinkedList(Capacity, Heads);
            for (var run = 0; run < 2; run++)
            {
                var before = GC.GetAllocatedBytesForCurrentThread();
                FillAndEmpty(dynamicList);
                FillAndEmpty(ref staticList);
                FillAndEmpty(ref relativeList);
                var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                if (run > 0)
                {
                    Assert.Equal(0L, allocated);
                }
            }
            Assert.Equal(0u, dynamicList.Size);
            Assert.Equal(0u, staticList.Size);
            Assert.Equal(0u, relativeList.SizeOf(1));
        }

        /// <summary>
        /// <para>The extension methods change the structure that the caller passes by reference rather than a copy of it: the first element, the last element and the size, which an absolute structure list keeps in its own fields, follow every attach and detach.</para>
        /// <para>Методы расширения изменяют структуру, которую вызывающий код передаёт по ссылке, а не её копию: первый элемент, последний элемент и размер, которые абсолютный список-структура хранит в собственных полях, следуют за каждым присоединением и отсоединением.</para>
        /// </summary>
        [Fact]
        public static void ExtensionMethodsChangeTheStructureByReference()
        {
            var list = new StructAbsoluteOpenDoublyLinkedList(Capacity);
            list.AttachAsFirst(5u);
            list.AttachAsLast(9u);
            list.AttachAfter(5u, 7u);
            list.AttachBefore(5u, 3u);
            Assert.Equal(4u, list.GetSize());
            Assert.Equal(3u, list.GetFirst());
            Assert.Equal(9u, list.GetLast());
            var copy = list;
            copy.Detach(3u);
            Assert.Equal(3u, copy.GetSize());
            Assert.Equal(5u, copy.GetFirst());
            Assert.Equal(4u, list.GetSize());
            Assert.Equal(3u, list.GetFirst());
        }

        /// <summary>
        /// <para>The protected <c>IncrementSize</c> and <c>DecrementSize</c> helpers of the class lists, which the list algorithms no longer call, still change the stored size of an absolute list and of one relative list by one.</para>
        /// <para>Защищённые вспомогательные методы <c>IncrementSize</c> и <c>DecrementSize</c> списков-классов, которые алгоритмы списков больше не вызывают, по-прежнему изменяют на единицу сохранённый размер абсолютного списка и одного относительного списка.</para>
        /// </summary>
        [Fact]
        public static void ProtectedSizeHelpersChangeTheSizeByOne()
        {
            var absolute = new SizeChangingAbsoluteList();
            absolute.Grow();
            absolute.Grow();
            absolute.Shrink();
            Assert.Equal(1u, absolute.Size);
            var relative = new SizeChangingRelativeList();
            relative.Grow(2);
            relative.Grow(2);
            relative.Shrink(2);
            Assert.Equal(1u, relative.SizeOf(2));
            Assert.Equal(0u, relative.SizeOf(1));
        }

        private sealed class SizeChangingAbsoluteList : AbsoluteOpenDoublyLinkedList
        {
            public SizeChangingAbsoluteList() : base(Capacity)
            {
            }

            public void Grow() => IncrementSize();

            public void Shrink() => DecrementSize();
        }

        private sealed class SizeChangingRelativeList : RelativeOpenDoublyLinkedList
        {
            public SizeChangingRelativeList() : base(Capacity, Heads)
            {
            }

            public void Grow(uint head) => IncrementSize(head);

            public void Shrink(uint head) => DecrementSize(head);
        }

        private static void FillAndEmpty(AbsoluteOpenDoublyLinkedList list)
        {
            for (var element = 1u; element < Capacity; element++)
            {
                switch (element % 4)
                {
                    case 0: list.AttachAsFirst(element); break;
                    case 1: list.AttachAsLast(element); break;
                    case 2: list.AttachBefore(list.First, element); break;
                    default: list.AttachAfter(list.Last, element); break;
                }
            }
            for (var element = 1u; element < Capacity; element++)
            {
                list.Detach(element);
            }
        }

        private static void FillAndEmpty(ref StructAbsoluteCircularDoublyLinkedList list)
        {
            for (var element = 1u; element < Capacity; element++)
            {
                switch (element % 4)
                {
                    case 0: list.AttachAsFirst(element); break;
                    case 1: list.AttachAsLast(element); break;
                    case 2: list.AttachBefore(list.First, element); break;
                    default: list.AttachAfter(list.Last, element); break;
                }
            }
            for (var element = 1u; element < Capacity; element++)
            {
                list.Detach(element);
            }
        }

        private static void FillAndEmpty(ref StructRelativeOpenDoublyLinkedList list)
        {
            const uint head = 1;
            for (var element = 1u; element < Capacity; element++)
            {
                switch (element % 4)
                {
                    case 0: list.AttachAsFirst(head, element); break;
                    case 1: list.AttachAsLast(head, element); break;
                    case 2: list.AttachBefore(head, list.GetFirst(head), element); break;
                    default: list.AttachAfter(head, list.GetLast(head), element); break;
                }
            }
            for (var element = 1u; element < Capacity; element++)
            {
                list.Detach(head, element);
            }
        }

        private static uint Take(List<uint> free, System.Random random)
        {
            var index = random.Next(free.Count);
            var element = free[index];
            free[index] = free[^1];
            free.RemoveAt(free.Count - 1);
            return element;
        }

        private static IInspectableList[] Create(string listName) => listName switch
        {
            "AbsoluteCircular" => new IInspectableList[] { new AbsoluteCircularDoublyLinkedList(Capacity) },
            "AbsoluteOpen" => new IInspectableList[] { new AbsoluteOpenDoublyLinkedList(Capacity) },
            "RelativeCircular" => Views(new RelativeCircularDoublyLinkedList(Capacity, Heads).For),
            "RelativeOpen" => Views(new RelativeOpenDoublyLinkedList(Capacity, Heads).For),
            "StructAbsoluteCircular" => new IInspectableList[] { new StructAbsoluteCircularDoublyLinkedList(Capacity) },
            "StructAbsoluteOpen" => new IInspectableList[] { new StructAbsoluteOpenDoublyLinkedList(Capacity) },
            "StructRelativeCircular" => Views(new StructRelativeCircularDoublyLinkedList(Capacity, Heads).For),
            "StructRelativeOpen" => Views(new StructRelativeOpenDoublyLinkedList(Capacity, Heads).For),
            _ => throw new ArgumentOutOfRangeException(nameof(listName)),
        };

        private static IInspectableList[] Views(Func<uint, IInspectableList> view) => Enumerable.Range(0, Heads).Select(head => view((uint)head)).ToArray();

        private static void AssertEqual(List<uint> expected, IInspectableList list)
        {
            Assert.Equal((uint)expected.Count, list.Size);
            if (expected.Count == 0)
            {
                Assert.Equal(0u, list.First);
                Assert.Equal(0u, list.Last);
                return;
            }
            Assert.Equal(expected[0], list.First);
            Assert.Equal(expected[^1], list.Last);
            for (var i = 0; i < expected.Count; i++)
            {
                var element = expected[i];
                var previous = i > 0 ? expected[i - 1] : list.IsCircular ? expected[^1] : 0u;
                var next = i < expected.Count - 1 ? expected[i + 1] : list.IsCircular ? expected[0] : 0u;
                Assert.Equal(previous, list.PreviousOf(element));
                Assert.Equal(next, list.NextOf(element));
            }
        }
    }
}
