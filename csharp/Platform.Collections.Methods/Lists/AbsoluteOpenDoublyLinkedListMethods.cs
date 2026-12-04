using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of an absolute open doubly linked list: a single list whose first element, last element and size are stored by the derived class, and whose ends are not linked to each other (the first element has no previous element and the last element has no next element).</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов абсолютного незамкнутого двусвязного списка: единственного списка, первый элемент, последний элемент и размер которого хранит производный класс, а концы не связаны друг с другом (у первого элемента нет предыдущего, а у последнего нет следующего).</para>
    /// </summary>
    /// <remarks>
    /// <para>An empty list has zero as both its first and last element. The missing neighbours of the end elements are represented by zero links.</para>
    /// <para>У пустого списка и первый, и последний элемент равны нулю. Отсутствующие соседи крайних элементов представлены нулевыми ссылками.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    /// <seealso cref="AbsoluteDoublyLinkedListMethodsBase{TElement}"/>
    public abstract class AbsoluteOpenDoublyLinkedListMethods<TElement> : AbsoluteDoublyLinkedListMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Inserts a new element into the list immediately before the base element and increases the size by one. If the base element has no previous element, the new element becomes the first element of the list.</para>
        /// <para>Вставляет новый элемент в список непосредственно перед базовым элементом и увеличивает размер на единицу. Если у базового элемента нет предыдущего, новый элемент становится первым элементом списка.</para>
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
            if (baseElementPrevious == TElement.Zero)
            {
                SetFirst(newElement);
            }
            else
            {
                SetNext(baseElementPrevious, newElement);
            }
            SetPrevious(baseElement, newElement);
            IncrementSize();
        }

        /// <summary>
        /// <para>Inserts a new element into the list immediately after the base element and increases the size by one. If the base element has no next element, the new element becomes the last element of the list.</para>
        /// <para>Вставляет новый элемент в список сразу после базового элемента и увеличивает размер на единицу. Если у базового элемента нет следующего, новый элемент становится последним элементом списка.</para>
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
            if (baseElementNext == TElement.Zero)
            {
                SetLast(newElement);
            }
            else
            {
                SetPrevious(baseElementNext, newElement);
            }
            SetNext(baseElement, newElement);
            IncrementSize();
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list and increases the size by one. If the list is empty, the element becomes both its first and last element, and its previous and next links are set to zero.</para>
        /// <para>Вставляет элемент в начало списка и увеличивает размер на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом, а его ссылки на предыдущий и следующий элементы обнуляются.</para>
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
                SetPrevious(element, TElement.Zero);
                SetNext(element, TElement.Zero);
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
        /// <para>Removes the element from the list: links its previous and next elements to each other, makes the next element the first one if the removed element had no previous element, makes the previous element the last one if it had no next element, resets the links of the removed element to zero and decreases the size by one.</para>
        /// <para>Удаляет элемент из списка: связывает друг с другом его предыдущий и следующий элементы, делает следующий элемент первым, если у удаляемого элемента не было предыдущего, делает предыдущий элемент последним, если у него не было следующего, обнуляет ссылки удалённого элемента и уменьшает размер на единицу.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of an element that is in the list.</para>
        /// <para>Индекс элемента, который находится в списке.</para>
        /// </param>
        public void Detach(TElement element)
        {
            var elementPrevious = GetPrevious(element);
            var elementNext = GetNext(element);
            if (elementPrevious == TElement.Zero)
            {
                SetFirst(elementNext);
            }
            else
            {
                SetNext(elementPrevious, elementNext);
            }
            if (elementNext == TElement.Zero)
            {
                SetLast(elementPrevious);
            }
            else
            {
                SetPrevious(elementNext, elementPrevious);
            }
            SetPrevious(element, TElement.Zero);
            SetNext(element, TElement.Zero);
            DecrementSize();
        }
    }
}
