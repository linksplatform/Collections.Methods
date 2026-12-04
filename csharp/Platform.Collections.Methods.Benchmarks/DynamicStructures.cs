using System.Diagnostics.CodeAnalysis;
using System.Text;
using Platform.Collections.Methods.Lists;
using Platform.Collections.Methods.Tests;
using Platform.Collections.Methods.Trees;

// The classes of this file keep the structure of the static polymorphism benchmark in a field and only forward to it,
// so both sides of DispatchBenchmarks use the same arrays and the same comparisons, and differ only in how the
// algorithms reach them: the structure through the static members of its interface, the class through virtual calls.
namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>The size balanced tree with dynamic polymorphism: every accessor overrides a virtual method of <see cref="SizeBalancedTreeMethods{TElement}"/> and forwards to a <see cref="StructSizeBalancedTree"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Дерево, сбалансированное по размеру с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="SizeBalancedTreeMethods{TElement}"/> и перенаправляет вызов в <see cref="StructSizeBalancedTree"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicSizeBalancedTree : SizeBalancedTreeMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructSizeBalancedTree _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicSizeBalancedTree(int capacity) => _storage = new StructSizeBalancedTree(capacity);

        /// <inheritdoc/>
        protected override ref uint GetLeftReference(uint node) => ref _storage.GetLeftReference(node);

        /// <inheritdoc/>
        protected override ref uint GetRightReference(uint node) => ref _storage.GetRightReference(node);

        /// <inheritdoc/>
        protected override uint GetLeft(uint node) => _storage.GetLeft(node);

        /// <inheritdoc/>
        protected override uint GetRight(uint node) => _storage.GetRight(node);

        /// <inheritdoc/>
        protected override uint GetSize(uint node) => _storage.GetSize(node);

        /// <inheritdoc/>
        protected override void SetLeft(uint node, uint left) => _storage.SetLeft(node, left);

        /// <inheritdoc/>
        protected override void SetRight(uint node, uint right) => _storage.SetRight(node, right);

        /// <inheritdoc/>
        protected override void SetSize(uint node, uint size) => _storage.SetSize(node, size);

        /// <inheritdoc/>
        protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => _storage.FirstIsToTheLeftOfSecond(first, second);

        /// <inheritdoc/>
        protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => _storage.FirstIsToTheRightOfSecond(first, second);

        /// <inheritdoc/>
        protected override void PrintNodeValue(uint node, StringBuilder sb) => _storage.PrintNodeValue(node, sb);
    }

    /// <summary>
    /// <para>The recursionless size balanced tree with dynamic polymorphism: every accessor overrides a virtual method of <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> and forwards to a <see cref="StructRecursionlessSizeBalancedTree"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Безрекурсивное дерево, сбалансированное по размеру с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> и перенаправляет вызов в <see cref="StructRecursionlessSizeBalancedTree"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicRecursionlessSizeBalancedTree : RecursionlessSizeBalancedTreeMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructRecursionlessSizeBalancedTree _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicRecursionlessSizeBalancedTree(int capacity) => _storage = new StructRecursionlessSizeBalancedTree(capacity);

        /// <inheritdoc/>
        protected override ref uint GetLeftReference(uint node) => ref _storage.GetLeftReference(node);

        /// <inheritdoc/>
        protected override ref uint GetRightReference(uint node) => ref _storage.GetRightReference(node);

        /// <inheritdoc/>
        protected override uint GetLeft(uint node) => _storage.GetLeft(node);

        /// <inheritdoc/>
        protected override uint GetRight(uint node) => _storage.GetRight(node);

        /// <inheritdoc/>
        protected override uint GetSize(uint node) => _storage.GetSize(node);

        /// <inheritdoc/>
        protected override void SetLeft(uint node, uint left) => _storage.SetLeft(node, left);

        /// <inheritdoc/>
        protected override void SetRight(uint node, uint right) => _storage.SetRight(node, right);

        /// <inheritdoc/>
        protected override void SetSize(uint node, uint size) => _storage.SetSize(node, size);

        /// <inheritdoc/>
        protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => _storage.FirstIsToTheLeftOfSecond(first, second);

        /// <inheritdoc/>
        protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => _storage.FirstIsToTheRightOfSecond(first, second);

        /// <inheritdoc/>
        protected override void PrintNodeValue(uint node, StringBuilder sb) => _storage.PrintNodeValue(node, sb);
    }

    /// <summary>
    /// <para>The sized and threaded AVL tree with dynamic polymorphism: every accessor overrides a virtual method of <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> and forwards to a <see cref="StructSizedAndThreadedAVLBalancedTree"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Прошитое АВЛ-дерево с размерами с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> и перенаправляет вызов в <see cref="StructSizedAndThreadedAVLBalancedTree"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicSizedAndThreadedAVLBalancedTree : SizedAndThreadedAVLBalancedTreeMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructSizedAndThreadedAVLBalancedTree _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicSizedAndThreadedAVLBalancedTree(int capacity) => _storage = new StructSizedAndThreadedAVLBalancedTree(capacity);

        /// <inheritdoc/>
        protected override bool GetLeftIsChild(uint node) => _storage.GetLeftIsChild(node);

        /// <inheritdoc/>
        protected override void SetLeftIsChild(uint node, bool value) => _storage.SetLeftIsChild(node, value);

        /// <inheritdoc/>
        protected override bool GetRightIsChild(uint node) => _storage.GetRightIsChild(node);

        /// <inheritdoc/>
        protected override void SetRightIsChild(uint node, bool value) => _storage.SetRightIsChild(node, value);

        /// <inheritdoc/>
        protected override sbyte GetBalance(uint node) => _storage.GetBalance(node);

        /// <inheritdoc/>
        protected override void SetBalance(uint node, sbyte value) => _storage.SetBalance(node, value);

        /// <inheritdoc/>
        protected override ref uint GetLeftReference(uint node) => ref _storage.GetLeftReference(node);

        /// <inheritdoc/>
        protected override ref uint GetRightReference(uint node) => ref _storage.GetRightReference(node);

        /// <inheritdoc/>
        protected override uint GetLeft(uint node) => _storage.GetLeft(node);

        /// <inheritdoc/>
        protected override uint GetRight(uint node) => _storage.GetRight(node);

        /// <inheritdoc/>
        protected override uint GetSize(uint node) => _storage.GetSize(node);

        /// <inheritdoc/>
        protected override void SetLeft(uint node, uint left) => _storage.SetLeft(node, left);

        /// <inheritdoc/>
        protected override void SetRight(uint node, uint right) => _storage.SetRight(node, right);

        /// <inheritdoc/>
        protected override void SetSize(uint node, uint size) => _storage.SetSize(node, size);

        /// <inheritdoc/>
        protected override bool FirstIsToTheLeftOfSecond(uint first, uint second) => _storage.FirstIsToTheLeftOfSecond(first, second);

        /// <inheritdoc/>
        protected override bool FirstIsToTheRightOfSecond(uint first, uint second) => _storage.FirstIsToTheRightOfSecond(first, second);

        /// <inheritdoc/>
        protected override void PrintNodeValue(uint node, StringBuilder sb) => _storage.PrintNodeValue(node, sb);
    }

    /// <summary>
    /// <para>The absolute circular doubly linked list with dynamic polymorphism: every accessor overrides a virtual method of <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> and forwards to a <see cref="StructAbsoluteCircularDoublyLinkedList"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Абсолютный кольцевой двусвязный список с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> и перенаправляет вызов в <see cref="StructAbsoluteCircularDoublyLinkedList"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicAbsoluteCircularDoublyLinkedList : AbsoluteCircularDoublyLinkedListMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructAbsoluteCircularDoublyLinkedList _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicAbsoluteCircularDoublyLinkedList(int capacity) => _storage = new StructAbsoluteCircularDoublyLinkedList(capacity);

        /// <inheritdoc/>
        protected override uint GetFirst() => _storage.GetFirst();

        /// <inheritdoc/>
        protected override uint GetLast() => _storage.GetLast();

        /// <inheritdoc/>
        protected override uint GetSize() => _storage.GetSize();

        /// <inheritdoc/>
        protected override void SetFirst(uint element) => _storage.SetFirst(element);

        /// <inheritdoc/>
        protected override void SetLast(uint element) => _storage.SetLast(element);

        /// <inheritdoc/>
        protected override void SetSize(uint size) => _storage.SetSize(size);

        /// <inheritdoc/>
        protected override uint GetPrevious(uint element) => _storage.GetPrevious(element);

        /// <inheritdoc/>
        protected override uint GetNext(uint element) => _storage.GetNext(element);

        /// <inheritdoc/>
        protected override void SetPrevious(uint element, uint previous) => _storage.SetPrevious(element, previous);

        /// <inheritdoc/>
        protected override void SetNext(uint element, uint next) => _storage.SetNext(element, next);
    }

    /// <summary>
    /// <para>The absolute open doubly linked list with dynamic polymorphism: every accessor overrides a virtual method of <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> and forwards to a <see cref="StructAbsoluteOpenDoublyLinkedList"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Абсолютный открытый двусвязный список с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> и перенаправляет вызов в <see cref="StructAbsoluteOpenDoublyLinkedList"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicAbsoluteOpenDoublyLinkedList : AbsoluteOpenDoublyLinkedListMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructAbsoluteOpenDoublyLinkedList _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicAbsoluteOpenDoublyLinkedList(int capacity) => _storage = new StructAbsoluteOpenDoublyLinkedList(capacity);

        /// <inheritdoc/>
        protected override uint GetFirst() => _storage.GetFirst();

        /// <inheritdoc/>
        protected override uint GetLast() => _storage.GetLast();

        /// <inheritdoc/>
        protected override uint GetSize() => _storage.GetSize();

        /// <inheritdoc/>
        protected override void SetFirst(uint element) => _storage.SetFirst(element);

        /// <inheritdoc/>
        protected override void SetLast(uint element) => _storage.SetLast(element);

        /// <inheritdoc/>
        protected override void SetSize(uint size) => _storage.SetSize(size);

        /// <inheritdoc/>
        protected override uint GetPrevious(uint element) => _storage.GetPrevious(element);

        /// <inheritdoc/>
        protected override uint GetNext(uint element) => _storage.GetNext(element);

        /// <inheritdoc/>
        protected override void SetPrevious(uint element, uint previous) => _storage.SetPrevious(element, previous);

        /// <inheritdoc/>
        protected override void SetNext(uint element, uint next) => _storage.SetNext(element, next);
    }

    /// <summary>
    /// <para>The relative circular doubly linked list with dynamic polymorphism: every accessor overrides a virtual method of <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> and forwards to a <see cref="StructRelativeCircularDoublyLinkedList"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Относительный кольцевой двусвязный список с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> и перенаправляет вызов в <see cref="StructRelativeCircularDoublyLinkedList"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicRelativeCircularDoublyLinkedList : RelativeCircularDoublyLinkedListMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructRelativeCircularDoublyLinkedList _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicRelativeCircularDoublyLinkedList(int capacity) => _storage = new StructRelativeCircularDoublyLinkedList(capacity, 1);

        /// <inheritdoc/>
        protected override uint GetFirst(uint headElement) => _storage.GetFirst(headElement);

        /// <inheritdoc/>
        protected override uint GetLast(uint headElement) => _storage.GetLast(headElement);

        /// <inheritdoc/>
        protected override uint GetSize(uint headElement) => _storage.GetSize(headElement);

        /// <inheritdoc/>
        protected override void SetFirst(uint headElement, uint element) => _storage.SetFirst(headElement, element);

        /// <inheritdoc/>
        protected override void SetLast(uint headElement, uint element) => _storage.SetLast(headElement, element);

        /// <inheritdoc/>
        protected override void SetSize(uint headElement, uint size) => _storage.SetSize(headElement, size);

        /// <inheritdoc/>
        protected override uint GetPrevious(uint element) => _storage.GetPrevious(element);

        /// <inheritdoc/>
        protected override uint GetNext(uint element) => _storage.GetNext(element);

        /// <inheritdoc/>
        protected override void SetPrevious(uint element, uint previous) => _storage.SetPrevious(element, previous);

        /// <inheritdoc/>
        protected override void SetNext(uint element, uint next) => _storage.SetNext(element, next);
    }

    /// <summary>
    /// <para>The relative open doubly linked list with dynamic polymorphism: every accessor overrides a virtual method of <see cref="RelativeOpenDoublyLinkedListMethods{TElement}"/> and forwards to a <see cref="StructRelativeOpenDoublyLinkedList"/>, so <see cref="DispatchBenchmarks"/> compares the same storage with static and with dynamic calls.</para>
    /// <para>Относительный открытый двусвязный список с динамическим полиморфизмом: каждый метод доступа переопределяет виртуальный метод <see cref="RelativeOpenDoublyLinkedListMethods{TElement}"/> и перенаправляет вызов в <see cref="StructRelativeOpenDoublyLinkedList"/>, поэтому <see cref="DispatchBenchmarks"/> сравнивает одно и то же хранилище со статическими и с динамическими вызовами.</para>
    /// </summary>
    internal sealed class DynamicRelativeOpenDoublyLinkedList : RelativeOpenDoublyLinkedListMethods<uint>
    {
        [SuppressMessage("Major Code Smell", "S2933:Fields that are only assigned in the constructor should be \"readonly\"", Justification = "A readonly structure field would make every mutating accessor run on a defensive copy.")]
        private StructRelativeOpenDoublyLinkedList _storage;

        /// <summary>
        /// <para>Creates an empty storage of the given capacity.</para>
        /// <para>Создаёт пустое хранилище заданной вместимости.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the arrays of the storage; the elements are 1..capacity - 1.</para>
        /// <para>Длина массивов хранилища; элементы — это 1..capacity - 1.</para>
        /// </param>
        public DynamicRelativeOpenDoublyLinkedList(int capacity) => _storage = new StructRelativeOpenDoublyLinkedList(capacity, 1);

        /// <inheritdoc/>
        protected override uint GetFirst(uint headElement) => _storage.GetFirst(headElement);

        /// <inheritdoc/>
        protected override uint GetLast(uint headElement) => _storage.GetLast(headElement);

        /// <inheritdoc/>
        protected override uint GetSize(uint headElement) => _storage.GetSize(headElement);

        /// <inheritdoc/>
        protected override void SetFirst(uint headElement, uint element) => _storage.SetFirst(headElement, element);

        /// <inheritdoc/>
        protected override void SetLast(uint headElement, uint element) => _storage.SetLast(headElement, element);

        /// <inheritdoc/>
        protected override void SetSize(uint headElement, uint size) => _storage.SetSize(headElement, size);

        /// <inheritdoc/>
        protected override uint GetPrevious(uint element) => _storage.GetPrevious(element);

        /// <inheritdoc/>
        protected override uint GetNext(uint element) => _storage.GetNext(element);

        /// <inheritdoc/>
        protected override void SetPrevious(uint element, uint previous) => _storage.SetPrevious(element, previous);

        /// <inheritdoc/>
        protected override void SetNext(uint element, uint next) => _storage.SetNext(element, next);
    }
}
