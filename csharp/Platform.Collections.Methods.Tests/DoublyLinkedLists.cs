using Platform.Collections.Methods.Lists;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Read-only view of a test list that the list tests use to walk it.</para>
    /// <para>Представление тестового списка только для чтения, используемое тестами списков для его обхода.</para>
    /// </summary>
    public interface IInspectableList
    {
        bool IsCircular { get; }

        uint First { get; }

        uint Last { get; }

        uint Size { get; }

        uint PreviousOf(uint element);

        uint NextOf(uint element);

        void AttachBefore(uint baseElement, uint newElement);

        void AttachAfter(uint baseElement, uint newElement);

        void AttachAsFirst(uint element);

        void AttachAsLast(uint element);

        void Detach(uint element);
    }

    public class AbsoluteCircularDoublyLinkedList : AbsoluteCircularDoublyLinkedListMethods<uint>, IInspectableList
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private uint _first;
        private uint _last;
        private uint _size;

        public AbsoluteCircularDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

        public bool IsCircular => true;

        public uint First => _first;

        public uint Last => _last;

        public uint Size => _size;

        public uint PreviousOf(uint element) => _previous[element];

        public uint NextOf(uint element) => _next[element];

        protected override uint GetFirst() => _first;

        protected override uint GetLast() => _last;

        protected override uint GetSize() => _size;

        protected override void SetFirst(uint element) => _first = element;

        protected override void SetLast(uint element) => _last = element;

        protected override void SetSize(uint size) => _size = size;

        protected override uint GetPrevious(uint element) => _previous[element];

        protected override uint GetNext(uint element) => _next[element];

        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        protected override void SetNext(uint element, uint next) => _next[element] = next;
    }

    public class AbsoluteOpenDoublyLinkedList : AbsoluteOpenDoublyLinkedListMethods<uint>, IInspectableList
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private uint _first;
        private uint _last;
        private uint _size;

        public AbsoluteOpenDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

        public bool IsCircular => false;

        public uint First => _first;

        public uint Last => _last;

        public uint Size => _size;

        public uint PreviousOf(uint element) => _previous[element];

        public uint NextOf(uint element) => _next[element];

        protected override uint GetFirst() => _first;

        protected override uint GetLast() => _last;

        protected override uint GetSize() => _size;

        protected override void SetFirst(uint element) => _first = element;

        protected override void SetLast(uint element) => _last = element;

        protected override void SetSize(uint size) => _size = size;

        protected override uint GetPrevious(uint element) => _previous[element];

        protected override uint GetNext(uint element) => _next[element];

        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        protected override void SetNext(uint element, uint next) => _next[element] = next;
    }

    /// <summary>
    /// <para>Several circular lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько кольцевых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    public class RelativeCircularDoublyLinkedList : RelativeCircularDoublyLinkedListMethods<uint>
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private readonly uint[] _first;
        private readonly uint[] _last;
        private readonly uint[] _size;

        public RelativeCircularDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

        public IInspectableList For(uint head) => new View(this, head);

        public uint SizeOf(uint head) => _size[head];

        protected override uint GetFirst(uint headElement) => _first[headElement];

        protected override uint GetLast(uint headElement) => _last[headElement];

        protected override uint GetSize(uint headElement) => _size[headElement];

        protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;

        protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;

        protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;

        protected override uint GetPrevious(uint element) => _previous[element];

        protected override uint GetNext(uint element) => _next[element];

        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        protected override void SetNext(uint element, uint next) => _next[element] = next;

        private sealed class View : IInspectableList
        {
            private readonly RelativeCircularDoublyLinkedList _list;
            private readonly uint _head;

            public View(RelativeCircularDoublyLinkedList list, uint head) => (_list, _head) = (list, head);

            public bool IsCircular => true;

            public uint First => _list._first[_head];

            public uint Last => _list._last[_head];

            public uint Size => _list.SizeOf(_head);

            public uint PreviousOf(uint element) => _list._previous[element];

            public uint NextOf(uint element) => _list._next[element];

            public void AttachBefore(uint baseElement, uint newElement) => _list.AttachBefore(_head, baseElement, newElement);

            public void AttachAfter(uint baseElement, uint newElement) => _list.AttachAfter(_head, baseElement, newElement);

            public void AttachAsFirst(uint element) => _list.AttachAsFirst(_head, element);

            public void AttachAsLast(uint element) => _list.AttachAsLast(_head, element);

            public void Detach(uint element) => _list.Detach(_head, element);
        }
    }

    /// <summary>
    /// <para>Several open lists that share one storage; each list is identified by its head element.</para>
    /// <para>Несколько незамкнутых списков с общим хранилищем; каждый список определяется своим головным элементом.</para>
    /// </summary>
    public class RelativeOpenDoublyLinkedList : RelativeOpenDoublyLinkedListMethods<uint>
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private readonly uint[] _first;
        private readonly uint[] _last;
        private readonly uint[] _size;

        public RelativeOpenDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

        public IInspectableList For(uint head) => new View(this, head);

        public uint SizeOf(uint head) => _size[head];

        protected override uint GetFirst(uint headElement) => _first[headElement];

        protected override uint GetLast(uint headElement) => _last[headElement];

        protected override uint GetSize(uint headElement) => _size[headElement];

        protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;

        protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;

        protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;

        protected override uint GetPrevious(uint element) => _previous[element];

        protected override uint GetNext(uint element) => _next[element];

        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        protected override void SetNext(uint element, uint next) => _next[element] = next;

        private sealed class View : IInspectableList
        {
            private readonly RelativeOpenDoublyLinkedList _list;
            private readonly uint _head;

            public View(RelativeOpenDoublyLinkedList list, uint head) => (_list, _head) = (list, head);

            public bool IsCircular => false;

            public uint First => _list._first[_head];

            public uint Last => _list._last[_head];

            public uint Size => _list.SizeOf(_head);

            public uint PreviousOf(uint element) => _list._previous[element];

            public uint NextOf(uint element) => _list._next[element];

            public void AttachBefore(uint baseElement, uint newElement) => _list.AttachBefore(_head, baseElement, newElement);

            public void AttachAfter(uint baseElement, uint newElement) => _list.AttachAfter(_head, baseElement, newElement);

            public void AttachAsFirst(uint element) => _list.AttachAsFirst(_head, element);

            public void AttachAsLast(uint element) => _list.AttachAsLast(_head, element);

            public void Detach(uint element) => _list.Detach(_head, element);
        }
    }
}
