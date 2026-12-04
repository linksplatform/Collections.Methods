using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the methods that attach and detach elements of an absolute open doubly linked list stored by a structure that implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>. This is static polymorphism: every method is compiled for the structure, so the calls of its accessors are direct and can be inlined, without virtual calls.</para>
    /// <para>Предоставляет методы присоединения и отсоединения элементов абсолютного незамкнутого двусвязного списка, который хранит структура, реализующая <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>. Это статический полиморфизм: каждый метод компилируется для структуры, поэтому вызовы её методов доступа прямые и могут быть встроены, без виртуальных вызовов.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class AbsoluteOpenDoublyLinkedListExtensions
    {
        /// <summary>
        /// <para>Inserts a new element into the list immediately before the base element and increases the size by one. If the base element has no previous element, the new element becomes the first element of the list.</para>
        /// <para>Вставляет новый элемент в список непосредственно перед базовым элементом и увеличивает размер на единицу. Если у базового элемента нет предыдущего, новый элемент становится первым элементом списка.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute open doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного незамкнутого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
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
            where TSelf : struct, IAbsoluteOpenDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementPrevious = list.GetPrevious(baseElement);
            list.SetPrevious(newElement, baseElementPrevious);
            list.SetNext(newElement, baseElement);
            if (baseElementPrevious == TElement.Zero)
            {
                list.SetFirst(newElement);
            }
            else
            {
                list.SetNext(baseElementPrevious, newElement);
            }
            list.SetPrevious(baseElement, newElement);
            AbsoluteDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list);
        }

        /// <summary>
        /// <para>Inserts a new element into the list immediately after the base element and increases the size by one. If the base element has no next element, the new element becomes the last element of the list.</para>
        /// <para>Вставляет новый элемент в список сразу после базового элемента и увеличивает размер на единицу. Если у базового элемента нет следующего, новый элемент становится последним элементом списка.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute open doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного незамкнутого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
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
            where TSelf : struct, IAbsoluteOpenDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var baseElementNext = list.GetNext(baseElement);
            list.SetPrevious(newElement, baseElement);
            list.SetNext(newElement, baseElementNext);
            if (baseElementNext == TElement.Zero)
            {
                list.SetLast(newElement);
            }
            else
            {
                list.SetPrevious(baseElementNext, newElement);
            }
            list.SetNext(baseElement, newElement);
            AbsoluteDoublyLinkedListExtensions.IncrementSize<TSelf, TElement>(ref list);
        }

        /// <summary>
        /// <para>Inserts the element at the beginning of the list and increases the size by one. If the list is empty, the element becomes both its first and last element, and its previous and next links are set to zero.</para>
        /// <para>Вставляет элемент в начало списка и увеличивает размер на единицу. Если список пуст, элемент становится одновременно его первым и последним элементом, а его ссылки на предыдущий и следующий элементы обнуляются.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute open doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного незамкнутого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsFirst<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteOpenDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var first = list.GetFirst();
            if (first == TElement.Zero)
            {
                list.SetFirst(element);
                list.SetLast(element);
                list.SetPrevious(element, TElement.Zero);
                list.SetNext(element, TElement.Zero);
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
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute open doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного незамкнутого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the element to insert; it must not belong to any list.</para>
        /// <para>Индекс вставляемого элемента; он не должен принадлежать ни одному списку.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AttachAsLast<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteOpenDoublyLinkedListMethods<TElement>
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
        /// <para>Removes the element from the list: links its previous and next elements to each other, makes the next element the first one if the removed element had no previous element, makes the previous element the last one if it had no next element, resets the links of the removed element to zero and decreases the size by one.</para>
        /// <para>Удаляет элемент из списка: связывает друг с другом его предыдущий и следующий элементы, делает следующий элемент первым, если у удаляемого элемента не было предыдущего, делает предыдущий элемент последним, если у него не было следующего, обнуляет ссылки удалённого элемента и уменьшает размер на единицу.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; its accessors are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IAbsoluteOpenDoublyLinkedListMethods{TElement}"/>; её методы доступа вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the absolute open doubly linked list; it is passed by reference, so a structure that keeps the first element, the last element or the size in its own fields sees the changes.</para>
        /// <para>Структура абсолютного незамкнутого двусвязного списка; она передаётся по ссылке, поэтому структура, хранящая первый элемент, последний элемент или размер в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of an element that is in the list.</para>
        /// <para>Индекс элемента, который находится в списке.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Detach<TSelf, TElement>(ref this TSelf list, TElement element)
            where TSelf : struct, IAbsoluteOpenDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var elementPrevious = list.GetPrevious(element);
            var elementNext = list.GetNext(element);
            if (elementPrevious == TElement.Zero)
            {
                list.SetFirst(elementNext);
            }
            else
            {
                list.SetNext(elementPrevious, elementNext);
            }
            if (elementNext == TElement.Zero)
            {
                list.SetLast(elementPrevious);
            }
            else
            {
                list.SetPrevious(elementNext, elementPrevious);
            }
            list.SetPrevious(element, TElement.Zero);
            list.SetNext(element, TElement.Zero);
            AbsoluteDoublyLinkedListExtensions.DecrementSize<TSelf, TElement>(ref list);
        }
    }
}
