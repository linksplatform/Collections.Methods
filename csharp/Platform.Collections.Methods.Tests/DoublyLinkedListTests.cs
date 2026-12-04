using System;
using System.Collections.Generic;
using System.Linq;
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

        public static IEnumerable<object[]> Lists => new[]
        {
            new object[] { "AbsoluteCircular" },
            new object[] { "AbsoluteOpen" },
            new object[] { "RelativeCircular" },
            new object[] { "RelativeOpen" },
        };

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
