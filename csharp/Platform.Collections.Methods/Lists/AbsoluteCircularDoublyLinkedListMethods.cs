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
            var baseElementPrevious = GetPrevious(baseElement);
            SetPrevious(newElement, baseElementPrevious);
            SetNext(newElement, baseElement);
            if ((baseElement == GetFirst()))
            {
                SetFirst(newElement);
            }
            SetNext(baseElementPrevious, newElement);
            SetPrevious(baseElement, newElement);
            IncrementSize();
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
            var baseElementNext = GetNext(baseElement);
            SetPrevious(newElement, baseElement);
            SetNext(newElement, baseElementNext);
            if ((baseElement == GetLast()))
            {
                SetLast(newElement);
            }
            SetPrevious(baseElementNext, newElement);
            SetNext(baseElement, newElement);
            IncrementSize();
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
            var first = GetFirst();
            if (first == TElement.Zero)
            {
                SetFirst(element);
                SetLast(element);
                SetPrevious(element, element);
                SetNext(element, element);
                IncrementSize();
            }
            else
            {
                AttachBefore(first, element);
            }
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
            var last = GetLast();
            if (last == TElement.Zero)
            {
                AttachAsFirst(element);
            }
            else
            {
                AttachAfter(last, element);
            }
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
            var elementPrevious = GetPrevious(element);
            var elementNext = GetNext(element);
            if (elementNext == element)
            {
                SetFirst(TElement.Zero);
                SetLast(TElement.Zero);
            }
            else
            {
                SetNext(elementPrevious, elementNext);
                SetPrevious(elementNext, elementPrevious);
                if ((element == GetFirst()))
                {
                    SetFirst(elementNext);
                }
                if ((element == GetLast()))
                {
                    SetLast(elementPrevious);
                }
            }
            SetPrevious(element, TElement.Zero);
            SetNext(element, TElement.Zero);
            DecrementSize();
        }
    }
}
