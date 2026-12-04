using Platform.Collections.Methods.Lists;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Read-only view of a test list that the list tests use to walk it.</para>
    /// <para>Представление тестового списка только для чтения, используемое тестами списков для его обхода.</para>
    /// </summary>
    public interface IInspectableList
    {
        /// <summary>
        /// <para>Whether the last element of the list links to the first one.</para>
        /// <para>Связан ли последний элемент списка с первым.</para>
        /// </summary>
        /// <value>
        /// <para><see langword="true"/> for a circular list, whose first and last elements link to each other; <see langword="false"/> for an open list, whose ends link to zero.</para>
        /// <para><see langword="true"/> для кольцевого списка, первый и последний элементы которого ссылаются друг на друга; <see langword="false"/> для незамкнутого списка, концы которого ссылаются на ноль.</para>
        /// </value>
        bool IsCircular { get; }

        /// <summary>
        /// <para>The first element of the list.</para>
        /// <para>Первый элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </value>
        uint First { get; }

        /// <summary>
        /// <para>The last element of the list.</para>
        /// <para>Последний элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </value>
        uint Last { get; }

        /// <summary>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </summary>
        /// <value>
        /// <para>The stored size of the list.</para>
        /// <para>Хранимый размер списка.</para>
        /// </value>
        uint Size { get; }

        /// <summary>
        /// <para>Returns the element that the previous link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает предыдущая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element; for the first element it is the last element of a circular list or zero of an open list.</para>
        /// <para>Предыдущий элемент; для первого элемента это последний элемент кольцевого списка или ноль для незамкнутого списка.</para>
        /// </returns>
        uint PreviousOf(uint element);

        /// <summary>
        /// <para>Returns the element that the next link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает следующая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The next element; for the last element it is the first element of a circular list or zero of an open list.</para>
        /// <para>Следующий элемент; для последнего элемента это первый элемент кольцевого списка или ноль для незамкнутого списка.</para>
        /// </returns>
        uint NextOf(uint element);

        /// <summary>
        /// <para>Inserts the new element right before the base element and increases the size by one.</para>
        /// <para>Вставляет новый элемент непосредственно перед базовым элементом и увеличивает размер на единицу.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>An element that is in no list.</para>
        /// <para>Элемент, который не входит ни в один список.</para>
        /// </param>
        void AttachBefore(uint baseElement, uint newElement);

        /// <summary>
        /// <para>Inserts the new element right after the base element and increases the size by one.</para>
        /// <para>Вставляет новый элемент непосредственно после базового элемента и увеличивает размер на единицу.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>An element that is in no list.</para>
        /// <para>Элемент, который не входит ни в один список.</para>
        /// </param>
        void AttachAfter(uint baseElement, uint newElement);

        /// <summary>
        /// <para>Inserts the element at the beginning of the list and increases the size by one.</para>
        /// <para>Вставляет элемент в начало списка и увеличивает размер на единицу.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element that is in no list.</para>
        /// <para>Элемент, который не входит ни в один список.</para>
        /// </param>
        void AttachAsFirst(uint element);

        /// <summary>
        /// <para>Inserts the element at the end of the list and increases the size by one.</para>
        /// <para>Вставляет элемент в конец списка и увеличивает размер на единицу.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element that is in no list.</para>
        /// <para>Элемент, который не входит ни в один список.</para>
        /// </param>
        void AttachAsLast(uint element);

        /// <summary>
        /// <para>Removes the element from the list, links its neighbours to each other and decreases the size by one.</para>
        /// <para>Удаляет элемент из списка, связывает его соседей друг с другом и уменьшает размер на единицу.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        void Detach(uint element);
    }

    /// <summary>
    /// <para>A single circular doubly linked list of the elements 1..capacity - 1 that keeps the links in two arrays and the first element, the last element and the size in fields; the list tests check <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> through it.</para>
    /// <para>Один кольцевой двусвязный список элементов 1..capacity - 1, который хранит ссылки в двух массивах, а первый элемент, последний элемент и размер — в полях; через него тесты списков проверяют <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/>.</para>
    /// </summary>
    public class AbsoluteCircularDoublyLinkedList : AbsoluteCircularDoublyLinkedListMethods<uint>, IInspectableList
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private uint _first;
        private uint _last;
        private uint _size;

        /// <summary>
        /// <para>Creates an empty list.</para>
        /// <para>Создаёт пустой список.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the link arrays; the elements are 1..capacity - 1 and zero means no element.</para>
        /// <para>Длина массивов ссылок; элементы — это 1..capacity - 1, а ноль означает отсутствие элемента.</para>
        /// </param>
        public AbsoluteCircularDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

        /// <summary>
        /// <para>Whether the last element of the list links to the first one.</para>
        /// <para>Связан ли последний элемент списка с первым.</para>
        /// </summary>
        /// <value>
        /// <para>Always <see langword="true"/>.</para>
        /// <para>Всегда <see langword="true"/>.</para>
        /// </value>
        public bool IsCircular => true;

        /// <summary>
        /// <para>The first element of the list.</para>
        /// <para>Первый элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </value>
        public uint First => _first;

        /// <summary>
        /// <para>The last element of the list.</para>
        /// <para>Последний элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </value>
        public uint Last => _last;

        /// <summary>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </summary>
        /// <value>
        /// <para>The stored size of the list.</para>
        /// <para>Хранимый размер списка.</para>
        /// </value>
        public uint Size => _size;

        /// <summary>
        /// <para>Returns the element that the previous link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает предыдущая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or the last element for the first element; zero for an element that is in no list.</para>
        /// <para>Предыдущий элемент или последний элемент для первого элемента; ноль для элемента, который не входит ни в один список.</para>
        /// </returns>
        public uint PreviousOf(uint element) => _previous[element];

        /// <summary>
        /// <para>Returns the element that the next link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает следующая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or the first element for the last element; zero for an element that is in no list.</para>
        /// <para>Следующий элемент или первый элемент для последнего элемента; ноль для элемента, который не входит ни в один список.</para>
        /// </returns>
        public uint NextOf(uint element) => _next[element];

        /// <summary>
        /// <para>Reads the first element of the list.</para>
        /// <para>Читает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetFirst() => _first;

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetLast() => _last;

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        protected override uint GetSize() => _size;

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetFirst(uint element) => _first = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetLast(uint element) => _last = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        protected override void SetSize(uint size) => _size = size;

        /// <summary>
        /// <para>Reads the previous link of the element.</para>
        /// <para>Читает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is read.</para>
        /// <para>Элемент, предыдущая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element before <paramref name="element"/>, or zero.</para>
        /// <para>Элемент перед <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetPrevious(uint element) => _previous[element];

        /// <summary>
        /// <para>Reads the next link of the element.</para>
        /// <para>Читает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is read.</para>
        /// <para>Элемент, следующая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element after <paramref name="element"/>, or zero.</para>
        /// <para>Элемент после <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetNext(uint element) => _next[element];

        /// <summary>
        /// <para>Writes the previous link of the element.</para>
        /// <para>Записывает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is written.</para>
        /// <para>Элемент, предыдущая ссылка которого записывается.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new element before <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент перед <paramref name="element"/> или ноль.</para>
        /// </param>
        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        /// <summary>
        /// <para>Writes the next link of the element.</para>
        /// <para>Записывает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is written.</para>
        /// <para>Элемент, следующая ссылка которого записывается.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new element after <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент после <paramref name="element"/> или ноль.</para>
        /// </param>
        protected override void SetNext(uint element, uint next) => _next[element] = next;
    }

    /// <summary>
    /// <para>A single open doubly linked list of the elements 1..capacity - 1 that keeps the links in two arrays and the first element, the last element and the size in fields; the list tests check <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> through it.</para>
    /// <para>Один незамкнутый двусвязный список элементов 1..capacity - 1, который хранит ссылки в двух массивах, а первый элемент, последний элемент и размер — в полях; через него тесты списков проверяют <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/>.</para>
    /// </summary>
    public class AbsoluteOpenDoublyLinkedList : AbsoluteOpenDoublyLinkedListMethods<uint>, IInspectableList
    {
        private readonly uint[] _previous;
        private readonly uint[] _next;
        private uint _first;
        private uint _last;
        private uint _size;

        /// <summary>
        /// <para>Creates an empty list.</para>
        /// <para>Создаёт пустой список.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the link arrays; the elements are 1..capacity - 1 and zero means no element.</para>
        /// <para>Длина массивов ссылок; элементы — это 1..capacity - 1, а ноль означает отсутствие элемента.</para>
        /// </param>
        public AbsoluteOpenDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

        /// <summary>
        /// <para>Whether the last element of the list links to the first one.</para>
        /// <para>Связан ли последний элемент списка с первым.</para>
        /// </summary>
        /// <value>
        /// <para>Always <see langword="false"/>.</para>
        /// <para>Всегда <see langword="false"/>.</para>
        /// </value>
        public bool IsCircular => false;

        /// <summary>
        /// <para>The first element of the list.</para>
        /// <para>Первый элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </value>
        public uint First => _first;

        /// <summary>
        /// <para>The last element of the list.</para>
        /// <para>Последний элемент списка.</para>
        /// </summary>
        /// <value>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </value>
        public uint Last => _last;

        /// <summary>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </summary>
        /// <value>
        /// <para>The stored size of the list.</para>
        /// <para>Хранимый размер списка.</para>
        /// </value>
        public uint Size => _size;

        /// <summary>
        /// <para>Returns the element that the previous link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает предыдущая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The previous element, or zero for the first element; zero for an element that is in no list.</para>
        /// <para>Предыдущий элемент или ноль для первого элемента; ноль для элемента, который не входит ни в один список.</para>
        /// </returns>
        public uint PreviousOf(uint element) => _previous[element];

        /// <summary>
        /// <para>Returns the element that the next link of the element points to.</para>
        /// <para>Возвращает элемент, на который указывает следующая ссылка элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>An element of the list.</para>
        /// <para>Элемент списка.</para>
        /// </param>
        /// <returns>
        /// <para>The next element, or zero for the last element; zero for an element that is in no list.</para>
        /// <para>Следующий элемент или ноль для последнего элемента; ноль для элемента, который не входит ни в один список.</para>
        /// </returns>
        public uint NextOf(uint element) => _next[element];

        /// <summary>
        /// <para>Reads the first element of the list.</para>
        /// <para>Читает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetFirst() => _first;

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetLast() => _last;

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        protected override uint GetSize() => _size;

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetFirst(uint element) => _first = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetLast(uint element) => _last = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        protected override void SetSize(uint size) => _size = size;

        /// <summary>
        /// <para>Reads the previous link of the element.</para>
        /// <para>Читает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is read.</para>
        /// <para>Элемент, предыдущая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element before <paramref name="element"/>, or zero.</para>
        /// <para>Элемент перед <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetPrevious(uint element) => _previous[element];

        /// <summary>
        /// <para>Reads the next link of the element.</para>
        /// <para>Читает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is read.</para>
        /// <para>Элемент, следующая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element after <paramref name="element"/>, or zero.</para>
        /// <para>Элемент после <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetNext(uint element) => _next[element];

        /// <summary>
        /// <para>Writes the previous link of the element.</para>
        /// <para>Записывает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is written.</para>
        /// <para>Элемент, предыдущая ссылка которого записывается.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new element before <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент перед <paramref name="element"/> или ноль.</para>
        /// </param>
        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        /// <summary>
        /// <para>Writes the next link of the element.</para>
        /// <para>Записывает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is written.</para>
        /// <para>Элемент, следующая ссылка которого записывается.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new element after <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент после <paramref name="element"/> или ноль.</para>
        /// </param>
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

        /// <summary>
        /// <para>Creates the storage with every list empty.</para>
        /// <para>Создаёт хранилище, в котором все списки пусты.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the link arrays; the elements are 1..capacity - 1 and zero means no element.</para>
        /// <para>Длина массивов ссылок; элементы — это 1..capacity - 1, а ноль означает отсутствие элемента.</para>
        /// </param>
        /// <param name="heads">
        /// <para>The number of lists; the heads are 0..heads - 1.</para>
        /// <para>Число списков; головные элементы — это 0..heads - 1.</para>
        /// </param>
        public RelativeCircularDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

        /// <summary>
        /// <para>Returns a view of one list of the storage, through which the list tests read and change it.</para>
        /// <para>Возвращает представление одного списка хранилища, через которое тесты списков читают и изменяют его.</para>
        /// </summary>
        /// <param name="head">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>A new circular view of the list of <paramref name="head"/>; every call allocates a new view.</para>
        /// <para>Новое кольцевое представление списка элемента <paramref name="head"/>; каждый вызов создаёт новое представление.</para>
        /// </returns>
        public IInspectableList For(uint head) => new View(this, head);

        /// <summary>
        /// <para>Returns the size of one list of the storage.</para>
        /// <para>Возвращает размер одного списка хранилища.</para>
        /// </summary>
        /// <param name="head">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements in the list of <paramref name="head"/>.</para>
        /// <para>Число элементов в списке элемента <paramref name="head"/>.</para>
        /// </returns>
        public uint SizeOf(uint head) => _size[head];

        /// <summary>
        /// <para>Reads the first element of the list.</para>
        /// <para>Читает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetFirst(uint headElement) => _first[headElement];

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetLast(uint headElement) => _last[headElement];

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        protected override uint GetSize(uint headElement) => _size[headElement];

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;

        /// <summary>
        /// <para>Reads the previous link of the element.</para>
        /// <para>Читает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is read.</para>
        /// <para>Элемент, предыдущая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element before <paramref name="element"/>, or zero.</para>
        /// <para>Элемент перед <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetPrevious(uint element) => _previous[element];

        /// <summary>
        /// <para>Reads the next link of the element.</para>
        /// <para>Читает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is read.</para>
        /// <para>Элемент, следующая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element after <paramref name="element"/>, or zero.</para>
        /// <para>Элемент после <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetNext(uint element) => _next[element];

        /// <summary>
        /// <para>Writes the previous link of the element.</para>
        /// <para>Записывает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is written.</para>
        /// <para>Элемент, предыдущая ссылка которого записывается.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new element before <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент перед <paramref name="element"/> или ноль.</para>
        /// </param>
        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        /// <summary>
        /// <para>Writes the next link of the element.</para>
        /// <para>Записывает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is written.</para>
        /// <para>Элемент, следующая ссылка которого записывается.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new element after <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент после <paramref name="element"/> или ноль.</para>
        /// </param>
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

        /// <summary>
        /// <para>Creates the storage with every list empty.</para>
        /// <para>Создаёт хранилище, в котором все списки пусты.</para>
        /// </summary>
        /// <param name="capacity">
        /// <para>The length of the link arrays; the elements are 1..capacity - 1 and zero means no element.</para>
        /// <para>Длина массивов ссылок; элементы — это 1..capacity - 1, а ноль означает отсутствие элемента.</para>
        /// </param>
        /// <param name="heads">
        /// <para>The number of lists; the heads are 0..heads - 1.</para>
        /// <para>Число списков; головные элементы — это 0..heads - 1.</para>
        /// </param>
        public RelativeOpenDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

        /// <summary>
        /// <para>Returns a view of one list of the storage, through which the list tests read and change it.</para>
        /// <para>Возвращает представление одного списка хранилища, через которое тесты списков читают и изменяют его.</para>
        /// </summary>
        /// <param name="head">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>A new open view of the list of <paramref name="head"/>; every call allocates a new view.</para>
        /// <para>Новое незамкнутое представление списка элемента <paramref name="head"/>; каждый вызов создаёт новое представление.</para>
        /// </returns>
        public IInspectableList For(uint head) => new View(this, head);

        /// <summary>
        /// <para>Returns the size of one list of the storage.</para>
        /// <para>Возвращает размер одного списка хранилища.</para>
        /// </summary>
        /// <param name="head">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements in the list of <paramref name="head"/>.</para>
        /// <para>Число элементов в списке элемента <paramref name="head"/>.</para>
        /// </returns>
        public uint SizeOf(uint head) => _size[head];

        /// <summary>
        /// <para>Reads the first element of the list.</para>
        /// <para>Читает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The first element, or zero when the list is empty.</para>
        /// <para>Первый элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetFirst(uint headElement) => _first[headElement];

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        protected override uint GetLast(uint headElement) => _last[headElement];

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        protected override uint GetSize(uint headElement) => _size[headElement];

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetFirst(uint headElement, uint element) => _first[headElement] = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        protected override void SetLast(uint headElement, uint element) => _last[headElement] = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, который определяет список.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        protected override void SetSize(uint headElement, uint size) => _size[headElement] = size;

        /// <summary>
        /// <para>Reads the previous link of the element.</para>
        /// <para>Читает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is read.</para>
        /// <para>Элемент, предыдущая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element before <paramref name="element"/>, or zero.</para>
        /// <para>Элемент перед <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetPrevious(uint element) => _previous[element];

        /// <summary>
        /// <para>Reads the next link of the element.</para>
        /// <para>Читает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is read.</para>
        /// <para>Элемент, следующая ссылка которого читается.</para>
        /// </param>
        /// <returns>
        /// <para>The element after <paramref name="element"/>, or zero.</para>
        /// <para>Элемент после <paramref name="element"/> или ноль.</para>
        /// </returns>
        protected override uint GetNext(uint element) => _next[element];

        /// <summary>
        /// <para>Writes the previous link of the element.</para>
        /// <para>Записывает предыдущую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose previous link is written.</para>
        /// <para>Элемент, предыдущая ссылка которого записывается.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The new element before <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент перед <paramref name="element"/> или ноль.</para>
        /// </param>
        protected override void SetPrevious(uint element, uint previous) => _previous[element] = previous;

        /// <summary>
        /// <para>Writes the next link of the element.</para>
        /// <para>Записывает следующую ссылку элемента.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The element whose next link is written.</para>
        /// <para>Элемент, следующая ссылка которого записывается.</para>
        /// </param>
        /// <param name="next">
        /// <para>The new element after <paramref name="element"/>, or zero.</para>
        /// <para>Новый элемент после <paramref name="element"/> или ноль.</para>
        /// </param>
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
