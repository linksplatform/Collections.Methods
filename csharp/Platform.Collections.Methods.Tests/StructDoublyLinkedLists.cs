using System.Diagnostics.CodeAnalysis;
using Platform.Collections.Methods.Lists;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>A single circular doubly linked list stored by a structure that keeps the links in two arrays and the first element, the last element and the size in its own fields, so the extension methods must change it by reference; the list tests check <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> through it, the static polymorphism counterpart of <see cref="AbsoluteCircularDoublyLinkedList"/>.</para>
    /// <para>Один кольцевой двусвязный список, хранимый структурой, которая хранит ссылки в двух массивах, а первый элемент, последний элемент и размер — в собственных полях, поэтому методы расширения должны изменять её по ссылке; через неё тесты списков проверяют <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> — аналог <see cref="AbsoluteCircularDoublyLinkedList"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
    public struct StructAbsoluteCircularDoublyLinkedList : IAbsoluteCircularDoublyLinkedListMethods<uint>, IInspectableList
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
        public StructAbsoluteCircularDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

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
        public uint GetFirst() => _first;

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        public uint GetLast() => _last;

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        public uint GetSize() => _size;

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        public void SetFirst(uint element) => _first = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        public void SetLast(uint element) => _last = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        public void SetSize(uint size) => _size = size;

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
        public uint GetPrevious(uint element) => _previous[element];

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
        public uint GetNext(uint element) => _next[element];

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
        public void SetPrevious(uint element, uint previous) => _previous[element] = previous;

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
        public void SetNext(uint element, uint next) => _next[element] = next;

        // Doxygen misreads explicit interface implementations, so they are hidden from it.
        // the members are documented by IInspectableList.
        //! \cond
        /// <inheritdoc/>
        void IInspectableList.AttachBefore(uint baseElement, uint newElement) => this.AttachBefore(baseElement, newElement);

        /// <inheritdoc/>
        void IInspectableList.AttachAfter(uint baseElement, uint newElement) => this.AttachAfter(baseElement, newElement);

        /// <inheritdoc/>
        void IInspectableList.AttachAsFirst(uint element) => this.AttachAsFirst(element);

        /// <inheritdoc/>
        void IInspectableList.AttachAsLast(uint element) => this.AttachAsLast(element);

        /// <inheritdoc/>
        void IInspectableList.Detach(uint element) => this.Detach(element);
        //! \endcond
    }

    /// <summary>
    /// <para>A single open doubly linked list stored by a structure that keeps the links in two arrays and the first element, the last element and the size in its own fields, so the extension methods must change it by reference; the list tests check <see cref="AbsoluteOpenDoublyLinkedListExtensions"/> through it, the static polymorphism counterpart of <see cref="AbsoluteOpenDoublyLinkedList"/>.</para>
    /// <para>Один незамкнутый двусвязный список, хранимый структурой, которая хранит ссылки в двух массивах, а первый элемент, последний элемент и размер — в собственных полях, поэтому методы расширения должны изменять её по ссылке; через неё тесты списков проверяют <see cref="AbsoluteOpenDoublyLinkedListExtensions"/> — аналог <see cref="AbsoluteOpenDoublyLinkedList"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
    public struct StructAbsoluteOpenDoublyLinkedList : IAbsoluteOpenDoublyLinkedListMethods<uint>, IInspectableList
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
        public StructAbsoluteOpenDoublyLinkedList(int capacity) => (_previous, _next) = (new uint[capacity], new uint[capacity]);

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
        public uint GetFirst() => _first;

        /// <summary>
        /// <para>Reads the last element of the list.</para>
        /// <para>Читает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The last element, or zero when the list is empty.</para>
        /// <para>Последний элемент или ноль, если список пуст.</para>
        /// </returns>
        public uint GetLast() => _last;

        /// <summary>
        /// <para>Reads the size of the list.</para>
        /// <para>Читает размер списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The number of elements in the list.</para>
        /// <para>Число элементов в списке.</para>
        /// </returns>
        public uint GetSize() => _size;

        /// <summary>
        /// <para>Writes the first element of the list.</para>
        /// <para>Записывает первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new first element, or zero when the list becomes empty.</para>
        /// <para>Новый первый элемент или ноль, если список становится пустым.</para>
        /// </param>
        public void SetFirst(uint element) => _first = element;

        /// <summary>
        /// <para>Writes the last element of the list.</para>
        /// <para>Записывает последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The new last element, or zero when the list becomes empty.</para>
        /// <para>Новый последний элемент или ноль, если список становится пустым.</para>
        /// </param>
        public void SetLast(uint element) => _last = element;

        /// <summary>
        /// <para>Writes the size of the list.</para>
        /// <para>Записывает размер списка.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое число элементов в списке.</para>
        /// </param>
        public void SetSize(uint size) => _size = size;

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
        public uint GetPrevious(uint element) => _previous[element];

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
        public uint GetNext(uint element) => _next[element];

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
        public void SetPrevious(uint element, uint previous) => _previous[element] = previous;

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
        public void SetNext(uint element, uint next) => _next[element] = next;

        // Doxygen misreads explicit interface implementations, so they are hidden from it.
        // the members are documented by IInspectableList.
        //! \cond
        /// <inheritdoc/>
        void IInspectableList.AttachBefore(uint baseElement, uint newElement) => this.AttachBefore(baseElement, newElement);

        /// <inheritdoc/>
        void IInspectableList.AttachAfter(uint baseElement, uint newElement) => this.AttachAfter(baseElement, newElement);

        /// <inheritdoc/>
        void IInspectableList.AttachAsFirst(uint element) => this.AttachAsFirst(element);

        /// <inheritdoc/>
        void IInspectableList.AttachAsLast(uint element) => this.AttachAsLast(element);

        /// <inheritdoc/>
        void IInspectableList.Detach(uint element) => this.Detach(element);
        //! \endcond
    }

    /// <summary>
    /// <para>Several circular lists stored by a structure that keeps the links, the first and last elements and the sizes in arrays; each list is identified by its head element; the list tests check <see cref="RelativeCircularDoublyLinkedListExtensions"/> through it, the static polymorphism counterpart of <see cref="RelativeCircularDoublyLinkedList"/>.</para>
    /// <para>Несколько кольцевых списков, хранимых структурой, которая хранит ссылки, первые и последние элементы и размеры в массивах; каждый список определяется своим головным элементом; через неё тесты списков проверяют <see cref="RelativeCircularDoublyLinkedListExtensions"/> — аналог <see cref="RelativeCircularDoublyLinkedList"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
    public struct StructRelativeCircularDoublyLinkedList : IRelativeCircularDoublyLinkedListMethods<uint>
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
        public StructRelativeCircularDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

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
        public uint GetFirst(uint headElement) => _first[headElement];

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
        public uint GetLast(uint headElement) => _last[headElement];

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
        public uint GetSize(uint headElement) => _size[headElement];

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
        public void SetFirst(uint headElement, uint element) => _first[headElement] = element;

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
        public void SetLast(uint headElement, uint element) => _last[headElement] = element;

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
        public void SetSize(uint headElement, uint size) => _size[headElement] = size;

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
        public uint GetPrevious(uint element) => _previous[element];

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
        public uint GetNext(uint element) => _next[element];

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
        public void SetPrevious(uint element, uint previous) => _previous[element] = previous;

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
        public void SetNext(uint element, uint next) => _next[element] = next;

        private sealed class View : IInspectableList
        {
            private StructRelativeCircularDoublyLinkedList _list;
            private readonly uint _head;

            public View(StructRelativeCircularDoublyLinkedList list, uint head) => (_list, _head) = (list, head);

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
    /// <para>Several open lists stored by a structure that keeps the links, the first and last elements and the sizes in arrays; each list is identified by its head element; the list tests check <see cref="RelativeOpenDoublyLinkedListExtensions"/> through it, the static polymorphism counterpart of <see cref="RelativeOpenDoublyLinkedList"/>.</para>
    /// <para>Несколько незамкнутых списков, хранимых структурой, которая хранит ссылки, первые и последние элементы и размеры в массивах; каждый список определяется своим головным элементом; через неё тесты списков проверяют <see cref="RelativeOpenDoublyLinkedListExtensions"/> — аналог <see cref="RelativeOpenDoublyLinkedList"/> со статическим полиморфизмом.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
    public struct StructRelativeOpenDoublyLinkedList : IRelativeOpenDoublyLinkedListMethods<uint>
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
        public StructRelativeOpenDoublyLinkedList(int capacity, int heads) => (_previous, _next, _first, _last, _size) = (new uint[capacity], new uint[capacity], new uint[heads], new uint[heads], new uint[heads]);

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
        public uint GetFirst(uint headElement) => _first[headElement];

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
        public uint GetLast(uint headElement) => _last[headElement];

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
        public uint GetSize(uint headElement) => _size[headElement];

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
        public void SetFirst(uint headElement, uint element) => _first[headElement] = element;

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
        public void SetLast(uint headElement, uint element) => _last[headElement] = element;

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
        public void SetSize(uint headElement, uint size) => _size[headElement] = size;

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
        public uint GetPrevious(uint element) => _previous[element];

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
        public uint GetNext(uint element) => _next[element];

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
        public void SetPrevious(uint element, uint previous) => _previous[element] = previous;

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
        public void SetNext(uint element, uint next) => _next[element] = next;

        private sealed class View : IInspectableList
        {
            private StructRelativeOpenDoublyLinkedList _list;
            private readonly uint _head;

            public View(StructRelativeOpenDoublyLinkedList list, uint head) => (_list, _head) = (list, head);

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
