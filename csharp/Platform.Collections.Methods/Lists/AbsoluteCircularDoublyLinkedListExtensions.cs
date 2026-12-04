using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of an absolute circular doubly linked list stored by a structure that implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors are direct and can be inlined, without virtual calls.</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов абсолютного кольцевого двусвязного списка, который хранит структура, реализующая <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа прямые и могут быть встроены, без виртуальных вызовов.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class AbsoluteCircularDoublyLinkedListExtensions
    {
        /// <summary>
        /// <para>Inserts a new element into the list immediately before the base element and increases the size by one. If the base element is the first element, the new element becomes the first one.</para>
        /// <para>Вставляет новый элемент в список непосредственно перед базовым элементом и увеличивает размер на единицу. Если базовый элемент является первым, новый элемент становится первым.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list.</para>
        /// <para>Индекс элемента, который уже находится в списке.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachBefore<TSelf, TElement>(ref this TSelf list, TElement baseElement, TElement newElement)
            where TSelf : struct, IAbsoluteCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementPrevious = list.GetPrevious(baseElement);
            list.SetPrevious(newElement, baseElementPrevious);
            list.SetNext(newElement, baseElement);
            if ((baseElement == list.GetFirst()))
            {
                list.SetFirst(newElement);
            }
            list.SetNext(baseElementPrevious, newElement);
            list.SetPrevious(baseElement, newElement);
            AbsoluteDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list);
        }

        /// <summary>
        /// <para>Inserts a new element into the list immediately after the base element and increases the size by one. If the base element is the last element, the new element becomes the last one.</para>
        /// <para>Вставляет новый элемент в список сразу после базового элемента и увеличивает размер на единицу. Если базовый элемент является последним, новый элемент становится последним.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The index of an element that is already in the list.</para>
        /// <para>Индекс элемента, который уже находится в списке.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAfter<TSelf, TElement>(ref this TSelf list, TElement baseElement, TElement newElement)
            where TSelf : struct, IAbsoluteCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementNext = list.GetNext(baseElement);
            list.SetPrevious(newElement, baseElement);
            list.SetNext(newElement, baseElementNext);
            if ((baseElement == list.GetLast()))
            {
                list.SetLast(newElement);
            }
            list.SetPrevious(baseElementNext, newElement);
            list.SetNext(baseElement, newElement);
            AbsoluteDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list);
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list and increases the size by one. If the list is empty, the element becomes both its first and last element and links to itself in both directions.</para>
        /// <para>Вставляет элемент в начало списка и увеличивает размер на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом и ссылается сам на себя в обоих направлениях.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsFirst<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var first = list.GetFirst();
            if (first == TElement.Zero)
            {
                list.SetFirst(element);
                list.SetLast(element);
                list.SetPrevious(element, element);
                list.SetNext(element, element);
                AbsoluteDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list);
            }
            else
            {
                AttachBefore(ref list, first, element);
            }
        }

        /// <summary>
        /// <para>Inserts the element at the end of the list and increases the size by one. If the list is empty, the element is attached as its only element by <see cref="AttachAsFirst{TSelf, TElement}(ref TSelf, TElement)"/>.</para>
        /// <para>Вставляет элемент в конец списка и увеличивает размер на единицу. Если список пуст, элемент присоединяется как единственный с помощью <see cref="AttachAsFirst{TSelf, TElement}(ref TSelf, TElement)"/>.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsLast<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var last = list.GetLast();
            if (last == TElement.Zero)
            {
                AttachAsFirst(ref list, element);
            }
            else
            {
                AttachAfter(ref list, last, element);
            }
        }

        /// <summary>
        /// <para>Removes the element from the list: links its previous and next elements to each other, moves the first or last element of the list to a neighbour if the removed element was one of them, empties the list if it was the only element, resets the links of the removed element to zero and decreases the size by one.</para>
        /// <para>Удаляет элемент из списка: связывает друг с другом его предыдущий и следующий элементы, переносит первый или последний элемент списка на соседний, если удаляемый элемент был одним из них, опустошает список, если элемент был единственным, обнуляет ссылки удалённого элемента и уменьшает размер на единицу.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteCircularDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute circular doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного кольцевого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of an element that is in the list.</para>
        /// <para>Индекс элемента, который находится в списке.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Detach<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteCircularDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var elementPrevious = list.GetPrevious(element);
            var elementNext = list.GetNext(element);
            if (elementNext == element)
            {
                list.SetFirst(TElement.Zero);
                list.SetLast(TElement.Zero);
            }
            else
            {
                list.SetNext(elementPrevious, elementNext);
                list.SetPrevious(elementNext, elementPrevious);
                if ((element == list.GetFirst()))
                {
                    list.SetFirst(elementNext);
                }
                if ((element == list.GetLast()))
                {
                    list.SetLast(elementPrevious);
                }
            }
            list.SetPrevious(element, TElement.Zero);
            list.SetNext(element, TElement.Zero);
            AbsoluteDoublyLinkedListExtensions.DecrementSize<TSelf, TElement>(ref list);
        }
    }
}
