using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of relative circular doubly linked lists: each list is identified by its head element, which stores the first element, last element and size of that list, and in each list the last element links forward to the first one while the first element links back to the last one.</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов относительных кольцевых двусвязных списков: каждый список обозначается своим головным элементом, который хранит первый элемент, последний элемент и размер этого списка, а в каждом списке последний элемент ссылается вперёд на первый, тогда как первый ссылается назад на последний.</para>
    /// </summary>
    /// <remarks>
    /// <para>An empty list has zero as both its first and last element. A list of one element links that element to itself in both directions.</para>
    /// <para>У пустого списка и первый, и последний элемент равны нулю. В списке из одного элемента этот элемент ссылается сам на себя в обоих направлениях.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    /// <seealso cref="RelativeDoublyLinkedListMethodsBase{TElement}"/>
    public abstract class RelativeCircularDoublyLinkedListMethods<TElement> : RelativeDoublyLinkedListMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Inserts a new element into the list of the head element immediately before the base element and increases the size of that list by one. If the base element is the first element of the list, the new element becomes the first one.</para>
        /// <para>Вставляет новый элемент в список головного элемента непосредственно перед базовым элементом и увеличивает размер этого списка на единицу. Если базовый элемент является первым в списке, новый элемент становится первым.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list of <paramref name="headElement"/>.</para>
        /// <para>Индекс элемента, который уже находится в списке <paramref name="headElement"/>.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachBefore(TElement headElement, TElement baseElement, TElement newElement)
        {
            var baseElementPrevious = GetPrevious(baseElement);
            SetPrevious(newElement, baseElementPrevious);
            SetNext(newElement, baseElement);
            if ((baseElement == GetFirst(headElement)))
            {
                SetFirst(headElement, newElement);
            }
            SetNext(baseElementPrevious, newElement);
            SetPrevious(baseElement, newElement);
            IncrementSize(headElement);
        }

        /// <summary>
        /// <para>Inserts a new element into the list of the head element immediately after the base element and increases the size of that list by one. If the base element is the last element of the list, the new element becomes the last one.</para>
        /// <para>Вставляет новый элемент в список головного элемента сразу после базового элемента и увеличивает размер этого списка на единицу. Если базовый элемент является последним в списке, новый элемент становится последним.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list of <paramref name="headElement"/>.</para>
        /// <para>Индекс элемента, который уже находится в списке <paramref name="headElement"/>.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAfter(TElement headElement, TElement baseElement, TElement newElement)
        {
            var baseElementNext = GetNext(baseElement);
            SetPrevious(newElement, baseElement);
            SetNext(newElement, baseElementNext);
            if ((baseElement == GetLast(headElement)))
            {
                SetLast(headElement, newElement);
            }
            SetPrevious(baseElementNext, newElement);
            SetNext(baseElement, newElement);
            IncrementSize(headElement);
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list of the head element and increases the size of that list by one. If the list is empty, the element becomes both its first and last element and links to itself in both directions.</para>
        /// <para>Вставляет элемент в начало списка головного элемента и увеличивает размер этого списка на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом и ссылается сам на себя в обоих направлениях.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAsFirst(TElement headElement, TElement element)
        {
            var first = GetFirst(headElement);
            if (first == TElement.Zero)
            {
                SetFirst(headElement, element);
                SetLast(headElement, element);
                SetPrevious(element, element);
                SetNext(element, element);
                IncrementSize(headElement);
            }
            else
            {
                AttachBefore(headElement, first, element);
            }
        }

        /// <summary>
        /// <para>Inserts the element at the end of the list of the head element and increases the size of that list by one. If the list is empty, the element is attached as its only element by <see cref="AttachAsFirst(TElement, TElement)"/>.</para>
        /// <para>Вставляет элемент в конец списка головного элемента и увеличивает размер этого списка на единицу. Если список пуст, элемент присоединяется как единственный с помощью <see cref="AttachAsFirst(TElement, TElement)"/>.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public void AttachAsLast(TElement headElement, TElement element)
        {
            var last = GetLast(headElement);
            if (last == TElement.Zero)
            {
                AttachAsFirst(headElement, element);
            }
            else
            {
                AttachAfter(headElement, last, element);
            }
        }

        /// <summary>
        /// <para>Removes the element from the list of the head element: links its previous and next elements to each other, moves the first or last element of the list to a neighbour if the removed element was one of them, empties the list if it was the only element, resets the links of the removed element to zero and decreases the size of the list by one.</para>
        /// <para>Удаляет элемент из списка головного элемента: связывает друг с другом его предыдущий и следующий элементы, переносит первый или последний элемент списка на соседний, если удаляемый элемент был одним из них, опустошает список, если элемент был единственным, обнуляет ссылки удалённого элемента и уменьшает размер списка на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of an element that is in the list of <paramref name="headElement"/>.</para>
        /// <para>Индекс элемента, который находится в списке <paramref name="headElement"/>.</para>
        /// </param>
        public void Detach(TElement headElement, TElement element)
        {
            var elementPrevious = GetPrevious(element);
            var elementNext = GetNext(element);
            if (elementNext == element)
            {
                SetFirst(headElement, TElement.Zero);
                SetLast(headElement, TElement.Zero);
            }
            else
            {
                SetNext(elementPrevious, elementNext);
                SetPrevious(elementNext, elementPrevious);
                if ((element == GetFirst(headElement)))
                {
                    SetFirst(headElement, elementNext);
                }
                if ((element == GetLast(headElement)))
                {
                    SetLast(headElement, elementPrevious);
                }
            }
            SetPrevious(element, TElement.Zero);
            SetNext(element, TElement.Zero);
            DecrementSize(headElement);
        }
    }
}
