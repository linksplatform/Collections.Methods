using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of an absolute circular doubly linked list: a single list whose first element, last element and size are stored by the derived class, and whose last element links forward to the first one while the first element links back to the last one.</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов абсолютного кольцевого двусвязного списка: единственного списка, первый элемент, последний элемент и размер которого хранит производный класс, а последний элемент ссылается вперёд на первый, тогда как первый ссылается назад на последний.</para>
    /// </summary>
    /// <remarks>
    /// <para>An empty list has zero as both its first and last element. A list of one element links that element to itself in both directions.</para>
    /// <para>У пустого списка и первый, и последний элемент равны нулю. В списке из одного элемента этот элемент ссылается сам на себя в обоих направлениях.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    /// <seealso cref="AbsoluteDoublyLinkedListMethodsBase{TElement}"/>
    public abstract class AbsoluteCircularDoublyLinkedListMethods<TElement> : AbsoluteDoublyLinkedListMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Inserts a new element into the list immediately before the base element and increases the size by one. If the base element is the first element, the new element becomes the first one.</para>
        /// <para>Вставляет новый элемент в список непосредственно перед базовым элементом и увеличивает размер на единицу. Если базовый элемент является первым, новый элемент становится первым.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list.</para>
        /// <para>Индекс элемента, который уже находится в списке.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachBefore(TElement baseElement, TElement newElement)
        {
            var list = new Forwarder(this);
            AbsoluteCircularDoublyLinkedListExtensions.AttachBefore(ref list, baseElement, newElement);
        }

        /// <summary>
        /// <para>Inserts a new element into the list immediately after the base element and increases the size by one. If the base element is the last element, the new element becomes the last one.</para>
        /// <para>Вставляет новый элемент в список сразу после базового элемента и увеличивает размер на единицу. Если базовый элемент является последним, новый элемент становится последним.</para>
        /// </summary>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list.</para>
        /// <para>Индекс элемента, который уже находится в списке.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAfter(TElement baseElement, TElement newElement)
        {
            var list = new Forwarder(this);
            AbsoluteCircularDoublyLinkedListExtensions.AttachAfter(ref list, baseElement, newElement);
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list and increases the size by one. If the list is empty, the element becomes both its first and last element and links to itself in both directions.</para>
        /// <para>Вставляет элемент в начало списка и увеличивает размер на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом и ссылается сам на себя в обоих направлениях.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAsFirst(TElement element)
        {
            var list = new Forwarder(this);
            AbsoluteCircularDoublyLinkedListExtensions.AttachAsFirst(ref list, element);
        }

        /// <summary>
        /// <para>Inserts the element at the end of the list and increases the size by one. If the list is empty, the element is attached as its only element by <see cref="AttachAsFirst(TElement)"/>.</para>
        /// <para>Вставляет элемент в конец списка и увеличивает размер на единицу. Если список пуст, элемент присоединяется как единственный с помощью <see cref="AttachAsFirst(TElement)"/>.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAsLast(TElement element)
        {
            var list = new Forwarder(this);
            AbsoluteCircularDoublyLinkedListExtensions.AttachAsLast(ref list, element);
        }

        /// <summary>
        /// <para>Removes the element from the list: links its previous and next elements to each other, moves the first or last element of the list to a neighbour if the removed element was one of them, empties the list if it was the only element, resets the links of the removed element to zero and decreases the size by one.</para>
        /// <para>Удаляет элемент из списка: связывает друг с другом его предыдущий и следующий элементы, переносит первый или последний элемент списка на соседний, если удаляемый элемент был одним из них, опустошает список, если элемент был единственным, обнуляет ссылки удалённого элемента и уменьшает размер на единицу.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of an element that is in the list.</para>
        /// <para>Индекс элемента, который находится в списке.</para>
        /// </param>
        public void Detach(TElement element)
        {
            var list = new Forwarder(this);
            AbsoluteCircularDoublyLinkedListExtensions.Detach(ref list, element);
        }

        // Doxygen attributes the members of a nested type of a generic class to the outer class,
        // so this implementation detail is hidden from it; the C# XML documentation stays complete.
        //! \cond
        /// <summary>
        /// <para>Forwards the accessors of <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/> to the abstract members of this class, so that <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> serves this class too (dynamic polymorphism).</para>
        /// <para>Перенаправляет методы доступа <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/> абстрактным членам этого класса, чтобы <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> обслуживал и этот класс (динамический полиморфизм).</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
        private readonly struct Forwarder : IAbsoluteCircularDoublyLinkedListMethods<TElement>
        {
            private readonly AbsoluteCircularDoublyLinkedListMethods<TElement> _list;

            /// <summary>
            /// <para>Creates a forwarder to the methods of the list.</para>
            /// <para>Создаёт перенаправитель к методам списка.</para>
            /// </summary>
            /// <param name="list">
            /// <para>The list whose abstract members are called.</para>
            /// <para>Список, абстрактные члены которого вызываются.</para>
            /// </param>
            public Forwarder(AbsoluteCircularDoublyLinkedListMethods<TElement> list) => _list = list;

            /// <inheritdoc/>
            public TElement GetPrevious(TElement element) => _list.GetPrevious(element);

            /// <inheritdoc/>
            public TElement GetNext(TElement element) => _list.GetNext(element);

            /// <inheritdoc/>
            public void SetPrevious(TElement element, TElement previous) => _list.SetPrevious(element, previous);

            /// <inheritdoc/>
            public void SetNext(TElement element, TElement next) => _list.SetNext(element, next);

            /// <inheritdoc/>
            public TElement GetFirst() => _list.GetFirst();

            /// <inheritdoc/>
            public TElement GetLast() => _list.GetLast();

            /// <inheritdoc/>
            public TElement GetSize() => _list.GetSize();

            /// <inheritdoc/>
            public void SetFirst(TElement element) => _list.SetFirst(element);

            /// <inheritdoc/>
            public void SetLast(TElement element) => _list.SetLast(element);

            /// <inheritdoc/>
            public void SetSize(TElement size) => _list.SetSize(size);
        }
        //! \endcond
    }
}
