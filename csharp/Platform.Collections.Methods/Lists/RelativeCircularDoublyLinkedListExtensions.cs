using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of a relative circular doubly linked list stored by a structure that implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors are direct and can be inlined, without virtual calls.</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов относительного кольцевого двусвязного списка, который хранит структура, реализующая <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа прямые и могут быть встроены, без виртуальных вызовов.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class RelativeCircularDoublyLinkedListExtensions
    {
        /// <summary>
        /// <para>Inserts a new element into the list of the head element immediately before the base element and increases the size of that list by one. If the base element is the first element of the list, the new element becomes the first one.</para>
        /// <para>Вставляет новый элемент в список головного элемента непосредственно перед базовым элементом и увеличивает размер этого списка на единицу. Если базовый элемент является первым в списке, новый элемент становится первым.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the relative circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура относительного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachBefore<TSelf, TElement>(ref this TSelf list, TElement headElement, TElement baseElement, TElement newElement)
            where TSelf : struct, IRelativeCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementPrevious = list.GetPrevious(baseElement);
            list.SetPrevious(newElement, baseElementPrevious);
            list.SetNext(newElement, baseElement);
            if ((baseElement == list.GetFirst(headElement)))
            {
                list.SetFirst(headElement, newElement);
            }
            list.SetNext(baseElementPrevious, newElement);
            list.SetPrevious(baseElement, newElement);
            RelativeDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list, headElement);
        }

        /// <summary>
        /// <para>Inserts a new element into the list of the head element immediately after the base element and increases the size of that list by one. If the base element is the last element of the list, the new element becomes the last one.</para>
        /// <para>Вставляет новый элемент в список головного элемента сразу после базового элемента и увеличивает размер этого списка на единицу. Если базовый элемент является последним в списке, новый элемент становится последним.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the relative circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура относительного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAfter<TSelf, TElement>(ref this TSelf list, TElement headElement, TElement baseElement, TElement newElement)
            where TSelf : struct, IRelativeCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementNext = list.GetNext(baseElement);
            list.SetPrevious(newElement, baseElement);
            list.SetNext(newElement, baseElementNext);
            if ((baseElement == list.GetLast(headElement)))
            {
                list.SetLast(headElement, newElement);
            }
            list.SetPrevious(baseElementNext, newElement);
            list.SetNext(baseElement, newElement);
            RelativeDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list, headElement);
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list of the head element and increases the size of that list by one. If the list is empty, the element becomes both its first and last element and links to itself in both directions.</para>
        /// <para>Вставляет элемент в начало списка головного элемента и увеличивает размер этого списка на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом и ссылается сам на себя в обоих направлениях.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the relative circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура относительного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsFirst<TSelf, TElement>(ref this TSelf list, TElement headElement, TElement element)
            where TSelf : struct, IRelativeCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var first = list.GetFirst(headElement);
            if (first == TElement.Zero)
            {
                list.SetFirst(headElement, element);
                list.SetLast(headElement, element);
                list.SetPrevious(element, element);
                list.SetNext(element, element);
                RelativeDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list, headElement);
            }
            else
            {
                AttachBefore(ref list, headElement, first, element);
            }
        }

        /// <summary>
        /// <para>Inserts the element at the end of the list of the head element and increases the size of that list by one. If the list is empty, the element is attached as its only element by <see cref="AttachAsFirst{TSelf, TElement}(ref TSelf, TElement, TElement)"/>.</para>
        /// <para>Вставляет элемент в конец списка головного элемента и увеличивает размер этого списка на единицу. Если список пуст, элемент присоединяется как единственный с помощью <see cref="AttachAsFirst{TSelf, TElement}(ref TSelf, TElement, TElement)"/>.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the relative circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура относительного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsLast<TSelf, TElement>(ref this TSelf list, TElement headElement, TElement element)
            where TSelf : struct, IRelativeCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var last = list.GetLast(headElement);
            if (last == TElement.Zero)
            {
                AttachAsFirst(ref list, headElement, element);
            }
            else
            {
                AttachAfter(ref list, headElement, last, element);
            }
        }

        /// <summary>
        /// <para>Removes the element from the list of the head element: links its previous and next elements to each other, moves the first or last element of the list to a neighbour if the removed element was one of them, empties the list if it was the only element, resets the links of the removed element to zero and decreases the size of the list by one.</para>
        /// <para>Удаляет элемент из списка головного элемента: связывает друг с другом его предыдущий и следующий элементы, переносит первый или последний элемент списка на соседний, если удаляемый элемент был одним из них, опустошает список, если элемент был единственным, обнуляет ссылки удалённого элемента и уменьшает размер списка на единицу.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the relative circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура относительного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of an element that is in the list of <paramref name="headElement"/>.</para>
        /// <para>Индекс элемента, который находится в списке <paramref name="headElement"/>.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Detach<TSelf, TElement>(ref this TSelf list, TElement headElement, TElement element)
            where TSelf : struct, IRelativeCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var elementPrevious = list.GetPrevious(element);
            var elementNext = list.GetNext(element);
            if (elementNext == element)
            {
                list.SetFirst(headElement, TElement.Zero);
                list.SetLast(headElement, TElement.Zero);
            }
            else
            {
                list.SetNext(elementPrevious, elementNext);
                list.SetPrevious(elementNext, elementPrevious);
                if ((element == list.GetFirst(headElement)))
                {
                    list.SetFirst(headElement, elementNext);
                }
                if ((element == list.GetLast(headElement)))
                {
                    list.SetLast(headElement, elementPrevious);
                }
            }
            list.SetPrevious(element, TElement.Zero);
            list.SetNext(element, TElement.Zero);
            RelativeDoublyLinkedListExtensions.DecrementSize<TSelf, TElement>(ref list, headElement);
        }
    }
}
